<%@ Page Title="Add Squad" Language="C#" AutoEventWireup="true" CodeBehind="AddSquad.aspx.cs" 
    Inherits="SportsManagementSysGPGC.SquadsManagement.AddSquad" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/SquadsManagement/ManageSquad.aspx"
        Text="Manage Squad" />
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
                            <h3 class="card-title">New Squad</h3>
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
                                <label for="">Title of the Squad</label>
                                <asp:TextBox ID="squadName" class="form-control" placeholder="Enter Title..." runat="server" />
                            </div>

                            <div class="form-group">
                                <label>Select Event</label>
                                <asp:DropDownList class="form-control" runat="server" ID="events" />
                            </div>

                            <div class="card-footer">
                                <asp:Button runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="InsertSquad" />
                            </div>

                        </div>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </div>
    </section>
</asp:Content>

