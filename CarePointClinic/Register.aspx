<%@ Page Title="Register | CarePoint Clinic" Language="C#"
    MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Register.aspx.cs" Inherits="CarePointClinic.Register" %>

<asp:Content ID="RegisterContent"
    ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row justify-content-center py-4">
        <div class="col-md-7 col-lg-5">
            <div class="card border-0 shadow-sm">
                <div class="card-body p-4 p-md-5">
                    <p class="text-success text-uppercase fw-semibold small mb-2">
                        Patient account
                    </p>
                    <h1 class="h3 fw-bold">Create your account</h1>
                    <p class="text-secondary mb-4">
                        Register to book clinic appointments.
                    </p>

                    <div class="mb-3">
                        <label class="form-label">Full name</label>
                        <asp:TextBox ID="txtFullName" runat="server"
                            CssClass="form-control" />
                        <asp:RequiredFieldValidator runat="server"
                            ControlToValidate="txtFullName"
                            ErrorMessage="Enter your name."
                            CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server"
                            TextMode="Email" CssClass="form-control" />
                        <asp:RequiredFieldValidator runat="server"
                            ControlToValidate="txtEmail"
                            ErrorMessage="Enter your email."
                            CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Password</label>
                        <asp:TextBox ID="txtPassword" runat="server"
                            TextMode="Password" CssClass="form-control" />
                        <asp:RequiredFieldValidator runat="server"
                            ControlToValidate="txtPassword"
                            ErrorMessage="Enter a password."
                            CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Confirm password</label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server"
                            TextMode="Password" CssClass="form-control" />
                        <asp:CompareValidator runat="server"
                            ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtPassword"
                            ErrorMessage="The passwords do not match."
                            CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="d-block mb-3" />

                    <asp:Button ID="btnRegister" runat="server"
                        Text="Create patient account"
                        CssClass="btn btn-success w-100"
                        OnClick="btnRegister_Click" />
                </div>
            </div>
        </div>
    </div>

</asp:Content>