<%@ Page Title="Manage Players" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="ManagePlayers.aspx.cs"
    Inherits="SportsManagementSysGPGC.Webforms.PlayersManagement.ManagePlayers" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="content">

        <div class="card">
            <div class="card-header">
                <h3 class="card-title col-md-4">
                    Add New Player
                </h3>
            </div>

            <div class="card-body">
                <asp:Panel ID="alertBox" runat="server" role="alert" Visible="false">
                    <asp:Label ID="status_msg" runat="server" />
                    <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </asp:Panel>
                <asp:RegularExpressionValidator runat="server" ControlToValidate="playerName" 
                    ErrorMessage="Error: Name is not valid, only alphabets and spaces are allowed." 
                    ValidationExpression="^[a-zA-Z]+([\s][a-zA-Z]+)*" ForeColor="Red" />
                <br />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="fatherName" 
                    ErrorMessage="Error: Father name is not valid, only alphabets and spaces are allowed." 
                    ValidationExpression="^[a-zA-Z]+([\s][a-zA-Z]+)*" ForeColor="Red" />
                <div class="row">
                    <div class="col-md-4">
                        <div class="form-group">
                            <label for="">Name: </label>
                            <asp:TextBox ID="playerName" class="form-control" placeholder="Enter Name..." runat="server" />
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group">
                            <label for="">Father Name: </label>
                            <asp:TextBox ID="fatherName" class="form-control" placeholder="Enter Father Name..." runat="server" />
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group">
                            <label for="">Class</label>
                            <asp:TextBox ID="pclass" class="form-control" placeholder="Enter Class..." runat="server" />
                        </div>
                    </div>
                </div>
                <!-- sencond row -->
                <div class="row">
                    <div class="form-group col-md-4">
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
                    <div class="col-md-4">
                        <div class="form-group">
                            <label>Select Team:</label>
                            <div>
                                <asp:DropDownList ID="teamList1" runat="server" CssClass="form-control" />
                            </div>
                        </div>
                    </div>
                    <div class="col-md-4">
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
                        <label> Profile Picture </label>
                        <div class="custom-file">
                            <asp:FileUpload ID="playerImg" runat="server" CssClass="custom-file-input" />
                            <label class="custom-file-label" for="playerImg">Choose Image</label>
                        </div>
                    </div>

                    <div class="col-6">
                        <label></label>
                        <div class="input-group">
                            <asp:Button runat="server" Text="Add Player" OnClick="AddPlayer"
                                CssClass="btn btn-primary" />
                        </div>
                    </div>
                </div>

            </div>
        </div>

        <!-- Default box -->
        <div class="card">
            <div class="card-header">
                <div class="row">
                    <h3 class="card-title col-md-4">Players
                    </h3>
                </div>
                <div class="card-tools">
                    Select Team:
                        <asp:DropDownList ID="teamList2" runat="server" Style="padding: 5px 15px" />
                    <asp:Button runat="server" Text="Find" OnClick="FindTeam" />
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                        <i class="fas fa-minus"></i>
                    </button>
                </div>
            </div>
            <div class="card-body p-0">
                <div class="row">
                    <asp:Repeater ID="PlayersRepeater" runat="server" ItemType="SportsManagementSysGPGC.Database.Player">
                        <ItemTemplate>
                            <div class="card-widget widget-user-2 col-md-4 player-card">
                                <!-- Add the bg color to the header using any of the bg-* classes -->
                                <div class="widget-user-header bg-warning">
                                    <div class="widget-user-image">
                                        <asp:Image runat="server" 
                                            ImageUrl='<%#: (Item.ImgUrl == null) ? "../../Content/dist/img/avatar.png" : Item.ImgUrl %>'
                                            class="img-circle elevation-2" alt="User Avatar" />
                                    </div>
                                    <!-- /.widget-user-image -->
                                    <h3 class="widget-user-username"><%#: Item.FullName %></h3>
                                    <h5 class="widget-user-desc">S/O: <%#: Item.FatherName %></h5>
                                </div>
                                <div class="card-footer p-0">
                                    <ul class="nav flex-column">
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">
                                                Class 
                                                <span class="float-right badge bg-primary"><%#: Item.Class %></span>
                                            </a>
                                        </li>
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">
                                                Date of Birth 
                                                <span class="float-right badge bg-fuchsia"><%#: Item.DOB.ToString("dd/MM/yyyy") %></span>
                                            </a>
                                        </li>
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">Contact 
                                                <span class="float-right badge bg-info"><%#: Item.Contact %></span>
                                            </a>
                                        </li>
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">Team  
                                                <span class="float-right badge bg-danger"><%#: Item.TeamName %></span>
                                            </a>
                                        </li>
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">Position  
                                                <span class="float-right badge bg-success"><%#: Item.Position %></span>
                                            </a>
                                        </li>
                                        <li class="nav-item">
                                            <a href="#" class="nav-link">Participations in Events 
                                                <span class="float-right badge bg-cyan"><%#: Item.SquadMembers.Count(p => p.PlayerId == Item.PlayerId) %></span>
                                            </a>
                                        </li>
                                        <li class="p-2">
                                            <br />
                                            <asp:HyperLink
                                                NavigateUrl='<%#: "~/Webforms/PlayersManagement/UpdatePlayers.aspx?id=" + Item.PlayerId %>'
                                                runat="server" CssClass="btn btn-success">
                                                    Update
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
