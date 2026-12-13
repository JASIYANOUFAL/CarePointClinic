using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CarePointClinic
{
    public partial class Admin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null ||
                Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindDoctors();
                BindAvailability();
                BindAppointments();
            }
        }

        private void BindDoctors()
        {
            DBConnection db = new DBConnection();

            string query =
                "SELECT DoctorId, DoctorName, Specialty, " +
                "CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status " +
                "FROM Doctors ORDER BY DoctorName";

            gvDoctors.DataSource = db.executeDataTable(query);
            gvDoctors.DataBind();

            ddlAvailabilityDoctor.DataSource = db.executeDataTable(
    "SELECT DoctorId, DoctorName FROM Doctors WHERE IsActive = 1 ORDER BY DoctorName");

            ddlAvailabilityDoctor.DataTextField = "DoctorName";
            ddlAvailabilityDoctor.DataValueField = "DoctorId";
            ddlAvailabilityDoctor.DataBind();

            ddlAvailabilityDoctor.Items.Insert(0,
                new System.Web.UI.WebControls.ListItem("Select a doctor", ""));
        }


        private void BindAvailability()
        {
            DBConnection db = new DBConnection();

            string query =
                "SELECT DoctorAvailability.AvailabilityId, Doctors.DoctorName, " +
                "DoctorAvailability.AvailableDay, " +
                "DoctorAvailability.StartTime, DoctorAvailability.EndTime, " +
                "DoctorAvailability.SlotMinutes " +
                "FROM DoctorAvailability " +
                "INNER JOIN Doctors ON DoctorAvailability.DoctorId = Doctors.DoctorId " +
                "ORDER BY Doctors.DoctorName, DoctorAvailability.AvailableDay";

            gvAvailability.DataSource = db.executeDataTable(query);
            gvAvailability.DataBind();
        }

        private void BindAppointments()
        {
            DBConnection db = new DBConnection();

            string query =
                "SELECT Appointments.AppointmentId, " + "Users.FullName AS Patient, " +
                "Doctors.DoctorName AS Doctor, " +
                "CONVERT(VARCHAR(10), Appointments.AppointmentDate, 103) AS [Date], " +
                "CONVERT(VARCHAR(5), Appointments.AppointmentTime, 108) AS [Time], " +
                "Appointments.VisitType, Appointments.Notes, Appointments.Status " +
                "FROM Appointments " +
                "INNER JOIN Users ON Appointments.PatientId = Users.UserId " +
                "INNER JOIN Doctors ON Appointments.DoctorId = Doctors.DoctorId " +
                "ORDER BY Appointments.AppointmentDate, Appointments.AppointmentTime";

            gvAppointments.DataSource = db.executeDataTable(query);
            gvAppointments.DataBind();
        }

        protected void btnAddDoctor_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string name = txtDoctorName.Text.Trim().Replace("'", "''");
            string specialty = txtSpecialty.Text.Trim().Replace("'", "''");

            string query =
                "INSERT INTO Doctors (DoctorName, Specialty, IsActive) VALUES (" +
                "N'" + name + "', N'" + specialty + "', 1)";

            DBConnection db = new DBConnection();
            int result = db.executeNonQuery(query);

            if (result > 0)
            {
                lblDoctorMessage.CssClass = "text-success d-block mb-3";
                lblDoctorMessage.Text = "Doctor added successfully.";
                txtDoctorName.Text = "";
                txtSpecialty.Text = "";
                BindDoctors();
            }
        }

        protected void btnSaveAvailability_Click(object sender, EventArgs e)
        {
            if (ddlAvailabilityDoctor.SelectedValue == "" ||
                ddlAvailableDay.SelectedValue == "" ||
                txtStartTime.Text == "" ||
                txtEndTime.Text == "")
            {
                lblAvailabilityMessage.CssClass = "text-danger d-block mb-3";
                lblAvailabilityMessage.Text = "Please complete all availability fields.";
                return;
            }

            int doctorId = Convert.ToInt32(ddlAvailabilityDoctor.SelectedValue);
            string day = ddlAvailableDay.SelectedValue;
            string startTime = txtStartTime.Text;
            string endTime = txtEndTime.Text;
            int slotMinutes = Convert.ToInt32(txtSlotMinutes.Text);

            string query =
                "INSERT INTO DoctorAvailability " +
                "(DoctorId, AvailableDay, StartTime, EndTime, SlotMinutes) VALUES (" +
                doctorId + ", N'" + day + "', '" + startTime + "', '" + endTime +
                "', " + slotMinutes + ")";

            DBConnection db = new DBConnection();
            int result = db.executeNonQuery(query);

            if (result > 0)
            {
                lblAvailabilityMessage.CssClass = "text-success d-block mb-3";
                lblAvailabilityMessage.Text = "Availability saved successfully.";
                BindAvailability();
            }
        }


        protected void gvDoctors_RowEditing(object sender,
    System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvDoctors.EditIndex = e.NewEditIndex;
            BindDoctors();
        }

        protected void gvDoctors_RowCancelingEdit(object sender,
            System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvDoctors.EditIndex = -1;
            BindDoctors();
        }

        protected void gvDoctors_RowUpdating(object sender,
            System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            e.Cancel = true;

            int doctorId = Convert.ToInt32(gvDoctors.DataKeys[e.RowIndex].Value);
            System.Web.UI.WebControls.GridViewRow row = gvDoctors.Rows[e.RowIndex];

            string doctorName =
                ((System.Web.UI.WebControls.TextBox)row.Cells[2].Controls[0])
                .Text.Trim().Replace("'", "''");

            string specialty =
                ((System.Web.UI.WebControls.TextBox)row.Cells[3].Controls[0])
                .Text.Trim().Replace("'", "''");

            string query =
                "UPDATE Doctors SET DoctorName = N'" + doctorName +
                "', Specialty = N'" + specialty +
                "' WHERE DoctorId = " + doctorId;

            DBConnection db = new DBConnection();
            db.executeNonQuery(query);

            gvDoctors.EditIndex = -1;
            BindDoctors();
        }

        protected void gvAvailability_RowEditing(object sender,
    System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvAvailability.EditIndex = e.NewEditIndex;
            BindAvailability();
        }

        protected void gvAvailability_RowCancelingEdit(object sender,
            System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvAvailability.EditIndex = -1;
            BindAvailability();
        }

        protected void gvAvailability_RowUpdating(object sender,
            System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            e.Cancel = true;

            int availabilityId =
                Convert.ToInt32(gvAvailability.DataKeys[e.RowIndex].Value);

            string day = Convert.ToString(e.NewValues["AvailableDay"])
                .Trim().Replace("'", "''");
            string startTime = Convert.ToString(e.NewValues["StartTime"]).Trim();
            string endTime = Convert.ToString(e.NewValues["EndTime"]).Trim();

            int slotMinutes;
            TimeSpan start;
            TimeSpan end;

            if (!int.TryParse(Convert.ToString(e.NewValues["SlotMinutes"]),
                    out slotMinutes) ||
                !TimeSpan.TryParse(startTime, out start) ||
                !TimeSpan.TryParse(endTime, out end) ||
                slotMinutes <= 0 || start >= end)
            {
                lblAvailabilityMessage.CssClass = "text-danger d-block mb-3";
                lblAvailabilityMessage.Text = "Enter valid day, times, and slot minutes.";
                return;
            }

            string query =
                "UPDATE DoctorAvailability SET " +
                "AvailableDay = N'" + day + "', " +
                "StartTime = '" + startTime + "', " +
                "EndTime = '" + endTime + "', " +
                "SlotMinutes = " + slotMinutes +
                " WHERE AvailabilityId = " + availabilityId;

            DBConnection db = new DBConnection();
            db.executeNonQuery(query);

            gvAvailability.EditIndex = -1;
            BindAvailability();

            lblAvailabilityMessage.CssClass = "text-success d-block mb-3";
            lblAvailabilityMessage.Text = "Availability updated successfully.";
        }
        protected void gvAppointments_RowEditing(object sender,
    System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvAppointments.EditIndex = e.NewEditIndex;
            BindAppointments();
        }

        protected void gvAppointments_RowCancelingEdit(object sender,
            System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvAppointments.EditIndex = -1;
            BindAppointments();
        }

        protected void gvAppointments_RowUpdating(object sender,
            System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            e.Cancel = true;

            int appointmentId =
                Convert.ToInt32(gvAppointments.DataKeys[e.RowIndex].Value);

            System.Web.UI.WebControls.GridViewRow row =
                gvAppointments.Rows[e.RowIndex];

            System.Web.UI.WebControls.DropDownList ddlStatus =
                (System.Web.UI.WebControls.DropDownList)
                row.FindControl("ddlStatusEdit");

            string status = ddlStatus.SelectedValue.Replace("'", "''");

            string query =
                "UPDATE Appointments SET Status = N'" + status +
                "' WHERE AppointmentId = " + appointmentId;

            DBConnection db = new DBConnection();
            db.executeNonQuery(query);

            gvAppointments.EditIndex = -1;
            BindAppointments();
        }
    }
}