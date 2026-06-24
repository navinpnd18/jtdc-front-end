<%--#region Page Info
//**********************************************************************************************
// File Name             : ConfirmationLocalSiteBooking.aspx.cs
// Description           : This page View Local site seeing receipt
// Created by            :  Subhashree Chinaray
// Created on            :  30/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_LocalSitePackage,USP_JTDC_Tour_DynamicPayment
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_Local_Site_Seeing_ConfirmationLocalSiteBooking" CodeFile="ConfirmationLocalSiteBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Local Sight Seeing Booking</title>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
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
        .style1
        {
            height: 29px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <ucheader:header ID="header1" runat="server" />
    <div class="clearfix">
    </div>
    <!--/header end-->
    <!--<div id="main-slider-in"> <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img"/> </div>-->
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container">
                <!--/Navigation end-->
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="marginb-15">
                </div>
                <%--<div class="row">
          <div class="col-sm-12">
            <div class="text-danger pd-10">
              <p class="text-center"><em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall be 100 % of the Amount of the period of Booking."</em></p>
            </div>
          </div>
        </div>--%>
                <div class="row">
                    <div class="col-sm-12">
                        <div id="crumbs">
                            <ul>
                                <li><a href="#" class="active" title="Edit Booking Details"><span>Booking</span></a></li>
                                <li><a href="#" class="active" title="Preview Details"><span>Preview Details</span></a></li>
                                <li><a href="#" class="active" title="Payment"><span>Terms & Condition</span></a></li>
                                <li><a href="#" class="active" title="Confirmation"><span>Confirmation</span></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-8 col-sm-offset-2">
                        <div class="bg-info text-center pd-15">
                            <p>
                                Thank you for your booking.<br />
                                Your booking is CONFIRMED with Acknowledgement
                                <asp:Label ID="lblAck" runat="server" Text=" " Font-Bold="true"></asp:Label>
                                and is subject to the booking terms and conditions.</p>
                        </div>
                    </div>
                    <%--<div class="col-sm-2">
                        <a href="javascript:PrintConfmPage();void(0)" id="print-link" title="Click aere to take Print"
                            class="btn btn-lg btn-primary print-link">Print <i class="fa fa-print"></i></a>
                    </div>--%>
                    <div class="col-sm-2">
                        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                            class="fa fa-print"></i></a>
                    </div>
                    <div class="clearfix">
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
                            Local Sightseeing Booking Receipt Voucher</h2>
                        <div class="leftsec">
                            <div class="row">
                                <div class="col-sm-7">
                                    <div class="left-p">
                                        <p>
                                            Local Sightseeing Name :
                                            <asp:Label ID="lblPkgNm" runat="server" Text=""></asp:Label>
                                        </p>
                                        <p>
                                            MR No :<asp:Label ID="lblMRNO" Text="" runat="server"></asp:Label></p>
                                        <p>
                                            MR Date :<asp:Label ID="lblMRDt" Text="" runat="server"></asp:Label></p>
                                    </div>
                                </div>
                                <div class="col-sm-5">
                                    <div class="left-p">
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
                        <h3 class="heading-text">
                            Booking Details :</h3>
                        <div class="bg-white">
                            <table class="table table-striped table-bordered table-hover table-responsive">
                                <tr style="height: 15px;">
                                    <th colspan="6">
                                        <h4 class="margin0 pull-left" style="font-size: 15px;">
                                            Booking Details:</h4>
                                    </th>
                                </tr>
                                <tr>
                                    <td>
                                        Booking No.
                                    </td>
                                    <td>
                                        <asp:Label ID="lblInvNo" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        Booking Date and Time
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBkgdt" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Guest Name
                                    </td>
                                    <td>
                                        <asp:Label ID="lblVisitorNm" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        Address
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style1">
                                        PickUp Point
                                    </td>
                                    <td class="style1">
                                        <asp:Label ID="lblPickUp" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td class="style1">
                                        Site Seeing Booked On
                                    </td>
                                    <td class="style1">
                                        <asp:Label ID="lblBookeddt" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Transaction date
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBilldt" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        Transaction Message
                                    </td>
                                    <td>
                                        <asp:Label ID="lblTransactionMessage" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Transaction Reference No.
                                    </td>
                                    <td>
                                        <asp:Label ID="lblTransactionRefNo" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        Bank Reference No.
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBankRefNo" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div class="bg-white addTable table-responsive">
                            <asp:GridView ID="grdVehicleDetails" runat="server" class="table table-bordered table-responsive"
                                AutoGenerateColumns="false" DataKeyNames="intTourPackageId">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                                        <ItemTemplate>
                                            <%#Eval("slno")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="vchCategory" HeaderText="Vehicle Type" />
                                    <asp:BoundField DataField="intNoOfNight" HeaderText="No of Vehicles" />
                                    <asp:TemplateField HeaderText="Bus Seat No(s)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSEatNo" runat="server" Text='<%#Eval("intSeatNo").ToString()=="0"?" ":Eval("intSeatNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="intAdult" HeaderText="Adult(9+Year)" />
                                    <%--   <asp:BoundField DataField="intChild" HeaderText="Child(0-9 Year)" />--%>
                                    <asp:TemplateField HeaderText="Child(0-9 Year)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblchild" runat="server" Text='<%#Eval("intChild").ToString()=="0"?" ":Eval("intChild") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--   <asp:BoundField DataField="intNoOfNight" HeaderText="No of Vehicles" />--%>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <h3 class="heading-text">
                            Passenger Details</h3>
                        <div class="row">
                            <div class="col-sm-12 col-xs-12 no-padding">
                                <div class="table-responsive">
                                    <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                                        HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="intBookingId">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="45px">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Title" DataField="Title" />
                                            <asp:BoundField HeaderText="Name" DataField="Name" />
                                            <asp:BoundField HeaderText="Age" HeaderStyle-Width="75px" DataField="Age" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <div class="leftsec btm">
                            <div class="left-p">
                                <p>
                                    GST Number for this booking (optional)
                                </p>
                                <p>
                                    Name : <span class="recv">
                                        <asp:Label ID="lblRecvName" runat="server"></asp:Label></span>
                                </p>
                                <p>
                                    Address : <span class="recv">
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
                        <div style="width: 40%; float: right;">
                            <div class="bg-white addTable table-responsive">
                                <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPaymentDetails_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Payment Detail
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                            </HeaderTemplate>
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
                            <br />
                            <br />
                        </div>
                        <div style="font-size: 14px; font-weight: bold; text-decoration: underline">
                            Important Notes</div>
                        <ul>
                            <li>This is electronically generated receipt and valid only with valid Identity Proof
                                i.e Voter Identity Card, Aadhaar, Passport, PAN Card, Driving License , Photo ID
                                card issued by Central/ State Govt., Student Identity Card with photograph issued
                                by recognized School or College for their students.</li>
                            <li>The package booked is not transferable to other person.</li>
                            <li>Cancellation will be permitted as per JTDC cancellation rule.</li>
                            <li>Any refund amount will be credited only in the same account through booking was
                                made by user. Customer is advised not to close that account so that refund amount
                                will be credited back.</li>
                            <li>Tariff will be subjected to change any time.</li>
                            <li>For any query and information please contact concerned TIC.</li>
                            <li>This is computer generated receipt and do not required signature or stamp</li>
                        </ul>
                        <%-- <h3 class="heading-text">
                            Visitor Details</h3>
                        <table class="table table-striped table-bordered table-hover table-responsive">
                            <tr>
                                <td width="30%">
                                    Visitor Name
                                </td>
                                <td width="30%">
                                </td>
                                <td width="25%">
                                    Mobile
                                </td>
                                <td>
                                    <asp:Label ID="lblMobile" runat="server" Text=" "></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Email-Id
                                </td>
                                <td>
                                    <asp:Label ID="lblEmail" runat="server" Text=" "></asp:Label>
                                </td>
                                <td>
                                    Address
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    No of Adult
                                </td>
                                <td>
                                    <asp:Label ID="lblnoofAdlt" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td>
                                    No of Child
                                </td>
                                <td>
                                    <asp:Label ID="lblnoOfchild" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <h3 class="heading-text">
                            Booking Details</h3>
                        <div class="bg-white">
                            <table class="table table-striped table-bordered table-hover table-responsive">
                                <tr>
                                    <td width="25%">
                                        Ticket No/Acknowledgement No
                                    </td>
                                    <td width="25%">
                                    </td>
                                    <td width="25%">
                                        Package name
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Booking date
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        No of Package for visit
                                    </td>
                                    <td>
                                        <asp:Label ID="lblNoofPackage" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Departure Time
                                    </td>
                                    <td>
                                        <asp:Label ID="lbldeptime" runat="server" Text="Label"></asp:Label>
                                    </td>
                                    <td>
                                        Arrival Time
                                    </td>
                                    <td>
                                        <asp:Label ID="lblaritime" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Package Iteration
                                    </td>
                                    <td>
                                        <asp:Label ID="lblpkgIter" runat="server" Text="Label"></asp:Label>
                                    </td>
                                    <td>
                                        Snippet
                                    </td>
                                    <td>
                                        <asp:Label ID="lblsnpt" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>--%>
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
                            <img src="../../images/webLogo.jpg" width="6%" /><a href="http://jharkhandtourism.gov.in/"
                                target="_blank">www.jharkhandtourism.gov.in</a></div>
                        <div class="col-sm-4">
                            <img src="../../images/facebook-icon.png" width="6%" /><a href="https://www.facebook.com/jharkhandtourismdepartment"
                                target="_blank">/jharkhandtourismdepartment</a></div>
                        <div class="col-sm-4">
                            <img src="../../images/Twitter-icon.png" width="6%" /><a href="https://twitter.com/visitjharkhand"
                                target="_blank">#visitjharkhand</a></div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <div>
                            <asp:HiddenField ID="hdnBokingId" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnUserId" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnLevelDtlId" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnTourPkgId" runat="server" />
                            <asp:HiddenField ID="hdnbasicAmt" runat="server" />
                            <asp:HiddenField ID="hdnCreatedOn" runat="server" />
                            <asp:HiddenField ID="hdnMobile" runat="server" />
                            <asp:HiddenField ID="hdnEmail" runat="server" />
                        </div>
                    </div>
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

    var location_detl_hdr = 'Print Local Sightseeing Booking Receipt';
    var location_detl_body_cnt = 'PrintConfirmation_LSS_Booking.aspx';
    var frm_hit = 350;
    var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
    $('.viewDetail').click(function () {

        openPageModal(location_detl_hdr, location_detl_body_cnt + "?BookingID=" + '<%=Request.QueryString["BookingID"] %>', location_detl_ftr, frm_hit);
    });



    $('document').ready(function () {
        loadNavigation('Local Sightseeing Booking', 'glOther', 'Local Sightseeing Booking', '', '');
        printHeader = "Confirmation Receipt for Local Sightseeing"
        groupTable($('#grdVehicleDetails tr:has(td)'), 0, 3);
        $('#grdVehicleDetails .deleted').remove();


        ////        // Right-click disable
        ////        $(document).bind("contextmenu", function (e) {
        ////            e.preventDefault();
        ////        });
        //Disable key press F12
        $(document).keydown(function (e) {
            if (e.which === 123) {
                return false;
            }
        });

        window.history.forward();
    });
   

</script>
</html>
