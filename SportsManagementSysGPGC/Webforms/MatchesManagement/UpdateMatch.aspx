<%@ Page Title="Update Match" Language="C#" AutoEventWireup="true"  CodeBehind="UpdateMatch.aspx.cs" 
    Inherits="SportsManagementSysGPGC.MatchesManagement.UpdateMatch" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/EventsManagement/ManageEvents.aspx"
        Text="Manage Events" />
</asp:Content>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder2" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/MatchesManagement/ScheduleMatches.aspx"
        Text="Schedule Match" />
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">
        <div class="container-fluid">
            <div class="row">
                <!-- left column -->
                <div class="col-md-9">
                    <!-- general form elements -->
                    <div class="card card-teal">
                        <div class="card-header">
                            <h3 class="card-title">Update Match
                                &nbsp;&nbsp; 
                                ( id =
                                <asp:Label runat="server" ID="matchIdLabel" Text="not found" />
                                )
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
                                <label>Select Event</label>
                                <asp:DropDownList class="form-control" runat="server" ID="events" />
                            </div>
                            <div class="form-group">
                                <label>Select Match Type</label>
                                <asp:DropDownList class="form-control" runat="server" ID="matchTypes" />
                            </div>
                            <div class="form-group">
                                <label for="">Venue</label>
                                <asp:TextBox ID="matchVenue" class="form-control" placeholder="Enter venue" runat="server" />
                            </div>
                            <div class="form-group">
                                <label for="">Opponent</label>
                                <asp:TextBox ID="opponentTeam" class="form-control" placeholder="Enter opponent" runat="server" />
                            </div>
                            <!-- Date dd/mm/yyyy -->
                            <div class="form-group row">
                                <label class="col-1">Date:</label>
                                <div class="col-4">
                                    <div class="input-group">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text"><i class="far fa-calendar-alt"></i></span>
                                        </div>
                                        <asp:TextBox ID="matchDate" class="form-control" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="" runat="server" />
                                    </div>
                                </div>

                                <label class="col-1 offset-1">Time:</label>
                                <div class="bootstrap-timepicker col-4">
                                    <div class="form-group">
                                        <div class="input-group date" id="timepicker" data-target-input="nearest">
                                            <asp:TextBox ID="matchTime" runat="server" class="form-control datetimepicker-input" data-target="#timepicker" />
                                            <div class="input-group-append" data-target="#timepicker" data-toggle="datetimepicker">
                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                            </div>
                                        </div>
                                        <!-- /.input group -->
                                    </div>
                                </div>
                                <!-- /.form group -->
                            </div>

                            <div class="form-group">
                                <label>Result</label>
                                <asp:TextBox TextMode="MultiLine" class="form-control"
                                    Rows="3" placeholder="Enter ..." runat="server" ID="result" />
                            </div>

                            <div class="form-group">
                                <label>Match Status</label>
                                <asp:DropDownList class="form-control" runat="server" ID="matchStatus" />
                            </div>
                        </div>

                        <div class="card-footer">
                            <asp:Button runat="server" Text="Update" CssClass="btn btn-primary" OnClick="EditMatch" />
                            <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="DeleteMatch" />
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
            $('#matchDate').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });

            //Timepicker
            $('#timepicker').datetimepicker({
                format: 'LT'
            });

            //Money Euro
            $('[data-mask]').inputmask();

        });
    </script>
</asp:Content>

