<%@ page language="C#" autoeventwireup="true" inherits="Booking_ConfirmationBooking" CodeFile="ConfirmationBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
<meta charset="utf-8">
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>JTDC :: Vehicle Booking</title>
<link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
<link href="../../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form2" runat="server">
  <ucheader:header ID="header1" runat="server" />
  <!--/header end-->
  <%--<div id="main-slider-in"> <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img"/> </div>--%>
  <div class="clearfix"></div>
  <div class="inner-content pdnone" id="divFirst" runat="server">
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
              <li><a href="#" class="active" title="Edit Booking Details"><span>Modify Booking</span></a></li>
                <li><a href="#" class="active" title="Preview Details"><span>Preview Details</span></a></li>
                <li><a href="#" class="active" title="Payment"><span>Payment</span></a></li>
                <li><a href="#" class="active" title="Confirmation"><span>Confirmation</span></a></li>
              </ul>
            </div>
           <a href="javascript:PrintConfmPage();void(0)" id="print-link" title="Click aere to take Print" class="btn btn-sm btn-primary print-linknew">Print <i class="fa fa-print"></i></a>
          </div>
        </div>
        <div class="marginb-15"></div>
        <div class="row">
    <div class="col-sm-8 col-sm-offset-2">
    <div class="bg-info text-center pd-15" >
<p>Thank you for your booking.<br />
Your booking is CONFIRMED with Acknowledgement 
    <asp:Label ID="lblAck" runat="server" Text=" " Font-Bold="true"></asp:Label> and is subject to the booking terms and conditions.
</p>
</div>
    </div>
</div>
        <div id="print-confirmed">
        <div class="row">
        <div class="col-sm-7">
            <h3 class="heading-text">Visitor Details</h3>
        <div class="bg-white addTable table-responsive">
          <div class="bg-white">
            <table style="font-weight:bold" class="table table-bordered table-responsive">
                <tr>
                    <td width="150px">Visitor Name</td>
                    <td width="7px">:</td>
                    <td width="220px"><asp:Label ID="lblVisitorNm" runat="server" Text=" "></asp:Label></td>
                    <td width="100px">Mobile</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblMobile" runat="server" Text=" "></asp:Label></td>
                </tr>
                <tr>
                    <td>Email-Id</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblEmail" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label></td>
                    <td>Address</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label></td>
                </tr>
            </table>
        </div>
        </div>
        <h3 class="heading-text">Booking Details</h3>
        <div class="bg-white addTable table-responsive">
          <div class="bg-white">
          <table style="font-weight:bold" class="table table-bordered table-responsive">
            <tr>
                    <td width="150px">Ticket No/Acknowledgement No</td>
                    <td width="7px">:</td>
                    <td width="220px"><asp:Label ID="lblTkt" runat="server" Text=" " Font-Bold="true"></asp:Label></td>
                    <td width="100px">Distance</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblDistance" runat="server"></asp:Label> (KM)</td>
                </tr>
                <tr>
                    <%--<td>Invoice No</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblInvoice" runat="server" Text=" "></asp:Label></td>--%>
                    <td width="150px">Bill date</td>
                    <td width="7px">:</td>
                    <td width="220px"><asp:Label ID="lblDate" runat="server" Text=" "></asp:Label></td>
                     <td width="100px">Duration</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblDuration" runat="server"></asp:Label> (Hrs)</td>
                </tr>
                <tr>
                    <td>Location From</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label></td>
                    <td>Location To</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblTo" runat="server" Text=" "></asp:Label></td>
                </tr>
                <tr>
                    <td>Pickup Date</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblPickUpDate" runat="server" Text=" "></asp:Label></td>
                    <td>Pickup Time</td>
                    <td width="7px">:</td>
                    <td> <asp:Label ID="lblPickUpTime" runat="server" Text=" "></asp:Label></td>
                </tr>
                <tr>
                    <td>Transaction Message</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblTransactionMessage" runat="server" Text=" "></asp:Label></td>
                    <td>Transaction Reference No.</td>
                    <td width="7px">:</td>
                    <td> <asp:Label ID="lblTransactionRefNo" runat="server" Text=" "></asp:Label></td>
                </tr>
                 <tr>
                    <td>Bank Reference No.</td>
                    <td width="7px">:</td>
                    <td colspan="4"><asp:Label ID="lblBankRefNo" runat="server" Text=" "></asp:Label></td>
                </tr>
            </table>
          </div>
        </div>
        </div>
        <div class="col-sm-5">
        <h3 class="heading-text">Payment Details</h3>
        <div class="bg-white addTable table-responsive">
          <div class="bg-white">
            
            <table class="table table-bordered full-table margnbot0" style="display:none">
                                                
                                                <tr>
                                                    <th class="adjst-wdth"> Payment Amount</th>
                                                    <th align="right" width="100px"><div align="right">(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</div></th>
                                                </tr>
                                               
                                                <tr>
                                                    <td>
                                                        Base Amount
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbltotBill" runat="server" CssClass="control-control red"></asp:Label> 
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border-bottom:none;">
                                                        Discount (<asp:Label ID="lblDixPer" runat="server" Text=" "></asp:Label> <asp:Label ID="lblDiscountIn" runat="server" Text=" "></asp:Label>)
                                                    </td>
                                                    
                                                    <td align="left" style="border-bottom:none;">
                                                        <asp:Label ID="lblDiscount" runat="server" Text=" "></asp:Label>
                                                        <asp:HiddenField ID="hdnDiscountPer" runat="server" Value="0"/>
                                                    </td>
                                                </tr>
                                           <%--     <tr>
                                                    <td>
                                                        After Discount Amount
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblAftrDisAmt" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        Service Tax (<asp:Label ID="lblTaxPer" runat="server" Text=" "></asp:Label> % )
                                                    </td>
                                                    
                                                    <td align="right">
                                                         <asp:Label ID="lblServiceTax" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="font-weight:bold">
                                                        Tot. Payable Amount 
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblAmt" runat="server"></asp:Label>
                                                    </td>
                                                </tr>--%>
                                                
                                            </table>
                                            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("AccountNo") %>'></asp:Label>
                                    
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("ActualPrice") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="100px" />
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Records Found.
                            </div>
                        </EmptyDataTemplate>
                        <HeaderStyle Font-Bold="True" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
        </div>
        </div>
        </div>
        <div class="clearfix"></div>
        </div>
        
         
        

        </div>
              <%--<input type="checkbox" name="checkbox" value="check" id="agree" />
              <span class="text-danger">I have read and agree to the Terms and Conditions and Privacy Poliy</span>--%> 
          
 
        <div>
          <%--<asp:Button ID="btnNext" OnClick="btnNext_Click" runat="server" Text="Next &raquo;" CssClass="btn btn-success btn-sm"></asp:Button>--%>
        <asp:HiddenField ID="hdnBookingId" runat="server" Value="0"/>
            <asp:HiddenField ID="hdnUser" runat="server" Value="0"/>
             <asp:HiddenField ID="hdnNewBookingId" runat="server" Value="0" />
        </div>
      </div>
    </div>
  </div>
  <ucfooter:footer ID="footer1" runat="server" />
</form>
</body>

<script src="../js/custom-print.js" type="text/javascript"></script>
<script type="text/javascript" src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />

<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('VehicleBooking', 'glOther', 'Vehicle Booking', '', '');
        printHeader = "Confirmation Receipt for Vehicle Booking"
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
    });
   

</script>
</html>
