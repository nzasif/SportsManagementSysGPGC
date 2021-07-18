<%@ Page Title="Log in" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs" Inherits="SportsManagementSysGPGC.Account.Login" Async="true" %>


<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <div class="login-box">
        <!-- /.login-logo -->
        <div class="card card-outline card-primary">
            <div class="card-header text-center">
                <a href="#" class="h1"><b>Admin</b></a>
            </div>
            <div class="card-body">
                <p class="login-box-msg">Sign in to start your session</p>
                <asp:PlaceHolder runat="server" ID="ErrorMessage" Visible="false">
                    <p class="text-danger">
                        <asp:Literal runat="server" ID="FailureText" />
                    </p>
                </asp:PlaceHolder>
                <div class="input-group">
                    <asp:TextBox runat="server" ID="Email" CssClass="form-control" style="width: auto;" TextMode="Email" />
                    <div class="input-group-append">
                        <div class="input-group-text">
                            <span class="fas fa-envelope"></span>
                        </div>
                    </div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="Email"
                        CssClass="text-danger" ErrorMessage="The email field is required." />
                </div>
                <div class="input-group mb-3">
                    <asp:TextBox runat="server" ID="Password" placeholder="Password" style="width: auto;"
                        TextMode="Password" CssClass="form-control" />
                    <div class="input-group-append">
                        <div class="input-group-text">
                            <span class="fas fa-lock"></span>
                        </div>
                    </div>
                    <asp:RequiredFieldValidator runat="server"
                        ControlToValidate="Password" CssClass="text-danger" ErrorMessage="The password field is required." />
                </div>
                <div class="row">
                    <div class="col-8">
                        <div>
                            <asp:CheckBox runat="server" ID="RememberMe" />
                            <label for="remember">
                                Remember Me
                            </label>
                        </div>
                    </div>
                    <!-- /.col -->
                    <div class="col-4">
                        <asp:Button runat="server" OnClick="LogIn" Text="Log in" CssClass="btn btn-default" />
                    </div>
                    <!-- /.col -->
                </div>

                <p class="mb-1">
                    <%-- Enable this once you have account confirmation enabled for password reset functionality
                    <asp:HyperLink runat="server" ID="ForgotPasswordHyperLink" ViewStateMode="Disabled">Forgot your password?</asp:HyperLink>
                    --%>
                </p>
                <p class="mb-0">
                    <span>Don't have an account &nbsp;&nbsp;&nbsp;</span>
                    <asp:HyperLink runat="server" ID="RegisterHyperLink">Create one here</asp:HyperLink>
                </p>
            </div>
            <!-- /.card-body -->
        </div>
        <!-- /.card -->
    </div>
    <!-- /.login-box -->
</asp:Content>
