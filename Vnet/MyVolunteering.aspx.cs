using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class MyVolunteering : System.Web.UI.Page
{
    // the types list, loaded once and used by every row that is being edited (like cities in ManageUsers)
    DataSet types;

    protected void Page_Load(object sender, EventArgs e)
    {
        // only signed in users can see their own works
        if (Session["userName"] == null || Session["userId"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        if (!IsPostBack)
        {
            BindDataList();
        }
    }

    // gets the works created by the logged in user and shows them in the DataList
    // it reads the session itself, so the list stays correct after any postback
    private void BindDataList()
    {
        int userId = (int)Session["userId"];
        VolunteerWorkService vws = new VolunteerWorkService();
        DataListMyVolunteering.DataSource = vws.GetVolunteerWorksByAuthor(userId);
        DataListMyVolunteering.DataBind();
    }

    protected void DataListMyVolunteering_ItemCommand(object source, DataListCommandEventArgs e)
    {
        if (e.CommandName == "Edit")
        {
            // the row that was clicked switches to its edit template
            DataListMyVolunteering.EditItemIndex = e.Item.ItemIndex;
            BindDataList();
        }
        else if (e.CommandName == "Cancel")
        {
            // leave edit mode, no changes saved
            DataListMyVolunteering.EditItemIndex = -1;
            BindDataList();
        }
        else if (e.CommandName == "Update")
        {
            // clear the error labels of this row first (same idea as the create pages, set to "" before checking)
            ((Label)e.Item.FindControl("lblEditTitleError")).Text = "";
            ((Label)e.Item.FindControl("lblEditDescriptionError")).Text = "";
            ((Label)e.Item.FindControl("lblEditTypeError")).Text = "";
            ((Label)e.Item.FindControl("lblEditMinAgeError")).Text = "";
            ((Label)e.Item.FindControl("lblEditAssociationError")).Text = "";

            // read the values from the edit template controls
            string title = ((TextBox)e.Item.FindControl("txtEditTitle")).Text.Trim();
            string description = ((TextBox)e.Item.FindControl("txtEditDescription")).Text.Trim();
            string minAgeText = ((TextBox)e.Item.FindControl("txtEditMinAge")).Text.Trim();
            string associationNum = ((TextBox)e.Item.FindControl("txtEditAssociationNum")).Text.Trim();
            bool requiresTraining = ((CheckBox)e.Item.FindControl("chkEditTraining")).Checked;
            bool active = ((CheckBox)e.Item.FindControl("chkEditActive")).Checked;
            DropDownList ddlType = (DropDownList)e.Item.FindControl("ddlEditType");

            bool isValid = true;

            // same rules as the create volunteering form - a message under each field
            if (title.Length < 2)
            {
                ((Label)e.Item.FindControl("lblEditTitleError")).Text = "Title must contain at least 2 characters.";
                isValid = false;
            }

            if (description.Length < 10)
            {
                ((Label)e.Item.FindControl("lblEditDescriptionError")).Text = "Description must contain at least 10 characters.";
                isValid = false;
            }

            // type: the dropdown value is the type id (empty only if the table has no rows)
            if (ddlType.SelectedValue == "")
            {
                ((Label)e.Item.FindControl("lblEditTypeError")).Text = "Please select a type.";
                isValid = false;
            }

            // TryParse returns false if the text is not a whole number
            int minAge = 0;
            if (!int.TryParse(minAgeText, out minAge) || minAge < 1 || minAge > 120)
            {
                ((Label)e.Item.FindControl("lblEditMinAgeError")).Text = "Minimum age must be a number from 1 to 120.";
                isValid = false;
            }

            // association number: can be empty, otherwise exactly 9 digits
            if (associationNum != "" && (associationNum.Length != 9 || !associationNum.All(char.IsDigit)))
            {
                ((Label)e.Item.FindControl("lblEditAssociationError")).Text = "Association number must be 9 digits.";
                isValid = false;
            }

            if (isValid)
            {
                int type = int.Parse(ddlType.SelectedValue);
                // the id comes from the DataKey of the row (it is not editable)
                int id = Convert.ToInt32(DataListMyVolunteering.DataKeys[e.Item.ItemIndex]);

                VolunteerWork vw = new VolunteerWork(id, title, description, type, minAge, associationNum, requiresTraining, active);
                vw.updateDB();

                // leave edit mode and show the new data
                DataListMyVolunteering.EditItemIndex = -1;
                BindDataList();
            }
            // if invalid - stay in edit mode. EditItemIndex is still set, the row keeps its
            // edit template and the textboxes keep what the user typed (we don't rebind)
        }
        else if (e.CommandName == "CreateSession")
        {
            // remember which work was clicked and go to the create session form
            Session["volunteerWorkId"] = Convert.ToInt32(DataListMyVolunteering.DataKeys[e.Item.ItemIndex]);
            Response.Redirect("CreateSession.aspx");
        }
        else if (e.CommandName == "ViewSessions")
        {
            // remember which work was clicked and go to the sessions page
            Session["volunteerWorkId"] = Convert.ToInt32(DataListMyVolunteering.DataKeys[e.Item.ItemIndex]);
            Response.Redirect("Sessions.aspx");
        }
    }

    protected void DataListMyVolunteering_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        // only the edit row has the type dropdown and checkboxes to fill in
        if (e.Item.ItemType == ListItemType.EditItem)
        {
            DataRowView row = (DataRowView)e.Item.DataItem;

            // types - same as the create volunteering page (loaded only once)
            DropDownList ddlType = (DropDownList)e.Item.FindControl("ddlEditType");
            if (types == null)
            {
                VolunteerWorkService vws = new VolunteerWorkService();
                types = vws.GetAllTypes();
            }
            ddlType.DataSource = types;
            ddlType.DataTextField = "Type";
            ddlType.DataValueField = "ID";
            ddlType.DataBind();
            ddlType.SelectedValue = row["Type"].ToString();
        }
    }
}