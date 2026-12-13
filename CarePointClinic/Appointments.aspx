<%@ Page Title="Appointments | CarePoint Clinic" Language="C#"
    MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Appointments.aspx.cs" Inherits="CarePointClinic.Appointments" %>

<asp:Content ID="AppointmentContent"
    ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row justify-content-center py-4">
        <div class="col-lg-8">
            <div class="card border-0 shadow-sm">
                <div class="card-body p-4 p-md-5">
                    <p class="text-success text-uppercase fw-semibold small mb-2">
                        Patient scheduling
                   
                    </p>
                    <h1 class="h3 fw-bold">Book an appointment</h1>
                    <p class="text-secondary mb-4">
                        Enter the patient and visit details below.
                   
                    </p>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label">Patient name</label>
                            <asp:TextBox ID="txtPatientName" runat="server"
                                CssClass="form-control" required="required" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Email</label>
                            <asp:TextBox ID="txtPatientEmail" runat="server"
                                TextMode="Email" CssClass="form-control"
                                required="required" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Doctor</label>
                            <asp:DropDownList ID="ddlDoctor" runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlDoctor_SelectedIndexChanged"
                                CssClass="form-select" required="required">
                                <asp:ListItem Text="Select a doctor" Value="" />

                            </asp:DropDownList>

                            <asp:Label ID="lblDoctorDays" runat="server"
                                CssClass="text-secondary small d-block mt-1" />


                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Visit type</label>
                            <asp:DropDownList ID="ddlVisitType" runat="server"
                                CssClass="form-select">
                                <asp:ListItem Text="General consultation" Value="General consultation" />
                                <asp:ListItem Text="Follow-up" Value="Follow-up" />
                                <asp:ListItem Text="Dental checkup" Value="Dental checkup" />
                                <asp:ListItem Text="Eye examination" Value="Eye examination" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Date</label>
                            <asp:TextBox ID="txtDate" runat="server"
                                TextMode="Date" CssClass="form-control"
                                AutoPostBack="true"
                                OnTextChanged="txtDate_TextChanged"
                                required="required" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Time</label>
                            <asp:DropDownList ID="ddlTime" runat="server"
                                CssClass="form-select" required="required">
                                <asp:ListItem Text="Select a time" Value="" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-12">
                            <label class="form-label">Notes</label>
                            <asp:TextBox ID="txtNotes" runat="server"
                                TextMode="MultiLine" Rows="3"
                                CssClass="form-control"
                                placeholder="Optional details about the visit" />
                        </div>

                        <div class="col-12 mt-4">

                            <asp:Label ID="lblAppointmentMessage" runat="server"
                                CssClass="d-block mb-3" />

                            <asp:Button ID="btnBook" runat="server"
                                Text="Book appointment"
                                CssClass="btn btn-success px-4"
                                OnClick="btnBook_Click" />
                            <a href="Home.aspx"
                                class="btn btn-outline-secondary ms-2">Cancel</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
