<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_HotelBooking_ExtendedHotelBooking" CodeFile="ExtendedHotelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Extend Hotel Booking</title>
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
    <script src="<%=Page.ResolveUrl("~/WebPortal/js/jquery.js")%>" type="text/javascript"
        language="javascript"></script>
    <script src="<%=Page.ResolveUrl("~/WebPortal/js/styleswitch.js")%>" type="text/javascript"></script>
    <script src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap.min.js")%>" type="text/javascript"></script>
    <script src="<%=Page.ResolveUrl("~/WebPortal/js/custom.js")%>" type="text/javascript"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap-datepicker.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap-timepicker.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/jquery.smartmenus.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/styleswitch.js")%>"></script>
    <link href="<%=Page.ResolveUrl("~/WebPortal/css/sm-core-css.css")%>" rel="stylesheet"
        type="text/css" />
    <link href="<%=Page.ResolveUrl("~/WebPortal/css/sm-simple.css")%>" rel="stylesheet"
        type="text/css" />
    <style type="text/css">
        .modal12345
        {
            position: fixed;
            z-index: 999;
            height: 100%;
            width: 100%;
            top: 0;
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
            -moz-opacity: 0.8;
        }
        
        .center
        {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }
        .center img
        {
            height: 128px;
            width: 128px;
        }
    </style>
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnl1">
        <ProgressTemplate>
            <div class="modal12345">
                <div class="center">
                    <b>Processing.....</b>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
   <%--  <ucheader:header ID="header1" runat="server" />--%>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <%--  <ucnavigation:navigation ID="navigation1" runat="server" />--%>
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
                <asp:UpdatePanel runat="server" ID="upnl1">
                    <ContentTemplate>
                        <%--  =========================================  Hotel Information    =================================================================--%>
                        <h3 class="heading-text">
                            Hotel Information</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div>
                                                    <asp:HiddenField ID="hdnBookingID" runat="server" />
                                                    <asp:HiddenField ID="hdnUserID" runat="server" />
                                                    <asp:Literal ID="ltrlHotelName" runat="server"></asp:Literal>
                                                </div>
                                                <div>
                                                    <asp:Literal ID="ltrlAddress" runat="server"></asp:Literal>
                                                </div>
                                            </td>
                                            <td>
                                                Phone No :<asp:Literal ID="ltrlPhoneNo" runat="server"></asp:Literal>
                                            </td>
                                            <td>
                                                Email ID :
                                                <asp:Literal ID="ltrlEmail" runat="server"></asp:Literal>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                        <%--  ========================================= End Hotel Information    =================================================================--%>
                        <%--  =========================================  Booking Information    =================================================================--%>
                        <h3 class="heading-text">
                            Booking Information</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td width="120px">
                                                Check-In Date
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCheckInDate" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Check-Out Date
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCheckOutDate" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                                <div id="viewTable1" class="table-responsive">
                                    <asp:GridView ID="grdRoomDetails" runat="server" class="table table-bordered table-condensed"
                                        AutoGenerateColumns="false">
                                        <RowStyle CssClass="gridrow" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:BoundField HeaderText="Status" DataField="Remarks" />
                                            <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName" />
                                             <asp:BoundField HeaderText="No. of Adult" DataField="NoOfAdult" />
                                              <asp:BoundField HeaderText="No. of Child" DataField="NoOfChild" />
                                            <asp:BoundField HeaderText="No.of Room" HeaderStyle-Width="10%"  DataField="PageSize" />
                                                <asp:BoundField HeaderText="Extra Person Allowed" DataField="AllowedExtraPerson" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="bg-well table-responsive">
                                <div class="form-group">
                                    <label class="col-sm-2 col-xs-3 control-label no-padding-right" for="txtCheckOutDate">
                                        Extend Booking Date</label>
                                    <div class="col-sm-3 col-xs-6">
                                        <span class="colon">:</span>
                                        <div class="input-group">
                                            <asp:TextBox ID="txtEBookingOut" runat="server" CssClass="form-control date-picker"
                                                data-date-format="dd-M-yyyy"></asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>
                                        <span class="requireed">*</span>
                                    </div>
                                    <div class="col-sm-4 col-xs-3">
                                        <asp:LinkButton ID="lnkdetail" CssClass="success" Font-Bold="true" runat="server"
                                            OnClick="lnkdetail_Click" OnClientClick="return validateAvailability();">Check Availability</asp:LinkButton></div>
                                   
                                   
                                    <%--  =========================================  END  Booking and Avalibility Information    =================================================================--%>
                                </div>
                                 <div class="clearfix">
                                    </div>
                                  <div class="col-sm-3 col-xs-12">  <asp:Label ID="lblAvailablity" runat="server" Visible="false"></asp:Label></div>
                            </div>
                            <div class="row" align="right">
                                <asp:HiddenField ID="hdnCheckInDate" runat="server" />
                                  <asp:HiddenField ID="hdnCheckOutDate" runat="server" />
                                <asp:HiddenField ID="hdnExtend" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnReferenceNo" runat="server" />
                                <asp:HiddenField ID="hdnVisitorEmail" runat="server" />
                                <asp:HiddenField ID="hdnVisitorMob" runat="server" />
                                <asp:HiddenField ID="hdnOldBookingRef" runat="server" />
                                <asp:Button ID="btnExtend" CssClass="btn btn-success" runat="server" Text="Extend Booking"
                                    OnClientClick="return validateExtendBooking();" OnClick="btnExtend_Click" />
                            </div>
                        </div>
                        <%--  ========================================= End Booking Information    =================================================================--%>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnExtend" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--  <ucfooter:footer ID="footer1" runat="server" />--%>
    </form>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {
            //            loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        });

        function validateAvailability() {
            if (!BlankTextBox('txtEBookingOut', 'Extend Booking Date')) {
                return false;
            };
//            if (!CompareDateRange('hdnCheckInDate', 'txtEBookingOut', 'Check In Date', 'Extend Booking Date')) {
//                return false;
            //            };
            if (!CompareTwoDateGreater('hdnCheckOutDate', 'txtEBookingOut', 'Check Out Date', 'Extend Booking Date')) {
                return false;
            };
        }

        function validateExtendBooking() {
            if (!BlankTextBox('txtEBookingOut', 'Extend Booking Date')) {
                return false;
            };
//            if (!CompareDateRange('hdnCheckInDate', 'txtEBookingOut', 'Check In Date', 'Extend Booking Date')) {
//                return false;
//            };
            if (!CompareTwoDateGreater('hdnCheckOutDate', 'txtEBookingOut', 'Check Out Date', 'Extend Booking Date')) {
                return false;
            };
            if ($('#hdnExtend').val() == '0') {
                alert('Click on check availability button first');
                return false;
            }
            if (!confirm('Are you sure you want to extend the booking?')) {
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</body>
</html>
