<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HotelPackageDetails.aspx.cs" Inherits="Hotel_HotelPackageDetails" %>
<%@ Register Src="../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
<meta charset="utf-8">
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
<link href="../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form1" runat="server">
  <ucheader:header ID="header" runat="server" />
  <!--/header end-->
  <div id="main-slider-in"> <img src="../images/banner-Tourpackages.jpg" alt="" width="100%" class="slider-img"/> </div>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
    <div class="bg-ltgary pd-35">
      <div class="container tourpakagedetails">
        <ucnavigation:navigation ID="navigation" runat="server" />
        <!--/Navigation end--> 
        <a href="javascript:void();" onClick="goBack();" class="knowmore-lnk morelnk-default screenReader" title="Previous"><i class="fa fa-angle-left"></i></a>
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <div class="marginb-15"></div>
        <div class="row">
          <div class="col-sm-12">
            <h3 class="hdr">Bibhuti Vihar (Jamshedpur)</h3>
            <!--<a href="../Login.aspx" class="btn btn-info btn-sm pull-right" title="Book Now"><i class="fa fa-check"></i> Book Now</a>
            <div class="clearfix"></div>-->
            <h4>Valid : <strong>10-Oct-15 to 30-Jan-16</strong></h4>
            <div class="marginb-25"></div>
            <h3>Package Detail</h3>
            <div class="row">
              <div class="col-sm-8">
              
              <table border="0" class="table table-bordered bg-white">
  <tbody>
    <tr>
      <th bgcolor="#F4F4F4"><strong>No. of Days/Night</strong></th>
      <th bgcolor="#F4F4F4"><strong>Room Type</strong></th>
      <th bgcolor="#F4F4F4">Accommodation</th>
      <th bgcolor="#F4F4F4"><strong>Price</strong></th>
    </tr>
    <tr>
      <td rowspan="3">1 Day/0 Night</td>
      <td rowspan="3">AC </td>
      <td>Single</td>
      <td align="right">Rs. 2,000/-</td>
    </tr>
    <tr>
      <td>Double</td>
      <td align="right">Rs. 3,000/-</td>
    </tr>
    <tr>
      <td>Extra person</td>
      <td align="right">Rs. 500/-</td>
    </tr>
    </tbody>
</table>
<h3>Offer Inclusions</h3>
            <ul class="inner-list">
        <li>Accommodation in a Oberoi Executive Suite, Ocean View.</li>
        <li>Return airport transfers in Audi A8 limousine.</li>
        <li>Sumptuous breakfast at Fenix.</li>
        <li>24-hours high speed internet access.</li>
        <li>Early check-in from 10:00 am and late check-out till 4:00 pm.</li>
        <li>Our signature butler service throughout the stay.</li>
        <li>Round the clock access to fitness centre, spa and business centre.</li>
        <li>Complimentary access to Capital O, the newly opened exclusive lounge for residents<br>
          at The Oberoi, Mumbai.</li>
      </ul>
            <h3>Term & Condition</h3>
            <p><em>The above rates are per night. All applicable taxes are extra.</em></p>
<!--<table border="0" class="table table-bordered bg-white">
  <tbody>
    <tr>
      <th colspan="3">Monsoon Package 16-Jun-2016 to 30-Sep-2016</th>
    </tr>
    <tr>
      <td bgcolor="#F4F4F4"><strong>No of Days</strong></td>
      <td colspan="2" bgcolor="#F4F4F4"><strong>AC DLX</strong></td>
    </tr>
    <tr>
      <td rowspan="2"><strong>3N/4D</strong></td>
      <td><strong>Couple</strong></td>
      <td>Rs. 7660</td>
    </tr>
    <tr>
      <td rowspan="2"><strong>Extra pax</strong></td>
      <td>Rs. 2190</td>
      </tr>
  </tbody>
</table>-->

                <!--<table border="0" cellspacing="0" cellpadding="0" class="table table-bordered bg-white" >
                  <tr>
                    <th width="150">No of Days </th>
                    <td>3N/4D</td>
                  </tr>
                  <tr>
                    <th>Validity</th>
                    <td>01-Oct-15 to 23-Dec-15</td>
                  </tr>
                  <tr>
                    <th>Vehicle Type</th>
                    <td>AC Deluxe</td>
                  </tr>
                  <tr>
                    <th>Price/Person</th>
                    <td>Rs. 10090</td>
                  </tr>
                </table>-->
              </div>
              <div class="col-sm-4">
                <div class="bg-white pd-15 bordr-ltgray">
                  <div id="demo5" class="scroll-img">
                    <ul>
                      <li><a class="fancybox" data-fancybox-group="gallery" href="../gallery/slide1.jpg" title="Shivgarh (Barkagaon)"><img src="../gallery/slide1.jpg" class="borderImage slickHoverZoom"></a></li>
                      <li><a class="fancybox" data-fancybox-group="gallery" href="../gallery/slide2.jpg" title="Shivgarh (Barkagaon)"><img src="../gallery/slide2.jpg"  class="borderImage slickHoverVideoAnimate"></a></li>
                      <li><a class="fancybox" data-fancybox-group="gallery" href="../gallery/slide3.jpg" title="Shivgarh (Barkagaon)"><img src="../gallery/slide3.jpg"  class="borderImage slickHoverZoom"></a></li>
                      <li><a class="fancybox" data-fancybox-group="gallery" href="../gallery/slide4.jpg" title="Shivgarh (Barkagaon)"><img src="../gallery/slide4.jpg"  class="borderImage slickHoverVideoAnimate"></a></li>
                    </ul>
                  </div>
                  <div id="demo5-btn"> <a id="demo5-backward"><i class="fa fa-angle-left"></i></a> <a id="demo5-forward"><i class="fa fa-angle-right"></i></a> </div>
                </div>
              </div>
            </div>

          </div>
        </div>
      </div
     
  >
    </div>
  </div>
  <ucfooter:footer ID="footer" runat="server" />
</form>
</body>
<script type="text/javascript" src="../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../css/jquery.fancybox.css" media="screen" />
<script src="../js/jquery.scrollbox.js"></script>
<script src="../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('HotelPackageDetails', 'glOther', 'Hotel Packages', '', '');

        $('.fancybox').fancybox();

        $(".slickHoverZoom").slickhover();
        $(".slickHoverVideoAnimate").slickhover({ icon: "images/video-white.png", animateIn: true });
    });

    $('#demo5').scrollbox({
        direction: 'h',
        distance: 330,
        autoPlay: false
    });
    $('#demo5-backward').click(function () {
        $('#demo5').trigger('backward');
    });
    $('#demo5-forward').click(function () {
        $('#demo5').trigger('forward');
    });

</script>
</html>