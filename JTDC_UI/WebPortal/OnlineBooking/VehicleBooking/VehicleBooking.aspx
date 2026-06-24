<%@ page language="C#" autoeventwireup="true" inherits="Booking_VehicleBooking" CodeFile="VehicleBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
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
<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
  <ucheader:header ID="header1" runat="server" />
  <!--/header end-->
<%--  <div id="main-slider-in"> <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img"/> </div>--%>
  <div class="clearfix"></div>
  <div class="inner-content pdnone" id="divFirst" runat="server" >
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
              <ul style="margin-top:49px">
              <li><a href="#" title="Edit Booking Details" class="active"><span>Modify Booking</span></a></li>
                <li><a href="#" class="active" title="Preview Details"><span>Preview Details</span></a></li>
                <li><a href="#" title="Payment"><span>Payment</span></a></li>
                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
              </ul>
            </div>
          </div>
        </div>
        <div class="marginb-15"></div>
         <h3 class="heading-text">Visitor Details</h3>
                    <div class="row">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                        <div class="bg-well">
                            <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Visitor Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblVisitorNm" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                            
                        </div>
                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                            Mobile</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                           <asp:Label ID="lblMobile" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                        </div>
                        <div class="clearfix"></div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Email-Id</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblEmail" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                            
                        </div>
                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                            Address</label>
                        <div class="col-sm-2">
                            <span class="colon">:</span>
                           <asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                        </div>
                        <div class="clearfix"></div>
                    </div>
                        </div>
                        </div>
                    </div>
                    <h3 class="heading-text">Booking Details</h3>
                    <div class="row">
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                        <div class="bg-well" style="min-height:262px;">
                           <div class="form-group">
                        <label class="col-sm-4" for="txtEmailId">
                            Location From</label>
                        <div class="col-sm-8">
                            <span class="colon">:</span>
                            <asp:Label ID="lblFrom" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                            
                        </div>
                        <div class="clearfix"></div>
                        </div>
                    <div class="form-group">
                        <label class="col-sm-4" for="ddlAgentName">
                            Location To</label>
                        <div class="col-sm-8">
                            <span class="colon">:</span>
                           <asp:Label ID="lblTo" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                        </div>
                        <div class="clearfix"></div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-4" for="txtEmailId">
                            Pickup Date</label>
                        <div class="col-sm-8">
                            <span class="colon">:</span>
                           <asp:Label ID="lblPickUpDate" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                            
                        </div>
                         <div class="clearfix"></div>
                        </div>
                    <div class="form-group">
                        <label class="col-sm-4" for="ddlAgentName">
                            Pickup Time</label>
                        <div class="col-sm-8">
                            <span class="colon">:</span>
                           <asp:Label ID="lblPickUpTime" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                        </div> 
                        <div class="clearfix"></div>
                           <div class="form-group">
                        <label class="col-sm-4" for="ddlAgentName">
                            Estimated Distance </label>
                        <div class="col-sm-8">
                            <span class="colon">:</span>
                           <asp:Label ID="lblDistance" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label> (In Km)
                        </div>
                        <div class="clearfix"></div>
                    </div>
                        </div>
                    <div class="form-group">
                        <label class="col-sm-4" for="txtEmailId">
                            Estimated Duration </label>
                        <div class="col-sm-8">
                            <span class="colon">:</span>
                           <asp:Label ID="lblDuration" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label> (In Hrs)
                        </div>
                         <div class="clearfix"></div>
                        </div>
                       <%-- Added by Subhahshree--%>
                    <div class="form-group">
                        <label class="col-sm-4" for="txtEmailId">
                           Travel Duration Type </label>
                        <div class="col-sm-8">
                            <span class="colon">:</span>
                              <asp:Label ID="lblTravelDurType" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                            <asp:HiddenField ID="hdnTravelDurType" runat="server" Value="0" />
                        </div>
                         <div class="clearfix"></div>
                        </div>
                   
                        </div>
                    </div>
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                       <%-- <div class="bg-well margnbot0">
                            <div class="form-group">
                            <label class="col-sm-4" for="txtEmailId">
                           Cost</label>
                        <div class="col-sm-8">
                            <span class="colon">:</span>
                           <asp:Label ID="lblCost" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                        </div>
                            <div class="clearfix"></div>
                            </div>
                        </div>--%>
                        <table class="table table-bordered full-table margnbot0">
                                                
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
                                                    <td>
                                                        Discount (<asp:Label ID="lblDixPer" runat="server" Text=" "></asp:Label> <asp:Label ID="lblDiscountIn" runat="server" Text=" "></asp:Label>)
                                                    </td>
                                                    
                                                    <td align="left">
                                                        <asp:Label ID="lblDiscount" runat="server" Text=" "></asp:Label>
                                                        <asp:HiddenField ID="hdnDiscountPer" runat="server" Value="0"/>
                                                    </td>
                                                </tr>
                                              <%--  <tr>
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
                                                        <asp:Label ID="lblPaybleAmt" runat="server"></asp:Label>
                                                    </td>
                                                </tr>--%>
                                                
                                            </table>
                                            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("DESC") %>'></asp:Label>
                                    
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
                    <div class="clearfix"></div>
        
        <div class="pd-10">
       <%-- <asp:Button ID="btnBack" OnClick="btnBack_Click" runat="server" Text="&raquo; Back" CssClass="btn btn-success btn-sm"></asp:Button>--%>
           
          <asp:Button ID="btnNext" OnClick="btnNext_Click" runat="server" Text="Next &raquo;" CssClass="btn btn-success btn-sm"></asp:Button>
         
            <asp:LinkButton ID="lnkBtn" runat="server" CssClass="btn btn-danger btn-sm" 
                onclick="lnkBtn_Click">Cancel</asp:LinkButton>
        <asp:HiddenField ID="hdnBookingId" runat="server" Value="0"/>
<asp:HiddenField ID="hdnType" runat="server" Value="0"/>
            <asp:HiddenField ID="hdnUser" runat="server" Value="0"/>
            <asp:HiddenField ID="hdnUserType" runat="server" Value="0" />
            <asp:HiddenField ID="hdnBookingMode" runat="server" Value="0" />
            
        </div>
      </div>
    </div>
  </div>
  </div>
  <ucfooter:footer ID="footer1" runat="server" />
</form>
</body>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('VehicleBooking', 'glOther', 'Vehicle Booking', '', '');
        // Right-click disable
////        $(document).bind("contextmenu", function (e) {
////            e.preventDefault();
////        });
        //Disable key press F12
        $(document).keydown(function (e) {
            if (e.which === 123) {
                return false;
            }
        });

        window.history.forward();
    });
//    $("#btnNext").click(function (e) {
//        if ((document.getElementById('chk').checked == false)) {
//            alert('Please choose I Agree');
//            $("#chk").focus();
//            return false;
//        }
//     });
</script>
</html>
