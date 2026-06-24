<%@ Page Language="C#" AutoEventWireup="true" CodeFile="hotelBookingDetails.aspx.cs" Inherits="Hotel_hotelBookingDetails" %>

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
<%--  <div class="orange-sec">
    <div class="container">
  <ucnavigation:navigation ID="navigation" runat="server" />
  <!--/Navigation end--> 
      <a href="javascript:void();" onClick="goBack();" class="knowmore-lnk screenReader" title="Previous"><i class="fa fa-angle-left"></i></a>
      <div class="text-center">
        <h2><span id="pageTitleid"></span></h2>
      </div>
      <p class="text-center screenReader">Tourism means exactly what it should for those who love to travel relatively undisturbed natural areas, jharkhand is a destination par excellence. With its natural bounties unspoiled the region always attract the tourist. And its habitants welcome them with the heartly laughter as the bubbling of their waterfall. Tourism is certainly not merely passing through an area. It involves studying appreciating, enjoying , flora and fauna the existing culture of the original inhabitants of the area. Jharkhand is a rare state that offers a tourist all these and much more together they make the state dream destination for tourist irrespective of their particular interest.</p>
    </div>
  </div>--%>
  <div class="bg-ltgary pd-35">
    <div class="container hoteldetails">
    <ucnavigation:navigation ID="navigation" runat="server" />
  <!--/Navigation end--> 
      <a href="javascript:void();" onClick="goBack();" class="knowmore-lnk screenReader" title="Previous"><i class="fa fa-angle-left"></i></a>
      <div class="text-center hdr-bg">
        <h2><span id="pageTitleid"></span></h2>
      </div>
    <div class="clearfix"></div>
      <div class="row">
        <div class="col-sm-4">
          <div class="marginb-25"></div>
          <div id="rightDisplay">
				<img src="../images/hotel-img1.jpg" id="currentImg" class="img-thumbnail marginb-25" alt="hotel-img1" title="hotel-img1" />
			</div>
          <div class="rating">
          <i class="fa star fa-star active" data-val="1"></i>
          <i class="fa star fa-star active"  data-val="2"></i>
          <i class="fa star fa-star active" data-val="3"></i>
          <i class="fa star fa-star-o" data-val="4"></i>
          <i class="fa star fa-star-o" data-val="5"></i>
          </div>
          <!--<div class="ratingText">Click to rate</div>
          <div class="clearfix marginb-10"></div>-->
          <div class="pdl-50 pull-left"><a href="shareReview.aspx" class="text-info" title="Share Experience">Share Review</a></div>
        </div>
        <div class="col-sm-5">
          <h3 class="screenReader">Bibhuti Vihar (Jamshedpur)</h3>
          <div class="row marginb-10"> 
            <!-- Nav tabs -->
            <ul class="nav nav-tabs" role="tablist">
              <li role="presentation" class="active"><a href="#images-hd" aria-controls="home" role="tab" data-toggle="tab">Images</a></li>
              <li role="presentation"><a href="#video-hd" aria-controls="video" role="tab" data-toggle="tab">Videos</a></li>
            </ul>
            <!-- Tab panes -->
            <div class="tab-content">
              <div role="tabpanel" class="tab-pane active" id="images-hd">
                <div class="col-sm-3"><a href="#"><img src="../images/hotel-img/hotel-interior1.jpg" class="img-thumbnail thumb-img" width="100%" alt=""/></a></div>
                <div class="col-sm-3"><a href="#"><img src="../images/hotel-img/hotel-interior2.jpg" class="img-thumbnail thumb-img" width="100%" alt=""/></a></div>
                <div class="col-sm-3"><a href="#"><img src="../images/hotel-img/hotel-interior3.jpg" class="img-thumbnail thumb-img" width="100%" alt=""/></a></div>
                <div class="col-sm-3"><a href="#"><img src="../images/hotel-img/hotel-interior4.jpg" class="img-thumbnail thumb-img" width="100%" alt=""/></a></div>
              </div>
              <div role="tabpanel" class="tab-pane" id="video-hd">
                <div class="col-sm-3"><a href="#"><img src="../images/hotel-img/hotel-interior2.jpg" class="img-thumbnail thumb-img" width="100%" alt=""/></a></div>
                <div class="col-sm-3"><a href="#"><img src="../images/hotel-img/hotel-interior3.jpg" class="img-thumbnail thumb-img" width="100%" alt=""/></a></div>
                <div class="col-sm-3"><a href="#"><img src="../images/hotel-img/hotel-interior4.jpg" class="img-thumbnail thumb-img" width="100%" alt=""/></a></div>
              </div>
            </div>
          </div>
          <p>Tourism means exactly what it should for those who love to travel relatively undisturbed natural areas, jharkhand is a destination par excellence. With its natural bounties unspoiled the region always attract the tourist. </p>
          <div class="text-left marginb-25"> <a href="#" class="btn btn-success btn-md" data-toggle="modal" data-target=".bs-example-modal-lg1"><i class="fa fa-list-alt"></i> Check Availability</a>
          <a href="../Login.aspx" class="btn btn-info btn-md"><i class="fa fa-check"></i> Book Now</a>
          <a href="#" class="btn btn-warning btn-md" data-toggle="modal" data-target="#myModal"><i class="fa fa-inr"></i> Tariff</a> </div>
        </div>
        <div class="col-sm-3 ">
          <h3>Customer Review</h3>
          <div class="itemdiv dialogdiv">
            <div class="user"> <img src="../images/user.jpg" alt=""> </div>
            <div class="body">
              <div class="name">Satyendra Mishra </div>
              <div class="text">	
