using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CarePointClinic
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string email = txtLoginEmail.Text.Trim().Replace("'", "''");
            string password = txtLoginPassword.Text.Replace("'", "''");

            DBConnection db = new DBConnection();

            string query =
                "SELECT COUNT(*) FROM Users WHERE Email = N'" + email +
                "' AND Password = N'" + password + "'";

            if (db.executeScalar(query) == "0")
            {
                lblMessage.CssClass = "text-danger d-block mb-3";
                lblMessage.Text = "Email or password is incorrect.";
                return;
            }

            string roleQuery =
                "SELECT Role FROM Users WHERE Email = N'" + email +
                "' AND Password = N'" + password + "'";

            string role = db.executeScalar(roleQuery);

            string userIdQuery =
    "SELECT UserId FROM Users WHERE Email = N'" + email +
    "' AND Password = N'" + password + "'";

            string userId = db.executeScalar(userIdQuery);

            Session["UserId"] = userId;

            Session["Role"] = role;
            Session["Email"] = email;

            if (role == "Admin")
                Response.Redirect("Admin.aspx");
            else
                Response.Redirect("Home.aspx");
        }



    }
}