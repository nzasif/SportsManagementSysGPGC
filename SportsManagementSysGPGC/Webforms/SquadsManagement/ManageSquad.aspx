<%@ Page MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="ManageSquad.aspx.cs" Inherits="SportsManagementSysGPGC.ManageSquad" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">

        <!-- Default box -->
        <div class="card">
            <div class="form-group">
                <asp:Label ID="success_msg" runat="server" class="alert alert-success" />
                <asp:Label ID="error_msg" runat="server" class="alert alert-danger" />
            </div>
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
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <%--Navigation property will be set from code.--%>
                        <asp:HyperLink runat="server" ID="squadUpdateLink" CssClass="btn btn-secondary">Update</asp:HyperLink>
                        <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                            <i class="fas fa-minus"></i>
                        </button>
                    </div>
                </div>

            </div>
            <div class="card-body">
                <div class="card-header">
                    <h4>Add Player to Squad</h4>
                    <div class="form-inline">
                        <label>Select Player: &nbsp;</label>
                        <asp:DropDownList ID="playerList" runat="server" CssClass="form-control"/> &nbsp;
                        <asp:Button runat="server" Text="Add" OnClick="AddPlayer" CssClass="btn btn-dark"/>
                    </div>
                </div>
                <div class="row">
                    <asp:Repeater ID="SquadMembersRepeater" runat="server" 
                        ItemType="SportsManagementSysGPGC.Database.SquadMember">
                        <ItemTemplate>
                           <div class="card-widget widget-user-2 col-4 player-card">
                                <!-- Add the bg color to the header using any of the bg-* classes -->
                                <div class="widget-user-header bg-warning">
                                    <div class="widget-user-image">
                                        <asp:Image runat="server" ImageUrl='<%#: Item.Player.ImgUrl %>' 
                                            class="img-circle elevation-2" alt="User Avatar" />                                    
                                    </div>
                                    <!-- /.widget-user-image -->
                                    <h3 class="widget-user-username"><%#: Item.Player.FullName %></h3>
                                    <h5 class="widget-user-desc">S/O: <%#: Item.Player.FatherName %></h5>
                                </div>
                                <div class="card-footer p-0">
                                    <ul class="nav flex-column">
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">
                                                Class 
                                                <span class="float-right badge bg-primary"><%#: Item.Player.Class %></span>
                                            </a>
                                        </li>
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">
                                                Contact 
                                                <span class="float-right badge bg-info"><%#: Item.Player.Contact %></span>
                                            </a>
                                        </li>
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">
                                                Team  
                                                <span class="float-right badge bg-danger"><%#: Item.Player.TeamName %></span>
                                            </a>
                                        </li>
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">
                                                Position  
                                                <span class="float-right badge bg-success"><%#: Item.Player.Position %></span>
                                            </a>
                                        </li>
                                        <li>
                                            <asp:HyperLink CssClass="btn btn-danger" 
                                                NavigateUrl='<%#: "~/Webforms/SquadsManagement/ManageSquad.aspx?mId=" + Item.SquadMemberId %>' runat="server">
                                                    Remove
                                                </asp:HyperLink>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                            <!-- /.widget-user -->
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </section>
</asp:Content>