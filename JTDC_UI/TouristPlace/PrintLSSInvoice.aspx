<%--#region Page Info
//**********************************************************************************************
// File Name             : PrintLSSInvoice.aspx
// Description           : Local Site Seeing Invoice Print
// Created by            :  Subhashree Chinaray
// Created on            :  19/12/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LSS_PICKUPPOINT,USP_JTDC_Tour_LocalSitePackage
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="TouristPlace_PrintLSSInvoice, App_Web_printlssinvoice.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'>
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>"
        media="all" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <script src="../js/custom.js" type="text/javascript"></script>
    <style type="text/css">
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
        .maindiv
        {
            text-align: center;
            color: Red;
            margin-left: 9px;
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
        .sm4 img
        {
            max-width: 124%;
        }
        .leftsec.btm
        {
            width: 55%;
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
        @media print
        {
            .sm3 img
            {
                max-width: 100%;
            }
            .sm4 img
            {
                max-width: 144%;
            }
            .table tr td
            {
                border: 1px solid #ccc !important;
                background: #f5f5f5;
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
            .nodisplay
            {
                display: none;
            }
            .print-header h1
            {
                font-size: 20px;
            }
            .table-bordered
            {
                border: 1px solid #ddd;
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
            .text-right
            {
                text-align: right;
            }
            .col-sm-6
            {
                width: 50%;
            }
            img.social
            {
                width: 8%;
                margin-right: 5px;
            }
            img.twiter
            {
                width: 8%;
                margin-right: 5px;
            }
            img.dept
            {
                width: 8%;
                margin-right: 5px;
            }
            .col-sm-4
            {
                width: 33.3333%;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="clearfix">
    </div>
    <a href="javascript:void(0);" onclick="window.print();" title="Click here to take Print"
        class="btn btn-sm btn-info noPrint" style="float: right"><i class="fa fa-print">
        </i></a>
    <br />
    <br />
    <div class="print-header" id="Div1">
        <div class="row">
            <div class="col-sm-3 col-xs-3 sm3">
                <div class="imag">
                    <img src="../img/jtdc-logo.png" /></div>
            </div>
            <div class="col-sm-6 col-xs-6">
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
                <img src="../img/Dept_of_tourism_L.png" />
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
                            <asp:Label ID="lblpackgNm" runat="server"></asp:Label>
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
                    <th colspan="4">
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
                        <asp:Label ID="lblbkgdt" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Guest Name
                    </td>
                    <td>
                        <asp:Label ID="lblName" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                        Address
                    </td>
                    <td>
                        <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        PickUp Point
                    </td>
                    <td>
                        <asp:Label ID="lblPickUp" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                        Site Seeing Booked On
                    </td>
                    <td>
                        <asp:Label ID="lblBookeddt" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Mode Of Payment
                    </td>
                    <td>
                        <asp:Label ID="lblModePay" runat="server"></asp:Label>
                    </td>
                    <td>
                        DD/Cheque/Card Swipe/Transaction No.
                    </td>
                    <td>
                        <asp:Label ID="lblCardNo" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Booking Type
                    </td>
                    <td>
                        <asp:Label ID="lblBkgType" runat="server"></asp:Label>
                    </td>
                    <td>
                        Booking Status
                    </td>
                    <td>
                        <asp:Label ID="lblBookingSts" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trCancel" runat="server">
                    <td>
                        Cancel Status
                    </td>
                    <td>
                        <asp:Label ID="lblCancelSts" runat="server" Text="Cancelled"></asp:Label>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
            </table>
        </div>
        <div class="bg-white table-responsive">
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
                    <%-- <asp:BoundField DataField="intSeatNo" HeaderText="Bus Seat No(s)" />--%>
                    <asp:TemplateField HeaderText="No. of Seat">
                        <ItemTemplate>
                            <asp:Label ID="lblSEatNo" runat="server" Text='<%#Eval("intSeatNo").ToString()=="0"?" ":Eval("intSeatNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="intAdult" HeaderText="Adult(9+Year)" />
                    <%-- <asp:BoundField DataField="intChild" HeaderText="Child(0-9 Year)" />--%>
                    <asp:TemplateField HeaderText="Child(0-9 Year)">
                        <ItemTemplate>
                            <asp:Label ID="lblchild" runat="server" Text='<%#Eval("intChild").ToString()=="0"?" ":Eval("intChild") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <div class="bg-white table-responsive">
            <h3 class="heading-text">
                Passenger Details :</h3>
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
            <div class="bg-white table-responsive">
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
                <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnUserId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnLevelDtlId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnTourPkgId" runat="server" />
                <asp:HiddenField ID="HiddenField1" runat="server" />
                <asp:HiddenField ID="hdnPickUp" runat="server" Value="0" />
                <asp:HiddenField ID="hdnMobile" runat="server" />
                <asp:HiddenField ID="hdnEmail" runat="server" />
                <asp:HiddenField ID="lblBillAmnt" runat="server" Value="0.00" />
            </div>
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
            <img src="../img/webLogo.jpg" width="6%" /><a>www.jharkhandtourism.gov.in</a></div>
        <div class="col-sm-4">
            <img src="../img/facebook-icon.png" width="6%" /><a>/jharkhandtourismdepartment</a></div>
        <div class="col-sm-4">
            <img src="../img/Twitter-icon.png" width="6%" /><a>#visitjharkhand</a></div>
    </div>
    <div class="clearfix">
    </div>
    <asp:HiddenField ID="hdnbasicAmt" runat="server" Value="0.00" />
    <asp:HiddenField ID="hdnCreatedOn" runat="server" />
    <asp:HiddenField ID="hdnBokingId" runat="server" Value="0" />
    </form>
</body>
<script type="text/javascript">
    $('document').ready(function () {

        // Merge rows in vehicle table
        groupTable($('#grdVehicleDetails tr:has(td)'), 0, 3);
        $('#grdVehicleDetails .deleted').remove();
    });
</script>
</html>
