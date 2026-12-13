using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CarePointClinic
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (Session["Role"].ToString() == "Admin")
            {
                Response.Redirect("Admin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindMyAppointments();
                BindDashboardSummary();
            }
        }

        private void BindMyAppointments()
        {
            int patientId = Convert.ToInt32(Session["UserId"]);
            DBConnection db = new DBConnection();

            string query =
                "SELECT Users.FullName AS Patient, " +
                "Doctors.DoctorName AS Doctor, " +
                "CONVERT(VARCHAR(10), Appointments.AppointmentDate, 103) AS [Date], " +
                "CONVERT(VARCHAR(5), Appointments.AppointmentTime, 108) AS [Time], " +
                "Appointments.Status " +
                "FROM Appointments " +
                "INNER JOIN Users ON Appointments.PatientId = Users.UserId " +
                "INNER JOIN Doctors ON Appointments.DoctorId = Doctors.DoctorId " +
                "WHERE Appointments.PatientId = " + patientId +
                " ORDER BY Appointments.AppointmentDate, Appointments.AppointmentTime";

            gvMyAppointments.DataSource = db.executeDataTable(query);
            gvMyAppointments.DataBind();
        }

        private void BindDashboardSummary()
        {
            int patientId = Convert.ToInt32(Session["UserId"]);
            DBConnection db = new DBConnection();

            string name = db.executeScalar(
                "SELECT FullName FROM Users WHERE UserId = " + patientId);

            string greeting;

            if (DateTime.Now.Hour < 12)
                greeting = "Good morning";
            else if (DateTime.Now.Hour < 17)
                greeting = "Good afternoon";
            else
                greeting = "Good evening";

            lblGreeting.Text = greeting + ", " + Server.HtmlEncode(name);

            lblTodayAppointments.Text = db.executeScalar(
                "SELECT COUNT(*) FROM Appointments " +
                "WHERE AppointmentDate = CONVERT(date, GETDATE())");

            lblPatientCount.Text = db.executeScalar(
                "SELECT COUNT(*) FROM Users WHERE Role = 'Patient'");

            lblDoctorCount.Text = db.executeScalar(
                "SELECT COUNT(*) FROM Doctors WHERE IsActive = 1");
        }

        protected void gvMyAppointments_RowDataBound(object sender,
    System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType ==
                System.Web.UI.WebControls.DataControlRowType.DataRow)
            {
                string status = e.Row.Cells[4].Text.Trim();

                if (status == "Booked")
                    e.Row.Cells[4].Text =
                        "<span class='badge text-bg-warning'>Booked</span>";
                else if (status == "Confirmed")
                    e.Row.Cells[4].Text =
                        "<span class='badge text-bg-success'>Confirmed</span>";
                else if (status == "Cancelled")
                    e.Row.Cells[4].Text =
                        "<span class='badge text-bg-danger'>Cancelled</span>";
            }
        }
    }
}