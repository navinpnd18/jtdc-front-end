<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnHoldBooking, App_Web_onholdbooking.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Booking On Hold" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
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
                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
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
                        Customer Name
                    </th>
                    <th>
                        Check-in Date
                    </th>
                    <th>
                        Check-out Date
                    </th>
                    <th>
                        No. of Rooms Required
                    </th>
                    <th>
                        No. of Person
                    </th>
                    <th>
                        Status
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
                        Hotel Basuki Vihar, Dumka
                    </td>
                    <td>
                        Suresh Aggrawal
                    </td>
                    <td>
                        11-Jan-2016
                    </td>
                    <td>
                        19-Jan-2016
                    </td>
                    <td>
                        2
                    </td>
                    <td>
                        12
                    </td>
                    <td>
                        On Hold
                    </td>
                    <td>
                        <a href="addHotelBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                            Complete Booking</a>
                    </td>
                </tr>
                <tr>
                    <td>
                        2
                    </td>
                    <td>
                        Hotel Basuki Vihar, Dumka
                    </td>
                    <td>
                        Manish Yadav
                    </td>
                    <td>
                        17-Jan-2016
                    </td>
                    <td>
                        20-Jan-2016
                    </td>
                    <td>
                        2
                    </td>
                    <td>
                        10
                    </td>
                    <td>
                        On Hold
                    </td>
                    <td>
                        <a href="addHotelBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                            Complete Booking</a>
                    </td>
                </tr>
                <tr>
                    <td>
                        2
                    </td>
                    <td>
                        Hotel Basuki Vihar, Dumka
                    </td>
                    <td>
                        Satish Sinha
                    </td>
                    <td>
                        15-Jan-2016
                    </td>
                    <td>
                        22-Jan-2016
                    </td>
                    <td>
                        1
                    </td>
                    <td>
                        3
                    </td>
                    <td>
                        On Hold
                    </td>
                    <td>
                        <a href="addHotelBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                            Complete Booking</a>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <!-- Modal -->
    <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="myModalLabel">
                        Hold On Entry</h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
                        <table>
                            <tr>
                                <td>
                                    Hotel Name
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <asp:Label ID="Label1" runat="server" Text="Hotel Basuki Vihar, Dumka"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Customer Name
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Check-in Date
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <div class="input-group" style="width: 100%">
                                        <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Check-out Date
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <div class="input-group" style="width: 100%">
                                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    No. of Rooms Required
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    No. of Visitors
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                                <td width="10" align="center">
                                </td>
                                <td>
                                    <asp:Button ID="Button2" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                                    <asp:Button ID="Button3" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                                </td>
                            </tr>
                        </table>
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
