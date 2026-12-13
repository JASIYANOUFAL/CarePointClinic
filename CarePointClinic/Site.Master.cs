using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CarePointClinic
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string role = "";

            if (Session["Role"] != null)
            {
                role = Session["Role"].ToString();
            }

            phPatientLinks.Visible = (role == "Patient");
            phAdminLinks.Visible = (role == "Admin");
            phGuestLinks.Visible = (role == "");
            phLogout.Visible = (role == "Patient" || role == "Admin");
        }
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}