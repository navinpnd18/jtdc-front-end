<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BookPackage, App_Web_bookpackage.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Book Package"
        $(function () {
            $('#<%=ddlPackage.ClientID%>').change(function () {
                var propertyval = $('#<%=ddlPackage.ClientID%>').val();
                if (propertyval == "1" || propertyval == "2") {
                    $('#divPackDesc').show();
                }
                else {
                    $('#divPackDesc').hide();
                }
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        Hotel Name</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5"
                            Enabled="false">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                            <asp:ListItem Value="1">Hotel Ratan Vihar, Dhanbad</asp:ListItem>
                            <asp:ListItem Value="2" Selected="True">Hotel Basuki Vihar, Dumka</asp:ListItem>
                            <asp:ListItem Value="3">Tourist Complex, Urwan</asp:ListItem>
                            <asp:ListItem Value="4">Hotel Prabhat Vihar, Netrahat</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        Package Title</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:DropDownList ID="ddlPackage" runat="server" CssClass="form-control" TabIndex="5">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">3D/4N Package</asp:ListItem>
                            <asp:ListItem Value="2">2D/3N Package</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <div id="divPackDesc" style="display: none;">
                        <label class="col-lg-2 col-sm-2">
                            Description</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:Label ID="Label1" runat="server" Text="Package Description of days/nights"></asp:Label>
                            <asp:LinkButton ID="LinkButton1" runat="server">More....</asp:LinkButton>
                        </div>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        No. of Package</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" TabIndex="6" MaxLength="10"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <%--<asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Book" TabIndex="16" />   --%>
                        <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-success btn-sm">
                            Book</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal -->
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="myModalLabel">
                        Book Package</h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
                        <div class="searchTable">
                            <div class="form-horizontal">
                                <div class="form-group">
                                    <label class="col-lg-2 col-sm-2">
                                        Hotel Name</label>
                                    <div class="col-md-3 col-sm-4">
                                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="5"
                                            Enabled="false">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">Mahavir Hotel Pvt. Ltd.</asp:ListItem>
                                            <asp:ListItem Value="2">Hotel Venus Inn</asp:ListItem>
                                            <asp:ListItem Value="3" Selected="True">Radission Blue Hotel</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="form-horizontal">
                                <div class="form-group">
                                    <label class="col-lg-2 col-sm-2">
                                        Check In Date</label>
                                    <div class="col-md-3 col-sm-4">
                                        <div class="input-group" style="width: 100%">
                                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>
                                    </div>
                                    <label class="col-lg-2 col-sm-2">
                                        Check Out Date</label>
                                    <div class="col-md-3 col-sm-4">
                                        <div class="input-group" style="width: 100%">
                                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="viewTable">
                            <table class="table table-striped table-bordered table-hover table-responsive">
                                <thead>
                                    <tr>
                                        <th width="50">
                                            SL #
                                        </th>
                                        <th>
                                            Hotel Name
                                        </th>
                                        <th>
                                            Room Type
                                        </th>
                                        <th>
                                            No. of Rooms
                                        </th>
                                        <th>
                                            No. of Rooms Available
                                        </th>
                                        <th>
                                            Book
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            1
                                        </td>
                                        <td>
                                            Hotel Ratan Vihar
                                        </td>
                                        <td>
                                            Deluxe AC
                                        </td>
                                        <td>
                                            20
                                        </td>
                                        <td>
                                            6
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="LinkButton2" runat="server" PostBackUrl="~/HotelManagement/addHotelBooking.aspx">Book</asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            1
                                        </td>
                                        <td>
                                            Hotel Basuki Vihar
                                        </td>
                                        <td>
                                            Single AC
                                        </td>
                                        <td>
                                            10
                                        </td>
                                        <td>
                                            2
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="LinkButton3" runat="server" PostBackUrl="~/HotelManagement/addHotelBooking.aspx">Book</asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            1
                                        </td>
                                        <td>
                                            Hotel Prabhat Vihar
                                        </td>
                                        <td>
                                            Double AC
                                        </td>
                                        <td>
                                            6
                                        </td>
                                        <td>
                                            0
                                        </td>
                                        <td>
                                            Not Available
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
