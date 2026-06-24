<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_BusBooking_BusCancelBooking" CodeFile="BusCancelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Cancel Bus Booking</title>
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
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td width="140px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Booking Amount
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="140px">
                                                <%--<h4 class="pab-amnt">--%>
                                               VAT
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblTaxAmount" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="140px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Cancellation Charges
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblCancellAmount" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="140px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Total Amount
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblTotalAmount" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="row" align="right">
                                <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" 
                                    Text="Cancel" onclick="btnCancel_Click" />
                                <asp:HiddenField ID="hdnBookingId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnUser" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnTicket" runat="server" Value="0"/>
                                 <asp:HiddenField ID="hdnCustoMail" runat="server" Value="0"/>
                                 <asp:HiddenField ID="hdnMob" runat="server" Value="0" />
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
            loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');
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
