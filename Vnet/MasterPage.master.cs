using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userId"] != null)
        {
            lblWelcome.Text = "Welcome, " + Session["userName"].ToString() + "   ";
            divWelcomeNLogOut.Visible = true;
            linkLogin.Visible = false;
            linkRegister.Visible = false;
        }
        else
        {
            divWelcomeNLogOut.Visible = false;
            linkCreateVolunteer.Visible = false;
            linkMyVolunteering.Visible = false;
        }
    }
}