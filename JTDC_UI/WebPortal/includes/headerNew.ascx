<%@ control language="C#" autoeventwireup="true" inherits="WebPortal_includes_headerNew, App_Web_headernew.ascx.60201ece" %>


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
             <div class="btm-head navbar-collapse" style="height:40px;">
                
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


