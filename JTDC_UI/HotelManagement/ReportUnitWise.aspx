<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="UnitWiseReport, App_Web_reportunitwise.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Unit Wise Report"   
    </script>
    <style type="text/css">
        head, body
        {
            background: white;
        }
        #mnContArea
        {
            height: 475px;
            overflow-y: auto;
            overflow--x: hidden;
            padding-bottom: 5px;
            z-index: 9999;
            width: 99%;
        }
    </style>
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
                        <asp:ListItem Value="1">Hotel Ratan Vihar,Dhanbad</asp:ListItem>
                        <asp:ListItem Value="2">Hotel Natraj Vihar,Deoghar</asp:ListItem>
                        <asp:ListItem Value="3">Jheel Restaurant,Urwan</asp:ListItem>
                        <asp:ListItem Value="4">Hotel Basuki Vihar,Dumka</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                        ValidationGroup="Search" TabIndex="1" OnClientClick="return validateshow();" />
                </div>
            </div>
        </div>
        <div id="mnContArea">
            <div id="viewTable">
                <table class="table table-bordered table-responsive">
                    <thead>
                        <tr>
                            <th rowspan="2">
                                Sl No.
                            </th>
                            <th rowspan="2">
                                Name of Unit
                            </th>
                            <th rowspan="2">
                                Income Target
                            </th>
                            <th colspan="2" class="text-center">
                                Actual Income
                            </th>
                            <th colspan="2" class="text-center">
                                Previous Year Income
                            </th>
                            <th>
                                Exp Budget in this Month
                            </th>
                            <th colspan="2" class="text-center">
                                Actual Expense
                            </th>
                            <th rowspan="2">
                                Overall
                            </th>
                            <th colspan="2" class="text-center">
                                Previous Year Expenditure
                            </th>
                            <th colspan="2" class="text-center">
                                Last Year Profit/Loss
                            </th>
                            <th colspan="2" class="text-center">
                                Current Year Profit/Loss
                            </th>
                        </tr>
                        <tr>
                            <th width="64">
                                Total Income in this month
                            </th>
                            <th width="64">
                                Total Income upto this month
                            </th>
                            <th width="64">
                                This Month
                            </th>
                            <th width="64">
                                Up to this Month
                            </th>
                            <th width="64">
                                Total Exp in this month
                            </th>
                            <th width="64">
                                Total Exp upto this month
                            </th>
                            <th>
                                % of Exp over Income
                            </th>
                            <th width="64">
                                This month
                            </th>
                            <th width="64">
                                Up to this month
                            </th>
                            <th width="64">
                                This month
                            </th>
                            <th width="64">
                                Up to this month
                            </th>
                            <th width="64">
                                Current month
                            </th>
                            <th width="64">
                                Up to this month
                            </th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>
                                1
                            </td>
                            <td>
                                Hotel Ratan Vihar,Dhanbad
                            </td>
                            <td>
                                2400000
                            </td>
                            <td width="64">
                                223745
                            </td>
                            <td width="64">
                                24546555
                            </td>
                            <td width="64">
                                23433
                            </td>
                            <td width="64">
                                23433
                            </td>
                            <td width="64">
                                23434
                            </td>
                            <td>
                                234324
                            </td>
                            <td width="64">
                                2343434
                            </td>
                            <td width="64">
                                234324
                            </td>
                            <td>
                                256767
                            </td>
                            <td width="64">
                                234234
                            </td>
                            <td width="64">
                                234234
                            </td>
                            <td width="64">
                                234324
                            </td>
                            <td width="64">
                                345435
                            </td>
                            <td width="64">
                                345345
                            </td>
                        </tr>
                        <tr>
                            <td>
                                2
                            </td>
                            <td>
                                Hotel Natraj Vihar,Deoghar
                            </td>
                            <td>
                                2400000
                            </td>
                            <td width="64">
                                223745
                            </td>
                            <td width="64">
                                24546555
                            </td>
                            <td width="64">
                                23433
                            </td>
                            <td width="64">
                                23433
                            </td>
                            <td width="64">
                                23434
                            </td>
                            <td>
                                234234
                            </td>
                            <td width="64">
                                2343434
                            </td>
                            <td width="64">
                                234324
                            </td>
                            <td>
                                2567567
                            </td>
                            <td width="64">
                                234234
                            </td>
                            <td width="64">
                                234234
                            </td>
                            <td width="64">
                                345435
                            </td>
                            <td width="64">
                                345345
                            </td>
                            <td width="64">
                                345345
                            </td>
                        </tr>
                        <tr>
                            <td>
                                3
                            </td>
                            <td>
                                Jheel Restaurant,Urwan
                            </td>
                            <td>
                                2400000
                            </td>
                            <td width="64">
                                223745
                            </td>
                            <td width="64">
                                24546555
                            </td>
                            <td width="64">
                                23433
                            </td>
                            <td width="64">
                                23433
                            </td>
                            <td width="64">
                                23434
                            </td>
                            <td>
                                234234
                            </td>
                            <td width="64">
                                2343434
                            </td>
                            <td>
                                25677
                            </td>
                            <td width="64">
                                234234
                            </td>
                            <td width="64">
                                234234
                            </td>
                            <td width="64">
                                234324
                            </td>
                            <td width="64">
                                345435
                            </td>
                            <td width="64">
                                345345
                            </td>
                            <td width="64">
                                345345
                            </td>
                        </tr>
                        <tr>
                            <td>
                                4
                            </td>
                            <td>
                                Hotel Basuki Vihar,Dumka
                            </td>
                            <td>
                                2400000
                            </td>
                            <td width="64">
                                223745
                            </td>
                            <td width="64">
                                24546555
                            </td>
                            <td width="64">
                                23433
                            </td>
                            <td width="64">
                                23434
                            </td>
                            <td>
                                234234
                            </td>
                            <td width="64">
                                2343434
                            </td>
                            <td width="64">
                                234324
                            </td>
                            <td>
                                256787
                            </td>
                            <td width="64">
                                234234
                            </td>
                            <td width="64">
                                234234
                            </td>
                            <td width="64">
                                234324
                            </td>
                            <td width="64">
                                345435
                            </td>
                            <td width="64">
                                345345
                            </td>
                            <td width="64">
                                345345
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</asp:Content>
