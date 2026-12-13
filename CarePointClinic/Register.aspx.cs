using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CarePointClinic
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
{
    if (!Page.IsValid)
        return;

    if (txtPassword.Text != txtConfirmPassword.Text)
    {
        lblMessage.CssClass = "text-danger d-block mb-3";
        lblMessage.Text = "Passwords do not match.";
        return;
    }

    string name = txtFullName.Text.Trim().Replace("'", "''");
    string email = txtEmail.Text.Trim().Replace("'", "''");
    string password = txtPassword.Text.Replace("'", "''");

    DBConnection db = new DBConnection();

    string checkQuery =
        "SELECT COUNT(*) FROM Users WHERE Email = N'" + email + "'";

    if (db.executeScalar(checkQuery) != "0")
    {
        lblMessage.CssClass = "text-danger d-block mb-3";
        lblMessage.Text = "This email is already registered.";
        return;
    }

    string query =
        "INSERT INTO Users (FullName, Email, Password, Role) VALUES (" +
        "N'" + name + "', N'" + email + "', N'" + password + "', 'Patient')";

    int result = db.executeNonQuery(query);

    if (result > 0)
    {
        lblMessage.CssClass = "text-success d-block mb-3";
        lblMessage.Text = "Patient account created successfully.";
    }
}
    }
}