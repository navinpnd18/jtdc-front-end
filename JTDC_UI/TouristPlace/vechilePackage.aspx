<%@ page language="C#" autoeventwireup="true" inherits="Vehicles_vechilePackage, App_Web_vechilepackage.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%--
<%@ Register Src="../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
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
      <div class="container tourpkg-container alter-colm">
    <%--<ucnavigation:navigation ID="navigation1" runat="server" />--%>
  <!--/Navigation end--> 
   <div class="text-center hdr-bg">
        <h2><span id="pageTitleid"></span></h2>
      </div>

      <div class="marginb-15"></div>
	 <div class="row marginb-25">
      <div class="col-md-2 col-sm-3">
        <div class="imghovereffect package-thumb"> <a href="#"><img src="../images/destination/netarhat.jpg" width="100%" alt="netarhat"></a></div>
      </div>
      <div class="col-md-10 col-sm-9">
        <div class="containt-sec">
          <h3 class="margntop0">Ranchi-Netarhat
          <a href="../TouristPlace/vechilePackageDetails.aspx?Bookid=4" class="screenReader know-more-btn pull-right" title="Know More" >Know More <i class="fa fa-angle-right"></i></a>
          <div class="clearfix"></div>
          </h3>
          <h4 class="text-info"> 1 Days - 0 Nights</h4>
          <p><strong>Betla:</strong> Chero Fort, National Park, Museum, Kechki Sangam, Koel View, Seven Rivers, Mirchaia fall, Suga Bandh, and Lodha Fall.</p>
<p><strong>Netarhat:</strong> Sun Set, Sun Rise.</p>
<p><strong>Ranchi:</strong> Ratu Fort, Fun castle, Pahari mandir, Museum, Tagore Hill.</p>
          
        </div>
      </div>
    </div>
    <div class="row  marginb-25">
      <div class="col-md-2 col-sm-3">
        <div class="imghovereffect package-thumb"> <a href="#"><img src="../images/destination/ghatshila.jpg" width="100%" alt="Ghatshila"></a></div>
      </div>
      <div class="col-md-10 col-sm-9">
        <div class="containt-sec">
          <h3 class="margntop0">Ranchi-Jamshedpur-Ghatshila
          <a href="../Vehicles/vechilePackageDetails.aspx?Bookid=4" class="screenReader know-more-btn pull-right" title="Know More" >Know More <i class="fa fa-angle-right"></i></a>
          <div class="clearfix"></div>
          </h3>
          <h4 class="text-info">1 Night - 2 Days</h4>
          <p><strong>Jamshedpur:</strong> Jubilee park, Jubilee Amusement Park, Dimna Lake, Dalma Wild Life Sanctuary, and other Local sight seeing.</p>
<p><strong>Ghatsila:</strong> Fuldungri, Ghatshila Local Site, Burudih Lake, Rankini Temple.</p>
          
        </div>
      </div>
    </div>
    <div class="row  marginb-25">
      <div class="col-md-2 col-sm-3">
        <div class="imghovereffect package-thumb"> <a href="#"><img src="../images/destination/rajrappa.jpg" width="100%" alt="Rajrappa"></a></div>
      </div>
      <div class="col-md-10 col-sm-9">
        <div class="containt-sec">
          <h3 class="margntop0">Ranchi-Rajrappa-Deoghar-Basukinath-Dhanbad
          <a href="../Vehicles/vechilePackageDetails.aspx?Bookid=4" class="screenReader know-more-btn pull-right" title="Know More" >Know More <i class="fa fa-angle-right"></i></a>
          <div class="clearfix"></div>
          </h3>
          <h4 class="text-info">3 Nights-4 Days </h4>
         <p> <strong>Ranchi :</strong> Rajrappa Temple (Maa Chhinnamastika), Tenughat Dam.</p>
<p><strong>Deoghar :</strong> Baba Baidyanath Dham, Satsang Ashram, Rikhiya Ashram, Ramkrishna Mission, Shivganga, Nauklakha Temple and other Local Sight Seeing Trikuti, Basukinath Tarapith, Massanjore Dam, Maithan Dam, Panchet Dam, Dhanbad, Shakti Mandir, Nation School of Mines, Purulia, Jonha Fall, Hundru Fall, Gatalsud Dam, Ranchi.</p>
          
        </div>
      </div>
    </div>
    
    </div
     
  
    </div>
  </div>
  <%--<ucfooter:footer ID="footer" runat="server" />--%>
</form>
</body>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('vechilePackage', 'glOther', 'Vechile Package', '', '');
    });
</script>
</html>