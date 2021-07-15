<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReturnAsset.aspx.cs" 
    Inherits="SportsManagementSysGPGC.Webforms.AssetsManagement.ReturnAsset" %>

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
                            <div class="form-group">
                                <asp:Label ID="success_msg" Visible="false" runat="server" class="alert alert-success" />
                                <asp:Label ID="error_msg" Visible="false" runat="server" class="alert alert-danger" />
                            </div>
                            <div class="form-group">
                                <label for="">Asset Current Condition.</label>
                                <asp:TextBox class="form-control" runat="server" ID="returnStatus" TextMode="MultiLine" />
                            </div>
                            <asp:TextBox ID="assignmentId" Visible="false" runat="server" />
                            <div class="card-footer">
                                <asp:Button runat="server" Text="Submit" CssClass="btn btn-primary" 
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
