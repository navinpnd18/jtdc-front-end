<%--#region Page Info
//**********************************************************************************************
// File Name             : PrintOnlineBookingReceiptt.aspx.cs
// Description           : This Page Prints Booking Receipt
// Created by            : Subhashree Chinaray
// Created on            : 17/07/2017
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : 
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_HotelBooking_PrintOnlineBookingReceiptt" CodeFile="PrintOnlineBookingReceiptt.aspx.cs" enableviewstatemac="false" enableEventValidation="false" viewStateEncryptionMode="Never" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC ::Print Hotel Booking</title>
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
        .nodisplay
        {
            color: White;
        }
        img.social
        {
            width: 9%;
            margin-right: 5px;
        }
        img.twiter
        {
            width: 11%;
            margin-right: 5px;
        }
        img.dept
        {
            width: 8%;
            margin-right: 5px;
        }
        span.recv
        {
            color: #123;
        }
        @media print
        {
            .heading
            {
                margin: 10px 0;
                background: #f5bebe !important;
                text-align: center;
                font-size: 22px;
                padding: 5px;
                margin-right: 5px;
            }
            .paymnt-rt
            {
                float: right;
            }
            .paymnt-lft
            {
                float: left;
            }
            .text-right
            {
                text-align: right;
            }
            .maindiv
            {
                float: left;
                text-align: center;
                margin-left: 76px;
                color: Red;
            }
            .bottomleft
            {
                float: left;
                padding: 15px 15px 5px 15px;
            }
            .bottomright
            {
                float: right;
                padding: 15px 15px 5px 15px;
            }
            .nodisplay
            {
                display: none;
            }
            .noPrint
            {
                display: none;
            }
           
            .heading
            {
                margin: 10px 0;
                background: #f5bebe !important;
                text-align: center;
                font-size: 22px;
                padding: 5px;
                margin-right: 5px;
            }
            .print-header h1
            {
                font-size: 20px;
            }
           
            .col-sm-7
            {
                width: 58.3333%;
            }
            .col-sm-5
            {
                width: 41.6666%;
            }
            .col-sm-1, .col-sm-2, .col-sm-3, .col-sm-4, .col-sm-5, .col-sm-6, .col-sm-7, .col-sm-8, .col-sm-9, .col-sm-10, .col-sm-11, .col-sm-12
            {
                float: left;
            }
            .left-p
            {
                font-size: 20px;
                color: #006EC8;
                font-weight: bold;
            }
            span.recv
            {
                color: #123;
            }
            .break
            {
                page-break-after: always;
            }
            .table th
            {
                background-color: #EAEAEA !important;
            }
           
            .left-p
            {
                font-size: 20px;
                color: #006EC8 !important;
                font-weight: bold;
            }
            .col-sm-6
            {
                width: 50%;
            }
            .col-sm-4
            {
                width: 33.33333333%;
                float: left;
            }
            img.social
            {
                width: 10%;
                margin-right: 5px;
            }
            img.twiter
            {
                width: 10%;
                margin-right: 5px;
            }
            img.dept
            {
                width: 10%;
                margin-right: 5px;
            }
            span.recv
            {
                color: #123;
            }
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
    <!--/header end-->
    <div class="clearfix">
    </div>
    <!--/Navigation end-->
    <div class="text-center hdr-bg">
        <h2>
            <span id="pageTitleid"></span>
        </h2>
    </div>
    <div class="row">
        <div class="col-sm-8 col-sm-offset-2">
            <%--<div class="bg-info text-center pd-15" id="divMsg" runat="server">
                            <p>
                                Thank you for your booking.<br />
                                Your booking is CONFIRMED and is subject to the booking terms and conditions.<br />
                                Click on the following button for your printable voucher.</p>
                        </div>--%>
        </div>
        <div class="col-sm-2">
            <%--<a href="javascript:PrintConfmPage();void(0)" id="print-link" title="Click aere to take Print"
                            class="btn btn-lg btn-primary print-link">Print <i class="fa fa-print"></i></a>--%>
            <a href="javascript:void(0);" onclick="window.print();" title="Click here to take Print"
                class="btn btn-sm btn-info noPrint"><i class="fa fa-print" aria-hidden="true"></i>
            </a>
        </div>
        <div class="clearfix">
        </div>
    </div>
    <div class="print-header">
        <div class="row">
            <div class="col-sm-2 col-xs-2 sm3">
                <div class="imag">
                    <img src="../../images/jtdclogo_L.png" /></div>
            </div>
            <div class="col-sm-6 col-xs-7">
                <div class="maindiv print-center">
                    <h1>
                        Jharkhand Tourism Development Corporation Ltd.</h1>
                    <div>
                        A Govt. of Jharkhand Undertaking</div>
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
                        <%--<p>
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
        
        <table class="table table-striped table-bordered" >
            <tr style="height: 15px;">
                <th colspan="6">
                    <h4 class="margin0" style="font-size: 15px;">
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
                    Mode of Payment
                </td>
                <td colspan="6">
                    <asp:Label ID="lblPaymentMode" runat="server"></asp:Label>
                </td>
                <%--<td>
                                    &nbsp;</td>
                                <td colspan="2">
                                    &nbsp;</td>--%>
            </tr>
        </table>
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
        
        <div class="bg-white addTable table-responsive">
            <table class="table table-bordered table-striped">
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
                       Primary Guest Address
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
            <h4>
                Room Details:</h4>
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
                    <asp:BoundField HeaderText="Booking Status" DataField="strStatus"></asp:BoundField>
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
        <div class="break">
        </div>
        <div class="row">
            <div class="col-sm-6 paymnt-lft">
                <div class="leftsec left-p">
                    <p>
                        GST Number for this booking (optional)</p>
                    <p>
                        Company Name :
                        <asp:Label ID="lblRecvName" class="recv" runat="server"></asp:Label>
                    </p>
                    <p>
                        Company Address :
                        <asp:Label ID="lblRecvAddress" class="recv" runat="server"></asp:Label>
                    </p>
                    <p>
                        GSTIN :<asp:Label ID="lblGSTIN" class="recv" Text="" runat="server"></asp:Label></p>
                    <p>
                        State :<asp:Label ID="lblRecvState" class="recv" Text="" runat="server"></asp:Label></p>
                    <p> 
                        State Code :<asp:Label ID="lblRecvStateCode" class="recv" Text="" runat="server"></asp:Label></p>
                </div>
            </div>
            <div class="col-sm-6 paymnt-rt">
                <%-- <h4 class="margin0 pull-left">
                                    Payment Details:</h4>--%>
                <asp:GridView ID="grdPaymentDetails" runat="server" Width="100%" AutoGenerateColumns="False"
                    CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                    CssClass="table table-bordered" HeaderStyle-CssClass="GVHeader" ShowHeader="false"
                    ShowFooter="false">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TxnType") %>'></asp:Label>
                                (in Rs)
                            </ItemTemplate>
                            <ItemStyle Width="92%" />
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
            </div>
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
            <img src="../../images/webLogo.jpg" class="dept" /><a >www.jharkhandtourism.gov.in</a></div>
        <div class="col-sm-4">
            <img src="../../images/facebook-icon.png" class="social" /><a >/jharkhandtourismdepartment</a></div>
        <div class="col-sm-4">
            <img src="../../images/Twitter-icon.png" class="twiter" /><a >#visitjharkhand</a></div>
    </div>
    <%--<asp:TemplateField HeaderText="Extra Bed" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExtraBed" runat="server" Text='<%# Eval("ExtraBed") %>'></asp:Label>
                                        <asp:Label ID="lblExtraBed1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
    </form>
</body>
<script src="../../js/custom-print.js" type="text/javascript"></script>
<script type="text/javascript" src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script type="text/javascript" language="javascript">

    $('document').ready(function () {

        groupTable($('#grdRoomDetails tr:has(td)'), 0, 9);
        groupTable($('#grdRoomDetails tr:has(td)'), 11, 2);

        $('#grdRoomDetails .deleted').remove();


        loadNavigation('HotelBook', 'glOther', 'Print Hotel Booking', '', '');
        printHeader = "Print Confirmation Receipt for Hotel Booking"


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
