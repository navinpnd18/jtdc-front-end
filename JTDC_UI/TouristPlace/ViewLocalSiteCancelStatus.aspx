<%--#region Page Info
//**********************************************************************************************
// File Name             : ViewLocalSiteCancelStatus.aspx
// Description           : This page is for view Approved cancel local site booking
// Created by            :  Subhashree Chinaray
// Created on            :  01/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LocalSightSeeing
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_ViewLocalSiteCancelStatus, App_Web_viewlocalsitecancelstatus.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">

        MasterTitle = "Cancel Status"    
    </script>
    <style type="text/css">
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2">
                    From Date</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtFromDt" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </div>
                <label class="col-lg-1 col-sm-2">
                    To Date</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtToDt" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" OnClientClick="return ValidateSearch();" />
                </div>
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-10">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged"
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
    <div class="addTable table-responsive">
        <div id="viewTable">
            <asp:GridView ID="grdPkg" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                DataKeyNames="intBookingId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPkg_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                            <asp:HiddenField ID="hdnApprovedStatus" runat="server" Value='<%# Eval("intApprovedStatus") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="LocalPackage Name" DataField="PackageName"></asp:BoundField>
                    <asp:BoundField HeaderText="Guest Name" DataField="vchVisitorName"></asp:BoundField>
                    <asp:BoundField HeaderText="Cancelled By" DataField="CancelledBy"></asp:BoundField>
                    <asp:BoundField HeaderText="Mobile" DataField="vchMobile"></asp:BoundField>
                    <asp:BoundField HeaderText="Booking Date" DataField="dtBookingDt"></asp:BoundField>
                    <asp:BoundField HeaderText="BookingRef No" DataField="vchInvoiceNo"></asp:BoundField>
                    <%-- <asp:BoundField HeaderText="Booking Amount" DataField="numTotalAmt"></asp:BoundField>
                                    <asp:BoundField HeaderText="Tax Amount" DataField="numServixTaxAmt"></asp:BoundField>
                                    <asp:BoundField HeaderText="Cancellation Charges" DataField="dcmCancellationCharges"></asp:BoundField>
                                    <asp:BoundField HeaderText="Refund Amount" DataField="dcmTotalPayable"></asp:BoundField>--%>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            Booking Amount (A)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblttl" runat="server" Text='<%#Eval("numTotalAmt") %>'>'></asp:Label>
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="75px" />
                        <ItemStyle Width="75px" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            Tax Amount (B)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbltxt" runat="server" Text='<%#Eval("numServixTaxAmt") %>'>'></asp:Label>
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="75px" />
                        <ItemStyle Width="75px" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            Cancellation Charges (C)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblcncl" runat="server" Text='<%#Eval("dcmCancellationCharges") %>'>'></asp:Label>
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="75px" />
                        <ItemStyle Width="75px" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            Refund Amount (A-B+C)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblrfnd" runat="server" Text='<%#Eval("numRefundAmt") %>'>'></asp:Label>
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="75px" />
                        <ItemStyle Width="75px" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Status" DataField="PackageName"></asp:BoundField>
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
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(pageLoad);
        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            CheckUncheckGrid();
        }
        function ValidateSearch() {
            if (!BlankTextBox('mainContent_txtFromDt', 'From Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtToDt', 'To Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtFromDt', 'mainContent_txtToDt', 'From Date', 'To Date')) {
                return false;
            };
        }
    </script>
</asp:Content>