this web site is a good source of information @ jhk tourism. pls update it regularly...</div>
<a href="javascript:void(0)" data-val="collapse1" class="btn btn-info btn-xs pull-right view-exprienc-btn"><i class="fa fa-arrow-down"></i></a>
<div class="clearfix"></div>
                <div id="collapse1" class="alter-colm" style="display:none">
                  <div class="bot-bordr-ltgray pd-5"></div>
                  <div class="row pd-10">
                    <div class="col-sm-12">
                      <div class="clearfix"></div>
                      <p>this web site is a good source of information @ jhk tourism. pls update it regularly. post recent activities also so that media people could also benefit from it. regular press releases must be posted here</p>
                    </div>
                  </div>
                </div>
            </div>
          </div>
          <div class="itemdiv dialogdiv">
            <div class="user"> <img src="../images/user.jpg" alt=""> </div>
            <div class="body">
              <div class="name">Satyendra Mishra </div>
              <div class="text">Hi, I am Sweta originally belong to Jharkhand. Currently I am working In Delhi in a travel company handling tours department...</div>
              <a href="javascript:void(0)" data-val="collapse2" class="btn btn-info btn-xs pull-right view-exprienc-btn"><i class="fa fa-arrow-down"></i></a>
              <div class="clearfix"></div>
                <div id="collapse2" class="alter-colm" style="display:none">
                  <div class="bot-bordr-ltgray pd-5"></div>
                  <div class="row pd-10">
                    <div class="col-sm-12">
                      <div class="clearfix"></div>
                      <p>Hi, I am Sweta originally belong to Jharkhand. Currently I am working In Delhi in a travel company handling tours department. I really want to promote my State in terms of tourism so that people can be aware of this state and also some employment can be generated through tourism among the local people. I see that there is good movement of tourist in Bihar specially Buddhist/ however in case if we can develop together some exciting packages as excursions or diversion tours we can target a good number of Indian as well as foreign tourist in our state. Do Contact or write me as I will be very obliged if by any ways I can do something for my state and the local people here. Dependably yours Sweta Sinha</p>
                    </div>
                  </div>
                </div>
            </div>
          </div>
           
          <div class="text-right"><a href="shareReview.aspx">Know More <i class="fa fa-angle-right"></i></a></div>
        </div>
      </div>
      <div class="row">
        <div class="col-sm-6">
          <h3 class="bot-bordr-gray pdb-10">Description :</h3>
          <p>This elegant hotel equipped with a mini conference hall, well designed rooms both air-conditioned and non-air-conditioned and a full-fledged bar and restaurant Preethi Classic which serving excellent cuisine of all types, Goan, Chinese, Continental. The restaurant has air-conditioned as well as non-air-conditioned areas. </p>
