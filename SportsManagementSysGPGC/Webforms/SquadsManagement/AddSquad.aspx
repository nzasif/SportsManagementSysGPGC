<%@ Page Title="Add Squad" Language="C#" AutoEventWireup="true" CodeBehind="AddSquad.aspx.cs" Inherits="SportsManagementSysGPGC.AddSquad" MasterPageFile="~/Site.Master" %>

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
                            <div class="form-group">
                                <asp:Label ID="success_msg" runat="server" class="alert alert-success" />
                                <asp:Label ID="error_msg" runat="server" class="alert alert-danger" />
                            </div>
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

