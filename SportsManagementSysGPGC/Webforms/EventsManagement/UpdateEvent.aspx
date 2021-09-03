<%@ Page Title="Update Event" Language="C#" AutoEventWireup="true" CodeBehind="UpdateEvent.aspx.cs" Inherits="SportsManagementSysGPGC.UpdateEvent" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/EventsManagement/ManageEvents.aspx"
        Text="Manage Events" />
</asp:Content>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder2" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/EventsManagement/AddEvent.aspx"
        Text="Add Event" />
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
                            <h3 class="card-title">
                                Edit Event &nbsp;&nbsp; 
                                ( id = <asp:Label runat="server" ID="eventIdLabel" Text="not found" /> )
                            </h3>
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
                            <div class="form-group row">
                                <label class="col-2">Start Date:</label>
                                <div class="input-group col-3">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text"><i class="far fa-calendar-alt"></i></span>
                                    </div>
                                    <asp:TextBox ID="startdatemask" class="form-control" data-inputmask-alias="datetime" 
                                        data-inputmask-inputformat="dd/mm/yyyy" data-mask="" runat="server" />
                                </div>

                                <label class="col-2 offset-2">End Date:</label>
                                <div class="input-group col-3">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text"><i class="far fa-calendar-alt"></i></span>
                                    </div>
                                    <asp:TextBox ID="enddatemask" class="form-control" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="" runat="server" />
                                </div>
                                <!-- /.input group -->
                            </div>

                            <div class="form-group">
                                <label>Summary (if event is finished.)</label>
                                <asp:TextBox TextMode="MultiLine" class="form-control"
                                    rows="3" placeholder="Enter ..."  runat="server" ID="result" />
                            </div>

                            <div class="card-footer">
                                <asp:Button runat="server" Text="Update" CssClass="btn btn-primary" OnClick="EditEvent" />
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

