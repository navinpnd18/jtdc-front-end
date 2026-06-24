<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ReportonEventCalender, App_Web_reportoneventcalender.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Report on Event Calender"   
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
                            Event Title
                        </th>
                        <th>
                            From Date
                        </th>
                        <th>
                            To Date
                        </th>
                        <th>
                            Description
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            1
                        </td>
                        <td>
                            Event 1
                        </td>
                        <td>
                            11-Nov-2015
                        </td>
                        <td>
                            21-Nov-2015
                        </td>
                        <td>
                            Ok
                        </td>
                    </tr>
                    <tr>
                        <td>
                            1
                        </td>
                        <td>
                            Event 2
                        </td>
                        <td>
                            11-Nov-2015
                        </td>
                        <td>
                            21-Nov-2015
                        </td>
                        <td>
                            Ok
                        </td>
                    </tr>
                    <tr>
                        <td>
                            1
                        </td>
                        <td>
                            Event 3
                        </td>
                        <td>
                            11-Nov-2015
                        </td>
                        <td>
                            21-Nov-2015
                        </td>
                        <td>
                            Ok
                        </td>
                    </tr>
                    <tr>
                        <td>
                            1
                        </td>
                        <td>
                            Event 4
                        </td>
                        <td>
                            11-Nov-2015
                        </td>
                        <td>
                            21-Nov-2015
                        </td>
                        <td>
                            Ok
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
