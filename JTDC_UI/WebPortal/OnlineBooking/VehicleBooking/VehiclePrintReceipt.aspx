<%@ page title="" language="C#" autoeventwireup="true" inherits="OnlineBooking_printreceipt, App_Web_vehicleprintreceipt.aspx.811016e3" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
<meta charset="utf-8">
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>JTDC :: Vehicle Booking</title>
<link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
<link href="../../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form2" runat="server">
  <ucheader:header ID="header1" runat="server" />
  <!--/header end-->
  <%--<div id="main-slider-in"> <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img"/> </div>--%>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
  <ucnavigation:navigation ID="navigation1" runat="server" />
    <div class="bg-ltgary pd-35">
      <div class="container tourpkg-container">
        
        <!--/Navigation end-->
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <div class="marginb-15"></div>
                <div class="row">
          <div class="col-sm-12">
            <div class="text-danger pd-10">
              <p class="text-center"><em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall be 100 % of the Amount of the period of Booking."</em></p>
            </div>
          </div>
        </div>
        <div class="row">
          <div class="col-sm-12">
            <div id="crumbs">
              <ul>
                <li><a href="#"  title="Preview Details" class="active"> <i class="fa fa-list-alt"></i> <span>Preview Details</span></a></li>
                <li><a href="#" title="Payment" class="active"> <i class="fa fa-money"></i> <span>Payment</span></a></li>
                <li><a href="#" class="active" title="Confirmation"> <i class="fa fa-check-circle-o"></i> <span>Confirmation</span></a></li>
             </ul>
            </div>
          </div>
        </div>
        <div class="marginb-15"></div>


<div class="row">
    <div class="col-sm-8 col-sm-offset-2">
    <div class="bg-info text-center pd-15" >
<p>Thank you for your booking.<br />
Your booking is CONFIRMED and is subject to the booking terms and conditions.<br />
Click on the following button for your printable voucher.</p>
</div>
    </div>
</div>
<div class="pd-10"></div>
        <div class="bg-white addTable table-responsive">
            <table border="0" cellspacing="0" cellpadding="0" class="table table-bordered">

               <tr>
                 <th colspan="2"><h4 class="margin0 pull-left">Your Booking (booked on September 19, 2015)</h4> <a href="#" class="btn btn-info btn-md pull-right"><i class="fa fa-print"></i></a> </th>
               </tr>
               <tr>
                <td width="250" bgcolor="#F1F1F1" >Transaction</td>
                <td>124554B0A0</td>
              </tr>

              <tr>
                <td bgcolor="#F1F1F1" >You have booked</td>
                <td>TAGAYTAY RIDGE TOUR<br>
                8 AM</td>
              </tr>
              <tr>
                <td bgcolor="#F1F1F1"  >Date</td>
                <td  >December 11, 2015</td>
              </tr>
              <tr>
                <td bgcolor="#F1F1F1"  >Duration </td>
                <td  >5 hours</td>
              </tr>
              <tr>
                <td bgcolor="#F1F1F1"  >Location</td>
                <td  >Jharkhand,Ranchi</td>
              </tr>
              <tr>
                <td bgcolor="#F1F1F1"  >Pickup/Departure Information</td>
                <td  ><div class="input-group" style="width:100%;">8 AM Free pick-up from your house/hotel in Jharkhand.</div></td>
              </tr>
            </table>
          </div>

          </div>
          </div>
          </div>

  <ucfooter:footer ID="footer1" runat="server" />
</form>
</body>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');
        loadNavigation('VehicleBooking', 'glOther', 'Vehicle Booking', '', '');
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


    $('.date-picker').datepicker({
        autoclose: true,
        todayHighlight: true
    });

</script>
</html>
