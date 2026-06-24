<%@ control language="C#" autoeventwireup="true" inherits="Affilationheader, App_Web_affilationheader.ascx.60201ece" %>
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
    <img src="../images/jtdc-logo.png" alt=""/>
        
        </a> </div>
          </div>
        </div>
      </div>
       <div class="clearfix"></div>
      </div>
     
     
     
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
