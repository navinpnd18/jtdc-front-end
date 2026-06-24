<%@ control language="C#" autoeventwireup="true" inherits="WebPortal_includes_tenderheader, App_Web_tenderheader.ascx.60201ece" %>

<script src="<%=Page.ResolveUrl("~/WebPortal/js/jquery.js")%>" type="text/javascript" language="javascript"></script>

<!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
<!--[if lt IE 9]>
		<script src="../js/html5shiv.js"></script>
		<script src="../js/respond.min.js"></script>
<![endif]-->
<script src="<%=Page.ResolveUrl("~/WebPortal/js/styleswitch.js")%>" type="text/javascript"></script>
<script src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap.min.js")%>" type="text/javascript"></script>
<script src="<%=Page.ResolveUrl("~/WebPortal/js/custom.js")%>" type="text/javascript" ></script>
<script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap-datepicker.min.js")%>"></script>
<script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/jquery.smartmenus.js")%>"></script>
<script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/styleswitch.js")%>"></script>
<link href="<%=Page.ResolveUrl("~/WebPortal/css/sm-core-css.css")%>" rel="stylesheet" type="text/css" />
<link href="<%=Page.ResolveUrl("~/WebPortal/css/sm-simple.css")%>" rel="stylesheet" type="text/css" />
<script type="text/javascript">
    $(function () {
        $('#main-nav').smartmenus({
            subMenusSubOffsetX: 1,
            subMenusSubOffsetY: -8
        });
        if ($(window).width() < 645) {

            //alert('Less 640');
        }

        else {
            //alert('More 640');
        }
    });
</script>
<div id="mentutop" class="navbar-fixed-top">
  <header id="header">
    <nav id="main-menu" class="navbar navbar-default">
    
      <div id="menubg">
       <div class="row">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding-right">
         
          <div class="container">
      <div class="navbar-header hg-80">
        <button type="button" class="navbar-toggle" data-toggle="collapse" data-target=".navbar-collapse"> <span class="sr-only">Toggle navigation</span> <span class="icon-bar"></span> <span class="icon-bar"></span> <span class="icon-bar"></span> </button>
        <a class="navbar-brand" href="http://server20/OnlineBooking/BookingCancel.aspx" title="Jharkhand Tourism Development Corporation Ltd."> <img src="<%=Page.ResolveUrl("~/img/jtdc-logo.png")%>" alt=""/>
        <div class="clearfix"></div>
        </a> </div>
        
            <div class="clearfix"></div>
             </div>
             <div class="btm-head navbar-collapse">
                <div class="container">
                <div class="row">
                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                <ul class="sm sm-simple" id="main-nav">
