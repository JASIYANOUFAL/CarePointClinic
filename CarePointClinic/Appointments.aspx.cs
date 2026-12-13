using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CarePointClinic
{
    public partial class Appointments : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDoctors();
                BindPatientDetails();
            }

        }
        private void BindDoctors()
        {
            DBConnection db = new DBConnection();

            string query =
                "SELECT DoctorId, DoctorName + N' - ' + Specialty AS DoctorDisplay FROM Doctors " +
                "WHERE IsActive = 1 ORDER BY DoctorName";

            ddlDoctor.DataSource = db.executeDataTable(query);
            ddlDoctor.DataTextField = "DoctorDisplay";
            ddlDoctor.DataValueField = "DoctorId";
            ddlDoctor.DataBind();

            ddlDoctor.Items.Insert(0,
                new System.Web.UI.WebControls.ListItem("Select a doctor", ""));
            ddlDoctor.SelectedIndex = 0;
        }

        private void BindPatientDetails()
        {
            int patientId = Convert.ToInt32(Session["UserId"]);
            DBConnection db = new DBConnection();

            string query =
                "SELECT FullName, Email FROM Users WHERE UserId = " + patientId;

            var patient = db.executeDataTable(query);

            if (patient.Rows.Count > 0)
            {
                txtPatientName.Text = patient.Rows[0]["FullName"].ToString();
                txtPatientEmail.Text = patient.Rows[0]["Email"].ToString();

                txtPatientName.ReadOnly = true;
                txtPatientEmail.ReadOnly = true;
            }
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Patient")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (ddlDoctor.SelectedValue == "" ||
                txtDate.Text == "" ||
                ddlTime.SelectedValue == "")
            {
                lblAppointmentMessage.CssClass = "text-danger d-block mb-3";
                lblAppointmentMessage.Text = "Please complete the appointment details.";
                return;
            }

            int patientId = Convert.ToInt32(Session["UserId"]);
            int doctorId = Convert.ToInt32(ddlDoctor.SelectedValue);

            DateTime appointmentDate;
            TimeSpan appointmentTime;

            if (!DateTime.TryParse(txtDate.Text, out appointmentDate) ||
                !TimeSpan.TryParse(ddlTime.SelectedValue, out appointmentTime))
            {
                lblAppointmentMessage.CssClass = "text-danger d-block mb-3";
                lblAppointmentMessage.Text = "Enter a valid date and time.";
                return;
            }

            string visitType = ddlVisitType.SelectedValue.Replace("'", "''");
            string notes = txtNotes.Text.Trim().Replace("'", "''");

            string day = appointmentDate.DayOfWeek.ToString();
            string bookingDate = appointmentDate.ToString("yyyy-MM-dd");
            string bookingTime = appointmentTime.ToString(@"hh\:mm\:ss");

            string checkQuery =
                "SELECT COUNT(*) FROM DoctorAvailability " +
                "WHERE DoctorId = " + doctorId +
                " AND AvailableDay = N'" + day + "'" +
                " AND CONVERT(TIME, '" + bookingTime + "') >= StartTime" +
                " AND DATEADD(MINUTE, SlotMinutes, CONVERT(TIME, '" + bookingTime + "')) <= EndTime" +
                " AND DATEDIFF(MINUTE, StartTime, CONVERT(TIME, '" + bookingTime + "')) " +
                "% NULLIF(SlotMinutes, 0) = 0" +
                " AND NOT EXISTS (" +
                "SELECT 1 FROM Appointments " +
                "WHERE DoctorId = " + doctorId +
                " AND AppointmentDate = '" + bookingDate + "'" +
                " AND AppointmentTime = CONVERT(TIME, '" + bookingTime + "'))";

            DBConnection checkDb = new DBConnection();

            if (checkDb.executeScalar(checkQuery) == "0")
            {
                lblAppointmentMessage.CssClass = "text-danger d-block mb-3";
                lblAppointmentMessage.Text =
                    "This doctor is not available at that time, or the slot is already booked.";
                return;
            }


            string query =
                "INSERT INTO Appointments " +
                "(PatientId, DoctorId, AppointmentDate, AppointmentTime, VisitType, Notes, Status) VALUES (" +
                patientId + ", " + doctorId + ", '" +
                appointmentDate.ToString("yyyy-MM-dd") + "', '" +
                appointmentTime.ToString(@"hh\:mm\:ss") + "', N'" +
                visitType + "', N'" + notes + "', N'Booked')";

            DBConnection db = new DBConnection();
            int result = db.executeNonQuery(query);

            if (result > 0)
            {
                lblAppointmentMessage.CssClass = "text-success d-block mb-3";
                lblAppointmentMessage.Text = "Appointment booked successfully.";
            }
        }
        protected void ddlDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindAvailableTimes();
            BindDoctorDays();
        }
        private void BindDoctorDays()
        {
            lblDoctorDays.Text = "";

            if (ddlDoctor.SelectedValue == "")
                return;

            int doctorId = Convert.ToInt32(ddlDoctor.SelectedValue);
            DBConnection db = new DBConnection();

            string query =
                "SELECT DISTINCT AvailableDay FROM DoctorAvailability " +
                "WHERE DoctorId = " + doctorId +
                " ORDER BY AvailableDay";

            var table = db.executeDataTable(query);

            if (table.Rows.Count == 0)
            {
                lblDoctorDays.Text = "No available days set for this doctor.";
                return;
            }

            var days = new System.Collections.Generic.List<string>();

            foreach (System.Data.DataRow row in table.Rows)
            {
                days.Add(row["AvailableDay"].ToString());
            }

            lblDoctorDays.Text = "Available days: " +
                string.Join(", ", days.ToArray());
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            BindAvailableTimes();
        }

        private void BindAvailableTimes()
        {
            ddlTime.Items.Clear();
            ddlTime.Items.Add(
                new System.Web.UI.WebControls.ListItem("Select a time", ""));

            lblAppointmentMessage.Text = "";

            DateTime selectedDate;

            if (ddlDoctor.SelectedValue == "" ||
                !DateTime.TryParse(txtDate.Text, out selectedDate))
            {
                return;
            }

            int doctorId = Convert.ToInt32(ddlDoctor.SelectedValue);
            string day = selectedDate.DayOfWeek.ToString();
            string date = selectedDate.ToString("yyyy-MM-dd");

            DBConnection db = new DBConnection();

            string query =
                "SELECT StartTime, EndTime, SlotMinutes " +
                "FROM DoctorAvailability " +
                "WHERE DoctorId = " + doctorId +
                " AND AvailableDay = N'" + day + "' ORDER BY StartTime";

            var availability = db.executeDataTable(query);

            string bookedQuery =
                "SELECT AppointmentTime FROM Appointments " +
                "WHERE DoctorId = " + doctorId +
                " AND AppointmentDate = '" + date + "'";

            var bookedRows = db.executeDataTable(bookedQuery);
            var bookedTimes = new System.Collections.Generic.List<string>();

            foreach (System.Data.DataRow row in bookedRows.Rows)
            {
                TimeSpan bookedTime =
                    TimeSpan.Parse(row["AppointmentTime"].ToString());

                bookedTimes.Add(bookedTime.ToString(@"hh\:mm\:ss"));
            }

            foreach (System.Data.DataRow row in availability.Rows)
            {
                TimeSpan startTime = (TimeSpan)row["StartTime"];
                TimeSpan endTime = (TimeSpan)row["EndTime"];
                int slotMinutes = Convert.ToInt32(row["SlotMinutes"]);

                if (slotMinutes <= 0)
                    continue;

                TimeSpan currentTime = startTime;

                while (currentTime.Add(TimeSpan.FromMinutes(slotMinutes)) <= endTime)
                {
                    string value = currentTime.ToString(@"hh\:mm\:ss");

                    if (!bookedTimes.Contains(value))
                    {
                        string display =
                            DateTime.Today.Add(currentTime).ToString("hh:mm tt");

                        ddlTime.Items.Add(
                            new System.Web.UI.WebControls.ListItem(display, value));
                    }

                    currentTime =
                        currentTime.Add(TimeSpan.FromMinutes(slotMinutes));
                }
            }

            if (ddlTime.Items.Count == 1)
            {
                lblAppointmentMessage.CssClass = "text-danger d-block mb-3";
                lblAppointmentMessage.Text =
                    "No available times for this doctor on the selected day.";
            }
        }
    }
}