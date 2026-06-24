<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HotelPackage.aspx.cs" Inherits="Hotel_HotelPackage" %>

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
<link href="../css/datepicker.min.css" type="text/css" rel="stylesheet"/>
<link href="../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
<style>
.navigation {margin-bottom:0;}
</style>
</head>
<body class="contentpage page-cont">
<form runat="server" id="form1">
<ucheader:header ID="header" runat="server" />
<!--/header end-->
<div id="main-slider-in"> <img src="../images/hotelbooking-banner.jpg" alt="" width="100%" class="slider-img"/> </div>
<div class="clearfix"></div>
<div class="inner-content pdnone">
<div class="bg-ltgary pd-35">
  
    <div class="container tourpkg-container hotlpkg-container alter-colm">
    <ucnavigation:navigation ID="navigation1" runat="server" />
  <!--/Navigation end--> 
   <div class="text-center hdr-bg">
        <h2><span id="pageTitleid"></span></h2>
      </div>

      <div class="marginb-15"></div>
      <div class="row ">
        <div class="col-sm-6">
        	 <div class="row marginb-25">
      <div class="col-md-3">
        <div class="imghovereffect package-thumb"> <a href="#"><img src="../images/hotel-img1.jpg" width="100%" alt="netarhat"></a></div>
      </div>
      <div class="col-md-9">
        <div class="containt-sec">
          <h4 class="margntop0">BIBHUTI VIHAR (JAMSHEDPUR)</h4>
          <h4>Winter Package</h4>
          <p><strong>Valid :</strong> 10-Oct-15 to 30-Jan-16</p>
          <a href="HotelPackageDetails.aspx" class="screenReader know-more-btn pull-right" title="Know More" >View <i class="fa fa-angle-right"></i></a>
        </div>
      </div>
    </div>
        </div>
        <div class="col-sm-6">
        	 <div class="row marginb-25">
      <div class="col-md-3">
        <div class="imghovereffect package-thumb"> <a href="#"><img src="../images/hotel-img2.jpg" width="100%" alt="netarhat"></a></div>
      </div>
      <div class="col-md-9">
        <div class="containt-sec">
          <h4 class="margntop0">HOTEL BASUKI VIHAR (DHANBAD)</h4>
          <h4>Winter Package</h4>
          <p><strong>Valid :</strong> 10-Oct-15 to 30-Jan-16</p>
          <a href="HotelPackageDetails.aspx" class="screenReader know-more-btn pull-right" title="Know More" >View <i class="fa fa-angle-right"></i></a>
        </div>
      </div>
    </div>
        </div>
      </div>
      <div class="row ">
        <div class="col-sm-6">
        	 <div class="row marginb-25">
      <div class="col-md-3">
        <div class="imghovereffect package-thumb"> <a href="#"><img src="../images/hotel-img3.jpg" width="100%" alt="netarhat"></a></div>
      </div>
      <div class="col-md-9">
        <div class="containt-sec">
          <h4 class="margntop0">BIBHUTI VIHAR (JAMSHEDPUR)</h4>
          <h4>Winter Package</h4>
          <p><strong>Valid :</strong> 10-Oct-15 to 30-Jan-16</p>
          <a href="HotelPackageDetails.aspx" class="screenReader know-more-btn pull-right" title="Know More" >View <i class="fa fa-angle-right"></i></a>
        </div>
      </div>
    </div>
        </div>
        <div class="col-sm-6">
        	 <div class="row marginb-25">
      <div class="col-md-3">
        <div class="imghovereffect package-thumb"> <a href="#"><img src="../images/hotel-img1.jpg" width="100%" alt="netarhat"></a></div>
      </div>
      <div class="col-md-9">
        <div class="containt-sec">
          <h4 class="margntop0">BIBHUTI VIHAR (JAMSHEDPUR)</h4>
          <h4>Winter Package</h4>
          <p><strong>Valid :</strong> 10-Oct-15 to 30-Jan-16</p>
          <a href="HotelPackageDetails.aspx" class="screenReader know-more-btn pull-right" title="Know More" >View <i class="fa fa-angle-right"></i></a>
        </div>
      </div>
    </div>
        </div>
      </div>
    </div
     
  </div>
  

</div>
<//div>
<ucfooter:footer ID="footer" runat="server" />
</form>
</body>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('HotelPackage', 'glOther', 'Hotel Packages', '', '');
    });

</script>
</html>
