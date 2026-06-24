<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_TourPackageBooking_TourPackageCancelBooking" CodeFile="TourPackageCancelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>JTDC :: Cancel TourPackage Booking</title>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <script src="../../js/jquery-1.4.1.min.js" type="text/javascript"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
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
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <%--<ucheader:header ID="header1" runat="server" />--%>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <%-- <ucnavigation:navigation ID="navigation1" runat="server" />--%>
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
                        <h3 class="heading-text">
                            Cancellation Policy</h3>
                        <%--  =========================================  Cancellation Policy    =================================================================--%>
                        <div id="viewTable" class="table-responsive">
                            <asp:GridView ID="grvCancell" runat="server" class="table table-bordered table-condensed"
                                AutoGenerateColumns="false" DataKeyNames="CancellID">
                                <RowStyle CssClass="gridrow" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="BeforeDays" HeaderText="Before Days" />
                                    <asp:BoundField DataField="Deduction" HeaderText="Deduction in (%)" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <%--  ========================================= End Cancellation Policy    =================================================================--%>
                        <%--  =========================================  Hotel Information    =================================================================--%>
                        <%--<h3 class="heading-text">
                            Hotel Information</h3>--%>
                        <%--<div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div>
                                                    <asp:HiddenField ID="hdnBookingID" runat="server" />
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
                        </div>--%>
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
                                                Package Name
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPakgNm" runat="server"></asp:Label>
                                            </td>
                                            <td width="120px">
                                                &nbsp;Validity
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblvalidity" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Booking Date
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBookingdt" runat="server"></asp:Label>
                                            </td>
                                            <td width="120px">
                                                PickUp Point
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPickup" runat="server" Text="Label"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Billing Date
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBilldate" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Refundable Amount =(Booking Amont - (Tax Amount + Cancellation Charges( Deduction % of Booking Amount )))"></asp:Label>
                            <br />
                            <br />
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td width="125px">
                                                Booking Amount<i class="ace-icon fa fa-inr icon-only bigger-110"></i>
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Tax Amount <i class="ace-icon fa fa-inr icon-only bigger-110"></i>
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTaxAmount" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Cancellation Charges <i class="ace-icon fa fa-inr icon-only bigger-110"></i>
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCancellAmount" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Refundable Amount <i class="ace-icon fa fa-inr icon-only bigger-110"></i>
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTotalAmount" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="row" align="right">
                                <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" Text="Cancel"
                                    OnClick="btnCancel_Click" />
                                <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnStax" runat="server" Value="0.00" />
                                <asp:HiddenField ID="hdnLtax" runat="server" Value="0.00" />
                                <asp:HiddenField ID="hdnBookingRefno" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnMob" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnUserMailId" runat="server" Value="" />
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
    <%--  ========================================= End Booking Information    =================================================================--%>
    </form>
    <script type="text/javascript" language="javascript">


        $(document).ready(function () {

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
            debugger;
            window.history.forward();
            $('#btnCancel').click(function () {
                if (!confirm('Are you sure you want to Cancel the booking?')) {
                    return false;
                }
                else {
                    return true;
                }
            });



        });

        Sys.Application.add_load(function () {
            debugger;
            loadNavigation('TourpackageBook', 'glOther', 'Tourpackage Booking', '', '');
            $('#btnCancel').click(function () {
                if (!confirm('Are you sure you want to Cancel the booking?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        });



     
   

    </script>
</body>
</html>
