<%@ Page Title="Manage Matches" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" 
    CodeBehind="ManageMatches.aspx.cs" Inherits="SportsManagementSysGPGC.Webforms.MatchesManagement.ManageMatches" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/EventsManagement/ManageEvents.aspx"
        Text="Manage Events" />
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">

        <!-- Default box -->
        <div class="card">
            <div class="card-header">
                <h3 class="card-title">&nbsp;&nbsp;
                    <asp:Label runat="server" ID="eventTitle" Text="not found" />
                </h3>
                <div style="display: none">
                    <asp:Label ID="eventId" runat="server" />
                </div>

                <div class="card-tools">
                    Filter by Date:
                    <asp:TextBox ID="matchDate" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy"
                        data-mask="" runat="server" OnTextChanged="FilterByDateType1" />
                    <%--Type:
                    <asp:DropDownList ID="typeFilterList" runat="server" />--%>
                    <%--<asp:Button Font-Size="Small" runat="server" Text="Filter" OnClick="FilterByDateType1" />--%>
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                        <i class="fas fa-minus"></i>
                    </button>
                </div>
            </div>
            <div class="card-body p-0">
                <table class="table table-bordered projects my-table">
                    <thead>
                        <tr style="background-color: dimgrey; color: whitesmoke">
                            <th>Match</th>
                            <th>Opponent</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="Repeater1" runat="server" ItemType="SportsManagementSysGPGC.Database.Match">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <b><%#: Item.Type %> Match</b>
                                        <br />
                                        <small>Date: <%#: Item.Date.ToString("dd/MM/yyyy") %> 
                                            Time: <%#: Item.Time %>
                                        </small>
                                        <br />
                                        <small>At -> <%#: Item.Venue %>
                                        </small>
                                    </td>
                                    <td>
                                        <b><%#: Item.Opponent %></b>
                                    </td>

                                    <td>
                                        <asp:HyperLink runat="server" CssClass="btn btn-info btn-sm"
                                            NavigateUrl='<%#: "~/Webforms/MatchesManagement/UpdateMatch.aspx?id=" + Item.MatchId %>'>
                                            <i class="fas fa-pencil-alt"></i>
                                            Edit
                                        </asp:HyperLink>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
        <!-- 1st box ends -->
        <!-- 2nd box box -->
        <div class="card">
            <div class="card-header">
                <h3 class="card-title">Played Matches</h3>

                <div class="card-tools">
                    Date:
                    <asp:TextBox ID="matchDate2" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy"
                        data-mask="" runat="server" OnTextChanged="FilterByDateType2" />
                    <%--Type:
                    <asp:DropDownList ID="typeFilterList2" runat="server" />--%>
                    <%--<asp:Button Font-Size="Small" runat="server" Text="Filter" OnClick="FilterByDateType2" />--%>
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                        <i class="fas fa-minus"></i>
                    </button>
                </div>
            </div>
            <div class="card-body p-0">
                <table class="table table-bordered projects">
                    <thead>
                        <tr style="background-color: dimgrey; color: whitesmoke">
                            <th>Match</th>
                            <th>Opponent</th>
                            <th class="text-center">Status</th>
                            <th class="text-center">Comments</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="Repeater2" runat="server" ItemType="SportsManagementSysGPGC.Database.Match">
                            <ItemTemplate>
                                <tr class=' <%# 
                                    (Item.Status == "Won") ? "won-matches" : 
                                        (Item.Status == "Lost") ? "lost-matches" : "draw-matches"
                                        %>'>
                                    <td>
                                        <b><%#: Item.Type %> Match</b>
                                        <br />
                                        <small>Date: <%#: Item.Date.ToString("dd/MM/yyyy") %> 
                                            Time: <%#: Item.Time %>
                                        </small>
                                        <br />
                                        <small>At -> <%#: Item.Venue %>
                                        </small>
                                    </td>
                                    <td>
                                        <b><%#: Item.Opponent %></b>

                                    </td>
                                    <td>
                                        <%#: Item.Status %>
                                    </td>

                                    <td>
                                        <%#: Item.Results %>
                                    </td>

                                    <td>
                                        <asp:HyperLink runat="server" CssClass="btn btn-info btn-sm"
                                            NavigateUrl='<%#: "~/Webforms/MatchesManagement/UpdateMatch.aspx?id=" + Item.MatchId %>'>
                                            <i class="fas fa-pencil-alt"></i>
                                            Edit
                                        </asp:HyperLink>
                                        <asp:HyperLink runat="server" CssClass="btn btn-danger btn-sm"
                                            NavigateUrl='<%#: "~/Webforms/MatchesManagement/ManageMatches.aspx?id=" + Item.MatchId %>'>
                                            <i class="fas fa-trash"></i>
                                        </asp:HyperLink>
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
            $('#matchDate').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });

            //Money Euro
            $('[data-mask]').inputmask();
        });
    </script>
</asp:Content>
