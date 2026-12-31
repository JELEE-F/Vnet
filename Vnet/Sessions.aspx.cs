using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Sessions : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // a sessions page always belongs to the volunteer work that was chosen earlier
        if (Session["volunteerWorkId"] == null)
        {
            Response.Redirect("Volunteering.aspx");
        }

        if (!IsPostBack)
        {
            BindDataList();
        }
    }

    // gets the sessions of the volunteer work in the session and shows them in the DataList
    private void BindDataList()
    {
        int volunteerId = (int)Session["volunteerWorkId"];
        VolunteerSessionService vss = new VolunteerSessionService();
        DataListSessions.DataSource = vss.GetSessionsByVolunteerWork(volunteerId);
        DataListSessions.DataBind();
    }

    // the "Sign Up" button on each session: does nothing for now
    protected void DataListSessions_ItemCommand(object source, DataListCommandEventArgs e)
    {
        if (e.CommandName == "Signup")
        {
            // to be filled in later: sign the logged in user up to this session
            // (the session id is DataListSessions.DataKeys[e.Item.ItemIndex])
        }
    }
}