<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_ViewTourPackageDiscounts, App_Web_viewtourpackagediscounts.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <link href="../css/bootstrap-timepicker.css" rel="stylesheet" type="text/css" />
    <script src="../js/bootstrap-timepicker.js" type="text/javascript"></script>
    <style type="text/css">
        .form-control
        {
        }
        .tdWidth
        {
            width: 100%;
        }
        
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
        }
    </style>
    <script type="text/javascript">
        MasterTitle = "View Discounts";
        indicate = true;
        
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <table>
            <tr>
                <td>
                    <div class="form-group">
                        <table>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblSelect" Text=" Booking Type" Width="100px">
                                    </asp:Label>
                                </td>
                                <td width="10px">
                                    :
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlBookingType" CssClass="form-control" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddlBookingType_SelectedIndexChanged" Width="200px">
                                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
                <td>
                </td>
                <td>
                    <div class="form-group" runat="server" id="divPkgName" visible="false">
                        <table>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblPkgNm">
                        Location</asp:Label>
                                </td>
                                <td width="10px">
                                    :
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlPkgNm" CssClass="form-control" runat="server" Width="400px"
                                        OnSelectedIndexChanged="ddlPkgNm_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
                <td>
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                </td>
            </tr>
        </table>
    </div>
    <div style="float: right" id="divPagingShow" runat="server">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddSize" runat="server" OnSelectedIndexChanged="ddsize_SelectedIndexChanged"
                AutoPostBack="true">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
    <div id="Div1" class="table-responsive">
        <asp:GridView ID="grvSeason" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" onrowdatabound="grvSeason_RowDataBound">
            <Columns>
                 <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField DataField="CatS" HeaderText="Booking Type" />
                <asp:BoundField DataField="PackageName" HeaderText="Discount For" />
                <asp:BoundField DataField="FromDate" HeaderText="From Date" />
                <asp:BoundField DataField="ToDate" HeaderText="To Date" />
                <asp:BoundField DataField="TypeS" HeaderText="Discount In" />
                <asp:BoundField DataField="DiscountSeasonAmt" HeaderText="Amount" />
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
</asp:Content>
