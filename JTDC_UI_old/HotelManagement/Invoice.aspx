<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Invoice.aspx.cs"
    Inherits="Invoice" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Print Invoice</title>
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
        .print-header {
            margin-top: 0px;
        }

            .print-header h1 {
                font-size: 25px;
                margin-top: 5px;
                margin-bottom: 5px;
                font-weight: bold;
            }

        /* .print-header p { font-size: 15px; }
        .print-header p span{ margin-left: 10px; padding-bottom: 2px; }*/

        .leftsec {
            float: left;
            border: 4px solid #545454;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            width: 100%;
        }

        .rightsec {
            float: right;
            border: 1px solid #b7b7b7;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            margin-right: 5px;
            height: 250px;
            width: 330px;
        }

        .left-p {
            font-size: 20px;
            color: #006EC8;
            font-weight: bold;
        }

        .heading {
            margin: 20px 0 10px 0px;
            background: #f5bebe;
            text-align: center;
            font-size: 22px;
            padding: 5px;
        }

        .maindiv {
            text-align: center;
            color: Red;
        }

        .bottomleft {
            border: 1px solid #ccc;
            float: left;
            padding: 15px 15px 5px 15px;
        }

        .bottomright {
            border: 1px solid #ccc;
            float: right;
            padding: 15px 15px 5px 15px;
        }

        span.signature {
            font-weight: 600;
            font-size: 16px;
            margin-top: 24px;
            display: block;
        }

        .leftsec.min-pd {
            padding: 34px;
        }

        span.recv {
            color: #123;
        }

        .signature {
            font-weight: 600;
            font-size: 16px;
            margin-top: 24px;
            display: block;
            margin-bottom: 30px;
        }

        .table tr td {
            border: 1px solid #ccc !important;
            background: #f5f5f5;
        }

        .nodisplay {
            display: none;
        }

        .sm3 img {
            max-width: 100%;
        }

        .leftsec.btm {
            width: 55%;
        }

        img.social {
            width: 10%;
            margin-right: 5px;
        }

        img.twiter {
            width: 10%;
            margin-right: 5px;
        }

        img.dept {
            width: 10%;
            margin-right: 5px;
        }

        @media print {
            .table tr td {
                border: 1px solid #ccc !important;
                background: #f5f5f5;
            }

            .heading {
                margin: 10px 0;
                background: #f5bebe !important;
                text-align: center;
                font-size: 22px;
                padding: 5px;
                margin-right: 5px;
            }

            .nodisplay {
                display: none;
            }

            .print-header h1 {
                font-size: 20px;
            }

            .table-bordered {
                border: 1px solid #ddd;
            }

            .col-sm-7 {
                width: 58.3333%;
            }

            .col-sm-5 {
                width: 41.6666%;
            }

            .col-sm-1, .col-sm-2, .col-sm-3, .col-sm-4, .col-sm-5, .col-sm-6, .col-sm-7, .col-sm-8, .col-sm-9, .col-sm-10, .col-sm-11, .col-sm-12 {
                float: left;
            }

            .left-p {
                font-size: 20px;
                color: #006EC8;
                font-weight: bold;
            }

            span.recv {
                color: #123;
            }

            .break {
                page-break-after: always;
            }

            .text-right {
                text-align: right;
            }

            .col-sm-6 {
                width: 50%;
            }

            img.social {
                width: 8%;
                margin-right: 5px;
            }

            img.twiter {
                width: 8%;
                margin-right: 5px;
            }

            img.dept {
                width: 8%;
                margin-right: 5px;
            }

            .col-sm-4 {
                width: 33.3333%;
            }
        }
    </style>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            //groupTable($('#grdRoomDetails tr:has(td)'), 0, 9);
            //groupTable($('#grdRoomDetails tr:has(td)'), 11, 1);
            //$('#grdRoomDetails .deleted').remove();
        });

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="clearfix">
        </div>
        <a href="javascript:void(0);" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info noPrint" style="float: right"><i class="fa fa-print"></i></a>
        <br />
        <br />
        <div class="addTable" id="viewTable">
            <div class="print-header">
                <div class="row">
                    <div class="col-sm-3 col-xs-3 sm3">
                        <center class="imag">
                            <img src="../img/jtdclogo.png" /></center>
                    </div>
                    <div class="col-sm-6 col-xs-6">
                        <div class="maindiv print-center">
                            <h1>Jharkhand Tourism Development Corporation Ltd.</h1>
                            <div>
                                A Govt. of Jharkhand Undertaking
                            </div>
                            <!-- <p runat="server" id="PServiceTax">
                    Service Tax Number :
                    </p>-->
                            <div>
                                (Tourist Complex, 5, Mahatma Gandhi Marg Ranchi-834001)
                            </div>
                            <h3>
                                <asp:Label ID="lblServicetaxNo" Text="" ForeColor="Black" runat="server"></asp:Label></h3>
                        </div>
                    </div>
                    <div class="col-sm-3 col-xs-3 sm3">
                        <center>
                            <img src="../img/Dept_of_tourism_L.png" /></center>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <h2 class="heading print-propose" style="text-decoration:underline;">INVOICE</h2>
                <div class="leftsec">
                    <div class="row">
                        <div class="col-sm-6">
                            <div class="left-p">
                                <p>
                                    Invoice No :<asp:Label ID="lblInvoiceNo" Text="" runat="server"></asp:Label>
                                </p>

                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="left-p">
                                <%-- <p>Place of Supply :<asp:Label ID="lblPlaceOfSuppl" Text="" runat="server"></asp:Label></p>--%>
                                <p style="text-align:right;">
                                    Invoice Date :<asp:Label ID="lblInvoiceDt" Text="" runat="server"></asp:Label>
                                </p>
                            </div>
                        </div>
                        <div>
                            <p style="text-align:center;">
                                <asp:Label ID="lblUnit" style="font-size: 30px;color:green; font-style: italic;text-decoration:underline;" runat="server"></asp:Label>
                            </p>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <table class="table table-bordered">
                <tr>
                    <td width="200">Booking Ref No.
                    </td>
                    <td>
                        <asp:Label ID="lblORSNo" runat="server"></asp:Label>
                    </td>
                    <td width="270px">Booking Date Time
                    </td>
                    <td>
                        <asp:Label ID="lblBookingDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Primary Guest Name
                    </td>
                    <td>
                        <asp:Label ID="lblName" runat="server"></asp:Label>
                    </td>
                    <td>Primary Guest Address
                    </td>
                    <td>
                        <asp:Label ID="lblAddress" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="">Mobile No.
                    </td>
                    <td>
                        <asp:Label ID="lblMobileNo" runat="server"></asp:Label>
                    </td>
                    <td width="">Email-ID
                    </td>
                    <td>
                        <asp:Label ID="lblEmail" runat="server"></asp:Label>
                    </td>
                </tr>
                <%--<tr>
                <td width="">
                    Check In Date &amp; Time
                </td>
                <td>
                    <asp:Label ID="lblCheckInDate" runat="server"></asp:Label>
                    <asp:Label ID="lblCheckInTime" runat="server"></asp:Label>
                </td>
                <td>
                    Check Out Date &amp; Time
                </td>
                <td>
                    <asp:Label ID="lblCheckOutDate" runat="server"></asp:Label>
                    <asp:Label ID="lblCheckOutTime" runat="server"></asp:Label>
                    <asp:HiddenField ID="hdnHotelID" runat="server" />
                    <asp:HiddenField ID="hdnBookingID" runat="server" />
                    <asp:HiddenField ID="hdnTotalAmount" runat="server" />
                </td>
            </tr>--%>
                <tr>
                    <td width="">MR No
                    </td>
                    <td>
                        <asp:Label ID="lblMRNo" runat="server"></asp:Label>
                    </td>
                    <td>
                        <p class="western" style="margin-bottom: 0in; line-height: 100%">
                            Booking Type
                        </p>
                    </td>
                    <td>
                        <asp:Label ID="lblBookingType" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="">Check in Time
                    </td>
                    <td>
                        <asp:Label ID="lblCheckinTime" runat="server"></asp:Label>
                    </td>
                    <td>
                        <p class="western" style="margin-bottom: 0in; line-height: 100%">
                            Check out Time
                        </p>
                    </td>
                    <td>
                        <asp:Label ID="lblCheckOutTime" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <h4 class="sml_hdng">Room Details</h4>
            <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered"
                HeaderStyle-CssClass="GVHeader" ShowFooter="false">
                <Columns>
                    <asp:TemplateField HeaderText="Sl.#">
                        <ItemTemplate>
                            <asp:Label ID="lblSlNo" runat="server" Text='<%#Container.DataItemIndex + 1%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" Check In Date">
                        <ItemTemplate>
                            <asp:Label ID="lblRoomTypeName" runat="server" Text='<%# Eval("stCheckInDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Check Out Date">
                        <ItemTemplate>
                            <asp:Label ID="lblstCheckOutDate" runat="server" Text='<%# Eval("stCheckOutDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Room Type">
                        <ItemTemplate>
                            <asp:Label ID="lblstRoomType" runat="server" Text='<%# Eval("stRoomType") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="No of Person">
                        <ItemTemplate>
                            <asp:Label ID="lblinNo_Person" runat="server" Text='<%# Eval("inNo_Person") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="No of Child">
                        <ItemTemplate>
                            <asp:Label ID="lblinNo_Child" runat="server" Text='<%# Eval("inNo_Child") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="No of Extra Per">
                        <ItemTemplate>
                            <asp:Label ID="lblinNo_ExtraPerson" runat="server" Text='<%# Eval("inNo_ExtraPerson") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="No of Day(s)">
                        <ItemTemplate>
                            <asp:Label ID="lblinNoDay" runat="server" Text='<%# Eval("inNoDay") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Per/day (&#8377;)">
                        <ItemTemplate>
                            <asp:Label ID="lbldc_PricePerDay" runat="server" Text='<%# Eval("dc_PricePerDay") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ext.Per/day (&#8377;)">
                        <ItemTemplate>
                            <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("dc_ExtraPricePerDay") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Amount (&#8377;)">
                        <ItemTemplate>
                            <asp:Label ID="lbldcAmt" runat="server" Text='<%# Eval("dcAmt") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Tax Amount (&#8377;)">
                        <ItemTemplate>
                            <asp:Label ID="lbldcTaxAmount" runat="server" Text='<%# Eval("dcTaxAmount") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--<asp:TemplateField HeaderText="Tax Type">
                        <ItemTemplate>
                            <asp:Label ID="lblstTaxType" runat="server" Text='<%# Eval("stTaxType") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Total Amount (&#8377;)">
                        <ItemTemplate>
                            <asp:Label ID="lbldcTotalAmt" runat="server" Text='<%# Eval("dcTotalAmt") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle Font-Bold="True" />
            </asp:GridView>
            <div class="row" >
                <div class="col-sm-6 paymnt-lft" style="display:none;">
                    <div class="leftsec min-pd" >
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
                                    <asp:Label ID="lblRecvStateCode" Text="" runat="server"></asp:Label></span>
                            </p>
                        </div>
                    </div>
                </div>
                <div class="col-sm-6 paymnt-rt" style="float: right;">
                    <h4 class="sml_hdng">Payment Details</h4>
                    <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                        <RowStyle CssClass="gridrow" />
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                    (&#8377;)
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
            </div>
            <div class="clearfix">
            </div>
            <h4 class="sml_hdng" style="display: none;">Extra Person Information</h4>
            <asp:HiddenField ID="hdnRoomType" runat="server" />
            <asp:HiddenField ID="HdnNoofRoom" runat="server" />
            <asp:HiddenField ID="hdnAmountPaid" runat="server" />
            <asp:HiddenField ID="hdnHtlManagerMail" runat="server" />
            <asp:HiddenField ID="hdnManagerMbl" runat="server" />
            <br />
            <div style="font-size: 14px; font-weight: bold; text-decoration: underline">
                Important Notes
            </div>
            <ul>
                <li>This is electronically generated receipt and valid only with valid Identity Proof
                i.e Voter Identity Card, Adhaar, Passport, PAN Card, Driving License , Photo ID
                card issued by Central/ State Govt., Student Identity Card with photograph issued
                by recognized School or College for their students.</li>
                <li>Customer has to show their electronic receipt and one of above original valid Identity
                proof mentioned during Hotel Booking to hotel manager or during their Check In at
                the Hotel.</li>
                <li>Check In time is
                    <asp:Label ID="lblChkInTime" runat="server"></asp:Label>
                    and Check out time is
                    <asp:Label ID="lblChkOutTime" runat="server"></asp:Label>
                    in hotel .</li>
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
            <div class="clearfix">
            </div>
            <div class="row">
                <div class="col-sm-5">
                    <span class="signature">Guests Signature</span>
                </div>
                <div class="col-sm-6 text-right">
                    <span class="signature">Authorised Signature For JTDC LTD.</span>
                </div>
            </div>
            <div class="clearfix">
            </div>
            <br />
            <div class="row" style="text-align: center">
                <div class="col-sm-4">
                    <img src="../img/webLogo.jpg" width="4%" /><a href="http://jharkhandtourism.gov.in/"
                        target="_blank">www.jharkhandtourism.gov.in</a>
                </div>
                <div class="col-sm-4">
                    <img src="../img/facebook-icon.png" width="4%" /><a href="https://www.facebook.com/jharkhandtourismdepartment"
                        target="_blank">/jharkhandtourismdepartment</a>
                </div>
                <div class="col-sm-4">
                    <img src="../img/Twitter-icon.png" width="4%" /><a href="https://twitter.com/visitjharkhand"
                        target="_blank">#visitjharkhand</a>
                </div>
            </div>
            <asp:Label ID="lblCheckOutDate" runat="server"></asp:Label>
            <asp:HiddenField ID="hdnHotelID" runat="server" />
            <asp:HiddenField ID="hdnBookingID" runat="server" />
            <asp:HiddenField ID="hdnTotalAmount" runat="server" />
            <asp:Label ID="lblCheckInDate" runat="server" Visible="false"></asp:Label>
            <asp:HiddenField ID="hdnbookingDate" runat="server" />
        </div>
    </form>
</body>
</html>
