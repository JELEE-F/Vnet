using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Volunteering : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDataList();
        }
    }

    // gets the volunteer works that match the filter boxes (empty boxes = no filter) and shows them
    // it reads the filter boxes itself, so the filter stays also after a postback
    private void BindDataList()
    {
        VolunteerWorkService vws = new VolunteerWorkService();
        DataListVolunteering.DataSource = vws.GetFilteredVolunteerWorks(
            VLtxtTitle.Text.Trim(),
            VLtxtMinAge.Text.Trim(),
            VLtxtRating.Text.Trim(),
            VLchkHideTraining.Checked,
            VLchkIncludeInactive.Checked);
        DataListVolunteering.DataBind();
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        BindDataList();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        VLtxtTitle.Text = "";
        VLtxtMinAge.Text = "";
        VLtxtRating.Text = "";
        VLchkHideTraining.Checked = false;
        VLchkIncludeInactive.Checked = false;
        BindDataList();
    }

    // the "View Sessions" button on each card: remembers which volunteer work was clicked and goes to the sessions page
    protected void DataListVolunteering_ItemCommand(object source, DataListCommandEventArgs e)
    {
        if (e.CommandName == "viewSessions")
        {
            Session["volunteerWorkId"] = Convert.ToInt32(DataListVolunteering.DataKeys[e.Item.ItemIndex]);
            Response.Redirect("Sessions.aspx");
        }
    }
}