<%--<li><a href="javascript:void(0);" class="screenReader has-submenu" title="Customer Care"><span class="sub-arrow">+</span>Customer Care</a>
    <ul class="sm-nowrap" style="display: none; width: auto; min-width: 10em; max-width: 20em; top: auto; left: 0px; margin-left: 0px; margin-top: 0px;">
      <li><a href="http://localhost:7001/ITA-JTDC/feedback/customer-care" title="Feedback">Feedback</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/onlineComplain/customer-care" title="Complain">Complain</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/applyOnlineRTI/customer-care" title="RTI">RTI</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/content/customer-care/helpline" title="Help Line">Help Line</a></li>
    </ul>
  </li>
  <li><a href="/JTDC_WEBSITE/WebPortal/Tender/BidderLogin.aspx" class="screenReader has-submenu" title="Tender"><span class="sub-arrow">+</span>Tender</a>
    <ul class="sm-nowrap">
      <li><a href="/JTDC_WEBSITE/WebPortal/Tender/BidderPages.aspx" target="_blank" title="Bidders Portal">Bidders Portal</a></li>
      <li><a href="/JTDC_WEBSITE/WebPortal/Tender/BidderLogin.aspx" target="_blank" title="New Tenders">Bidders Login</a></li>
    </ul>
  </li>--%>
   <%--<li><a href="javascript:void(0);" class="screenReader has-submenu" title="Tourist Favorite"><span class="sub-arrow">+</span>Tourist Favorite</a>
    <ul class="sm-nowrap" style="display: none; width: auto; min-width: 10em; max-width: 20em; top: auto; left: 0px; margin-left: 0px; margin-top: 0px;">
      <li><a href="http://localhost:7001/ITA-JTDC/content/tourists-favorite/destinations" title="Destinations">Destinations</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/content/tourists-favorite/foods" title="Cuisines">Cuisines</a></li>
    </ul>
  </li>
 <li><a href="javascript:void(0);" class="screenReader has-submenu" title="Apply Online"><span class="sub-arrow">+</span>Apply Online</a>
    <ul class="sm-nowrap" style="display: none; width: auto; min-width: 10em; max-width: 20em; top: auto; left: 0px; margin-left: 0px; margin-top: 0px;">
      <li><a href="http://localhost:7001/ITA-JTDC/afilsnHotel/apply-online" title="Hotel Affiliation">Hotel Affiliation</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/afilsnTrasprt/apply-online" title="Transport Affiliation">Transport Affiliation</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/afilsnAgent/apply-online" title="Agent Affiliation">Agent Affiliation</a></li>
    </ul>
  </li>
  <li><a href="javascript:void(0);" class="active screenReader has-submenu" title="Book Online"><span class="sub-arrow">+</span>Book Online</a>
    <ul class="sm-nowrap" style="display: none; width: auto; top: auto; left: 0px; margin-left: 0px; margin-top: 0px; min-width: 10em; max-width: 20em;">
      <li><a href="http://localhost:7001/ITA-JTDC/hotelBooking/book-online" title="Hotel">Hotel</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/vehiclesBooking/book-online" title="Vehicle">Vehicle</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/bookBus/book-online" title="Bus">Bus</a></li>
      <li><a href="http://localhost:7001/ITA-JTDC/tourPackages/book-online" title="Tour Package">Tour Package</a></li>
    </ul>
  </li>--%>

  <li><a id="setting" runat="server" title="Setting">Setting  <span class="caret"></span></a>
    <ul class="sm-nowrap" style="display: none; width: auto; top: auto; left: 0px; margin-left: 0px; margin-top: 0px; min-width: 10em; max-width: 20em;">
        <li><a href="BidderProfile.aspx" title="View Profile">View Profile</a></li>
        <li><a href="ChangePassword.aspx" title="Change Password">Change Password</a></li>
        <li> <a href="../Tender/BidderLogin.aspx"> Logout</a></li>
    </ul>
  </li>
  <li><a id="DocumentLib" runat="server" title="Document Library">Document Library</a></li>
  <li><a id="UploadBOQ" runat="server" title="Upload BoQ">Upload BoQ</a></li>
  <%--<li><a id="TenderStatus" runat="server" title="Tender Status">Tender Status</a></li>--%>
 
  <li><a id="InProgress" runat="server" title="InProgress">InProgress</a></li>
   <li><a id="NewTender" runat="server" title="New Tenders">New Tenders</a></li>
  <%--<li><a id="BidderPortal" runat="server" title="Bidders Portal">Bidders Portal</a></li>--%>
  <li><%--<a id="BidderLogin" runat="server" target="_blank" title="New Tenders">Bidders Login</a>--%></li>
  <li><a id="PhpHome"  class="glHome  screenReader" title="Home" runat="server"><i class="fa fa-home"></i></a></li>
</ul>


            </div>
             </div></div>
            </div>
            <div class="clearfix"></div>
          </div>
        </div>
      </div>
      
      <!--<div class="default-menu">
        <div class="collapse navbar-collapse navbar-right">
          <ul class="nav navbar-nav">
            <li ><a href="#" class="glHome screenReader" title="Home"><i class="fa fa-home"></i></a></li>
            <li><a href="#" class="glJTourism screenReader" title="Jharkhand Tourism">Jharkhand Tourism</a></li>
            <li><a href="#" class="glExplor screenReader" title="Explore">Explore</a></li>
            <li><a href="#" class="glDestination screenReader" title="Destination">Destination</a></li>
            <li><a href="#" class="glEservice screenReader" title="e-Services">e-Services </a></li>
            <li><a href="#" class="glTender screenReader" title="Tender">Tender</a></li>
            <li><a href="#" class="glUtiliti screenReader" title="Utilities">Utilities</a></li>
            <li><a href="#" class="glTDelight screenReader" title="Tourist’s Delight">Tourist’s Delight</a></li>
            <li><a href="../Hotel/VisitorExperience.aspx" class="glResponse screenReader" title="Visitor Experience">Visitor Experience</a></li>
          </ul>
          <div class="clearfix"></div>
        </div>
      </div>-->
      <div class="clearfix"></div>
     
    </nav>
  </header>
  <div class="clearfix"></div>
</div>
<div class="clearfix"></div>
<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        $('.toggle-btn').click(function () {
            $('#menubg').slideToggle();
        });
    });   
    
    
 </script>