<p>Souvenir caps, jute bags, t-shirts handicraft items and miniature liquor bottles – in short a survival kit for a Goan holiday, are on sale at the Residency.</p>

          <div class="row">
            <div class="col-sm-4"><a href="#"><img src="../images/hotel-img/hotel-interior1.jpg" class="img-thumbnail" width="100%" alt=""/></a></div>
            <div class="col-sm-4"><a href="#"><img src="../images/hotel-img/hotel-interior2.jpg" class="img-thumbnail" width="100%" alt=""/></a></div>
            <div class="col-sm-4"><a href="#"><img src="../images/hotel-img/hotel-interior3.jpg" class="img-thumbnail" width="100%" alt=""/></a></div>
          </div>
        </div>
        <div class="col-sm-6">
          <h3 class="bot-bordr-gray pdb-10">Facilities :</h3>
          <ul class="list-item">
            <li> Tavern Restaurant Lounge Bar and Verandah </li>
            <li>Garden Cafe Al Fresco </li>
            <li>All rooms with Kings Size Beds</li>
            <li> AC - Satellite 42 “ Flat Screen TV </li>
            <li>Coffee Maker </li>
            <li>Electronic safe </li>
            <li>Free Wifi Internet access in all rooms and public areas </li>
            <li>Coast cruising- River fishing </li>
            <li>Trips and Picnics can be organized on the surrounding beaches </li>
            <li>Hotel transport is available at all times </li>
            <li>Doctor on call. </li>
          </ul>
        </div>
      </div>
      <div class="row">
        <div class="col-sm-6">
          <h3 class="bot-bordr-gray pdb-10">Restaurant and Bar :</h3>
          <p><strong>Garden Cafe (Al fresco)</strong></p>
          All Day Café serving Goan, Indian and Continental snacks, delicatessen and pastry
          <p><strong>24 Seats Beautiful view over the Bay of Tiracol river</strong></p>
          <strong>Opening Hours:</strong> 10:00 am till 7:00 pm
          Closed in Monsoon from june till October
          <p><strong>Tavern - Restaurant, Lounge , Bar & Verandah</strong></p>
          Enjoy a beautiful meal in a sophisticated and relaxed setting, a casual bite or a drink at the bar. The Fort Tiracol “Tavern” offers seasonal tasting and fixed price menu in the evening, with an a la carte menu for lunch and dinner featuring Goan, Indian and Continental cuisine.
          <p><strong>16 seats in the dining room and bar</strong></p>
          <p><strong>24 seats on the veranda overlooking Tiracol river and the historical courtyard and church</strong></p>
          <p><strong>Opening Hours: All Year</strong></p>
          <strong>Breakfast</strong> - 07:00 am till 11:00 am<br>
          <strong>Lunch</strong> - 12: 00 pm till 04:30 pm<br>
          <strong>Dinner</strong> - 07:00 pm till 10:30 pm<br>
          <strong>Tavern Bar</strong> - 11:00am till 11:30<br>
          <br>
          <p><strong>From 1st November till 15th, April the “ Tavern” is opening it’s doors for a unique culinary restaurant experience by our signature Chef’s.</strong></p>
        </div>
        <div class="col-sm-6 ">
          <h3 class="bot-bordr-gray pdb-10">Seasonal Offer :</h3>
          <div class="row">
            <div class="col-md-10 col-md-offset-1 col-sm-12">
              <div class="bg-white offerbox">
                <div class=" pd-20 ">
                  <div class="offer" > Flat 20% off*
                    <div class="circle"><img src="../images/hotelicon-black.png" width="41" alt=""/></div>
                  </div>
                  <div class="clearfix"></div>
                  <p class="text-center text-danger"><strong>on hotel bookings at <br>
                    www.jtdc.com/bookhotel</strong></p>
                  <p >
                  <h4 class="text-center text-warning"><strong>(Minimum booking of Rs. 2000/-)</strong></h4>
                  </p>
                  <p>&nbsp;</p>
                  <div class="row">
                    <div class="col-sm-4 col-sm-offset-2"><img src="../images/hotel-img/hotel-interior1.jpg" width="100%" class="img-thumbnail" alt=""/></div>
                    <div class="col-sm-4"><img src="../images/hotel-img/hotel-interior1.jpg" width="100%" class="img-thumbnail" alt=""/></div>
                  </div>
                </div>
                <div class="bg-gray pd-10 text-right"><a href="#" class="btn btn-danger">book Now</a></div>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div class="row">
        <div class="col-sm-12">
          <h3 class="bot-bordr-gray pdb-10">Tariff :</h3>
          <p>Room Tariff (incl. breakfast and taxes)</p>
          <h4>Soft Opening Promotion Rate</h4>
          <table border="0" cellspacing="0" cellpadding="0" class="table table-bordered bg-white" >
            <tr>
              <td>Period </td>
              <td>Luxury Suite </td>
              <td>Individual designed Deluxe Rooms </td>
            </tr>
            <tr>
              <td>7- Jul to 12-Aug </td>
              <td> ---- </td>
              <td>3000 </td>
            </tr>
          </table>
          <h4>Room Tariff ( incl. breakfast and 3 course dinner plus applicable taxes)</h4>
          <table border="0" cellspacing="0" cellpadding="0" class="table table-bordered bg-white" >
            <tr>
              <th>Period</th>
              <th>Luxury Suite</th>
              <th>Individual designed Deluxe Rooms</th>
            </tr>
            <tr>
              <td>13-Aug to 30-Sept</td>
              <td>11000</td>
              <td>7000</td>
            </tr>
            <tr>
              <td>01-Oct to 19-Dec</td>
              <td>15000</td>
              <td>11000</td>
            </tr>
            <tr>
              <td>20-Dec to 10-Jan</td>
              <td>20000</td>
              <td>15000</td>
            </tr>
            <tr>
              <td>11-Jan to 30-Apr</td>
              <td>15000</td>
              <td>11000</td>
            </tr>
            <tr>
              <td><b>Extra Bed</b></td>
              <td><b>5000</b></td>
              <td><b>not avaialable</b></td>
            </tr>
          </table>
        </div>
        <h3 class="bot-bordr-gray pdb-10">Address :</h3>
        <div class="row">
          <div class="col-sm-7">
            <div class="detailstble">
              <table border="0" cellspacing="0" cellpadding="0" >
                <tbody>
                  <tr>
                    <td valign="top">Address</td>
                    <td width="20" align="center" valign="top">:</td>
                    <td>Ground Floor, Engineer's Hostel - I, Near Golchakkar, Dhurwa, Ranchi, Jharkhand.</td>
                  </tr>
                  <tr>
                    <td valign="top">Phone</td>
                    <td align="center" valign="top">:</td>
                    <td>0651-2441042</td>
                  </tr>
                  <tr>
                    <td valign="top">Fax</td>
                    <td align="center" valign="top">:</td>
                    <td>0651-2401040</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
          <div class="col-sm-5">
            <iframe src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3630.837524398089!2d86.68652771499559!3d24.49108578422948!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x39f116270020ff91%3A0x8ba7685e450d8c32!2sJharkhand+Tourism+Office!5e0!3m2!1sen!2sin!4v1448705981437" width="100%" height="150" frameborder="0" style="border:0" allowfullscreen></iframe>
          </div>
        </div>
      </div>
    </div>
  </div>
