<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AssignAsset.aspx.cs" 
    Inherits="SportsManagementSysGPGC.Webforms.AssetsManagement.AssignAsset" %>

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
                                Asset Assignment
                            </h3>
                        </div>
                        <!-- /.card-header -->
                        <!-- form start -->
                        <div class="card-body">
                            <div class="form-group">
                                <asp:Label ID="success_msg" runat="server" class="alert alert-success" />
                                <asp:Label ID="error_msg" runat="server" class="alert alert-danger" />
                            </div>
                            <div class="form-group">
                                <label for="">Select Match for which assets has been assign.</label>
                                <asp:DropDownList class="form-control" runat="server" ID="matchesDropdown" />
                            </div>
                            <div class="form-group">
                                <label for="">Select Player to which assets is being assigned.</label>
                                <asp:DropDownList class="form-control" runat="server" ID="playerListDropdown" />
                            </div>

                            <div class="form-group">
                                <label>Select the Asset to be assigned.</label>
                                <asp:DropDownList class="form-control" runat="server" ID="assetDropdown" />
                            </div>

                            <div class="card-footer">
                                <asp:Button runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="EnterAssignment" />
                            </div>

                        </div>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </div>
    </section>
</asp:Content>
