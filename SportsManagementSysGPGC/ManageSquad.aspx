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
                    <div>
                        Select Player:
                        <asp:DropDownList ID="playerList" runat="server" />
                        <asp:Button runat="server" Text="Add" OnClick="AddPlayer" />
                    </div>
                </div>
                <div class="row">
                    <asp:Repeater ID="SquadMembersRepeater" runat="server" ItemType="SportsManagementSysGPGC.Database.SquadMember">
                        <ItemTemplate>
                            <!-- Widget: user widget style 1 -->
                            <div class="card card-widget widget-user col-3">
                                <!-- Add the bg color to the header using any of the bg-* classes -->
                                <div class="widget-user-header bg-info">
                                    <h3 class="widget-user-username">
                                        <%#: Item.Player.FullName %>
                                    </h3>
                                    <h5 class="widget-user-desc">S/O: <%#: Item.Player.FatherName %>
                                    </h5>
                                </div>
                                <div class="widget-user-image">
                                    <img class="img-circle elevation-2" src="Content/dist/img/user1-128x128.jpg" alt="User Avatar">
                                </div>
                                <div class="card-footer">
                                    <div class="row">
                                        <div class="col-sm-4 border-right">
                                            <div class="description-block">
                                                <h5 class="description-header">Class</h5>
                                                <span class="description-text">
                                                    <%#: Item.Player.Class %>
                                                </span>
                                            </div>
                                            <!-- /.description-block -->
                                        </div>
                                        <!-- /.col -->
                                        <div class="col-sm-4 border-right">
                                            <div class="description-block">
                                                <h5 class="description-header">Contact</h5>
                                                <span class="description-text">
                                                    <%#: Item.Player.Contact %>
                                                </span>
                                            </div>
                                            <!-- /.description-block -->
                                        </div>
                                        <!-- /.col -->
                                        <div class="col-sm-4">
                                            <div class="description-block">
                                                <asp:HyperLink
                                                    NavigateUrl='<%#: "~/ManageSquad.aspx?mId=" + Item.SquadMemberId %>' runat="server">
                                                    Remove
                                                </asp:HyperLink>
                                            </div>
                                            <!-- /.description-block -->
                                        </div>
                                        <!-- /.col -->
                                    </div>
                                    <!-- /.row -->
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
