<%@ page language="C#" autoeventwireup="true" inherits="Vehicles_vechilePackageDetails, App_Web_vechilepackagedetails.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%--<%@ Register Src="../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>--%>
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
  <%--<ucheader:header ID="header" runat="server" />--%>
  <!--/header end-->
  <div id="main-slider-in"> <img src="../images/hotelbooking-banner.jpg" alt="" width="100%" class="slider-img"/> </div>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
    <div class="pd-35">
      <div class="container tourpakagedetails">
        <%--<ucnavigation:navigation ID="navigation" runat="server" />--%>
        <!--/Navigation end--> 
        <a href="javascript:void();" onClick="goBack();" class="knowmore-lnk morelnk-default screenReader" title="Previous"><i class="fa fa-angle-left"></i></a>
        <div class="text-center hdr-bg marginb-25">
          <h2><span id="pageTitleid"></span></h2>
        </div>
<div class="row">
        <div class="col-sm-12">
          <h3 class="hdr">Ranchi - Netarhat  (200 Kms Approx.)</h3>
          <h4 class="text-warning pull-left"><strong>1 Day ( Return in the same day )</strong></h4>
          <a href="../Login.aspx" class="btn btn-info btn-sm pull-right" title="Book Now"><i class="fa fa-check"></i> Book Now</a>
          	<div class="clearfix"></div>
			<p><strong>Netarhat:</strong> Sun Set, Sun Rise.</p>
<div class="marginb-25"></div>
<h4>Package Detail</h4>
<div class="row">
	<div class="col-sm-8">
    
<table border="0" cellspacing="0" cellpadding="0" class="table table-bordered bg-white" >
            <tr>
              <th>Validity</th>
              <th>Timing</th>
              <th>Vehicle Type</th>
              <th>RATE</th>
              <th>Itinerary</th>
              </tr>
            <tr>
              <td rowspan="2">13-Aug to 30-Sept</td>
              <td rowspan="2">Dep : 9.30 am – Arr : 6.00 pm</td>
              <td>AC</td>
              <td>Rs. 500/-</td>
              <td>Daily</td>
            </tr>
            <tr>
              <td>Non-AC</td>
              <td>Rs. 400/-</td>
              <td>Daily</td>
            </tr>
            </table>
            <h3>Inclusions</h3>
         <p>Tour Guide, Monument Fee, Transport are included in tour package. Also All transfers & sightseeing by AC/Non-AC BUS (Vehicles are on point to point bases not at Disposal)</p>
         <h3>Exclusions</h3>
         <p>Package excludes any type of transportation & stay, which is not mentioned in itinerary, Shopping.</p>
         <h3>Description</h3>
<p>Package requires minimum 4 persons. Package don't include any entry fee, boating charge or other individual charges, Package includes free transfer to and from the Ranchi Railway Station. Accommodation is on twine sharing basis. Child below 12yrs has discount @25% and Free below 2yrs. Group Booking will be given attractive discount. Restaurant Facility is available at almost all hotel units.</p>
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
         



<h3>Contact Us</h3>
<div class="row">
	<div class="col-sm-4">
    <p><strong>Department of Tourism</strong></p>
 
<p>Govt. of Jharkhand<br>
F.F.P Bhawan, 2nd Floor, Dhurwa,<br>
Ranchi-4.</p>
    </div>
    <div class="col-sm-4">
    <p>Phone: +91 651 2400981,<br>
Fax: +91 651 2400982<br>
E-mail : info@jharkhandtourism.in</p>
    </div>
</div>
        </div>
        
      </div>
      </div>
    </div>
  </div>
  <%--<ucfooter:footer ID="footer" runat="server" />--%>
</form>
</body>
<script type="text/javascript" src="../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../css/jquery.fancybox.css" media="screen" />
<script src="../js/jquery.scrollbox.js"></script>
<script src="../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" language="javascript">
$('document').ready(function(){
	loadNavigation('vechilePackageDetails', 'glOther', 'Vechile Package Details', 'Ranchi-Netarhat-Betla', ''); 
	
	$('.fancybox').fancybox();	
	
	$(".slickHoverZoom").slickhover();
	$(".slickHoverVideoAnimate").slickhover({icon:"../images/video-white.png", animateIn:true});
});

$('#demo5').scrollbox({
  direction: 'h',
  distance: 380,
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