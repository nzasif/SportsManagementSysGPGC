<%@ Page Title="Asset Assignment History" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ViewAssetHistory.aspx.cs" Inherits="SportsManagementSysGPGC.Webforms.AssetsManagement.ViewAssetHistory" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/AssetsManagement/ManageAssets.aspx"
        Text="Manage Assets" />
</asp:Content>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder2" runat="server">
    <div class="col-1 offset-3">
        <asp:HyperLink NavigateUrl="~/Webforms/AssetsManagement/ManageAssets.aspx"
            runat="server" Text="Back" />
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">
        <!-- Default box -->
        <div class="card">
            <div class="card-header row">
                <div class="col-md-5">
                    <h5>Showing history for: </h5>
                    <asp:Label ID="assetTitleLabel" runat="server" CssClass="card-title" />
                </div>
                <div class="form-group col-md-6 offset-1">
                            <label>Select Category:</label>
                    <div class="row">
                        <div class="col-md-10">
                            <asp:DropDownList ID="assetDropdown" runat="server" CssClass="form-control select2" Style="width: 100%;" />
                        </div>
                        <div class="col-md-2">
                            <asp:Button runat="server" Text="Find" OnClick="FindAsset" CssClass="btn btn-outline-info" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="card">
            <div class="card-body p-0">
                <asp:Panel ID="alertBox" runat="server" role="alert" Visible="false">
                    <asp:Label ID="status_msg" runat="server" />
                    <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </asp:Panel>
                <table class="table table-bordered my-table">
                    <thead>
                        <tr>
                            <th>Assignment</th>
                            <th>Assigned Date</th>
                            <th>Returned Date</th>
                            <th>Status on return</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="AssetHistoryRepeater" runat="server"
                            ItemType="SportsManagementSysGPGC.Database.AssetAssignment">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <%#: "To: " + Item.Player.FullName + " s/o " + Item.Player.FatherName %>
                                        <br />
                                        <small>
                                            <%#: "For: " + Item.Match.Type + " match vs " + Item.Match.Opponent +
                                                    " [ " + Item.Match.Date.ToShortDateString() + " ] " %>
                                        </small>
                                        <br />
                                        <small>
                                            <%#: "Event: " + Item.Match.Event.Name %>
                                        </small>
                                    </td>
                                    <td><%#: Item.AssignmentDate.ToShortDateString() %></td>
                                    <td><%# (Item.ReturnDate == new DateTime(1, 1, 1)) ?
                                                "Not yet returned" : Item.ReturnDate.ToShortDateString() %>
                                    </td>
                                    <td><%#: Item.ReturnStatus %></td>

                                    <%--<td>
                                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-secondary"
                                            OnClick="PrepareForEdit" CommandArgument='<%#: Item.AssetId %>' />
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Button runat="server" Text="X" CssClass="btn btn-danger"
                                            OnClick="DeleteAsset" CommandArgument='<%#: Item.AssetId %>' />
                                    </td>--%>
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
