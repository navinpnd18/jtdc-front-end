<%@ page language="C#" autoeventwireup="true" inherits="Tender_paymentEMD, App_Web_paymentemd.aspx.c92b18c4" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
<meta charset="utf-8">
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>JTDC::Web Portal</title>
<link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
<link href="../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form1" runat="server">
  <ucheader:header ID="header1" runat="server" />
  <!--/header end-->
  <div id="main-slider-in"> <img src="../images/inner-banner.jpg" alt="" width="100%" class="slider-img"/> </div>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
  <ucnavigation:navigation ID="navigation1" runat="server" />
    <div class="bg-ltgary pd-35">
      <div class="container tourpkg-container alter-colm">
        
        <!--/Navigation end-->
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <div class="table-responsive">
           <div class="bg-white pd-10">
 <div class="form-horizontal">
            <h4>EMD Payment</h4>
              <div class="addTable">
            <div class="form-group">
                  
                                        <div class="col-sm-2">
                                          <a  href="#" style="color: #FF0000" title="Request"> e-Payment </a>
                                        </div> 
                                                                                                      
                                    </div>
                                     <div class="form-group">
                     
                                        <div class="col-sm-2">
                                           <a  href="payEMDManual.aspx" style="color: #FF0000" title="Request">Manual Payment</a>
                                        </div> 
                                                                                                      
                                    </div>
                                    </div>
                                    </div>
   </div>  
        </div>
      </div>
    </div>
  </div>
  <ucfooter:footer ID="footer" runat="server" />
  <!--/Footer end-->
</form>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('RegistrationBidder', 'glOther', 'Registration Bidder', '', '');
    });
    $('.date-picker').datepicker({
        autoclose: true,
        todayHighlight: true
    });
    </script>
</body>
</html>
