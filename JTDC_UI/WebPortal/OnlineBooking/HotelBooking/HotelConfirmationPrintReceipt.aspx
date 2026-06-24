<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_HotelBooking_HotelConfirmationPrintReceipt" CodeFile="HotelConfirmationPrintReceipt.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html>
<head>
    <link href="../../css/bootstrap.min.css" rel="stylesheet">
    <link href="../../css/font-awesome.min.css" rel="stylesheet">
    <link href="../../css/Print.css" rel="stylesheet">
    <title>Confirmation Receipt for Hotel Booking</title>
    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../js/custom.js"></script>
    <style type="text/css">
        .table > thead > tr > th, .table > tbody > tr > th, .table > tfoot > tr > th, .table > thead > tr > td, .table > tbody > tr > td, .table > tfoot > tr > td
        {
            padding: 3px;
        }
        .nodisplay
        {
            display: none;
        }
        
        @media print
        {
            .nodisplay
            {
                display: none;
            }
        
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
    <div style="padding: 0px 5px 5px 5px; margin-bottom: 10px; border-bottom: #aeaeae solid 3px;">
        <img src="../../../img/jtdc-logo.png" height="55" style="float: left; margin-right: 10px;"><div
            style="float: right; padding-top: 10px; width: 100px;">
            <a href="javascript:void();" onclick="window.print()" id="print-linkf" title="Click aere to take Print"
                class="btn btn-lg btn-primary print-link"><i class="fa fa-print"></i></a>
        </div>
        <div style="clear: both;">
        </div>
    </div>
    <div id="printHeader" class="hd_title">
        Confirmation Receipt for Hotel Booking</div>
    <div id="printContent">
        <div class="bg-white addTable table-responsive">
            <div class="bg-white">
                <table class="table table-striped table-bordered table-hover table-responsive">
                    <tbody>
                        <tr style="height: 15px;">
                            <th colspan="6">
                                <h4 class="margin0 pull-left" style="font-size: 15px;">
                                    Hotel Booking Details:</h4>
                            </th>
                        </tr>
                        <tr>
                            <td>
                                O.R.S. No./Booking No.
                            </td>
                            <td>
                                <asp:Label ID="lblBookingNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Status
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Booking Date and Time
                            </td>
                            <td>
                                <asp:Label ID="lblBookingDt" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Unit Name
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblHotelName" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Unit Contact Details
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblHotelMobileNo" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Transaction No.
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblTranNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Bank Reference No.
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblBankRefNo" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Check-In Date Time
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblCheckIndt" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                CheckOut Date Time
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblCheckOutdt" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
        <div class="bg-white addTable table-responsive">
            <table border="0" cellspacing="0" cellpadding="0" class="table table-bordered">
                <tbody>
                    <tr>
                        <th colspan="4">
                            <h4 class="margin0 pull-left">
                                Customer Details:</h4>
                        </th>
                    </tr>
                    <tr>
                        <td width="25%">
                            Customer Name
                        </td>
                        <td width="25%">
                            <asp:Label ID="lblCustomerNm" runat="server" Text=""></asp:Label>
                        </td>
                        <td width="25%">
                            Address
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerAddress" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Email ID
                        </td>
                        <td>
                            <asp:Label ID="lblEmailID" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            Mobile No.
                        </td>
                        <td>
                            <asp:Label ID="lblMobNo" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Identity Type
                        </td>
                        <td>
                            <asp:Label ID="lblIdentityType" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            Identity No
                        </td>
                        <td>
                            <asp:Label ID="lblIdentityNo" runat="server" Text=""></asp:Label>
                            <asp:HiddenField ID="hdnAmount" runat="server" />
                            <asp:HiddenField ID="hdnBookingId" runat="server" />
                            <asp:HiddenField ID="hdnPropertyID" runat="server" />
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <div class="bg-white addTable table-responsive">
            <h4 class="margin0 pull-left">
                Room Details:</h4>
            <div>
                <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-striped"
                    HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="grdRoomDetails_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl #">
                            <ItemTemplate>
                                <asp:Label ID="lblSlNo" runat="server" Text='<%# Eval("SlNo") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="55px" />
                            <ItemStyle Width="55px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Room Type">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("additionalInfo2") %>'></asp:Label>
                                <asp:Label ID="lblStatus1" Class="nodisplay" runat="server" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="No. of Room">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("NoOfDay") %>'></asp:Label>
                                        <asp:Label ID="lblRoomNo1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Adult">
                            <ItemTemplate>
                                <asp:Label ID="lbladditionalInfo3" runat="server" Text='<%# Eval("additionalInfo3") %>'></asp:Label>
                                <asp:Label ID="lbladditionalInfo31" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Child">
                            <ItemTemplate>
                                <asp:Label ID="lblChild" runat="server" Text='<%# Eval("AdditionalInfo7") %>'></asp:Label>
                                <asp:Label ID="lblChild1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Extra Person">
                            <ItemTemplate>
                                <asp:Label ID="lbladditionalInfo5" runat="server" Text='<%# Eval("additionalInfo5") %>'></asp:Label>
                                <asp:Label ID="lbladditionalInfo51" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ext. Pax">
                            <ItemTemplate>
                                <asp:Label ID="lblAdditionalInfo6" runat="server" Text='<%# Eval("AdditionalInfo6") %>'></asp:Label>
                                <asp:Label ID="lblAdditionalInfo61" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="RR/Day(in Rs)">
                            <ItemTemplate>
                                <asp:Label ID="lblTaxAmt" runat="server" Text='<%# Eval("TaxAmt") %>'></asp:Label>
                                <asp:Label ID="lblTaxAmt1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ext.Pax/day(in Rs)">
                            <ItemTemplate>
                                <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("txnAmount") %>'></asp:Label>
                                <asp:Label ID="lblExtraPerson1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <b>
                                    <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label></b>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField HeaderText="Price(in Rs)" DataField="TaxAmt"></asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Total Price(in Rs)">
                            <ItemTemplate>
                                <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("TotalAmt") %>'></asp:Label>
                                <asp:Label ID="lblAmount1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblTotAmount" runat="server"></asp:Label>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Tax Type" DataField="TaxType"></asp:BoundField>
                        <asp:BoundField HeaderText="Tax Amount (in Rs)" DataField="TaxAmount"></asp:BoundField>
                        <asp:TemplateField HeaderText="Total Amt. (in Rs)">
                            <ItemTemplate>
                                <asp:Label ID="lblTotAmount" runat="server" Text='<%# Eval("TaxPer") %>'></asp:Label>
                                <asp:Label ID="Label1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                            </ItemTemplate>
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
                <%--<asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="grdRoomDetails_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="55px" />
                            <ItemStyle Width="55px" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Room Type" DataField="additionalInfo2"></asp:BoundField>
                        <asp:BoundField HeaderText="No. Of Person" DataField="additionalInfo3"></asp:BoundField>
                        <asp:BoundField HeaderText="Extra Person" DataField="additionalInfo5"></asp:BoundField>
                        <asp:BoundField HeaderText="No. Of Extra Person" DataField="AdditionalInfo6"></asp:BoundField>
                        <asp:BoundField HeaderText="Extra Bed" Visible="false" DataField="ExtraBed"></asp:BoundField>
                        <asp:TemplateField HeaderText="Extra Person Rate(in Rs)">
                            <ItemTemplate>
                                <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("txnAmount") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <b>
                                    <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label></b>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Price(in Rs)" DataField="TaxAmt"></asp:BoundField>
                        <asp:TemplateField HeaderText="Total Price(in Rs)">
                            <ItemTemplate>
                                <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("TotalAmt") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblTotAmount" runat="server"></asp:Label>
                            </FooterTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                            No Records Found.
                        </div>
                    </EmptyDataTemplate>
                    <HeaderStyle Font-Bold="True" />
                    <PagerStyle CssClass="paging" />
                </asp:GridView>--%>
            </div>
        </div>
        <div class="bg-white addTable table-responsive">
            <h4 class="margin0 pull-left">
                Payment Details:</h4>
            <div>
                <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                (in Rs)
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TaxAmount") %>'></asp:Label>
                            </ItemTemplate>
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
            <asp:HiddenField ID="hdnRoomType" runat="server" />
            <asp:HiddenField ID="HdnNoofRoom" runat="server" />
            <asp:HiddenField ID="hdnAmountPaid" runat="server" />
            <asp:HiddenField ID="hdnHtlManagerMail" runat="server" />
        </div>
        <div style="font-size: 14px; font-weight: bold; text-decoration: underline">
            Important Notes</div>
        <ul>
            <li>This is electronically generated receipt and valid only with valid Identity Proof
                i.e Voter Identity Card, Adhaar, Passport, PAN Card, Driving License , Photo ID
                card issued by Central/ State Govt., Student Identity Card with photograph issued
                by recognized School or College for their students.</li>
            <li>Customer has to show their electronic receipt and one of above original valid Identity
                proof mentioned during Hotel Booking to hotel manager or during their Check In at
                the Hotel.</li>
            <li>Check In and Check out time in hotel is 12:00 noon.</li>
            <li>If the customer has booked the room with extra person, customer has to provide the
                details of extra person like name, age, and relation with customer to hotel manager
                during their visit.</li>
            <li>The accommodation booked is not transferable to other person.</li>
            <li>Cancellation will be permitted as per JTDC cancellation policy.</li>
            <li>Any refund amount will be credited only in the same account through booking was
                made by user. Customer is advised not to close that account so that refund amount
                will be credited back. Tariff will be subjected to change any time.</li>
            <li>For any query and information please contact Hotel Manager and concerned TIC.</li>
            <li>This is computer generated receipt and do not required signature or stamp</li>
        </ul>
        <br>
        <div align="center">
            <b>Visit us at : http://jharkhandtourism.gov.in/ </b>
        </div>
    </div>
    </form>
</body>
<script src="../../js/jquery-1.4.1.min.js" type="text/javascript"></script>
<script type="text/javascript">
    $(function () {
        window.print();
    });
    $('document').ready(function () {

        groupTable($('#grdRoomDetails tr:has(td)'), 0, 9);
        groupTable($('#grdRoomDetails tr:has(td)'), 11, 1);

        $('#grdRoomDetails .deleted').remove();


        loadNavigation('HotelBook', 'glOther', 'Print Hotel Booking', '', '');
        printHeader = "Print Confirmation Receipt for Hotel Booking"


    });
        
</script>
</html>
