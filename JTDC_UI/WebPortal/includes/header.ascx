<%@ control language="C#" autoeventwireup="true" inherits="header, App_Web_header.ascx.60201ece" %>
<script src="<%=Page.ResolveUrl("~/WebPortal/js/jquery.js")%>" type="text/javascript"
    language="javascript"></script>
<!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
<!--[if lt IE 9]>
		<script src="../js/html5shiv.js"></script>
		<script src="../js/respond.min.js"></script>
<![endif]-->
<script src="<%=Page.ResolveUrl("~/WebPortal/js/styleswitch.js")%>" type="text/javascript"></script>
<script src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap.min.js")%>" type="text/javascript"></script>
<script src="<%=Page.ResolveUrl("~/WebPortal/js/custom.js")%>" type="text/javascript"></script>
<script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap-datepicker.min.js")%>"></script>
<script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap-timepicker.min.js")%>"></script>
<script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/jquery.smartmenus.js")%>"></script>
<script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/styleswitch.js")%>"></script>
<link href="<%=Page.ResolveUrl("~/WebPortal/css/sm-core-css.css")%>" rel="stylesheet"
    type="text/css" />
<link href="<%=Page.ResolveUrl("~/WebPortal/css/sm-simple.css")%>" rel="stylesheet"
    type="text/css" />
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
<style type="text/css">
    .user-detail-area
    {
        float: right;
        width: auto;
        color: #D2F1FF;
        padding: 10px;
        background: #439EC9;
        text-align: center;
        font-size: 13px;
        margin-top: 15px;
        border: 1px solid #2F6E8C;
        min-width: 225px;
    }
    .user-detail-area .lblUser
    {
        font-weight: bold;
        color: #fff;
        font-size: 14px;
    }
    .navbar-brand img
    {
        width: 276px;
    }
</style>
<div id="mentutop" class="navbar-fixed-top">
    <header id="header">
    <nav id="main-menu" class="navbar navbar-default">
    
      <div id="menubg">
       <div class="row">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding-right">
         
          <div class="container">
      <div class="navbar-header hg-80">
        <button type="button" class="navbar-toggle" data-toggle="collapse" data-target=".navbar-collapse"> <span class="sr-only">Toggle navigation</span> <span class="icon-bar"></span> <span class="icon-bar"></span> <span class="icon-bar"></span> </button>
        <a runat="server" id="anchrNavbarHom" class="navbar-brand" href="#" title="Jharkhand Tourism Development Corporation Ltd."> 
<%--        <a class="navbar-brand" href="http://server20/OnlineBooking/BookingCancel.aspx" title="Jharkhand Tourism Development Corporation Ltd."> 
--%>        <img src="<%=Page.ResolveUrl("~/img/jtdc-logo.png")%>" alt=""/>
        <div class="clearfix"></div>
        </a> </div>
        <div class="user-detail-area">
            Welcome <asp:Label runat="server" ID="lbluser" CssClass="lblUser"></asp:Label>
        </div>
            <div class="clearfix"></div>
             </div>
             <div class="btm-head navbar-collapse">
                <div class="container">
                <div class="row">
                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                <ul class="sm sm-simple" id="main-nav">
<li><a href="javascript:void(0);" class="screenReader has-submenu" title="Customer Care"><span class="sub-arrow">+</span>Customer Care</a>
    <ul class="sm-nowrap" style="display: none; width: auto; min-width: 10em; max-width: 20em; top: auto; left: 0px; margin-left: 0px; margin-top: 0px;">
      <li><a  id="anchrFeeddBack" href="#" title="Feedback" runat="server">Feedback</a></li>
      <li><a runat="server" id="anchrComplain" href="#" title="Complain">Complain</a></li>
      <li><a runat="server" id="anchrRTI" href="#" title="RTI">RTI</a></li>
      <li><a runat="server" id="anchrHlpline" href="#" title="Help Line">Help Line</a></li>
    </ul>
  </li>
  <%-- <li><a href="http://localhost:7001/ITA-JTDC/tender" class="screenReader has-submenu" title="Tender"><span class="sub-arrow">+</span>Tender</a>
    <ul class="sm-nowrap">
      <li><a href="http://203.129.207.124/JTDC_WEBUI/Tender/BidderPages.aspx" target="_blank" title="Bidders Portal">Bidders Portal</a></li>
      <li><a href="http://203.129.207.124/JTDC_WEBUI/Tender/registrationBidder.aspx" target="_blank" title="New Tenders">New Tenders</a></li>
    </ul>
  </li>
  <li><a href="javascript:void(0);" class="screenReader has-submenu" title="Tourist Favorite"><span class="sub-arrow">+</span>Tourist Favorite</a>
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
  <li><a runat="server" id="anchrBkSiteSeeing" href="#" class="  screenReader" title="Book Site Seeing">Book Site Seeing</a></li>
  <li><a runat="server" id="anchrBkPkg" href="#" class="  screenReader" title="Book Package">Book Package</a></li>
  <li><a runat="server" id="anchrBkBs" href="#" class="  screenReader" title="Book Bus">Book Bus</a></li>
  <li><a runat="server" id="anchrBkVckl" href="#" class="  screenReader" title="Book Vehicle">Book Vehicle</a></li>
  <li><a runat="server" id="anchrBkHtl" href="#" class="  screenReader" title="Book Hotel">Book Hotel</a></li>
  <%--<li><a href="http://localhost:7001/ITA-JTDC/content/jharkhand-tourism" class="  screenReader" title="Jharkhand Tourism">Jharkhand Tourism</a></li>--%>
  <li><a runat="server" id="anchrHom" href="#" class="glHome  screenReader" title="Home"><i class="fa fa-home"></i></a></li>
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
    <div class="clearfix">
    </div>
</div>
<div class="clearfix">
</div>
<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        $('.toggle-btn').click(function () {
            $('#menubg').slideToggle();
        });
    });   
    
    
</script>
