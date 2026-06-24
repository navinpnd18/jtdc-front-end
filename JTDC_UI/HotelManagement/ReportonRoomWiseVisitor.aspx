<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ReportonRoomwiseVisitor, App_Web_reportonroomwisevisitor.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Room Wise Visitor Report" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="form-group">
                <label class="col-sm-1 control-label no-padding-right">
                    Hotel Name
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="1">Mahavir Hotel Pvt. Ltd.</asp:ListItem>
                        <asp:ListItem Value="2">Hotel Venus Inn</asp:ListItem>
                        <asp:ListItem Value="3">Radission Blue Hotel</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                        ValidationGroup="Search" TabIndex="1" OnClientClick="return validateshow();" />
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
                            Visitor Name
                        </th>
                        <th>
                            Address
                        </th>
                        <th>
                            Mobile No.
                        </th>
                        <th>
                            Booked No.
                        </th>
                        <th>
                            Check-in Date
                        </th>
                        <th>
                            Check-out Date
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            1
                        </td>
                        <td>
                            Mahesh
                        </td>
                        <td>
                            Ranchi
                        </td>
                        <td>
                            8772888233
                        </td>
                        <td>
                            1120
                        </td>
                        <td>
                            11-Jan-2016
                        </td>
                        <td>
                            26-Jan-2016
                        </td>
                    </tr>
                    <tr>
                        <td>
                            2
                        </td>
                        <td>
                            Sunil
                        </td>
                        <td>
                            Ranchi
                        </td>
                        <td>
                            8772788677
                        </td>
                        <td>
                            1121
                        </td>
                        <td>
                            15-Jan-2016
                        </td>
                        <td>
                            30-Jan-2016
                        </td>
                    </tr>
                    <tr>
                        <td>
                            3
                        </td>
                        <td>
                            Ratan
                        </td>
                        <td>
                            Ranchi
                        </td>
                        <td>
                            8772888233
                        </td>
                        <td>
                            1122
                        </td>
                        <td>
                            11-Jan-2016
                        </td>
                        <td>
                            26-Jan-2016
                        </td>
                    </tr>
                    <tr>
                        <td>
                            4
                        </td>
                        <td>
                            Manisha
                        </td>
                        <td>
                            Ranchi
                        </td>
                        <td>
                            8772888233
                        </td>
                        <td>
                            1123
                        </td>
                        <td>
                            11-Jan-2016
                        </td>
                        <td>
                            26-Jan-2016
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
