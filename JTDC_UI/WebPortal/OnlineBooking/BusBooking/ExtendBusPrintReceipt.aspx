<%@ page title="" language="C#" autoeventwireup="true" inherits="OnlineBooking_ExtendBusPrintReceipt" CodeFile="ExtendBusPrintReceipt.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
<meta charset="utf-8">
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
<link href="../../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form2" runat="server">
  <%--<ucheader:header ID="header1" runat="server" />--%>
  <!--/header end-->
  <%--<div id="main-slider-in"> <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img"/> </div>--%>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
  <ucnavigation:navigation ID="navigation1" runat="server" />
    <div class="bg-ltgary pd-35">
      <div class="container tourpkg-container">
        
        <!--/Navigation end-->
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <div class="marginb-15"></div>
                <%--<div class="row">
          <div class="col-sm-12">
            <div class="text-danger pd-10">
              <p class="text-center"><em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall be 100 % of the Amount of the period of Booking."</em></p>
            </div>
          </div>
        </div>--%>
        <div class="row">
          <div class="col-sm-12">
            <div id="crumbs">
              <ul>
              <li><a href="#" class="active" title="Booking Details"><span>Booking Details</span></a></li>
                <li><a href="#" class="active" title="Preview Details" ><span>Preview Details</span></a></li>
                <li><a href="#" class="active" title="Payment"><span>Payment</span></a></li>
                <li><a href="#" class="active" title="Confirmation"><span>Confirmation</span></a></li>
             </ul>
            </div>
          </div>
        </div>
        <div class="marginb-15"></div>


<div class="row">
    <div class="col-sm-8 col-sm-offset-2">
    <div class="bg-info text-center pd-15" >
<p>Thank you for your booking.<br />
Your Extended booking is CONFIRMED with Acknowledgement 
    <asp:Label ID="lblAck" runat="server" Text=" " Font-Bold="true"></asp:Label> and is subject to the booking terms and conditions.</p>
</div>
    </div>
    <div class="col-sm-2"><a href="javascript:PrintConfmPage();void(0)" id="print-link" title="Click aere to take Print" class="btn btn-lg btn-primary print-link">Print <i class="fa fa-print"></i></a></div>
          <div class="clearfix"></div>
</div>
<div class="pd-10"></div>
 <div id="print-confirmed">
 <h3 class="heading-text">User Details</h3>
 <div class="bg-white addTable table-responsive">
 <div class="bg-white">
            <table class="table table-striped table-bordered table-hover table-responsive">
              <tr>
                <td width="25%"> Name</td>
                <td width="25%"> <asp:Label ID="lblVisitorNm" runat="server" Text=" "></asp:Label> </td>
                <td width="25%"> Mobile </td>
                <td> <asp:Label ID="lblMobile" runat="server" Text=" "></asp:Label> </td>
                </tr>
                <tr>
                <td>Address</td>
                <td> <asp:Label ID="lblAddress" runat="server" Text=" "></asp:Label> </td>
                 <td>Email-Id</td>
                <td><asp:Label ID="lblEmail" runat="server" Text=" "></asp:Label></td>
              </tr>
            </table>
          </div>

          <h3 class="heading-text">Booking Details</h3>
          <div class="bg-white">
          <table class="table table-striped table-bordered table-hover table-responsive">
            <tr>
                <td width="25%">Location From</td>
                <td width="25%"><asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label></td>
                <td width="25%">Location To</td>
                <td><asp:Label ID="lblTo" runat="server" Text=" "></asp:Label> </td>
            </tr>
            <tr>
                <td>Bus Name </td>
                <td><asp:Label ID="lblBusNm" runat="server" Text=" "></asp:Label>  </td>
                <td>Date Of Journey </td>
                <td><asp:Label ID="lblDateJourny" runat="server" Text=" "></asp:Label> </td>
            </tr>
             <tr>
                <td>Departure Time </td>
                <td><asp:Label ID="txtDeparture" runat="server" Text=" "></asp:Label>  </td>
                <td>Arrival Time </td>
                <td><asp:Label ID="txtArrival" runat="server" Text=" "></asp:Label> </td>
            </tr>
             <tr>
                <td>Seat Nos </td>
                <td><asp:Label ID="lblNoOfPerson" runat="server" Text=" "></asp:Label> </td>
                <td>Invoice No. </td>
                <td><asp:Label ID="lblInvoice" runat="server" Text=" "></asp:Label> </td>
            </tr>
             <tr>
                <td>Payable Amount  </td>
                <td><asp:Label ID="lblFare" runat="server" Text=" "></asp:Label> </td>
                <td>Ticket No. </td>
                <td><asp:Label ID="lblTkt" runat="server" Text=" "></asp:Label> </td>
            </tr>
          </table>
          </div>
          <h3 class="heading-text">Passenger Details</h3>
          <div class="bg-white">
          <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                                        HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="BookingId">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Title" DataField="Title" />
                                            <asp:BoundField HeaderText="Name" DataField="Name" />
                                            <asp:BoundField HeaderText="Age" DataField="Age" />
                                        </Columns>
                                    </asp:GridView>
              <asp:HiddenField ID="hdnOldTicketNo" runat="server" />
          </div>

</div>

                    
 </div>


          </div>
          </div>
          </div>

  <%--<ucfooter:footer ID="footer1" runat="server" />--%>
</form>
</body>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script src="../../js/custom-print.js" type="text/javascript"></script>
<script src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('BusBook', 'glOther', 'Bus Booking', '', '');
        // Right-click disable
        $(document).bind("contextmenu", function (e) {
            e.preventDefault();
        });
        //Disable key press F12
        $(document).keydown(function (e) {
            if (e.which === 123) {
                return false;
            }
        });
        window.history.forward();
        printHeader = "Confirmation Receipt for Bus Booking"
    });


    $('.date-picker').datepicker({
        autoclose: true,
        todayHighlight: true
    });

</script>
</html>
