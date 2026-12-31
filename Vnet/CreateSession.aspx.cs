using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Globalization;

public partial class CreateSession : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // only signed in users can create a session
        if (Session["userName"] == null || Session["userId"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        // a session always belongs to the volunteer work that was chosen on the volunteering page
        if (Session["volunteerWorkId"] == null)
        {
            Response.Redirect("Volunteering.aspx");
        }

        lblCityError.Text = "";
        lblAddressError.Text = "";
        lblMessageError.Text = "";
        lblMaxParticipantsError.Text = "";
        lblStartError.Text = "";
        lblEndError.Text = "";

        if (!IsPostBack)
        {
            UsersService us = new UsersService();
            DataSet cities = us.GetAllCities();

            CScity.DataSource = cities;
            CScity.DataTextField = "city";
            CScity.DataValueField = "id";
            CScity.DataBind();
        }
    }

    protected void btnCreate_Click(object sender, EventArgs e)
    {
        string address = CSaddress.Text.Trim();
        string message = CSmessage.Text.Trim();
        string startText = CSstartDate.Text.Trim() + " " + CSstartTime.Text.Trim();
        string endText = CSendDate.Text.Trim() + " " + CSendTime.Text.Trim();
        int cityId = 1;
        int maxParticipants = 0;
        DateTime start = DateTime.MinValue;
        DateTime end = DateTime.MinValue;

        bool isValid = true;

        // server side checks - a message under each field
        if (address.Length < 2)
        {
            lblAddressError.Text = "Address must contain at least 2 characters.";
            isValid = false;
        }

        if (message.Length < 10)
        {
            lblMessageError.Text = "Message must contain at least 10 characters.";
            isValid = false;
        }

        // max participants: TryParse returns false if the text is not a whole number
        if (!int.TryParse(CSmaxParticipants.Text.Trim(), out maxParticipants) || maxParticipants < 1 || maxParticipants > 10000)
        {
            lblMaxParticipantsError.Text = "Max participants must be a number from 1 to 10000.";
            isValid = false;
        }

        // city: the dropdown value is the city id (empty only if the table has no rows)
        if (CScity.SelectedValue == "")
        {
            lblCityError.Text = "Please select a city.";
            isValid = false;
        }
        else
        {
            cityId = int.Parse(CScity.SelectedValue);
        }

        // the date and time textboxes give a date like 2026-01-15 and a time like 10:30
        // the browser sets these formats, so we parse with the invariant culture
        string[] dateFormats = { "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd H:mm" };

        // start date and time: both must be filled and together form a real date
        if (CSstartDate.Text.Trim() == "" || CSstartTime.Text.Trim() == "")
        {
            lblStartError.Text = "Please enter start date and time.";
            isValid = false;
        }
        else if (!DateTime.TryParseExact(startText, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out start))
        {
            lblStartError.Text = "Invalid start date or time.";
            isValid = false;
        }

        // end date and time: both must be filled and together form a real date
        if (CSendDate.Text.Trim() == "" || CSendTime.Text.Trim() == "")
        {
            lblEndError.Text = "Please enter end date and time.";
            isValid = false;
        }
        else if (!DateTime.TryParseExact(endText, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out end))
        {
            lblEndError.Text = "Invalid end date or time.";
            isValid = false;
        }

        // the session must end after it starts (only checked when both dates are valid)
        if (isValid && end <= start)
        {
            lblEndError.Text = "End must be after start.";
            isValid = false;
        }

        if (isValid)
        {
            int volunteerId = (int)Session["volunteerWorkId"];

            // a new session is active by default
            VolunteerSession s1 = new VolunteerSession(volunteerId, cityId, address, maxParticipants, message, start, end, true);
            s1.insertIntoDB();

            Response.Redirect("Sessions.aspx");
        }
    }
}