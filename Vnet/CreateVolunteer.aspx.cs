using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;

public partial class CreateVolunteer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // only signed in users can create a volunteering
        if (Session["userName"] == null || Session["userId"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        lblTitleError.Text = "";
        lblDescriptionError.Text = "";
        lblTypeError.Text = "";
        lblMinAgeError.Text = "";
        lblAssociationError.Text = "";
        lblImageError.Text = "";

        if (!IsPostBack)
        {
            VolunteerWorkService vs = new VolunteerWorkService();
            DataSet types = vs.GetAllTypes();

            CVtype.DataSource = types;
            CVtype.DataTextField = "Type";
            CVtype.DataValueField = "ID";
            CVtype.DataBind();
        }
    }

    protected void btnCreate_Click(object sender, EventArgs e)
    {
        string title = CVtitle.Text.Trim();
        string description = CVdescription.Text.Trim();
        string associationNum = CVassociationNum.Text.Trim();
        bool requiresTraining = CVrequiresTraining.Checked;
        int type = 0;
        int minAge = 0;
        string image = "";

        bool isValid = true;

        // server side checks - a message under each field
        if (title.Length < 2)
        {
            lblTitleError.Text = "Title must contain at least 2 characters.";
            isValid = false;
        }

        if (description.Length < 10)
        {
            lblDescriptionError.Text = "Description must contain at least 10 characters.";
            isValid = false;
        }

        // type: the dropdown value is the type id (empty only if the table has no rows)
        if (CVtype.SelectedValue == "")
        {
            lblTypeError.Text = "Please select a type.";
            isValid = false;
        }
        else
        {
            type = int.Parse(CVtype.SelectedValue);
        }

        // TryParse returns false if the text is not a whole number
        if (!int.TryParse(CVminAge.Text.Trim(), out minAge) || minAge < 1 || minAge > 120)
        {
            lblMinAgeError.Text = "Minimum age must be a number from 1 to 120.";
            isValid = false;
        }

        // association number: can be empty, otherwise exactly 9 digits
        if (associationNum != "" && (associationNum.Length != 9 || !associationNum.All(char.IsDigit)))
        {
            lblAssociationError.Text = "Association number must be 9 digits.";
            isValid = false;
        }

        // image: can be empty, otherwise only png or jpeg
        if (CVimage.HasFile)
        {
            string extension = Path.GetExtension(CVimage.FileName).ToLower();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                lblImageError.Text = "Only png or jpeg files.";
                isValid = false;
            }
        }

        if (isValid)
        {
            // the path of the picture in the Pictures folder, this is what the db keeps
            if (CVimage.HasFile)
            {
                Directory.CreateDirectory(Server.MapPath("~/Pictures/"));
                // the time makes the name unique, so pictures don't replace each other
                image = "Pictures/" + DateTime.Now.Ticks + Path.GetExtension(CVimage.FileName);
            }

            int authorId = (int)Session["userId"];

            VolunteerWork v1 = new VolunteerWork(title, description, type, minAge, associationNum, image, requiresTraining, authorId);
            v1.insertIntoDB();

            // save the file only after the db insert worked
            if (CVimage.HasFile)
            {
                CVimage.SaveAs(Server.MapPath("~/" + image));
            }

            Response.Redirect("Home.aspx");
        }
    }
}