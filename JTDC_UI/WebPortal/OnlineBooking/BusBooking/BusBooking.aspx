<%@ page language="C#" autoeventwireup="true" inherits="BookPayment_BusBooking" CodeFile="BusBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <%--<div id="main-slider-in">
        <img src="../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img" />
    </div>--%>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
    <%--<ucnavigation:navigation ID="navigation1" runat="server" />--%>
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container">
                
                <!--/Navigation end-->
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="marginb-15">
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <div class="text-danger pd-10">
                            <p class="text-center">
                                <em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall
                                    be 100 % of the Amount of the period of Booking."</em></p>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <div id="crumbs">
                            <ul>
                                <li><a href="#" class="active" title="Booking Details"><span>Booking Details</span></a></li>
                                <li><a href="#" class="active" title="Preview Details"> <span>Preview Details</span></a></li>
                                <li><a href="#" title="Payment"><span>Payment</span></a></li>
                                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="marginb-15"></div>
                <h3 class="heading-text">User Details</h3>

                <div class="row">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                        <div class="bg-well">
                            <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Name</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblVisitorNm" runat="server" Text=" "></asp:Label>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                            Mobile</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblMobile" runat="server" Text=" "></asp:Label>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Email-Id</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblEmail" runat="server" Text=" "></asp:Label>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                            Address</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblAddress" runat="server" Text=" "></asp:Label>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                        <div class="bg-well">
                            <div class="form-group">
                            <label class="col-sm-4" for="txtEmailId"> Location From</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblFrom" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="ddlAgentName"> Location To</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblTo" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                     <label class="col-sm-4" for="txtEmailId"> Bus Name</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblBusNm" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label> 
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="txtEmailId"> Date Of Journey</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblDateJourny" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label> 
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="txtEmailId"> Departure Time</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="txtDeparture" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="ddlAgentName"> Arrival Time</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="txtArrival" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="ddlAgentName"> Seat Nos</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblNoOfPerson" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>  
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>

                        </div>
                    </div>
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                        <table class="table table-striped table-bordered table-hover full-table ">
                        <tr>
                                                    <th class="adjst-wdth"> Total Fare</th>
                                                    <th align="right" width="125px"><div align="right">(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</div></th>
                                                </tr>
                                               
                                                <tr>
                                                    <td>
                                                        Base Amount
                                                    </td>
                                                    <td align="right">
                                                     <asp:Label ID="lblFare" runat="server" Text=" "></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        Discount (<asp:Label ID="lblDixPer" runat="server" Text=" "></asp:Label> <asp:Label ID="lblDiscountIn" runat="server" Text=" "></asp:Label>)
                                                        
                                                    </td>
                                                    
                                                    <td align="right">
                                                     <asp:HiddenField ID="hdnDiscountPer" runat="server" Value="0"/>
                                                        <asp:Label ID="lblDiscount" runat="server" Text=" "></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        Amount After Discount 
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
                                                    <td>
                                                        Payable Amount 
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblPaybleAmt" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" height="80px"> </td>
                                                </tr>
                                                
                                            </table>
                    </div>
                    <div class="clearfix"></div>
                </div>
                <h3 class="heading-text">Passenger Details</h3>

                 <div class="row">
                    <div class="col-sm-12 col-xs-12 no-padding">
                        <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                                        HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="BookingId">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="55px">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Title" DataField="Title" />
                                            <asp:BoundField HeaderText="Name" DataField="Name" />
                                            <asp:BoundField HeaderText="Age" DataField="Age" HeaderStyle-Width="65px" />
                                        </Columns>
                                    </asp:GridView>
                                    <div>
                    <asp:HiddenField ID="hdnBookingId" runat="server" />
                    <asp:HiddenField ID="hdnType" runat="server" Value="3" />
       <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
        <asp:HiddenField ID="hdnUserType" runat="server" Value="0" />
        <asp:HiddenField ID="hdnSS" runat="server" Value="0" />
                    <asp:Button ID="btnNext" runat="server" Text="Next &raquo;" OnClick="btnNext_Click"
                        CssClass="btn btn-success btn-sm"></asp:Button>
                        <asp:LinkButton ID="lnkBtn" runat="server" CssClass="btn btn-danger btn-sm" 
                onclick="lnkBtn_Click">Cancel</asp:LinkButton>
                    <%--<asp:Button ID="Button2" runat="server" Text="Next &raquo;" PostBackUrl="~/OnlineBooking/printreceipt.aspx" CssClass="btn btn-success btn-sm"></asp:Button>--%>
                </div>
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
    });

</script>
</html>
