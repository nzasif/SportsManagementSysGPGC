<%@ Page Title="Log in" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" 
    CodeBehind="ChangePassword.aspx.cs" Inherits="SportsManagementSysGPGC.Account.ChangePassword" Async="true" %>


<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <div class="login-box">
        <!-- /.login-logo -->
        <div class="card card-outline card-primary">
            <div class="card-header text-center">
                <a href="#" class="h1"><b>Change Password</b></a>
            </div>
            <div class="card-body">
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
                <div class="input-group mb-3">
                    <asp:TextBox runat="server" ID="NewPassword" placeholder="New Password" style="width: auto;"
                        TextMode="Password" CssClass="form-control" />
                    <div class="input-group-append">
                        <div class="input-group-text">
                            <span class="fas fa-lock"></span>
                        </div>
                    </div>
                    <asp:RequiredFieldValidator runat="server"
                        ControlToValidate="NewPassword" CssClass="text-danger" ErrorMessage="The new password field is required." />
                </div>
                <div class="row">
                    <!-- /.col -->
                    <div class="col-4">
                        <asp:Button runat="server" OnClick="UpdatePassword" Text="Change Password" CssClass="btn btn-default" />
                    </div>
                    <!-- /.col -->
                </div>
            </div>
            <!-- /.card-body -->
        </div>
        <!-- /.card -->
    </div>
    <!-- /.login-box -->
</asp:Content>
