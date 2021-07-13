<%@ Page MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="ManagePlayers.aspx.cs" 
    Inherits="SportsManagementSysGPGC.Webforms.PlayersManagement.ManagePlayers" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">

        <div class="card">
            <div class="card-header">
                <h3 class="card-title col-4">Add New Player
                </h3>
            </div>

            <div class="card-body">
                <div class="form-group">
                    <asp:Label ID="success_msg" runat="server" class="alert alert-success" />
                    <asp:Label ID="error_msg" runat="server" class="alert alert-danger" />
                </div>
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
                            <asp:TextBox ID="fatherName" class="form-control" placeholder="Enter Title..." runat="server" />
                        </div>
                    </div>
                    <div class="col-4">
                        <div class="form-group">
                            <label for="">Class</label>
                            <asp:TextBox ID="pclass" class="form-control" placeholder="Enter Title..." runat="server" />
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
                    <div class="form-group col-6">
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
                        <label>Image:</label>
                        <div class="input-group">
                            <asp:FileUpload ID="playerImg" runat="server" />
                        </div>
                    </div>
                   
                    <div class="col-6">
                        <label></label>
                        <div class="input-group">
                            <asp:Button runat="server" Text="Add Player" OnClick="AddPlayer"
                                CssClass="btn btn-primary" />
                        </div>
                    </div>

                    <div class="form-group">
                        <asp:RegularExpressionValidator
                            ID="FileUpLoadValidator" runat="server"
                            ErrorMessage="Upload Jpeg, PNG, and Gifs only."
                            ValidationExpression="^(([a-zA-Z]:)|(\\{2}\w+)\$?)(\\(\w[\w].*))(.png|.PNG|.jpg|.JPG|.gif|.GIF)$"
                            ControlToValidate="playerImg">  
                        </asp:RegularExpressionValidator>
                    </div>
                </div>

            </div>
        </div>

        <!-- Default box -->
        <div class="card">
            <div class="card-header">
                <div class="row">
                    <h3 class="card-title col-4">
                        Players
                    </h3>
                    <div class="col-4 offset-4">
                        Select Team:
                        <asp:DropDownList ID="teamList2" runat="server" />
                        <asp:Button runat="server" Text="Find" OnClick="FindTeam" />
                    </div>
                </div>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                        <i class="fas fa-minus"></i>
                    </button>
                </div>
            </div>
            <div class="card-body p-0">
                <div class="row">
                    <asp:Repeater ID="PlayersRepeater" runat="server" ItemType="SportsManagementSysGPGC.Database.Player">
                        <ItemTemplate>
                            <!-- Widget: user widget style 1 -->
                            <div class="card card-widget widget-user col-3">
                                <!-- Add the bg color to the header using any of the bg-* classes -->
                                <div class="widget-user-header bg-info">
                                    <h3 class="widget-user-username">
                                        <%#: Item.FullName %>
                                    </h3>
                                    <h5 class="widget-user-desc">S/O: <%#: Item.FatherName %>
                                    </h5>
                                </div>
                                <div class="widget-user-image">
                                    <img class="img-circle elevation-2" src='<%#: Item.ImgUrl %>' alt="User Avatar">
                                </div>
                                <div class="card-footer">
                                    <div class="row">
                                        <div class="col-sm-4 border-right">
                                            <div class="description-block">
                                                <h5 class="description-header">Class</h5>
                                                <span class="description-text">
                                                    <%#: Item.Class %>
                                                </span>
                                            </div>
                                            <!-- /.description-block -->
                                        </div>
                                        <!-- /.col -->
                                        <div class="col-sm-4 border-right">
                                            <div class="description-block">
                                                <h5 class="description-header">Contact</h5>
                                                <span class="description-text">
                                                    <%#: Item.Contact %>
                                                </span>
                                            </div>
                                            <!-- /.description-block -->
                                        </div>
                                        <!-- /.col -->
                                        <div class="col-sm-4">
                                            <div class="description-block">
                                                <asp:HyperLink
                                                    NavigateUrl='<%#: "~/Webforms/PlayersManagement/UpdatePlayers.aspx?id=" + Item.PlayerId %>'
                                                    runat="server">
                                                    Update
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
<asp:Content ContentPlaceHolderID="scripts" runat="server">
    <!-- Page specific script -->
    <script>
        $(function () {

            //Datemask dd/mm/yyyy
            $('#dob').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });

            //Money Euro
            $('[data-mask]').inputmask();

        });
    </script>
</asp:Content>
