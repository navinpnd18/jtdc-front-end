<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_HotelBooking_CancelBooking" CodeFile="CancelBooking.aspx.cs" enableviewstatemac="false" enableEventValidation="false" viewStateEncryptionMode="Never" %>

<%--
<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Cancel Hotel Booking</title>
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
    <%--<ucheader:header ID="header1" runat="server" />--%>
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
                <asp:UpdatePanel runat="server" ID="upnl1">
                    <ContentTemplate>
                        <asp:RadioButtonList ID="rbnCancellationType" runat="server" AutoPostBack="true"
                            class="pab-amnt" Style="font-weight: bold" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbnCancellationType_SelectedIndexChanged">
                            <asp:ListItem Value="1" Selected="True">Total Cancel</asp:ListItem>
                            <asp:ListItem Value="2">Partial Cancel</asp:ListItem>
                        </asp:RadioButtonList>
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
                                                <asp:HiddenField ID="hdnPartialCancelStatus" runat="server" Value="0" />
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding" id="divTotal" runat="server">
                                <asp:GridView ID="grdRoomDetails" runat="server" class="table table-bordered table-condensed"
                                    AutoGenerateColumns="false">
                                    <RowStyle CssClass="gridrow" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                            <ItemStyle Width="5%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName" />
                                        <asp:BoundField HeaderText="Adult" DataField="NoOfAdult"></asp:BoundField>
                                        <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>
                                        <asp:BoundField HeaderText="Extra Person" DataField="AllowedExtraPerson"></asp:BoundField>
                                        <asp:BoundField HeaderText="Extra Person Price (in RS)" DataField="ExtraPersonRate">
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Price Per Day (in RS)" DataField="PricePerDay"></asp:BoundField>
                                        <asp:BoundField HeaderText="Total Price (in RS)" DataField="TaxPercentage"></asp:BoundField>
                                    </Columns>
                                </asp:GridView>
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
                                                Tax Amount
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
                                                Total Refund Amount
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
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding" id="divRoomDetails"
                                runat="server">
                                <asp:GridView ID="grdRoomDetailPartial" runat="server" class="table table-bordered table-condensed"
                                    AutoGenerateColumns="false">
                                    <RowStyle CssClass="gridrow" />
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                            ItemStyle-CssClass="noPrint">
                                            <%-- <HeaderTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" />
                                            </HeaderTemplate>--%>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" AutoPostBack="true"
                                                    OnCheckedChanged="chkSelectSingle_CheckedChanged" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="35px" />
                                            <ItemStyle Width="35px" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                                        <asp:BoundField HeaderText="Adult" DataField="NoOfAdult"></asp:BoundField>
                                        <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>
                                        <asp:BoundField HeaderText="Extra Person" DataField="AllowedExtraPerson"></asp:BoundField>
                                        <asp:BoundField HeaderText="Extra Person Price (in RS)" DataField="ExtraPersonRate">
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Price Per Day (in RS)" DataField="PricePerDay"></asp:BoundField>
                                        <%--<asp:BoundField HeaderText="Total Price (in RS)" DataField="TaxPercentage"></asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Total Price (in RS)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("TaxPercentage") %>'></asp:Label>
                                                <asp:HiddenField ID="hdnRoomBookingID" runat="server" Value='<%# Eval("RoomBookingID") %>' />
                                                <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("RoomType") %>' />
                                                <asp:HiddenField ID="hdnAdult" runat="server" Value='<%# Eval("NoOfAdult") %>' />
                                                <asp:HiddenField ID="hdnchild" runat="server" Value='<%# Eval("NoOfChild") %>' />
                                                <asp:HiddenField ID="hdnChildAge1" runat="server" Value='<%# Eval("ChildAge1") %>' />
                                                <asp:HiddenField ID="hdnChildAge2" runat="server" Value='<%# Eval("ChildAge2") %>' />
                                                <asp:HiddenField ID="hdnExtraPersonAllowed" runat="server" Value='<%# Eval("ExtraPersonAllowed") %>' />
                                                <asp:HiddenField ID="hdnExtraPersonPrice" runat="server" Value='<%# Eval("ExtraPersonRate") %>' />
                                                <asp:HiddenField ID="hdnTotalPrice" runat="server" Value='<%# Eval("TaxPercentage") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                                    <RowStyle CssClass="gridrow" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                                (in RS)
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TaxAmount") %>'></asp:Label>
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
                            <div id="divPartial" runat="server">
                                <div style="color: Red; float: left">
                                    <asp:Label ID="Label1" runat="server" Text=" * Note:-  (A -Total Amount),    (B -Total Cancellation Charges),   (C -Total Refund Amount).  C = A - B"></asp:Label>
                                </div>
                                <br />
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td width="250px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Total Amount (in RS)
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblPartlAmt" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="300px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Total Cancellation Charges (in RS)
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblPartlCanclCharges" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="300px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Total Refund Amount (in RS)
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblPartlRefAmt" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="row" align="right" id="divPartial1" runat="server">
                                <asp:Button ID="btnPartialCancel" CssClass="btn btn-success" runat="server" Text="Cancel Booking"
                                    OnClick="btnPartialCancel_Click" />
                            </div>
                            <div class="row" align="right" id="divTotal1" runat="server">
                                <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" Text="Cancel Booking"
                                    OnClick="btnCancel_Click" />
                                <asp:HiddenField ID="hdnBookingRefno" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnVisitorMob" runat="server" Value="0" />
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
    <%--<ucfooter:footer ID="footer1" runat="server" />--%>
    </form>
    <script type="text/javascript" language="javascript"> 
   
        Sys.Application.add_load(function () {
            
            $('#btnCancel').click(function () {
//                debugger;
//                var totChecked;
//                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
//                if (totChecked == 0) {
//                    alert('Select Record(s) Want To Cancel');
//                    e.preventDefault();
//                    return;
//                }

                if (!confirm('Are you sure you want to Cancel the booking?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        
         $('#btnPartialCancel').click(function () {
                var totChecked;
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Cancel');
                    e.preventDefault();
                    return false;
                }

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
