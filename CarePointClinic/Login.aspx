<%@ Page Title="Login | CarePoint Clinic" Language="C#"
    MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs" Inherits="CarePointClinic.Login" %>

<asp:Content ID="LoginContent"
    ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row justify-content-center py-4">
        <div class="col-md-6 col-lg-5">
            <div class="card border-0 shadow-sm">
                <div class="card-body p-4 p-md-5">
                    <p class="text-success text-uppercase fw-semibold small mb-2">
                        CarePoint Clinic
                    </p>
                    <h1 class="h3 fw-bold">Welcome back</h1>
                    <p class="text-secondary mb-4">Log in to your account.</p>

                    <div class="mb-3">
                        <label class="form-label">Email</label>
                        <asp:TextBox ID="txtLoginEmail" runat="server"
                            TextMode="Email" CssClass="form-control" />
                        <asp:RequiredFieldValidator runat="server"
                            ControlToValidate="txtLoginEmail"
                            ErrorMessage="Enter your email."
                            CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Password</label>
                        <asp:TextBox ID="txtLoginPassword" runat="server"
                            TextMode="Password" CssClass="form-control" />
                        <asp:RequiredFieldValidator runat="server"
                            ControlToValidate="txtLoginPassword"
                            ErrorMessage="Enter your password."
                            CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="d-block mb-3" />

                    <asp:Button ID="btnLogin" runat="server"
                        Text="Log in" CssClass="btn btn-success w-100"
                        OnClick="btnLogin_Click" />

                    <p class="text-center text-secondary mt-4 mb-0">
                        New patient?
                        <a href="Register.aspx">Create an account</a>
                    </p>
                </div>
            </div>
        </div>
    </div>

</asp:Content>