<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Payment_ErrorPayment, App_Web_errorpayment.aspx.e79ac6ec" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
                                Due To Some Internal Problem payment has not been done.<br />
                                Please try after some time.</p>
                        </div>
                    </div>
                 
                </div>
                <div class="pd-10">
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
