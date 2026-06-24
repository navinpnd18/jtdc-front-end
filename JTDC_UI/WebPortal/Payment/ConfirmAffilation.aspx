<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Payment_ConfirmAffilation" CodeFile="ConfirmAffilation.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/WebPortal/includes/Affilationheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="~/WebPortal/includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Confirm Payment</title>
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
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
                        <a href="javascript:PrintConfmPage();void(0)" id="print-link" title="Click aere to take Print"
                            class="btn btn-lg btn-primary print-link">Print <i class="fa fa-print"></i></a>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="pd-10">
                </div>
                <div id="print-confirmed">
                    <div class="bg-white addTable table-responsive">
                        <div class="bg-white">
                            <table style="font-weight: bold" class="table table-striped table-bordered table-hover table-responsive">
                                <tr>
                                    <td>
                                        Application No.
                                    </td>
                                    <td>
                                        <asp:Label ID="lblApplicationNo" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        Amount Paid
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Transaction Date
                                    </td>
                                    <td>
                                        <asp:Label ID="lblTransactionDate" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        Transaction Status 
                                    </td>
                                    <td>
                                        <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                       Transaction No.
                                    </td>
                                    <td>
                                        <asp:Label ID="lblTranNo" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        Bank Reference No.
                                     </td>
                                    <td>
                                        <asp:Label ID="lblBankRefNo" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            <table style="font-weight: bold" class="table table-striped table-bordered table-hover table-responsive" id="tblDetails" runat="server">
                                <tr>
                                    <th colspan="4">
                                        <h4 class="margin0 pull-left">
                                           Affiliation Details</h4>
                                    </th>
                                </tr>
                                <tr>
                                    <td width="25%">
                                       <asp:Label ID="lblUnitName" runat="server" ></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblName" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        Contact Person
                                     </td>
                                    <td>
                                        <asp:Label ID="lblContactPerson" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                       Email Id
                                    </td>
                                    <td>
                                        <asp:Label ID="lblEmailId" runat="server" Text=""></asp:Label>
                                    </td>
                                    <td>
                                        Mobile
                                    </td>
                                    <td>
                                        <asp:Label ID="lblMobile" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--   <ucfooter:footer ID="footer1" runat="server" />--%>
    </form>
</body>
<script src="../js/custom-print.js" type="text/javascript"></script>
<script type="text/javascript" src="../js/jquery.scrollbox.js"></script>
<script src="../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" src="../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../css/jquery.fancybox.css" media="screen" />
<script type="text/javascript" language="javascript">
    $('document').ready(function () {

        printHeader = "Confirmation Receipt"
    });    
</script>
</html>
