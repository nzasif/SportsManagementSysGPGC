<%@ Page Title="Manage Events" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="ManageEvents.aspx.cs" Inherits="SportsManagementSysGPGC.ManageEvents" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/EventsManagement/AddEvent.aspx"
        Text="Add Event" />
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">

        <!-- Default box -->
        <div class="card">
            <div class="card-header">
                <h3 class="card-title">Events</h3>

                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                        <i class="fas fa-minus"></i>
                    </button>
                </div>
            </div>
            <div class="card-body p-0">
                <table class="table table-bordered projects my-table">
                    <thead>
                        <tr style="background-color: dimgrey; color: whitesmoke">
                            <th>Event Title</th>
                            <th class="text-center">Summary</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="Repeater1" runat="server" ItemType="SportsManagementSysGPGC.Database.Event">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <b><%#: Item.Name %></b>
                                        <br />
                                        <small>
                                            From <%#: Item.StartDate.ToString("dd/MM/yyyy") %> 
                                            to <%#: Item.EndDate.ToString("dd/MM/yyyy") %>
                                        </small>
                                        <br />
                                        <small>
                                            At -> <%#: Item.Venue %>
                                        </small>
                                    </td>

                                    <td style="width: 45%">
                                        <%#: Item.Results %>
                                    </td>

                                    <td>
                                        <asp:HyperLink runat="server" CssClass="btn btn-primary btn-sm"
                                            NavigateUrl='<%#: "~/Webforms/MatchesManagement/ManageMatches.aspx?evId=" + Item.EventId %>'>
                                            <i class="fas fa-folder"></i>
                                            View Matches
                                        </asp:HyperLink>
                                        <asp:HyperLink runat="server" CssClass="btn btn-info btn-sm"
                                            NavigateUrl='<%#: "~/Webforms/EventsManagement/UpdateEvent.aspx?id=" + Item.EventId %>'>
                                            <i class="fas fa-pencil-alt"></i>
                                            Edit Event
                                        </asp:HyperLink>
                                        <asp:HyperLink runat="server" CssClass="btn btn-danger btn-sm" 
                                            NavigateUrl='<%#: "~/Webforms/EventsManagement/ManageEvents.aspx?id=" + Item.EventId %>'>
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
