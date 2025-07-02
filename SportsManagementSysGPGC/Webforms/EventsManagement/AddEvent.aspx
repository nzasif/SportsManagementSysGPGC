<%@ Page Title="Add New Event" Language="C#" AutoEventWireup="true" CodeBehind="AddEvent.aspx.cs"
    Inherits="SportsManagementSysGPGC.AddEvent" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/EventsManagement/ManageEvents.aspx"
        Text="Manage Events" />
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
                            <h3 class="card-title">New Event</h3>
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
                                <label for="">Name of the Event</label>
                                <asp:TextBox ID="eventName" class="form-control" placeholder="Enter Name..." runat="server" />
                            </div>
                            <div class="form-group">
                                <label for="">Venue</label>
                                <asp:TextBox ID="venue" class="form-control" placeholder="Enter venue" runat="server" />
                            </div>
                            <div class="form-group">
                                <label>Select event type</label>
                                <asp:DropDownList class="form-control" runat="server" ID="eventTypes" />
                            </div>
                            <!-- Date dd/mm/yyyy -->
                            <div class="row">
                                <div class="form-group col-md-5">
                                    <label>Start Date:</label>
                                    <div class="input-group">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text"><i class="far fa-calendar-alt"></i></span>
                                        </div>
                                        <asp:TextBox ID="startdatemask" class="form-control" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="" runat="server" />
                                    </div>
                                </div>
                                <div class="form-group col-md-5 offset-md-2">
                                    <label>End Date:</label>
                                    <div class="input-group">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text"><i class="far fa-calendar-alt"></i></span>
                                        </div>
                                        <asp:TextBox ID="enddatemask" class="form-control" data-inputmask-alias="datetime" 
                                            data-inputmask-inputformat="dd/mm/yyyy" data-mask="" runat="server" />
                                    </div>
                                    <!-- /.input group -->
                                </div>
                            </div>
                            <div style="display: flex; justify-content: right">
                                <asp:Button runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="InsertEvent" />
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
    <!-- Page specific script -->
    <script>
        $(function () {

            //Datemask dd/mm/yyyy
            $('#startdatemask').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' })
            $('#enddatemask').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' })

            //Money Euro
            $('[data-mask]').inputmask()

        });
    </script>
</asp:Content>

