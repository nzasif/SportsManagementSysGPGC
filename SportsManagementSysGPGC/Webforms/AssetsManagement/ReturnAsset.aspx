<%@ Page Title="Return Asset" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReturnAsset.aspx.cs" 
    Inherits="SportsManagementSysGPGC.Webforms.AssetsManagement.ReturnAsset" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/AssetsManagement/ManageAssets.aspx"
        Text="Manage Assets" />
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">
        <div class="container-fluid">
            <div class="row">
                <!-- left column -->
                <div class="col-md-9">
                    <!-- general form elements -->
                    <div class="card card-primary">
                        <div class="card-header">
                            <h3 class="card-title">
                                Return Asset 
                                <asp:Label ID="assetTitleLabel" runat="server"></asp:Label>
                                from 
                                <asp:Label ID="playerDiscLabel" runat="server"></asp:Label>
                            </h3>
                        </div>
                        <!-- /.card-header -->
                        <!-- form start -->
                        <div class="card-body">
                            <asp:Panel ID="alertBox" runat="server" role="alert" Visible="false">
                                <asp:Label ID="status_msg" runat="server" />
                                <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </asp:Panel>
                            <div class="form-group">
                                <label for="">Asset Current Condition.</label>
                                <asp:TextBox class="form-control" runat="server" ID="returnStatus" TextMode="MultiLine" />
                            </div>
                            <asp:TextBox ID="assignmentId" Visible="false" runat="server" />
                            <div class="card-footer">
                                <asp:Button runat="server" Text="Confirm" CssClass="btn btn-primary" 
                                    OnClick="UpdateAssignment" />
                            </div>
                        </div>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </div>
    </section>
</asp:Content>
