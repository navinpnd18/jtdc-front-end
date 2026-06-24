<%@ page language="C#" autoeventwireup="true" inherits="JTDC_UI.WebPortal.OnlineBooking.HotelBooking.HotelPrintReceipt" CodeFile="HotelPrintReceipt.aspx.cs" enableviewstatemac="false" enableEventValidation="false" viewStateEncryptionMode="Never" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Hotel Booking</title>
    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../js/custom.js"></script>
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
    <style type="text/css">
        .table > thead > tr > th, .table > tbody > tr > th, .table > tfoot > tr > th, .table > thead > tr > td, .table > tbody > tr > td, .table > tfoot > tr > td
        {
            padding: 3px;
        }
        
        .print-header
        {
            margin-top: 0px;
        }
        .print-header h1
        {
            font-size: 25px;
            margin-top: 5px;
            margin-bottom: 5px;
            font-weight: bold;
        }
        
        /* .print-header p { font-size: 15px; }
        .print-header p span{ margin-left: 10px; padding-bottom: 2px; }*/
        
        .leftsec
        {
            float: left;
            border: 4px solid #545454;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            width: 100%;
        }
        .rightsec
        {
            float: right;
            border: 1px solid #b7b7b7;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            margin-right: 5px;
            height: 250px;
            width: 330px;
        }
        .left-p
        {
            font-size: 20px;
            color: #006EC8;
            font-weight: bold;
        }
        .heading
        {
            margin: 20px 0 10px 0px;
            background: #f5bebe;
            text-align: center;
            font-size: 22px;
            padding: 5px;
        }
        
        .leftsec
        {
            float: left;
            border: 4px solid #545454;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            width: 100%;
        }
        .rightsec
        {
            float: right;
            border: 1px solid #b7b7b7;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            margin-right: 5px;
            height: 250px;
            width: 330px;
        }
        .left-p
        {
            font-size: 20px;
            color: #006EC8;
            font-weight: bold;
        }
        .heading
        {
            margin: 20px 0 10px 0px;
            background: #f5bebe;
            text-align: center;
            font-size: 22px;
            padding: 5px;
        }
        .maindiv
        {
            text-align: center;
            color: Red;
        }
        .bottomleft
        {
            border: 1px solid #ccc;
            float: left;
            padding: 15px 15px 5px 15px;
        }
        .bottomright
        {
            border: 1px solid #ccc;
            float: right;
            padding: 15px 15px 5px 15px;
        }
        span.signature
        {
            font-weight: 600;
            font-size: 16px;
            margin-top: 24px;
            display: block;
        }
        .leftsec.min-pd
        {
            padding: 34px;
        }
        span.recv
        {
            color: #123;
        }
        .signature
        {
            font-weight: 600;
            font-size: 16px;
            margin-top: 24px;
            display: block;
            margin-bottom: 30px;
        }
        .table tr td
        {
            border: 1px solid #ccc !important;
            background: #f5f5f5;
        }
        .nodisplay
        {
            display: none;
        }
        .sm3 img
        {
            max-width: 100%;
        }
        .leftsec.btm
        {
            width: 55%;
        }
        .inner-content h2
        {
            display: block;
        }
    </style>
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone" id="divFirst" runat="server">
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container">
                <%--  --%>
                <!--/Navigation end-->
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="marginb-15">
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <div class="text-danger pd-10">
                            <p class="text-center">
                                <em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall
                                    be 100 % of the Amount of the period of Booking."</em></p>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <div id="crumbs">
                            <ul>
                                <li><a href="#" class="active" title="Hotel Booking"><span>Booking</span></a></li>
                                <li><a href="#" class="active" title="Preview Details"><span>Preview Details</span></a></li>
                                <li><a href="#" class="active" title="Payment"><span>Terms & Condition</span></a></li>
                                <li><a href="#" class="active" title="Confirmation"><span>Confirmation</span></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="marginb-15">
                </div>
                <div class="row">
                    <div class="col-sm-8 col-sm-offset-2">
                        <div class="bg-info text-center pd-15" id="divMsg" runat="server">
                            <p>
                                Thank you for your booking.<br />
                                Your booking is CONFIRMED and is subject to the booking terms and conditions.<br />
                                Click on the following button for your printable voucher.</p>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                            class="fa fa-print"></i></a>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="pd-10">
                </div>
                <div class="print-header">
                    <div class="row">
                        <div class="col-sm-2 col-xs-3 sm3">
                            <div class="imag">
                                <img src="../../images/jtdclogo_L.png" /></div>
                        </div>
                        <div class="col-sm-7 col-xs-6">
                            <div class="maindiv print-center">
                                <h1>
                                    Jharkhand Tourism Development Corporation Ltd.</h1>
                                <div>
                                    A Govt. of Jharkhand Undertaking</div>
                                <!-- <p runat="server" id="PServiceTax">
                    Service Tax Number :
                    </p>-->
                                <div>
                                    (Tourist Complex, 5, Mahatma Gandhi Marg Ranchi-834001)</div>
                                <h1>
                                    <asp:Label ID="lblServicetaxNo" Text="" ForeColor="Black" runat="server"></asp:Label></h1>
                            </div>
                        </div>
                        <div class="col-sm-3 col-xs-3 sm3">
                            <img src="../../images/Dept_of_tourism_L.png" />
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                    <h2 class="heading print-propose">
                        Booking Receipt Voucher</h2>
                    <div class="leftsec">
                        <div class="row">
                            <div class="col-sm-7">
                                <div class="left-p">
                                    <p>
                                        Unit Name :
                                        <asp:Label ID="lblHotelName" runat="server" Text=""></asp:Label>
                                    </p>
                                    <p>
                                        MR No :<asp:Label ID="lblMRNO" Text="" runat="server"></asp:Label></p>
                                    <p>
                                        MR Date :<asp:Label ID="lblMRDt" Text="" runat="server"></asp:Label></p>
                                </div>
                            </div>
                            <div class="col-sm-5">
                                <div class="left-p">
                                    <%-- <p>
                            Place of Supply :<asp:Label ID="lblPlaceOfSuppl" Text="" runat="server"></asp:Label></p>--%>
                                    <p>
                                        HSN Code :</p>
                                    <p>
                                        State :<asp:Label ID="lblstate" Text="" runat="server"></asp:Label></p>
                                    <p>
                                        State Code :<asp:Label ID="lblStateCode" Text="" runat="server"></asp:Label></p>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div id="print-confirmed">
                    <div class="bg-white addTable table-responsive">
                        <div class="bg-white">
                            <table class="table table-striped table-bordered table-hover table-responsive">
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
                                <%-- <tr style="visibility: hidden">
                                    <td>
                                        Unit Name
                                    </td>
                                    <td colspan="2">
                                    </td>
                                    <td>
                                        Unit Contact Details
                                    </td>
                                    <td colspan="2">
                                        <asp:Label ID="lblHotelMobileNo" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>--%>
                                <asp:Label ID="lblHotelMobileNo" Visible="false" runat="server" Text=""></asp:Label>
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
                                <tr>
                                    <td>
                                        No of Day(s)
                                    </td>
                                    <td colspan="2">
                                        <asp:Label ID="lblNoofDay" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        Booking Type
                                    </td>
                                    <td colspan="2">
                                        <asp:Label ID="lblBookingMode" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Mode Of Payment
                                    </td>
                                    <td colspan="6">
                                        <asp:Label ID="lblPaymentMode" runat="server"></asp:Label>
                                    </td>
                                    <%--<td style="display:none;visibility=false">
                                        Cheque/DD/Card Swipe Number</td>
                                    <td colspan="2">
                                        <asp:Label ID="lblCardNo" runat="server"></asp:Label>
                                    </td>--%>
                                </tr>
                            </table>
                        </div>
                        <%--<table border="0" cellspacing="0" cellpadding="0" class="table table-bordered">
                            <tr>
                                <th colspan="4">
                                    <h4 class="margin0 pull-left">
                                        Hotel Details</h4>
                                </th>
                            </tr>
                            <tr>
                                <td width="25%">
                                    Hotel Name
                                </td>
                                <td>
                                    
                                </td>
                                <td>
                                    Amount Paid 
                                </td>
                                <td>
                                    <asp:Label ID="lblAmountPaid" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            
                        </table>--%>
                    </div>
                    <div class="bg-white addTable table-responsive">
                        <table border="0" cellspacing="0" cellpadding="0" class="table table-bordered">
                            <tr>
                                <th colspan="4">
                                    <h4 class="margin0 pull-left">
                                        Primary Guest Details:</h4>
                                </th>
                            </tr>
                            <tr>
                                <td width="25%">
                                    Primary Guest Name
                                </td>
                                <td width="25%">
                                    <asp:Label ID="lblCustomerNm" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="25%">
                                  Primary Guest  Address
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
                        </table>
                    </div>
                    <div class="bg-white addTable table-responsive">
                        <h4 class="margin0 pull-left">
                            Room Details:</h4>
                        <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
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
                                        <asp:Label ID="lblStatus1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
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
                                        <asp:Label ID="lbladditionalInfo31" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Child">
                                    <ItemTemplate>
                                        <asp:Label ID="lblChild" runat="server" Text='<%# Eval("AdditionalInfo7") %>'></asp:Label>
                                        <asp:Label ID="lblChild1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Extra Person">
                                    <ItemTemplate>
                                        <asp:Label ID="lbladditionalInfo5" runat="server" Text='<%# Eval("additionalInfo5") %>'></asp:Label>
                                        <asp:Label ID="lbladditionalInfo51" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ext. Pax">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAdditionalInfo6" runat="server" Text='<%# Eval("AdditionalInfo6") %>'></asp:Label>
                                        <asp:Label ID="lblAdditionalInfo61" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Extra Bed" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExtraBed" runat="server" Text='<%# Eval("ExtraBed") %>'></asp:Label>
                                        <asp:Label ID="lblExtraBed1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <%--  <asp:BoundField HeaderText="Room Type" DataField="additionalInfo2"></asp:BoundField>--%>
                                <%--<asp:BoundField HeaderText="No. Of Person" DataField="additionalInfo3"></asp:BoundField>--%>
                                <%--<asp:BoundField HeaderText="Extra Person" DataField="additionalInfo5"></asp:BoundField>--%>
                                <%--  <asp:BoundField HeaderText="No. Of Extra Person" DataField="AdditionalInfo6"></asp:BoundField>--%>
                                <%--  <asp:BoundField HeaderText="Extra Bed" Visible="false" DataField="ExtraBed"></asp:BoundField>--%>
                                <asp:TemplateField HeaderText="RR/Day(in Rs)">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTaxAmt" runat="server" Text='<%# Eval("TaxAmt") %>'></asp:Label>
                                        <asp:Label ID="lblTaxAmt1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ext.Pax/day(in Rs)">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("txnAmount") %>'></asp:Label>
                                        <asp:Label ID="lblExtraPerson1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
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
                                        <asp:Label ID="lblAmount1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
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
                                        <asp:Label ID="Label1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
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
                    <div class="leftsec btm">
                        <div class="left-p">
                            <p>
                                GST Number for this booking (optional)
                            </p>
                            <p>
                                Company Name : <span class="recv">
                                    <asp:Label ID="lblRecvName" runat="server"></asp:Label></span>
                            </p>
                            <p>
                               Company Address : <span class="recv">
                                    <asp:Label ID="lblRecvAddress" runat="server"></asp:Label></span>
                            </p>
                            <p>
                                GSTIN : <span class="recv">
                                    <asp:Label ID="lblGSTIN" Text="" runat="server"></asp:Label>
                                </span>
                            </p>
                            <p>
                                State : <span class="recv">
                                    <asp:Label ID="lblRecvState" Text="" runat="server"></asp:Label></span>
                            </p>
                            <p>
                                State Code : <span class="recv">
                                    <asp:Label ID="lblRecvStateCode" Text="" runat="server"></asp:Label>
                                </span>
                            </p>
                        </div>
                    </div>
                    <div style="width: 42%; float: right;">
                        <div class="bg-white addTable table-responsive">
                            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TxnType") %>'></asp:Label>
                                            (in Rs)
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TotalAmt") %>'></asp:Label>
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
                            <asp:HiddenField ID="hdnRoomType" runat="server" />
                            <asp:HiddenField ID="HdnNoofRoom" runat="server" />
                            <asp:HiddenField ID="hdnAmountPaid" runat="server" />
                            <asp:HiddenField ID="hdnHtlManagerMail" runat="server" />
                            <asp:HiddenField ID="hdnBookingMode" Value="0" runat="server" />
                        </div>
                    </div>
                    <div style="font-size: 14px; font-weight: bold; text-decoration: underline">
                        Important Notes</div>
                    <ul>
                        <li>This is electronically generated receipt and valid only with valid Identity Proof
                            i.e Voter Identity Card, Adhaar, Passport, PAN Card, Driving License , Photo ID
                            card issued by Central/ State Govt. Student Identity Card with photograph issued
                            by recognized School or College for their students.</li>
                        <li>Customer has to show their electronic receipt and one of above original valid Identity
                            proof mentioned during Hotel Booking to hotel manager or during their Check In at
                            the Hotel.</li>
                        <li>Check In time is <asp:Label ID="lblCheckInTime" runat="server"></asp:Label> and Check out time is <asp:Label ID="lblCheckoutTime" runat="server"></asp:Label> in hotel .</li>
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
                </div>
                <div class="row">
                    <div class="col-sm-5">
                        <span class="signature">Guests Signature</span>
                    </div>
                    <div class="col-sm-6 ">
                        <span class="signature text-right">Authorised Signature For JTDC LTD.</span>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <div class="row" style="text-align: center">
                    <div class="col-sm-4">
                        <img src="../../images/webLogo.jpg" width="6%" /><a href="http://jharkhandtourism.gov.in/" target="_blank">www.jharkhandtourism.gov.in</a></div>
                    <div class="col-sm-4">
                        <img src="../../images/facebook-icon.png" width="6%"  /><a href="https://www.facebook.com/jharkhandtourismdepartment" target="_blank" >/jharkhandtourismdepartment</a></div>
                    <div class="col-sm-4">
                        <img src="../../images/Twitter-icon.png" width="6%"  /><a href="https://twitter.com/visitjharkhand" target="_blank" >#visitjharkhand</a></div>
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
<script src="../../js/custom-print.js" type="text/javascript"></script>
<script type="text/javascript" src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script type="text/javascript" language="javascript">

    var location_detl_hdr = 'Print Hotel Booking Receipt';
    var location_detl_body_cnt = 'PrintOnlineBookingReceiptt.aspx';
    var frm_hit = 350;
    var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
    $('.viewDetail').click(function () {

        openPageModal(location_detl_hdr, location_detl_body_cnt + "?PaymentId=" + '<%=Request.QueryString["PaymentId"] %>' + "&BrefNo=" + '<%=Request.QueryString["BrefNo"] %>' + "&AuthStatus=" + '<%=Request.QueryString["AuthStatus"] %>', location_detl_ftr, frm_hit);
    });



    $('document').ready(function () {

        groupTable($('#grdRoomDetails tr:has(td)'), 0, 9);
        groupTable($('#grdRoomDetails tr:has(td)'), 11, 1);

        $('#grdRoomDetails .deleted').remove();


        loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');
        printHeader = "Confirmation Receipt for Hotel Booking"



        //************************* Open Feed Back PopUp <button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>*********************************************

        if ($('#hdnBookingMode').val() != '3') {

            var location_detl_hdr1 = 'Hotel Booking Feedback';
            var location_detl_body_cnt1 = 'HotelFeedBack.aspx';
            var frm_hit1 = 470;
            var location_detl_ftr1 = '';
            var x = '<%= Request.QueryString["PaymentId"]%>';
            //openPageModal(location_detl_hdr1, location_detl_body_cnt1 , location_detl_ftr1, frm_hit1);

            openPageModal(location_detl_hdr1, location_detl_body_cnt1 + "?PaymentId=" + x, location_detl_ftr1, frm_hit1);

        }

        //************************* Open Feed Back PopUp*********************************************

    });




    $('.date-picker').datepicker({
        autoclose: true,
        todayHighlight: true
    });


    // Right-click disable
    //    $(document).bind("contextmenu", function (e) {
    //        e.preventDefault();
    //    });


    //Disable key press F12
    $(document).keydown(function (e) {
        if (e.which === 123) {
            return false;
        }
    });
    window.history.forward();
    //prevent key pressing F5 and Ctrl+R 
    $(document).on("keydown", keydown);
    $(document).on("keyup", keyup);
    //                window.onbeforeunload = function () {
    //                    return false;
    //                }
    function keydown(e) {

        if ((e.which || e.keyCode) == 116 || ((e.which || e.keyCode) == 82 && ctrlKeyDown)) {
            // Pressing F5 or Ctrl+R
            e.preventDefault();
        } else if ((e.which || e.keyCode) == 17) {
            // Pressing  only Ctrl
            ctrlKeyDown = true;
        }

    };

    function keyup(e) {
        // Key up Ctrl
        if ((e.which || e.keyCode) == 17)
            ctrlKeyDown = false;
    };

   
</script>
</html>
