<%@ Page Title="Dashboard | CarePoint Clinic" Language="C#"
    MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Home.aspx.cs" Inherits="CarePointClinic.Home" %>

<asp:Content ID="HomeContent"
    ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="py-4">
        <div class="d-flex justify-content-between align-items-center
                    flex-wrap gap-3 mb-4">
            <div>
                <p class="text-success text-uppercase fw-semibold small mb-2">
                    Clinic overview
               
                </p>
                <h1 class="h2 fw-bold mb-1">
                    <asp:Label ID="lblGreeting" runat="server" />
                </h1>
                <p class="text-secondary mb-0">
                    Here's what's happening today.
               
                </p>
            </div>

            <a href="Appointments.aspx" class="btn btn-success px-4">+ New appointment
            </a>
        </div>

        <div class="row g-3 mb-4">
            <div class="col-md-4">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body p-4">
                        <p class="text-secondary mb-2">Today's appointments</p>
                        <asp:Label ID="lblTodayAppointments" runat="server" />
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body p-4">
                        <p class="text-secondary mb-2">Registered patients</p>
                        <asp:Label ID="lblPatientCount" runat="server" />
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body p-4">
                        <p class="text-secondary mb-2">Available doctors</p>
                        <asp:Label ID="lblDoctorCount" runat="server" />
                    </div>
                </div>
            </div>
        </div>

        <div class="card border-0 shadow-sm">
            <div class="card-body p-4">
                <h2 class="h5 fw-bold mb-3">Upcoming appointments</h2>

                <div class="table-responsive">
                    <asp:GridView ID="gvMyAppointments" runat="server"
                        CssClass="table table-striped"
                        AutoGenerateColumns="true"
                        EmptyDataText="No appointments booked yet."
                        GridLines="None"
                        OnRowDataBound="gvMyAppointments_RowDataBound">
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
