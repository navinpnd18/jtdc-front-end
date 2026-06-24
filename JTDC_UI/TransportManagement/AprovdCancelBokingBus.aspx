<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="TransportManagement_AprovdCancelBokingBus" CodeFile="AprovdCancelBokingBus.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
                        <asp:TextBox ID="txtFromDt" runat="server" Style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </div>
                <label class="col-lg-1 col-sm-2">
                    To Date</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtToDt" runat="server" Style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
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
                                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                        ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                        </ItemTemplate>
                        <ItemStyle Width="25px" />
                        <HeaderStyle Width="25px" />
                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                                <asp:HiddenField ID="hdnCancelID" runat="server" Value='<%# Eval("TBusDtailsId") %>' />
                            <asp:HiddenField ID="hdnBookingID" runat="server" Value='<%# Eval("BookingId") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                                    <asp:BoundField HeaderText="From" DataField="RouteFrom"></asp:BoundField> 
                                    <asp:BoundField HeaderText="To" DataField="RouteTo"></asp:BoundField> 
                                    <asp:BoundField HeaderText="Bus Name" DataField="BusName"></asp:BoundField>
                                    <asp:BoundField HeaderText="User Name" DataField="CustomerName"></asp:BoundField>
                                    <asp:BoundField HeaderText="Mobile" DataField="CustomerMob"></asp:BoundField>
                                    <asp:BoundField HeaderText="Booking Date" DataField="BookingDate"></asp:BoundField>
                                    <asp:BoundField HeaderText="Start Depart." DataField="StartDeparture"></asp:BoundField>
                                    <asp:BoundField HeaderText="Ending Arival" DataField="EndingArival"></asp:BoundField>
                                    <asp:BoundField HeaderText="Seat No" DataField="SeatNos"></asp:BoundField>
                                    <asp:BoundField HeaderText="Ticket No" DataField="TicketNo"></asp:BoundField> 
                                    <asp:BoundField HeaderText="Booking Amount" DataField="BusFare"></asp:BoundField>
                                    <asp:BoundField HeaderText="Tax Amount" DataField="ServiceTax"></asp:BoundField>
                                    <asp:BoundField HeaderText="Cancellation Charges" DataField="DiscountValue"></asp:BoundField>
                                    <asp:BoundField HeaderText="Refund Amount" DataField="Discount"></asp:BoundField>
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
        <table align="center">
            <tr>
                <td align="center">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Approve"
                         OnClientClick="return ValidateApprove();" OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>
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
