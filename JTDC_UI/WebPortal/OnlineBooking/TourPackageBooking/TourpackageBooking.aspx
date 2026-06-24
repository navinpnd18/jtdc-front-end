<%@ page language="C#" autoeventwireup="true" inherits="TourpackageBooking" CodeFile="TourpackageBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
    <link href="../../css/jquery.fancybox.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
    <script src="../../js/jquery.scrollbox.js"></script>
    <script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
    <link href="../../css/bootstrap-timepicker.css" type="text/css" rel="stylesheet" />
    <link href="../../js/bootstrap-timepicker.min.js" type="text/javascript" />
</head>
<body>
    <form id="form2" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <!--<div id="main-slider-in">
        <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img" />
    </div>-->
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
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
                                        <li><a href="#" title="Booking Details" class="active"><span>Booking Details</span></a></li>
                                        <li><a href="#" title="Preview" class="active"><span>Preview</span></a></li>
                                        <li><a href="#" title="Make Payment"><span>Make Payment</span></a></li>
                                        <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                        <div class="marginb-15">
                        </div>
                        <h3 class="heading-text">
                            Primary Guest Details</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Guest Name</label>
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
                                        <div class="clearfix">
                                        </div>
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
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Identity Type</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblIdentityNM" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                            <asp:HiddenField ID="hdnIdentId" runat="server" />
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                            Identity No</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblIdentity" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <%--<div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            No of Adult</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblAdult" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                            No of Child</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblChild" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>--%>
                                </div>
                            </div>
                        </div>
                        <h3 class="heading-text">
                            Booking Details</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Package Name</label>
                                        <div class="col-sm-5">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblPackageName" runat="server" Text="Label" CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <label class="col-sm-2" for="txtEmailId">
                                            Booking Date</label>
                                        <div class="col-sm-2">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblbkgdt" runat="server" Text="Label" CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            PickUp Point</label>
                                        <div class="col-sm-5">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblPick" runat="server" Text="Label" CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                            </div>
                        </div>
                        <h3 class="heading-text">
                            Accomodation Details</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <asp:GridView ID="grvAccomm" runat="server" class="table table-striped table-bordered table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="intRoomType,intHotelName">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                                <asp:HiddenField ID="hdnRmId" runat="server" Value='<%#Eval("intRoomType") %>' />
                                                <asp:HiddenField ID="hdnHtlId" runat="server" Value='<%#Eval("intHotelName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
                                        <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
                                        <asp:BoundField DataField="intNoOfNight" HeaderText="No. of Night" />
                                        <asp:BoundField DataField="intNoOfDays" HeaderText="No. of Days" />
                                        <asp:TemplateField HeaderText="Sl#">
                                            <HeaderTemplate>
                                                Room Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblroomprc" runat="server" Text='<%#Eval("dcmRoomPrice") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <HeaderTemplate>
                                                Ext Pax Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblextprc" runat="server" Text='<%#Eval("dcmExtPaxPrice") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <%-- <h3 class="heading-text">
                    Price Details</h3>
                <div class="row">
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">--%>
                        <h3 class="heading-text" id="hVehicle" runat="server">
                            Vehicle Details
                        </h3>
                        <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover"
                            AutoGenerateColumns="false" DataKeyNames="intPriceId">
                            <Columns>
                                <asp:TemplateField HeaderText="Sl#">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="vchCategoryName" HeaderText="Vehicle Name" />
                                <asp:TemplateField HeaderText="Sl#">
                                    <HeaderTemplate>
                                        Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblprc" runat="server" Text='<%#Eval("vchPrice") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="intSeatNo" HeaderText="Total Seat No" />
                                <asp:BoundField DataField="intBackSeatNo" HeaderText="Back Seat No" />
                                <%--<asp:BoundField DataField="vchPrice" HeaderText="Price " />--%>
                            </Columns>
                        </asp:GridView>
                        <%--</div>--%>
                        <h3 class="heading-text">
                            Price Detail</h3>
                        <asp:GridView ID="grdPrice" runat="server" class="table table-bordered table-condensed"
                            AutoGenerateColumns="false" DataKeyNames="intTourPackageId">
                            <Columns>
                                <asp:TemplateField HeaderText="Sl#">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="vchCategory" HeaderText="Vehicle" />
                                <asp:BoundField DataField="intSeatNo" HeaderText="Total Seat" />
                                <asp:TemplateField HeaderText="Bus Seat No(s)">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSeatNO" runat="server" Text='<%#Eval("intNoOfNight") %>'></asp:Label>
                                        <asp:HiddenField ID="hdnPriceId" runat="server" Value='<%#Eval("intpriceid") %>' />
                                        <asp:HiddenField ID="hdnCatid" runat="server" Value='<%#Eval("intCategory") %>' />
                                        <asp:HiddenField ID="hdnVehclePrc" runat="server" Value='<%#Eval("decvehiclePrc") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="intAdult" HeaderText="Adult" />
                                <asp:BoundField DataField="intChild" HeaderText="Child" />
                                <asp:BoundField DataField="intExtPax" HeaderText="Extra Pax" />
                                <asp:BoundField DataField="intRoomNo" HeaderText="Room" />
                            </Columns>
                        </asp:GridView>
                        <div runat="server" id="divGst">
                            <h3 class="heading-text">
                                GST Number for this booking (optional)</h3>
                            <div class="row">
                                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                    <div class="bg-well">
                                        <div class="form-group">
                                            <label class="col-sm-2" for="txtEmailId">
                                                Name</label>
                                            <div class="col-sm-3">
                                                <span class="colon">:</span>
                                                <asp:Label ID="lblReceiverName" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                                Address</label>
                                            <div class="col-sm-3">
                                                <span class="colon">:</span>
                                                <asp:Label ID="lblReceAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                            </div>
                                            <div class="clearfix">
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2" for="txtEmailId">
                                                State</label>
                                            <div class="col-sm-3">
                                                <span class="colon">:</span>
                                                <asp:Label ID="lblState" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                                State Code</label>
                                            <div class="col-sm-3">
                                                <span class="colon">:</span>
                                                <asp:Label ID="lblReceivStateCode" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                            </div>
                                            <div class="clearfix">
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2" for="txtEmailId">
                                                GSTIN</label>
                                            <div class="col-sm-3">
                                                <span class="colon">:</span>
                                                <asp:Label ID="lblGSTIN" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                                <asp:HiddenField ID="hdnRecvStateId" Value="0" runat="server" />
                                            </div>
                                            <div class="clearfix">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        <div class="clearfix">
                            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                HeaderStyle-CssClass="GVHeader">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            Payment Detail
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("vchInvoiceNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("numbaseAmt") %>'></asp:Label>
                                        </ItemTemplate>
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
                </ContentTemplate>
            </asp:UpdatePanel>
            <div class="pd-10">
                <div>
                    <asp:Button ID="btnBack" OnClick="btnBack_Click" runat="server" Text="&laquo; Back"
                        CssClass="btn btn-success btn-sm" OnClientClick="return validate()" Visible="False">
                    </asp:Button>
                    <asp:Button ID="btnNext" runat="server" Text="Next &raquo;" CssClass="btn btn-success btn-sm"
                        OnClick="btnNext_Click"></asp:Button>
                    <%-- <asp:LinkButton ID="lnkBtn" runat="server" CssClass="btn btn-danger btn-sm" 
                onclick="lnkBtn_Click">Cancel</asp:LinkButton>--%>
                    <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnLevelDetlId" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnUserId" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnTourPkgId" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnPickUp" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnBookingdt" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnvchTypeId" runat="server" />
                    <asp:HiddenField ID="hdnPriceID" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnExtraPrice" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnNoofAdult" Value="0" runat="server" />
                    <asp:HiddenField ID="hdnNoofChild" Value="0" runat="server" />
                    <asp:HiddenField ID="hdnGst" Value="0" runat="server" />
                    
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
    function validate() {
        if (!confirm('Are you sure want to Back?')) {
            return false;
        }
        else {
            return true;
        }
    }
    $('document').ready(function () {
        loadNavigation('TourpackageBooking', 'glOther', 'Tour Package', '', '');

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