</div>
<ucfooter:footer ID="footer" runat="server" />



<!-- Modal 1 -->
<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Tariff</h4>
      </div>
      <div class="modal-body">
        <table cellspacing="0" cellpadding="0" class="table table-bordered table-striped">
            <tr>
              <th>Type</th>
              <th>Room</th>
              <th>Double</th>
              <th>Single</th>
              <th>Extra Person</th>
            </tr>
            <tr>
              <td>A.C.</td>
              <td>8</td>
              <td>1300</td>
              <td>1100</td>
              <td>400</td>
            </tr>
            <tr>
              <td>Non A.C.</td>
              <td>4</td>
              <td>1100</td>
              <td>900</td>
              <td>400</td>
            </tr>
        </table>
        <p><strong>Note :</strong> Applicable Taxes extra as per Govt. order at the time of Check out.</p> 
         <p>Tariff is subject to change without any notice </p>
                                                
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>

<!-- Modal 2 -->
<div class="modal fade bs-example-modal-lg1" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel">
    <div class="modal-dialog modal-lg">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Check Availability</h4>
      </div>
      <div class="modal-body">
             <div class="sec-box searchbox no-border">
        <table border="0" cellspacing="0" cellpadding="0">
  <tbody>
    <tr>
      <td>Check In</td>
      <td><div class="input-group" style="width:100%">
      <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy" ></asp:TextBox>
      <span class="input-group-addon"> <i class="fa fa-calendar"></i> </span> </div></td>
      <td width="10"></td>
      <td>Check Out</td>
      <td><div class="input-group" style="width:100%">
      <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy" ></asp:TextBox>
      <span class="input-group-addon"> <i class="fa fa-calendar"></i> </span> </div></td>
      <td width="10"></td>
      <td width="10"></td>
      <td><asp:Button ID="Button1" runat="server" CssClass="btn btn-success btn-sm" Text="Show"></asp:Button> </td>
    </tr>
  </tbody>
