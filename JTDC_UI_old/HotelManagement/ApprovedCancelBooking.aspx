<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ApprovedCancelBooking.aspx.cs"
    MasterPageFile="~/DefaultMaster.Master" Inherits="HotelManagement_ApprovedCancelBooking" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Cancel Request"    
    </script>
    <style type="text/css">
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            From Date</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtFromDt" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </div>
                        <label class="col-lg-1 col-sm-2">
                            To Date</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtToDt" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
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
            <div class="table-responsive">
                <div style="float: right" id="divPagingShow" runat="server">
                    <span class="text-muted">
                        <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                        -
                        <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                        of
                        <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
                        <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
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
                    <asp:GridView ID="grdCancelDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdCancelDetails_RowDataBound">
                        <RowStyle CssClass="gridrow" />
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
                            <asp:TemplateField HeaderText="Sl.#">
                                <ItemTemplate>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Hotel Name" DataField="PropertyName"></asp:BoundField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    Booking Ref. No.</HeaderTemplate>
                                <ItemTemplate>
                                    <a href="#" class="viewDetail" data-bookingid='<%#String.Format("{0}",Eval("BookingID"))%>'
                                        data-cancelid='<%#String.Format("{0}",Eval("CancelID"))%>'>
                                        <%#String.Format("{0}", Eval("BookingRefNo"))%></a>
                                </ItemTemplate>
                                <HeaderStyle Width="150px" />
                                <ItemStyle Width="150px" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Customer Name" DataField="CustomerName"></asp:BoundField>
                            <asp:BoundField HeaderText="Checkin Date" DataField="CheckinDate"></asp:BoundField>
                            <asp:BoundField HeaderText="CheckOut Date" DataField="CheckOutDate"></asp:BoundField>
                            <asp:BoundField HeaderText="Booking Amount" DataField="TotalAmount"></asp:BoundField>
                            <asp:BoundField HeaderText="Tax Amount" DataField="TaxAmount"></asp:BoundField>
                            <asp:BoundField HeaderText="Cancellation Charges" DataField="Discount"></asp:BoundField>
                            <asp:BoundField HeaderText="Refund Amount" DataField="Amount"></asp:BoundField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    Refund</HeaderTemplate>
                                <ItemTemplate>
                                    <%--    <a id="Edit" class="btn btn-xs bigger btn-primary" title="Refund" href="../WebPortal/Payment/PaymentRequest.aspx?TType=R&ServiceType=HotelRefund&BRefNo=<%# DataBinder.Eval(Container.DataItem,"BookingRefNo") %>&SId=11&BId=<%# DataBinder.Eval(Container.DataItem,"BookingID") %>&CId=<%# DataBinder.Eval(Container.DataItem,"CancelID") %>&TXNAmt=<%# DataBinder.Eval(Container.DataItem,"TotalAmount") %>&RAmount=<%# DataBinder.Eval(Container.DataItem,"Amount") %>&TranNo=<%# DataBinder.Eval(Container.DataItem,"ChequeDDNo") %>&TranDate=<%# DataBinder.Eval(Container.DataItem,"BillDate") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>">
                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Refund"
                                        OnClick="btnSubmit_Click" />
                                    <asp:HiddenField ID="hdnCancelID" runat="server" Value='<%# Eval("CancelID") %>' />
                                    <asp:HiddenField ID="hdnBookingID" runat="server" Value='<%# Eval("BookingID") %>' />
                                    <asp:HiddenField ID="hdnBookingNo" runat="server" Value='<%# Eval("BookingRefNo") %>' />
                                    <asp:HiddenField ID="hdnTotalAmount" runat="server" Value='<%# Eval("TotalAmount") %>' />
                                    <asp:HiddenField ID="hdnRefundAmount" runat="server" Value='<%# Eval("Amount") %>' />
                                    <asp:HiddenField ID="hdnTransactionNo" runat="server" Value='<%# Eval("ChequeDDNo") %>' />
                                    <asp:HiddenField ID="hdnTransactionDate" runat="server" Value='<%# Eval("BillDate") %>' />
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
                <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                    <uc1:Pagingnation ID="uclPager" runat="server" />
                    <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                </div>
                <table align="center">
                    <tr>
                        <td align="center">
                            <asp:HiddenField ID="hdnBookingIds" runat="server" />
                            <%-- <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Approve"
                        TabIndex="16" OnClientClick="return ValidateApprove();" OnClick="btnSubmit_Click" />--%>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(pageLoad);
        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            CheckUncheckGrid();

            var location_detl_hdr = 'View Hotel Booking Details';
            var location_detl_body_cnt = 'CancelHotelBooking.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                var CancelId = $(this).attr('data-cancelId');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId + "&CID=" + CancelId + "&PID=3", location_detl_ftr, frm_hit);
            });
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
