<%@ Page Title="Manage Squad" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="ManageSquad.aspx.cs" Inherits="SportsManagementSysGPGC.ManageSquad" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/SquadsManagement/AddSquad.aspx"
        Text="Add Squad" />
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">

        <!-- Default box -->
        <div class="card">
            <asp:Panel ID="alertBox" runat="server" role="alert" Visible="false">
                <asp:Label ID="status_msg" runat="server" />
                <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </asp:Panel>
            <div class="card-header">
                <div class="row">
                    <h3 class="card-title col-4">
                        <asp:Label ID="squadNameLabel" runat="server"></asp:Label>
                        <br />
                        <small>(
                            <asp:Label ID="squadEventName" runat="server"></asp:Label>
                            )
                        </small>
                    </h3>
                    <div class="card-tools col-6 offset-2">
                        <label>Select Squad:</label>
                        <asp:DropDownList ID="squadList" runat="server" />
                        <asp:Button runat="server" Text="Find" OnClick="FindSquad" />
                        &nbsp;&nbsp;&nbsp;
                    <%--Navigation property will be set from code.--%>
                        <asp:HyperLink runat="server" ID="squadUpdateLink" 
                            CssClass="btn btn-outline-success">Update squad</asp:HyperLink>
                    </div>
                </div>

            </div>
        </div>
        <div class="card">
            <div class="card-body">
                <div class="card-header">
                    <h5>Add Player to Squad</h5>
                    <div class="form-inline">
                        <label>Select Player: &nbsp;</label>
                        <asp:DropDownList ID="playerList" runat="server" CssClass="form-control" />
                        &nbsp;
                        <asp:Button runat="server" Text="Add" OnClick="AddPlayer" CssClass="btn btn-dark" />
                    </div>
                </div>
                <div class="row">
                    <table class="table table-bordered my-table">
                        <tr>
                            <th>--</th>
                            <th>Name</th>
                            <th>Father Name</th>
                            <th>Class</th>
                            <th>Contact</th>
                            <th>Team</th>
                            <th>Postion</th>
                            <th></th>
                        </tr>
                        <asp:Repeater ID="SquadMembersRepeater" runat="server"
                            ItemType="SportsManagementSysGPGC.Database.SquadMember">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <div class="attachment-img">
                                            <asp:Image runat="server" 
                                                ImageUrl='<%#: (Item.Player.ImgUrl == null) ? "../../Content/dist/img/avatar.png" : Item.Player.ImgUrl %>'
                                                Width="60" Height="60" />
                                        </div>
                                    </td>
                                    <td><%#: Item.Player.FullName %></td>
                                    <td><%#: Item.Player.FatherName %></td>
                                    <td><%#: Item.Player.Class %></td>
                                    <td><%#: Item.Player.Contact %></td>
                                    <td><%#: Item.Player.TeamName %></td>
                                    <td><%#: Item.Player.Position %></td>
                                    <td>
                                        <asp:Button CssClass="btn btn-danger" runat="server" OnClick="RemoveFromSquad" 
                                            CommandArgument='<%#: Item.SquadMemberId %>' Text="X" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