</table>
 
            </div>

        <table cellspacing="0" cellpadding="0" class="table table-bordered table-striped">
            <tr>
              <th>Type</th>
              <th>Room</th>
              <th>Double</th>
              <th>Single</th>
              <th>Extra Person</th>
              <th>Available Room</th>
              <th>&nbsp;</th>
            </tr>
            <tr>
              <td>A.C.</td>
              <td>8</td>
              <td>1300</td>
              <td>1100</td>
              <td>400</td>
              <td>300</td>
              <td><asp:Button ID="Button2" runat="server" CssClass="btn btn-success btn-sm" Text="Book Now"></asp:Button> </td>
            </tr>
            <tr>
              <td>Non A.C.</td>
              <td>4</td>
              <td>1100</td>
              <td>900</td>
              <td>400</td>
              <td>400</td>
              <td><asp:Button ID="Button3" runat="server" CssClass="btn btn-success btn-sm" Text="Book Now"></asp:Button></td>
            </tr>
            <tr>
              <td>AC Deluxe</td>
              <td>2</td>
              <td>500</td>
              <td>300</td>
              <td>100</td>
              <td>0</td>
              <td><span class="label label-danger">Not Available</span></td>
            </tr>
        </table>
        
        <p><strong>Note :</strong> Applicable Taxes extra as per Govt. order at the time of Check out.</p> 
         <p>Tariff is subject to change without any notice </p>
         
         <script type="text/javascript" language="javascript">

             $('.date-picker').datepicker({
                 autoclose: true,
                 todayHighlight: true
             });
</script>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
</form>
</body>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('hotelBookingDetails', 'glOther', 'Hotel Booking', '', '');


        $('.thumb-img').mouseover(function () {
            var curSrc = $(this).attr('src');
            $('#currentImg').attr('src', curSrc);
        });
		
$('.view-exprienc-btn').click(function () {
            $(this).find('.view-exprienc-dtls').slideToggle();
        });

        $('.view-exprienc-btn').click(function () {
            var collapse_content_selector = $(this).attr('data-val');
            $('#' + collapse_content_selector).slideToggle();
        });	
    });

        
</script>
</html>