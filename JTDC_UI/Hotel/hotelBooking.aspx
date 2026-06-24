<%@ Page Language="C#" AutoEventWireup="true" CodeFile="hotelBooking.aspx.cs" Inherits="Hotel_hotelBooking" %>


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
<%--<div class="orange-sec">
<div class="container">
  <ucnavigation:navigation ID="navigation" runat="server" />
  <!--/Navigation end--> 
  <div class="text-center"><h2><span id="pageTitleid"></span></h2></div>
  <p class="text-center">Tourism means exactly what it should for those who love to travel relatively undisturbed natural areas, jharkhand is a destination par excellence. With its natural bounties unspoiled the region always attract the tourist. And its habitants welcome them with the heartly laughter as the bubbling of their waterfall. Tourism is certainly not merely passing through an area. It involves studying appreciating, enjoying , flora and fauna the existing culture of the original inhabitants of the area. Jharkhand is a rare state that offers a tourist all these and much more together they make the state dream destination for tourist irrespective of their particular interest.</p>

</div>
</div>--%>
<div class="bg-ltgary pd-35">
  <div class="container">
    <ucnavigation:navigation ID="navigation" runat="server" />
  <!--/Navigation end--> 
  <div class="text-center hdr-bg"><h2><span id="pageTitleid"></span></h2></div>
  <div class="form-inline text-center pd-10">
  <div class="form-group">
    <select class="form-control input-lg">
            	<option>-- Select Location --</option>
            </select>
  </div>
  <input type="button" value="Search" class="btn btn-lg bg-drgray text-white">
