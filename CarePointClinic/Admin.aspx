<%@ Page Title="Admin | CarePoint Clinic" Language="C#"
    MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Admin.aspx.cs" Inherits="CarePointClinic.Admin" %>

<asp:Content ID="AdminContent"
    ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="py-4">
        <p class="text-success text-uppercase fw-semibold small mb-2">
            Clinic administration
       
        </p>
        <h1 class="h2 fw-bold">Admin dashboard</h1>
        <p class="text-secondary">
            Manage doctors, their available times, and appointments.
       
        </p>

        <div class="row g-4 mt-3">
            <div class="col-lg-5">
                <div class="card border-0 shadow-sm">
                    <div class="card-body p-4">
                        <h2 class="h5 fw-bold mb-3">Add a doctor</h2>

                        <div class="mb-3">
                            <label class="form-label">Doctor name</label>
                            <asp:TextBox ID="txtDoctorName" runat="server"
                                CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="txtDoctorName"
                                ErrorMessage="Enter the doctor's name."
                                CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="AddDoctor" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Specialty</label>
                            <asp:TextBox ID="txtSpecialty" runat="server"
                                CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="txtSpecialty"
                                ErrorMessage="Enter the specialty."
                                CssClass="text-danger small" Display="Dynamic"
                                ValidationGroup="AddDoctor" />
                        </div>

                        <asp:Label ID="lblDoctorMessage" runat="server"
                            CssClass="d-block mb-3" />

                        <asp:Button ID="btnAddDoctor" runat="server"
                            Text="Add doctor"
                            CssClass="btn btn-success"
                            OnClick="btnAddDoctor_Click" />
                    </div>
                </div>
            </div>

            <div class="col-lg-7">
                <div class="card border-0 shadow-sm">
                    <div class="card-body p-4">
                        <h2 class="h5 fw-bold mb-3">Doctor list</h2>

                        <div class="table-responsive">
                            <asp:GridView ID="gvDoctors" runat="server"
                                AutoGenerateColumns="true"
                                AutoGenerateEditButton="true"
                                DataKeyNames="DoctorId"
                                OnRowEditing="gvDoctors_RowEditing"
                                OnRowCancelingEdit="gvDoctors_RowCancelingEdit"
                                OnRowUpdating="gvDoctors_RowUpdating"
                                CssClass="table table-striped align-middle mb-0"
                                GridLines="None"
                                EmptyDataText="No doctors have been added yet." />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="card border-0 shadow-sm mt-4">
            <div class="card-body p-4">
                <h2 class="h5 fw-bold mb-3">Set doctor availability</h2>

                <div class="mb-3">
                    <label class="form-label">Doctor</label>
                    <asp:DropDownList ID="ddlAvailabilityDoctor" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="Select a doctor" Value="" />
                    </asp:DropDownList>
                </div>

                <div class="mb-3">
                    <label class="form-label">Available day</label>
                    <asp:DropDownList ID="ddlAvailableDay" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="Select a day" Value="" />
                        <asp:ListItem Text="Monday" Value="Monday" />
                        <asp:ListItem Text="Tuesday" Value="Tuesday" />
                        <asp:ListItem Text="Wednesday" Value="Wednesday" />
                        <asp:ListItem Text="Thursday" Value="Thursday" />
                        <asp:ListItem Text="Friday" Value="Friday" />
                        <asp:ListItem Text="Saturday" Value="Saturday" />
                        <asp:ListItem Text="Sunday" Value="Sunday" />
                    </asp:DropDownList>
                </div>

                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Start time</label>
                        <asp:TextBox ID="txtStartTime" runat="server"
                            TextMode="Time" CssClass="form-control" />
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="form-label">End time</label>
                        <asp:TextBox ID="txtEndTime" runat="server"
                            TextMode="Time" CssClass="form-control" />
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="form-label">Slot minutes</label>
                        <asp:TextBox ID="txtSlotMinutes" runat="server"
                            Text="30" TextMode="Number" CssClass="form-control" />
                    </div>
                </div>

                <asp:Label ID="lblAvailabilityMessage" runat="server"
                    CssClass="d-block mb-3" />

                <asp:Button ID="btnSaveAvailability" runat="server"
                    Text="Save availability"
                    CssClass="btn btn-success"
                    CausesValidation="false"
                    OnClick="btnSaveAvailability_Click" />

                <asp:GridView ID="gvAvailability" runat="server"
                    CssClass="table table-striped mt-4"
                    AutoGenerateColumns="false"
                    DataKeyNames="AvailabilityId"
                    OnRowEditing="gvAvailability_RowEditing"
                    OnRowCancelingEdit="gvAvailability_RowCancelingEdit"
                    OnRowUpdating="gvAvailability_RowUpdating"
                    EmptyDataText="No availability has been added yet."
                    GridLines="None">

                    <Columns>
                        <asp:BoundField DataField="AvailabilityId" HeaderText="ID"
                            ReadOnly="true" />
                        <asp:BoundField DataField="DoctorName" HeaderText="Doctor"
                            ReadOnly="true" />
                        <asp:BoundField DataField="AvailableDay" HeaderText="Day" />
                        <asp:BoundField DataField="StartTime" HeaderText="Start time" />
                        <asp:BoundField DataField="EndTime" HeaderText="End time" />
                        <asp:BoundField DataField="SlotMinutes" HeaderText="Slot minutes" />
                        <asp:CommandField ShowEditButton="true" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div class="card border-0 shadow-sm mt-4">
            <div class="card-body p-4">
                <h2 class="h5 fw-bold mb-3">Appointments</h2>

                <asp:GridView ID="gvAppointments" runat="server"
    CssClass="table table-striped"
    AutoGenerateColumns="false"
    DataKeyNames="AppointmentId"
    OnRowEditing="gvAppointments_RowEditing"
    OnRowCancelingEdit="gvAppointments_RowCancelingEdit"
    OnRowUpdating="gvAppointments_RowUpdating"
    EmptyDataText="No appointments have been booked yet."
    GridLines="None">

    <Columns>
        <asp:BoundField DataField="Patient" HeaderText="Patient"
            ReadOnly="true" />
        <asp:BoundField DataField="Doctor" HeaderText="Doctor"
            ReadOnly="true" />
        <asp:BoundField DataField="Date" HeaderText="Date"
            ReadOnly="true" />
        <asp:BoundField DataField="Time" HeaderText="Time"
            ReadOnly="true" />
        <asp:BoundField DataField="VisitType" HeaderText="Visit type"
            ReadOnly="true" />
        <asp:BoundField DataField="Notes" HeaderText="Notes"
            ReadOnly="true" />

        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
                <%# Eval("Status") %>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:DropDownList ID="ddlStatusEdit" runat="server"
                    CssClass="form-select"
                    SelectedValue='<%# Bind("Status") %>'>
                    <asp:ListItem Text="Booked" Value="Booked" />
                    <asp:ListItem Text="Confirmed" Value="Confirmed" />
                    <asp:ListItem Text="Cancelled" Value="Cancelled" />
                </asp:DropDownList>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:CommandField ShowEditButton="true" />
    </Columns>
</asp:GridView>
            </div>
        </div>
</asp:Content>
