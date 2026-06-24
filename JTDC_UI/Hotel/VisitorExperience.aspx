<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VisitorExperience.aspx.cs" Inherits="Hotel_VisitorExperience" %>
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
  <div id="main-slider-in"> <img src="../images/hotelbooking-banner.jpg" alt="" width="100%" class="slider-img"/> </div>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
    <div class="bg-ltgary pd-35">
      <div class="container">
        <ucnavigation:navigation ID="navigation" runat="server" />
        <!--/Navigation end--> 
<!--        <a href="javascript:void();" onClick="goBack();" class="knowmore-lnk morelnk-default screenReader" title="Previous"><i class="fa fa-angle-left"></i></a>-->
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <div class="marginb-15"></div>
        <div class="row">
          <div class="col-sm-8 right-shadow-box bg-white"> 
           
            <h4>Your first-hand experiences really help other travellers. Thanks!</h4>
           
            <div class="clearfix marginb-25"></div>
            <div class="form-group marginb-35">
              <h4>
                <asp:Label ID="Label1" runat="server" Text="Title of your Experience"></asp:Label>
              </h4>
              <div class="col-sm-12">
                <asp:TextBox ID="TextBox1" TextMode="MultiLine" CssClass="form-control" runat="server"></asp:TextBox>
                (Maximum <span class="text-warning">500</span> characters allowed)</div>
            </div>
            <div class="clearfix marginb-15"></div>
            <div class="form-group">
              <h4>
                <asp:Label ID="Label2" runat="server" Text="Your Experience"></asp:Label>
              </h4>
              <div class="col-sm-12">
                <asp:TextBox ID="TextBox2" TextMode="MultiLine" CssClass="form-control" runat="server"></asp:TextBox>
                (Maximum <span class="text-warning">500</span> characters allowed)</div>
            </div>
            <div class="clearfix"></div>
            <hr>
            <h4>Do you have photos to share?</h4>
            <div class="form-group">
              <div class="col-sm-10">
                <asp:FileUpload ID="FileUpload1" CssClass="form-control" runat="server" />
              </div>
              <div class="col-sm-2"> <img src="../images/user.jpg" width="100" class="img-thumbnail bg-gray" alt=""> </div>
            </div>
            <p><strong>Submit your Experience</strong></p>
            <div class="checkbox marginb-25 pdl-30">
              <asp:CheckBox ID="CheckBox1" runat="server" CssClass="checkbox"></asp:CheckBox>
              I certify that this Experience is based on my own experience and is my genuine opinion of this hotel, and that I have no personal or business relationship with this establishment, and have not been offered any incentive or payment originating from the establishment to write this Experience. I understand that TripAdvisor has a zero-tolerance policy on fake Experiences. </div>
            <a href="#" class="btn btn-success btn-lg">Submit your Experience</a>
            <div class="pd-10"></div>
          </div>
          <div class="col-sm-4">
            <div class="itemdiv dialogdiv">
              <div class="user"> <img src="../images/user.jpg" alt=""> </div>
              <div class="body">
                <div class="name">Satyendra Mishra </div>
                <div class="text">Ourism means exactly what it should for those who love.</div>
                <a href="javascript:void(0)" data-val="collapse1" class="btn btn-info btn-xs pull-right view-exprienc-btn"><i class="fa fa-arrow-down"></i></a>
                <div class="clearfix"></div>
                <div id="collapse1" class="alter-colm" style="display:none">
                  <div class="bot-bordr-ltgray pd-5"></div>
                  <div class="row pd-10">
                    <div class="col-sm-12">
                      <div class="clearfix"></div>
                      <h4 class="screenReader margntop0">Title of Experience</h4>
                      <p>Tourism means exactly what it should for those who love to travel relatively undisturbed natural areas, jharkhand is a destination par excellence. With its natural bounties unspoiled the region always attract the tourist. </p>
                    </div>
                    <div class="col-sm-8 col-sm-offset-2"> <img src="../images/hotel-img1.jpg" alt="hotel-img1" width="100%" class="img-thumbnail" title="hotel-img1" /> </div>
                  </div>
                </div>
              </div>
            </div>
            <div class="itemdiv dialogdiv">
              <div class="user"> <img src="../images/user.jpg" alt=""> </div>
              <div class="body">
                <div class="name">Satyendra Mishra </div>
                <div class="text">Ourism means exactly what it should for those who love.</div>
                <a href="javascript:void(0)" data-val="collapse2" class="btn btn-info btn-xs pull-right view-exprienc-btn"><i class="fa fa-arrow-down"></i></a>
                <div class="clearfix"></div>
                <div id="collapse2" class="alter-colm" style="display:none">
                  <div class="bot-bordr-ltgray pd-5"></div>
                  <div class="row pd-10">
                    <div class="col-sm-12">
                      <div class="clearfix"></div>
                      <h4 class="screenReader margntop0">Title of Experience</h4>
                      <p>Tourism means exactly what it should for those who love to travel relatively undisturbed natural areas, jharkhand is a destination par excellence. With its natural bounties unspoiled the region always attract the tourist. </p>
                    </div>
                    <div class="col-sm-8 col-sm-offset-2"> <img src="../images/hotel-img1.jpg" alt="hotel-img1" width="100%" class="img-thumbnail" title="hotel-img1" /> </div>
                  </div>
                </div>
              </div>
            </div>
            <div class="itemdiv dialogdiv">
              <div class="user"> <img src="../images/user.jpg" alt=""> </div>
              <div class="body">
                <div class="name">Satyendra Mishra </div>
                <div class="text">Ourism means exactly what it should for those who love.</div>
                <a href="javascript:void(0)" data-val="collapse3" class="btn btn-info btn-xs pull-right view-exprienc-btn"><i class="fa fa-arrow-down"></i></a>
                <div class="clearfix"></div>
                <div id="collapse3" class="alter-colm" style="display:none">
                  <div class="bot-bordr-ltgray pd-5"></div>
                  <div class="row pd-10">
                    <div class="col-sm-12">
                      <div class="clearfix"></div>
                      <h4 class="screenReader margntop0">Title of Experience</h4>
                      <p>Tourism means exactly what it should for those who love to travel relatively undisturbed natural areas, jharkhand is a destination par excellence. With its natural bounties unspoiled the region always attract the tourist. </p>
                    </div>
                    <div class="col-sm-8 col-sm-offset-2"> <img src="../images/hotel-img1.jpg" alt="hotel-img1" width="100%" class="img-thumbnail" title="hotel-img1" /> </div>
                  </div>
                </div>
              </div>
            </div>
            <div class="itemdiv dialogdiv">
              <div class="user"> <img src="../images/user.jpg" alt=""> </div>
              <div class="body">
                <div class="name">Satyendra Mishra </div>
                <div class="text">Ourism means exactly what it should for those who love.</div>
                <a href="javascript:void(0)" data-val="collapse4" class="btn btn-info btn-xs pull-right view-exprienc-btn"><i class="fa fa-arrow-down"></i></a>
                <div class="clearfix"></div>
                <div id="collapse4" class="alter-colm" style="display:none">
                  <div class="bot-bordr-ltgray pd-5"></div>
                  <div class="row pd-10">
                    <div class="col-sm-12">
                      <div class="clearfix"></div>
                      <h4 class="screenReader margntop0">Title of Experience</h4>
                      <p>Tourism means exactly what it should for those who love to travel relatively undisturbed natural areas, jharkhand is a destination par excellence. With its natural bounties unspoiled the region always attract the tourist. </p>
                    </div>
                    <div class="col-sm-8 col-sm-offset-2"> <img src="../images/hotel-img1.jpg" alt="hotel-img1" width="100%" class="img-thumbnail" title="hotel-img1" /> </div>
                  </div>
                </div>
              </div>
            </div>
            <div class="moreContent1 more-contnt">
              <div class="itemdiv dialogdiv">
                <div class="user"> <img src="../images/user.jpg" alt=""> </div>
                <div class="body">
                  <div class="name">Satyendra Mishra </div>
                  <div class="text">Ourism means exactly what it should for those who love.</div>
                  <a href="javascript:void(0)" data-val="collapse5" class="btn btn-info btn-xs pull-right view-exprienc-btn"><i class="fa fa-arrow-down"></i></a>
                <div class="clearfix"></div>
                <div id="collapse5" class="alter-colm" style="display:none">
                  <div class="bot-bordr-ltgray pd-5"></div>
                  <div class="row pd-10">
                    <div class="col-sm-12">
                      <div class="clearfix"></div>
                      <h4 class="screenReader margntop0">Title of Experience</h4>
                      <p>Tourism means exactly what it should for those who love to travel relatively undisturbed natural areas, jharkhand is a destination par excellence. With its natural bounties unspoiled the region always attract the tourist. </p>
                    </div>
                    <div class="col-sm-8 col-sm-offset-2"> <img src="../images/hotel-img1.jpg" alt="hotel-img1" width="100%" class="img-thumbnail" title="hotel-img1" /> </div>
                  </div>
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
</form>
</body>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('VisitorExperience', 'glOther', 'Visitor Experience', '', '');

		$('.view-exprienc-btn').click(function(){
				$(this).find('.view-exprienc-dtls').slideToggle();
		});
		
		$('.view-exprienc-btn').click(function(){
			  var collapse_content_selector = $(this).attr('data-val');	
			  $('#'+collapse_content_selector).slideToggle();
		  });		
		
    });

</script>
</html>