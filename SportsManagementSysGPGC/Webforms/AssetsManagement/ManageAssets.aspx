<%@ Page Title="Manage Sports Asset" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="ManageAssets.aspx.cs"
    Inherits="SportsManagementSysGPGC.Webforms.AssetsManagement.ManageAssets" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/AssetsManagement/AssignAsset.aspx"
        Text="Assign Assets" />
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">
        <div class="card">
            <div class="card-header">
                <h3 class="card-title col-4">
                    <asp:Label ID="formTitle" runat="server" Text="Add New Asset" />
                </h3>
            </div>

            <div class="card-body">
                <asp:Panel ID="alertBox" runat="server" role="alert" Visible="false">
                    <asp:Label ID="status_msg" runat="server" />
                    <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </asp:Panel>
                <div class="row">
                    <div class="col-md-4">
                        <div class="form-group">
                            <label for="">Name/Title: </label>
                            <asp:TextBox ID="assetName" class="form-control" placeholder="Enter Name..." runat="server" />

                            <asp:TextBox ID="assetIdTextBox" Visible="false" runat="server" />
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group">
                            <label for="">Asset brand: </label>
                            <asp:TextBox ID="assetBrand" class="form-control" placeholder="Enter brand..." runat="server" />
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group">
                            <label for="">Code</label>
                            <asp:TextBox ID="assetCode" CssClass="form-control" runat="server"
                                data-inputmask='"mask": "99999"' data-mask="" />
                        </div>
                    </div>

                </div>
                <!-- sencond row -->
                <div class="row">
                    <div class="form-group col-md-4">
                        <label>Unit Price: </label>
                        <div class="input-group">
                            <asp:TextBox ID="unitPri" CssClass="form-control" runat="server" TextMode="Number" />
                        </div>
                        <!-- /.input group -->
                    </div>
                    <!-- Date dd/mm/yyyy -->
                    <div class="form-group col-md-4">
                        <label>Purchase date: </label>
                        <div class="input-group">
                            <div class="input-group-prepend">
                                <span class="input-group-text"><i class="far fa-calendar-alt"></i></span>
                            </div>
                            <asp:TextBox ID="purchaseDate" class="form-control" data-inputmask-alias="datetime"
                                data-inputmask-inputformat="dd/mm/yyyy" data-mask="" runat="server" />
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group">
                            <label for="">Status: </label>
                            <asp:TextBox ID="status" class="form-control"
                                placeholder="e.g good, best, old, new..." runat="server" />
                        </div>
                    </div>
                </div>
                <!-- third row -->
                <div class="row">
                    <div class="form-group col-md-4">
                        <label>Category: </label>
                        <div>
                            <asp:DropDownList ID="typesList1" runat="server" CssClass="form-control form-control select2" />
                        </div>
                    </div>
                    <div class="col-md-4 form-group">
                        <label></label>
                        <div class="input-group m-2">
                            <asp:Button runat="server" Text="Add Asset" OnClick="AddOrUpdateAsset" ID="addBtn"
                                CssClass="btn btn-primary" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Default box -->
        <div class="card">
            <div class="card-header">
                <div class="row">
                    <h2 class="card-title col-md-4">
                        Assets
                    </h2>
                </div>
                <div class="card-tools">
                    Select Category:
                        <asp:DropDownList ID="typesList2" runat="server" />
                    <asp:Button runat="server" Text="Filter" OnClick="FindAssets" />
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                        <i class="fas fa-minus"></i>
                    </button>
                </div>
            </div>
            <div class="card-body p-0">
                <table class="table table-bordered my-table">
                    <thead>
                        <tr>
                            <th>Asset disc.</th>
                            <th>Category</th>
                            <th>Purchase Date</th>
                            <th>Status</th>
                            <th>Availability</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="AssetsRepeater" runat="server"
                            ItemType="SportsManagementSysGPGC.Database.SportAsset">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <%#: Item.Name %>
                                        <small>[ Code: <%#: Item.Code %> ] </small>
                                        <br />
                                        <small>Brand: <%#: Item.Brand %></small>
                                        <br />
                                        <small>Price: <%#: Item.UnitPrice %></small>
                                    </td>
                                    <td><%#: Item.Category %></td>
                                    <td><%#: Item.PurchaseDate.ToString("dd/MM/yyyy")  %></td>
                                    <td><%#: Item.Status %></td>
                                    <td>
                                        <span class='badge p-2 m-1 <%#: (Item.IsAvailable == true) ? "bg-success" : "bg-danger" %>'>
                                            <%#: (Item.IsAvailable == true) ? "Yes" : "No" %>
                                        </span> &nbsp;
                                        <asp:HyperLink runat="server" Visible="<%# !(Item.IsAvailable) %>"
                                            NavigateUrl='<%#: "~/Webforms/AssetsManagement/ReturnAsset.aspx?id=" + Item.AssetId %>'
                                            Text="Return Asset" CssClass="btn btn-outline-info" />
                                    </td>
                                    <td>
                                        <asp:HyperLink runat="server"
                                            NavigateUrl='<%#: "~/Webforms/AssetsManagement/ViewAssetHistory.aspx?id=" + Item.AssetId %>'
                                            Text="View history" CssClass="btn btn-outline-info" />
                                        &nbsp;
                                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline-info"
                                            OnClick="PrepareForEdit" CommandArgument='<%#: Item.AssetId %>' />
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Button runat="server" Text="X" CssClass="btn btn-danger"
                                            OnClick="DeleteAsset" CommandArgument='<%#: Item.AssetId %>'
                                            Visible="<%# Item.IsAvailable %>" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ContentPlaceHolderID="scripts" runat="server">
    <!-- Page specific script -->
    <script>
        $(function () {

            //Datemask dd/mm/yyyy
            $('#dob').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });

            //Money Euro
            $('[data-mask]').inputmask();

            //Initialize Select2 Elements
            $('.select2').select2();

            //Initialize Select2 Elements
            $('.select2bs4').select2({
                theme: 'bootstrap4'
            });
        });
    </script>
</asp:Content>