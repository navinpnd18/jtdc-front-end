<%@ control language="C#" autoeventwireup="true" inherits="footer, App_Web_footer.ascx.60201ece" %>
<div class="footer-inr">
<div id="footer-sec">

  <div class="container">

    <div class="row">
      <div class="col-sm-12 footer-bot">
       <div class="row">
        <div class="col-sm-12 footer-bot" style="padding-bottom:5px;">
        <%--<a href="http://localhost:7001/ITA-JTDC/home">Home</a> |  <a href="http://localhost:7001/ITA-JTDC/downloads">Download</a> | <a href="http://localhost:7001/ITA-JTDC/contact">Contact</a> | <a href="http://localhost:7001/ITA-JTDC/importantLink">Useful</a> | <a href="http://localhost:7001/ITA-JTDC/touristGuide">Tourist Guide</a>--%>
        <a runat="server" id="anchrHom" href="#">Home</a> |  <a runat="server" id="anchrDwnlod" href="#">Download</a> | <a runat="server" id="anchrContact" href="#">Contact</a> | <a runat="server" id="anchrUsful" href="#">Useful</a> | <a runat="server" id="anchrTurstGude" href="#">Tourist Guide</a>
        </div>
        </div>
      
        <div class="row">
        <div class="col-sm-12 footer-bot">
        <p class="pull-left" id="copy">Copyright © <b>2016</b> JTDC, All Rights Reserved</p>
        <p class="pull-right"><a runat="server" id="anchrPrvcyPolis" href="http://localhost:7001/ITA-JTDC/content/policy" title="Privacy Policy">
          Privacy Policy          </a> | <a runat="server" id="anchrTrmCondTion" href="http://localhost:7001/ITA-JTDC/content/terms" title="Terms &amp; Condition">
          Terms &amp; Condition          </a></p>
          </div>
          </div>
      </div>
    </div>
  </div>
  </div>

<!-- Large Modal Window Panel -->
<div class="modal fade bs-example-modal-lg" id="pageModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-lg">
    <div class="modal-content">
      <div class="modal-header">
       <img src="<%=Page.ResolveUrl("~/WebPortal/images/jtdc-logo.png")%>" width="250" class="pull-left" alt=""/>
      <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
        <%--<h4 class="modal-title pull-left" id="myModalLabel"></h4>--%>
        <div class="clearfix"></div>
      </div>
      <div id="Div1" class="modal-body" runat="server"></div>
      <div class="modal-footer"></div>
    </div>
  </div>
</div>
<!-- Medium Modal Window Panel -->
<div class="modal fade" id="pageModal-md" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
  <div class="modal-dialog">
    <div class="modal-content">
      <div class="modal-header">
      <img src="<%=Page.ResolveUrl("~/WebPortal/images/jtdc-logo.png")%>" width="250" class="pull-left" alt=""/>
        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
        <%--<h4 class="modal-title -left" id="myModalLabel"></h4>--%>
        <div class="clearfix"></div>
      </div>
      <div class="modal-body"></div>
      <div class="modal-footer"></div>
    </div>
  </div>
</div>

<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        var windowHeight = $(window).height();
        var winW = $(window).width();
        var menutopHeight = $('#mentutop').innerHeight();

        var bodyHeight = $('.page-cont').height();

        if (bodyHeight >= windowHeight + 0) {
            var scrollHeight = 10;
            if ($(window).width() <= 767) { var scrollHeight = 10; }
            $(window).resize(function () {
                if ($(window).width() <= 767)
                    scrollHeight = 10;
                else
                    scrollHeight = 10;
            });
            $(window).scroll(function () {
                if ($(this).scrollTop() >= scrollHeight) {
                    //$('#menubg').hide().addClass('scroll-body');
                    $('.language_chng').hide();
                    $('.navbar-default').addClass('scroll-body');

                } else {
                    //$('#menubg').show().removeClass('scroll-body');
                    $('.language_chng').show();
                    $('.navbar-header').addClass('normal-screen');
                    $('.navbar-default').removeClass('scroll-body');
                }
            });
        }

    });   
    
    
 </script>
