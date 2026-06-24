<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_ApprovedCancelBooking, App_Web_approvedcancelbooking.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "New Approved Request"    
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
                        <asp:TextBox ID="txtFromDt" runat="server" CssClass="form-control date-picker" Style="cursor: pointer"
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </div>
                <label class="col-lg-1 col-sm-2">
                    To Date</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtToDt" runat="server" CssClass="form-control date-picker" Style="cursor: pointer"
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
    <div id="viewTable">
        <asp:GridView ID="grdPkg" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="intBookingId" HeaderStyle-CssClass="GVHeader">
            <Columns>
                <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                        ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                        </ItemTemplate>
                        <ItemStyle Width="25px" />
                        <HeaderStyle Width="25px" />
                    </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Package Name" DataField="PackageName"></asp:BoundField>
                <asp:BoundField HeaderText="Guest Name" DataField="vchVisitorName"></asp:BoundField>
                <asp:BoundField HeaderText="Cancelled By" DataField="CancelledBy"></asp:BoundField>
                <asp:BoundField HeaderText="Mobile" DataField="vchMobile"></asp:BoundField>
                <asp:BoundField HeaderText="Booking Date" DataField="bookingDt"></asp:BoundField>
                <asp:BoundField HeaderText="BookingRef No" DataField="vchbookingRef"></asp:BoundField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Booking Amount (A)
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblttl" runat="server" Text='<%#Eval("numTotalAmt") %>'>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Tax Amount (B)
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lbltxt" runat="server" Text='<%#Eval("numServixTaxAmt") %>'>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Cancellation Charges (C)
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblcncl" runat="server" Text='<%#Eval("dcmCancellationCharges") %>'>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Refund Amount (A-B+C)
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblrfnd" runat="server" Text='<%#Eval("dcmTotalPayable") %>'>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Refund</HeaderTemplate>
                    <ItemTemplate>
                        <%--    <a id="Edit" class="btn btn-xs bigger btn-primary" title="Refund" href="../WebPortal/Payment/PaymentRequest.aspx?TType=R&ServiceType=HotelRefund&BRefNo=<%# DataBinder.Eval(Container.DataItem,"BookingRefNo") %>&SId=11&BId=<%# DataBinder.Eval(Container.DataItem,"BookingID") %>&CId=<%# DataBinder.Eval(Container.DataItem,"CancelID") %>&TXNAmt=<%# DataBinder.Eval(Container.DataItem,"TotalAmount") %>&RAmount=<%# DataBinder.Eval(Container.DataItem,"Amount") %>&TranNo=<%# DataBinder.Eval(Container.DataItem,"ChequeDDNo") %>&TranDate=<%# DataBinder.Eval(Container.DataItem,"BillDate") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>">
                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Refund"
                            OnClick="btnSubmit_Click" />
                        <asp:HiddenField ID="hdnCancelID" runat="server" Value='<%# Eval("intCancelID") %>' />
                        <asp:HiddenField ID="hdnBookingID" runat="server" Value='<%# Eval("intBookingId") %>' />
                        <asp:HiddenField ID="hdnBookingNo" runat="server" Value='<%# Eval("vchbookingRef") %>' />
                        <asp:HiddenField ID="hdnTotalAmount" runat="server" Value='<%# Eval("numTotalAmt") %>' />
                        <asp:HiddenField ID="hdnRefundAmount" runat="server" Value='<%# Eval("dcmTotalPayable") %>' />
                        <asp:HiddenField ID="hdnTransactionNo" runat="server" Value='<%# Eval("vchTransactinNo") %>' />
                        <asp:HiddenField ID="hdnTransactionDate" runat="server" Value='<%# Eval("vchChqueDDNo") %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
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
    <%--<table align="center">
            <tr>
                <td align="center">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Make Payment"
                        OnClientClick="return ValidateApprove();" OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>--%>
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

            if ($('#mainContent_txtToDt').val() != '') {
                if (!BlankTextBox('mainContent_txtFromDt', 'From Date')) {
                    return false;
                };
            };
            if (!CompareDateRange('mainContent_txtFromDt', 'mainContent_txtToDt', 'From Date', 'To Date')) {
                return false;
            };
        }
        function ValidateApprove() {
            totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
            if (totChecked == 0) {
                alert('Select record(s) want to approve');
                return false;
            }
            if (!confirm('Are you sure you want to Approve?')) {
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</asp:Content>
