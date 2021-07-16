<%@ Page Title="Asset Assignment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AssignAsset.aspx.cs"
    Inherits="SportsManagementSysGPGC.Webforms.AssetsManagement.AssignAsset" %>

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
                                Assign Asset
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
                                <label for="">Select Match for which asset has to be assigned.</label>
                                <asp:DropDownList CssClass="form-control form-control select2" runat="server"
                                    ID="matchesDropdown" />
                            </div>
                            <div class="form-group">
                                <label for="">Select Player to which asset is being assigned.</label>
                                <asp:DropDownList CssClass="form-control form-control select2"
                                    runat="server" ID="playerListDropdown" />
                            </div>

                            <div class="form-group">
                                <label>Select the Asset to be assigned.</label>
                                <asp:DropDownList CssClass="form-control form-control select2"
                                    runat="server" ID="assetDropdown" />
                            </div>

                            <div class="card-footer">
                                <asp:Button runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="DoAssign" />
                            </div>

                        </div>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </div>
    </section>
</asp:Content>

<asp:Content ContentPlaceHolderID="scripts" runat="server">
    <script>
        $(function () {
            //Initialize Select2 Elements
            $('.select2').select2();

            //Initialize Select2 Elements
            $('.select2bs4').select2({
                theme: 'bootstrap4'
            });
        });

    </script>
</asp:Content>
