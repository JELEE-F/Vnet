using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class ManageUsers : System.Web.UI.Page
{
    // the cities list, loaded once and used by every row
    DataSet cities;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // cities for the filter dropdown ("All Cities" is already in the aspx), the rows use the same list
            UsersService us = new UsersService();
            cities = us.GetAllCities();
            ddlCityFilter.DataSource = cities;
            ddlCityFilter.DataTextField = "city";
            ddlCityFilter.DataValueField = "id";
            ddlCityFilter.DataBind();

            BindGrid();
        }
    }

    // gets the users that match the filter boxes (empty boxes = no filter) and shows them in the grid
    // it reads the filter boxes itself, so the filter stays also after edit / cancel / update
    private void BindGrid()
    {
        UsersService us = new UsersService();
        GridUsers.DataSource = us.GetFilteredUsers(txtIdFilter.Text.Trim(), txtPointsFilter.Text.Trim(), ddlCityFilter.SelectedValue);
        GridUsers.DataBind();
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        // the rows change, so no row can stay in edit mode
        GridUsers.EditIndex = -1;
        BindGrid();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtIdFilter.Text = "";
        txtPointsFilter.Text = "";
        ddlCityFilter.SelectedIndex = 0;
        GridUsers.EditIndex = -1;
        BindGrid();
    }

    protected void GridUsers_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridUsers.EditIndex = e.NewEditIndex;
        BindGrid();
    }

    protected void GridUsers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridUsers.EditIndex = -1;
        BindGrid();
    }

    protected void GridUsers_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridViewRow row = GridUsers.Rows[e.RowIndex];

        // the id is the key of the row (it is not editable, so it has no textbox)
        string identification = GridUsers.DataKeys[e.RowIndex].Value.ToString();

        // the BoundField columns turn into textboxes in edit mode: 0 = first name, 1 = last name, 3 = phone, 4 = password, 5 = points
        string firstName = ((TextBox)row.Cells[0].Controls[0]).Text;
        string lastName = ((TextBox)row.Cells[1].Controls[0]).Text;
        string phoneNumber = ((TextBox)row.Cells[3].Controls[0]).Text;
        string password = ((TextBox)row.Cells[4].Controls[0]).Text;
        int points = int.Parse(((TextBox)row.Cells[5].Controls[0]).Text);

        // gender and city are template fields, so we find their controls (1 = male, 2 = female)
        RadioButtonList rblGender = (RadioButtonList)row.FindControl("rblGender");
        DropDownList ddlCity = (DropDownList)row.FindControl("ddlCity");
        bool gender = (rblGender.SelectedValue == "1");
        int cityId = int.Parse(ddlCity.SelectedValue);

        // update the user in the db, same flow as the sign up page
        User user = new User(firstName, lastName, identification, phoneNumber, gender, password, points, cityId);
        user.updateDB();

        // leave edit mode and show the new data
        GridUsers.EditIndex = -1;
        BindGrid();
    }

    protected void GridUsers_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView row = (DataRowView)e.Row.DataItem;
            RadioButtonList rblGender = (RadioButtonList)e.Row.FindControl("rblGender");
            DropDownList ddlCity = (DropDownList)e.Row.FindControl("ddlCity");

            // cities - same as the sign up page (loaded only once)
            if (cities == null)
            {
                UsersService us = new UsersService();
                cities = us.GetAllCities();
            }
            ddlCity.DataSource = cities;
            ddlCity.DataTextField = "city";
            ddlCity.DataValueField = "id";
            ddlCity.DataBind();

            // select the current city and gender of this user (1 = male, 2 = female)
            ddlCity.SelectedValue = row["CityId"].ToString();
            if (Convert.ToBoolean(row["Gender"]))
            {
                rblGender.SelectedValue = "1";
            }
            else
            {
                rblGender.SelectedValue = "2";
            }

            // only the row that is being edited can be changed
            if ((e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                rblGender.Enabled = true;
                ddlCity.Enabled = true;
            }
        }
    }
}