</div>
  
      
    <div class="row">
            <div class="col-sm-3">
              <div class="hotel-div bg-ltgreen"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img1.jpg" width="100%" alt=""/></a></span>
                <div class="pd-10"><h3 class="text-white">BIBHUTI VIHAR (JAMSHEDPUR)</h3>
                <p>Main Road Kadru Diversion, Ranchi, Jharkhand, 834001</p>
                <h4>Contact no. 0651 660 2222</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
              </div>
              <div class="col-sm-3">
              <div class="hotel-div bg-ltyellow"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img2.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Hotel Basuki Vihar (Dhanbad)</h3>
                <p> Poddar Tower, Jharia Road, Near ICICI Bank, Shastri Nagar, 828106</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
              </div>
              <div class="col-sm-3">
              <div class="hotel-div bg-ltcayan"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img3.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Bibhuti Vihar (jamshedpur)</h3>
                <p>Inner Circle Road, Bistupur, Jamshedpur, Jharkhand, 831001</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
            </div>
            <div class="col-sm-3">
              <div class="hotel-div bg-skblue"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img3.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Bibhuti Vihar (jamshedpur)</h3>
                <p>Inner Circle Road, Bistupur, Jamshedpur, Jharkhand, 831001</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
            </div>
            <div class="clearfix marginb-35"></div>
            <a href="javascript:void();" class="content-show1 showcont-btn btn btn-info">See More <i class="fa fa-arrow-down"></i></a>
          </div>
     <div class="moreContent1 more-contnt">
	<div class="row">
            <div class="col-sm-3">
              <div class="hotel-div bg-ltcayan"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img1.jpg" width="100%" alt=""/></a></span>
                <div class="pd-10"><h3 class="text-white">BIBHUTI VIHAR (JAMSHEDPUR)</h3>
                <p>Main Road Kadru Diversion, Ranchi, Jharkhand, 834001</p>
                <h4>Contact no. 0651 660 2222</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
              </div>
              <div class="col-sm-3">
              <div class="hotel-div bg-skblue"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img2.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Hotel Basuki Vihar (Dhanbad)</h3>
                <p> Poddar Tower, Jharia Road, Near ICICI Bank, Shastri Nagar, 828106</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
              </div>
              <div class="col-sm-3">
              <div class="hotel-div bg-ltgreen"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img3.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Bibhuti Vihar (jamshedpur)</h3>
                <p>Inner Circle Road, Bistupur, Jamshedpur, Jharkhand, 831001</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
            </div>
            <div class="col-sm-3">
              <div class="hotel-div bg-ltyellow"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img3.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Bibhuti Vihar (jamshedpur)</h3>
                <p>Inner Circle Road, Bistupur, Jamshedpur, Jharkhand, 831001</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
            </div>
            <div class="clearfix marginb-35"></div>
          <a href="javascript:void();" class="content-show2 showcont-btn btn btn-info">See More <i class="fa fa-arrow-down"></i></a>
          </div>
          </div>
          
    <div class="moreContent2 more-contnt">
    <div class="row">
            <div class="col-sm-3">
              <div class="hotel-div bg-ltgreen"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img1.jpg" width="100%" alt=""/></a></span>
                <div class="pd-10"><h3 class="text-white">BIBHUTI VIHAR (JAMSHEDPUR)</h3>
                <p>Main Road Kadru Diversion, Ranchi, Jharkhand, 834001</p>
                <h4>Contact no. 0651 660 2222</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
              </div>
              <div class="col-sm-3">
              <div class="hotel-div bg-ltyellow"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img2.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Hotel Basuki Vihar (Dhanbad)</h3>
                <p> Poddar Tower, Jharia Road, Near ICICI Bank, Shastri Nagar, <br>828106</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
              </div>
              <div class="col-sm-3">
              <div class="hotel-div bg-ltcayan"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img3.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Bibhuti Vihar (jamshedpur)</h3>
                <p>Inner Circle Road, Bistupur, Jamshedpur, Jharkhand, 831001</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
            </div>
            <div class="col-sm-3">
              <div class="hotel-div bg-skblue"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img3.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Bibhuti Vihar (jamshedpur)</h3>
                <p>Inner Circle Road, Bistupur, Jamshedpur, Jharkhand, 831001</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
            </div>
            <div class="clearfix marginb-35"></div>
    <a href="javascript:void();" class="content-show3 showcont-btn btn btn-info ">See More <i class="fa fa-arrow-down"></i></a>
          </div>
    </div>
    <div class="moreContent3 more-contnt ">
    <div class="row">
            <div class="col-sm-3">
              <div class="hotel-div bg-ltcayan"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img1.jpg" width="100%" alt=""/></a></span>
                <div class="pd-10"><h3 class="text-white">BIBHUTI VIHAR (JAMSHEDPUR)</h3>
                <p>Main Road Kadru Diversion, Ranchi, Jharkhand, 834001</p>
                <h4>Contact no. 0651 660 2222</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
              </div>
              <div class="col-sm-3">
              <div class="hotel-div bg-ltyellow"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img2.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Hotel Basuki Vihar (Dhanbad)</h3>
                <p> Poddar Tower, Jharia Road, Near ICICI Bank, Shastri Nagar, 828106</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
              </div>
              <div class="col-sm-3">
              <div class="hotel-div bg-ltgreen"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img3.jpg" width="100%" alt=""/></a></span>
                <div  class="pd-10"><h3 class="text-white">Bibhuti Vihar (jamshedpur)</h3>
                <p>Inner Circle Road, Bistupur, Jamshedpur, Jharkhand, 831001</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
                </div>
              </div>
            </div>
            <div class="col-sm-3">
              <div class="hotel-div bg-skblue"><span class="imgebox imghovereffect"><a href="hotelBookingDetails.aspx?BookId=1"><img src="../images/hotel-img3.jpg" width="100%" alt=""/></a></span>
                <div class="pd-10"><h3 class="text-white">Bibhuti Vihar (jamshedpur)</h3>
                <p>Inner Circle Road, Bistupur, Jamshedpur, Jharkhand, 831001</p>
                <h4>Contact no. 0326 230 0430</h4>
                <a href="hotelBookingDetails.aspx?BookId=1" class="morelnk"><i class="fa fa-angle-right"></i></a>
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
        loadNavigation('hotelBooking', 'glOther', 'Hotel Booking', '', '');

        $('.content-show1').click(function () {
            $('.moreContent1').show();
            $('.content-show1').hide();
        });
        $('.content-show2').click(function () {
            $('.moreContent2').show();
            $('.content-show2').hide();
        });
        $('.content-show3').click(function () {
            $('.moreContent3').show();
            $('.content-show3').hide();
        });

    });

</script>
</html>