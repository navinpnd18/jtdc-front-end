<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Payment_InprogressTransaction, App_Web_inprogresstransaction.aspx.e79ac6ec" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/WebPortal/includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="~/WebPortal/includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="~/WebPortal/includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Confirmation Receipt</title>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
    <link href="../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server">
    <ucheader:header ID="header1" runat="server" />
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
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
                                Unable to make payment.Transaction Failed.
                            </p>
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="pd-10">
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
<script src="../js/custom-print.js" type="text/javascript"></script>
<script type="text/javascript" src="../js/jquery.scrollbox.js"></script>
<script src="../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" src="../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../css/jquery.fancybox.css" media="screen" />
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');
        printHeader = "Confirmation Receipt for Booking"
    });

    // Right-click disable
    $(document).bind("contextmenu", function (e) {
        e.preventDefault();
    });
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
    //            window.onbeforeunload = function () {
    //                return false;
    //            }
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
