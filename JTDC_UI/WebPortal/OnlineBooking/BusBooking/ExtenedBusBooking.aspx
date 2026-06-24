<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_BusBooking_ExtenedBusBooking" CodeFile="ExtenedBusBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Extended Bus Booking</title>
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
    <%--<asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnl1">
        <ProgressTemplate>
            <div class="modal12345">
                <div class="center">
                    <b>Processing.....</b>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>--%>
    <%--<ucheader:header ID="header1" runat="server" />--%>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <ucnavigation:navigation ID="navigation1" runat="server" />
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
                        
                        <%--  =========================================  Booking Information    =================================================================--%>
                        <h3 class="heading-text">
                            Booking Information</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td width="120px">
                                                Location From
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblFrom" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Location To
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTo" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Bus Name
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBusName" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Date Of Journey
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBookingDate" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Departure Time
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDepature" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Arrival Time
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblArrival" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Seat Nos
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblSeatNo" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Invoice No.
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblInvoice" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Paid Amount
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPaymentAmt" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Ticket No.
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTktNo" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                                
                            </div>
                             <h3 class="heading-text">
                                Extended Booking Information</h3>
                            <div class="row">
                                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <tbody>
                                            <tr>
                                                <td width="120px">
                                                    Extended Booking Date
                                                </td>
                                                <td width="8px">
                                                    :
                                                </td>
                                                <td>
                                                    <div class="col-sm-3">
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtPickupDate" runat="server" CssClass="form-control date-picker"
                                                                data-date-format="dd-M-yyyy"></asp:TextBox>
                                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                                        </div>
                                                    </div>
                                                    <div id="divMsg" runat="server" class="col-sm-3" style="font-weight:bold">
                                                        <asp:Label ID="lblMsg" runat="server" Text=" "></asp:Label></div>
                                                </td>
                                                <td>
                                                <asp:Button ID="btnCheck" CssClass="btn btn-success" runat="server" 
                                    Text="Check Availabilities" onclick="btnCheck_Click"/>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="row" align="right">
                                <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" 
                                    Text="Extend Booking" onclick="btnCancel_Click" />
                                <asp:HiddenField ID="hdnBookingId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnUser" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnUserId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnBusId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnSeatAvl" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnSS" runat="server" Value="0"/>
                            </div>
                        </div>
                        <%--  ========================================= End Booking Information    =================================================================--%>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnCancel" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--<ucfooter:footer ID="footer1" runat="server" />--%>
    </form>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {
//            loadNavigation('BusBook', 'glOther', 'Bus Booking', '', '');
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
            $('.timepicker1').timepicker();
        });
        function pageLoad() {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            
        }
        $("#btnCheck").click(function (e) {
            if (!BlankTextBox('txtPickupDate', 'Extended Booking Date')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtPickupDate')) {
                return false;
            };
            if (!CheckLessDate('txtPickupDate', 'Extended Booking Date')) {
                return false;
            };
         });
        $("#btnCancel").click(function (e) {
            if (!BlankTextBox('txtPickupDate', 'Extended Booking Date')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtPickupDate')) {
                return false;
            };
            if (!CheckLessDate('txtPickupDate', 'Extended Booking Date')) {
                return false;
            };
            if (!confirm('Are you sure you want to Extend the booking?')) {
                return false;
            }
            else {
                return true;
            }
        });
     
   

    </script>
</body>
</html>
