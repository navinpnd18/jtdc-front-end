<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="TransportManagement_ApprovedCancelBooking" CodeFile="ApprovedCancelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "New Approved Request"    
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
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
                        <asp:TextBox ID="txtFromDt" runat="server" style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </div>
                <label class="col-lg-1 col-sm-2">
                    To Date</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtToDt" runat="server" style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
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
    <div class="addTable table-responsive">
        <div id="viewTable">
            <asp:GridView ID="grdBus" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                DataKeyNames="BookingId" HeaderStyle-CssClass="GVHeader">
                <Columns>
                    <%--    <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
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
                          <%--  <asp:HiddenField ID="hdnCancelID" runat="server" Value='<%# Eval("TLocalTarifId") %>' />
                            <asp:HiddenField ID="hdnBookingID" runat="server" Value='<%# Eval("BookingId") %>' />--%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="From" DataField="LocationFrom"></asp:BoundField>
                    <asp:BoundField HeaderText="To" DataField="LocationTo"></asp:BoundField>
                    <asp:BoundField HeaderText="Visitor Name" DataField="VisitorName"></asp:BoundField>
                    <asp:BoundField HeaderText="Mobile" DataField="VisitorMobile"></asp:BoundField>
                    <asp:BoundField HeaderText="Pickup Date" DataField="PickUpDate"></asp:BoundField>
                    <asp:BoundField HeaderText="Pickup Time" DataField="PickUpTime"></asp:BoundField>
                    <asp:BoundField HeaderText="Ticket No" DataField="TicketNo"></asp:BoundField>
                    <asp:BoundField HeaderText="Booking Amount" DataField="TotAmount"></asp:BoundField>
                    <asp:BoundField HeaderText="Tax Amount" DataField="ServiceTax"></asp:BoundField>
                    <asp:BoundField HeaderText="Cancellation Charges" DataField="TaxPer"></asp:BoundField>
                    <asp:BoundField HeaderText="Refund Amount" DataField="TotPaidAmt"></asp:BoundField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            Refund</HeaderTemplate>
                        <ItemTemplate>
                            <%--    <a id="Edit" class="btn btn-xs bigger btn-primary" title="Refund" href="../WebPortal/Payment/PaymentRequest.aspx?TType=R&ServiceType=HotelRefund&BRefNo=<%# DataBinder.Eval(Container.DataItem,"BookingRefNo") %>&SId=11&BId=<%# DataBinder.Eval(Container.DataItem,"BookingID") %>&CId=<%# DataBinder.Eval(Container.DataItem,"CancelID") %>&TXNAmt=<%# DataBinder.Eval(Container.DataItem,"TotalAmount") %>&RAmount=<%# DataBinder.Eval(Container.DataItem,"Amount") %>&TranNo=<%# DataBinder.Eval(Container.DataItem,"ChequeDDNo") %>&TranDate=<%# DataBinder.Eval(Container.DataItem,"BillDate") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>">
                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Refund"
                                OnClick="btnSubmit_Click" />
                             <asp:HiddenField ID="hdnCancelID" runat="server" Value='<%# Eval("TLocalTarifId") %>' />
                            <asp:HiddenField ID="hdnBookingID" runat="server" Value='<%# Eval("BookingId") %>' />
                            <asp:HiddenField ID="hdnBookingNo" runat="server" Value='<%# Eval("TicketNo") %>' />
                            <asp:HiddenField ID="hdnTotalAmount" runat="server" Value='<%# Eval("TotAmount") %>' />
                            <asp:HiddenField ID="hdnRefundAmount" runat="server" Value='<%# Eval("TotPaidAmt") %>' />
                            <asp:HiddenField ID="hdnTransactionNo" runat="server" Value='<%# Eval("CheckDDNo") %>' />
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
        <%--<table align="center">
            <tr>
                <td align="center">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Approve"
                        OnClientClick="return ValidateApprove();" OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>--%>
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
