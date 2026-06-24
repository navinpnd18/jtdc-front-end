<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_TourPackageBooking_TourpackageCancelBookingMessage, App_Web_tourpackagecancelbookingmessage.aspx.cc302584" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <title>JTDC :: Tour Package Booking</title>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
</head>
<body>
   <form id="form2" runat="server">
  <%--  <ucheader:header ID="header1" runat="server" />--%>
    <!--/header end-->
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
      <%--  <ucnavigation:navigation ID="navigation1" runat="server" />--%>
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
               <%-- <div class="row">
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
                </div>--%>
                <div class="marginb-15">
                </div>
                <div class="row">
                    <div class="col-sm-8 col-sm-offset-2">
                        <div class="bg-info text-center pd-15">
                            <p>
                                You have cancelled your TourPackage booking sucessfully<br />
                                Action will be taken with in 7 working days.</p>
                        </div>
                    </div>
                    <div class="col-sm-2">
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
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script src="../../js/custom-print.js" type="text/javascript"></script>
<script src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('TourPackageBook', 'glOther', 'TourPackage Booking', '', '');
        printHeader = "Cancel Receipt for TourPackage Booking"

      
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
     

    });
</script>
</html>
