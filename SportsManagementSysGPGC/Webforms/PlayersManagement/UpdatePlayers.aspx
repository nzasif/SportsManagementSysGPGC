<%@ Page Title="Update Player" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true"
    CodeBehind="UpdatePlayers.aspx.cs" Inherits="SportsManagementSysGPGC.Webforms.PlayersManagement.UpdatePlayers" %>

<asp:Content ContentPlaceHolderID="customLinkPlaceHolder1" runat="server">
    <asp:HyperLink runat="server" NavigateUrl="~/Webforms/PlayersManagement/ManagePlayers.aspx"
        Text="Manage Players" />
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">

        <div class="card">
            <div class="card-header">
                <h3 class="card-title col-4">
                    Update Player
                </h3>
            </div>

            <div class="card-body">
                <asp:Panel ID="alertBox" runat="server" role="alert" Visible="false">
                    <asp:Label ID="status_msg" runat="server" />
                    <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </asp:Panel>
                <div class="row">
                    <div class="col-4">
                        <div class="form-group">
                            <label for="">Name: </label>
                            <asp:TextBox ID="playerName" class="form-control" placeholder="Enter Name..." runat="server" />
                        </div>
                    </div>
                    <div class="col-4">
                        <div class="form-group">
                            <label for="">Father Name: </label>
                            <asp:TextBox ID="fatherName" class="form-control" placeholder="Enter Father Name..." runat="server" />
                        </div>
                    </div>
                    <div class="col-4">
                        <div class="form-group">
                            <label for="">Class</label>
                            <asp:TextBox ID="pclass" class="form-control" placeholder="Enter Class..." runat="server" />
                        </div>
                    </div>
                </div>
                <!-- sencond row -->
                <div class="row">
                    <div class="form-group col-4">
                        <label>Contact:</label>
                        <div class="input-group">
                            <div class="input-group-prepend">
                                <span class="input-group-text"><i class="fas fa-phone"></i></span>
                            </div>
                            <asp:TextBox ID="contact" CssClass="form-control" runat="server"
                                data-inputmask='"mask": "9999-9999999"' data-mask="" />
                        </div>
                        <!-- /.input group -->
                    </div>
                    <div class="col-4">
                        <div class="form-group">
                            <label>Select Team:</label>
                            <div>
                                <asp:DropDownList ID="teamList1" runat="server" CssClass="form-control" />
                            </div>
                        </div>
                    </div>
                    <div class="col-4">
                        <div class="form-group">
                            <label for="">Positon</label>
                            <asp:TextBox ID="pPosition" class="form-control" placeholder="Enter Position..." runat="server" />
                        </div>
                    </div>
                </div>
                <!-- third row -->
                <div class="row">
                    <!-- Date dd/mm/yyyy -->
                    <div class="form-group col-4">
                        <label>DOB:</label>
                        <div class="input-group">
                            <div class="input-group-prepend">
                                <span class="input-group-text"><i class="far fa-calendar-alt"></i></span>
                            </div>
                            <asp:TextBox ID="dobTextBox" class="form-control" data-inputmask-alias="datetime" 
                                data-inputmask-inputformat="dd/mm/yyyy" data-mask="" runat="server" />
                        </div>
                    </div>

                    <div class="form-group col-6">
                        <label>Profile Picture </label>
                        <div class="custom-file">
                            <asp:FileUpload ID="playerImg" runat="server" CssClass="custom-file-input" />
                            <label class="custom-file-label" for="playerImg">Choose Image</label>
                        </div>
                    </div>

                    <div class="col-4">
                        <div class="row">
                            <div class="col-4">
                                <asp:Button runat="server" Text="Update" OnClick="EditPlayer"
                                    CssClass="btn btn-primary" />
                            </div>

                            <div class="col-4">
                                <asp:Button runat="server" Text="Remove" OnClick="RemovePlayer"
                                    CssClass="btn btn-danger" />
                            </div>

                        </div>

                    </div>
                    <div style="display: none;">
                        <asp:Label ID="playerIdLabel" runat="server" />
                    </div>
                </div>
            </div>

        </div>
        </div>
    </section>
</asp:Content>
<asp:Content ContentPlaceHolderID="scripts" runat="server">
    <!-- Page specific script -->
    <script>
        $(function () {

            //Datemask dd/mm/yyyy
            $('#dob').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });

            //Money Euro
            $('[data-mask]').inputmask();

            $(function () {
                bsCustomFileInput.init();
            });
        });
    </script>
</asp:Content>
