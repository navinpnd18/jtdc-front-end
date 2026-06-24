<%@ page language="C#" autoeventwireup="true" inherits="JTDC_UI.WebPortal.OnlineBooking.HotelBooking.BookingPrivacy" CodeFile="BookingPrivacy.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <title>JTDC :: Hotel Booking</title>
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
    <style type="text/css">
        .emClass
        {
            margin-top: 40px;
        }
    </style>
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone" id="divFirst" runat="server">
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
                <div class="row">
                    <div class="col-sm-12">
                        <div class="text-danger pd-10">
                            <p class="text-center emClass" id="Pem" runat="server">
                                <em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall
                                    be 100 % of the Amount of the period of Booking."</em></p>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <div id="crumbs">
                            <ul>
                                <li><a href="#" class="active" title="Hotel Booking"><span>Booking</span></a></li>
                                <li><a href="#" class="active" title="Preview Details"><span>Preview Details</span></a></li>
                                <li><a href="#" class="active" title="Terms & Condition"><span>Terms & Condition</span></a></li>
                                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="marginb-15">
                    <div style="width: 100%">
                        <div style="text-align: center; width: 100%; font-weight: bold">
                            <h4>
                                <u>Terms & Conditions</u></h4>
                        </div>
                    </div>
                    <div class="bg-white">
                        <table class="table table-striped table-bordered table-hover table-responsive">
                            <tr>
                                <td style="width: 80%">
                                    <h3>
                                        Cancellation Policy</h3>
                                    <p>
                                        Cancellation charges will be applied as per below mentioned table.</p>
                                    <div class="table-responsive">
                                        <asp:GridView ID="grdTransport" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                            DataKeyNames="CancellID" HeaderStyle-CssClass="GVHeader">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex+1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Before Days" DataField="BeforeDays"></asp:BoundField>
                                                <asp:BoundField HeaderText="Deduction %" DataField="Deduction"></asp:BoundField>
                                                <asp:BoundField HeaderText="Description" DataField="Description"></asp:BoundField>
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
                                    <h3>
                                        Children Policy</h3>
                                    <p>
                                        Children above 9 years will be considered as adult.Children Policy will be applied
                                        as per below mentioned table.</p>
                                    <div class="table-responsive">
                                        <asp:GridView ID="gvChildPol" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                            DataKeyNames="ChildBookingPolId" HeaderStyle-CssClass="GVHeader">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex+1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="AgeRange" HeaderText="Age" />
                                                <asp:BoundField DataField="DiscountPercnt" HeaderText="Discount In(%)" />
                                                <asp:BoundField DataField="Description" HeaderText="Description" />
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
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <asp:Panel Style="display: none" runat="server" ID="pnl1">
                    <div class="marginb-15">
                        <table class="table table-striped table-bordered table-hover table-responsive">
                            <tr>
                                <td>
                                    <div style="width: 50%; font-weight: bold">
                                        Booking Information</div>
                                    <div class="bg-white">
                                        <table class="table table-striped table-bordered table-hover table-responsive">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        Check-In Date
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblCheckInDate" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td>
                                                        Check-Out Date
                                                    </td>
                                                    <td>
                                                        :
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblCheckOutDate" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                </td>
                                <td>
                                    <div class="bg-white">
                                        <table class="table table-striped table-bordered table-hover table-responsive">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <h3>
                                                            Payble Amount</h3>
                                                    </td>
                                                    <td>
                                                        <h2>
                                                            <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label></h2>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                </td>
                            </tr>
                        </table>
                        <div style="width: 50%; font-weight: bold">
                            Hotel Information</div>
                        <div class="bg-white">
                            <table class="table table-striped table-bordered table-hover table-responsive">
                                <tbody>
                                    <tr>
                                        <td>
                                            <div>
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
                        <div style="float: left; width: 50%; font-weight: bold">
                            Primary Guest Details</div>
                        <div class="bg-white">
                            <table class="table table-striped table-bordered table-hover table-responsive">
                                <tr>
                                    <td width="50%">
                                        <table class="table table-striped table-bordered table-hover table-responsive">
                                            <tr>
                                                <td class="style1">
                                                    Primary Guest Name
                                                </td>
                                                <td class="style2">
                                                    :
                                                </td>
                                                <td class="style3">
                                                    <asp:Label ID="lblname" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style1">
                                                    Mobile No
                                                </td>
                                                <td class="style2">
                                                    :
                                                </td>
                                                <td>
                                                    <asp:Label ID="txtMobileNo" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style1">
                                                    Identity Type
                                                </td>
                                                <td class="style2">
                                                    :
                                                </td>
                                                <td>
                                                    <asp:Label ID="txtIdentityType" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="50%">
                                        <table class="table table-striped table-bordered table-hover table-responsive">
                                            <tr>
                                                <td class="style1">
                                                    Primary Guest Address
                                                </td>
                                                <td class="style2">
                                                    :
                                                </td>
                                                <td class="style3">
                                                    <asp:Label ID="txtCustAddress" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style1">
                                                    Email Id
                                                </td>
                                                <td class="style2">
                                                    :
                                                </td>
                                                <td class="style3">
                                                    <asp:Label ID="txtEmailId" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style1">
                                                    Identity No
                                                </td>
                                                <td class="style2">
                                                    :
                                                </td>
                                                <td>
                                                    <asp:Label ID="txtIdentity" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <%--  =========================================  START  Receiver Information    =================================================================--%>
                        <h3 class="heading-text">
                            GST Number for this booking (optional)</h3>
                        <div class="row">
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="">
                                          Company Name</label>
                                        <%--<asp:Label ID="lblUserType" runat="server"></asp:Label>--%>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:HiddenField ID="hdnGST" runat="server" />
                                            <asp:Label ID="txtReceiverName" runat="server" CssClass="mrgn-top-4" Text=""></asp:Label>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCustAddress">
                                            State / State Code</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:Label ID="txtState" runat="server" CssClass="mrgn-top-4" Text=""></asp:Label>
                                            /
                                            <asp:Label ID="txtStateCode" runat="server" CssClass="mrgn-top-4" Text=""></asp:Label>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCustAddress">
                                           Company Address</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:Label ID="txtReceiverAddress" runat="server" CssClass="mrgn-top-4" Text=""></asp:Label>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtEmailId">
                                            GSTIN</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:Label ID="txtGSTIN" runat="server" CssClass="mrgn-top-4" Text="Label"></asp:Label>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <%--  =========================================  END  Receiver Information    =================================================================--%>
                        <div style="width: 100%">
                            <div style="float: left; width: 100%; font-weight: bold">
                                Booking Information</div>
                        </div>
                        <div class="bg-white">
                            <table class="table table-striped table-bordered table-hover table-responsive">
                                <tr>
                                    <td style="width: 100%">
                                        <asp:HiddenField ID="hdnDiscount" Value="0" runat="server" />
                                        <asp:GridView ID="grdRoomDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                            HeaderStyle-CssClass="GVHeader">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex+1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Room Type" DataField="RoomType"></asp:BoundField>
                                                <asp:BoundField HeaderText="No.of Adults" HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Right"
                                                    DataField="Adult"></asp:BoundField>
                                                <asp:BoundField HeaderText="No.of Childs" HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Right"
                                                    DataField="child"></asp:BoundField>
                                                <asp:BoundField HeaderText="Age(Child1)" HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Right"
                                                    DataField="Age1"></asp:BoundField>
                                                <asp:BoundField HeaderText="Age(Child2)" HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Right"
                                                    DataField="Age1"></asp:BoundField>
                                                <asp:BoundField HeaderText="Extra Person" HeaderStyle-Width="12%" DataField="ExtraPerson">
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="No. Of Extra Person" DataField="NoOfExtraPerson"></asp:BoundField>
                                                <asp:BoundField HeaderText="Extra Bed" HeaderStyle-Width="8%" Visible="false" DataField="ExtraBed">
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="B (Extra Person) (in &#8377;)" DataFormatString="{0:c}"
                                                    HtmlEncode="false" ItemStyle-HorizontalAlign="Right" DataField="ExtraPersonRate">
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="A (Per Night) (in &#8377;)" DataFormatString="{0:c}"
                                                    HtmlEncode="false" ItemStyle-HorizontalAlign="Right" DataField="Price"></asp:BoundField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                                    No Records Found.
                                                </div>
                                            </EmptyDataTemplate>
                                            <HeaderStyle Font-Bold="True" />
                                            <PagerStyle CssClass="paging" />
                                        </asp:GridView>
                                        <div class="row">
                                            <asp:GridView ID="grdAmountCalc" ViewStateMode="Enabled" runat="server" HorizontalAlign="Right"
                                                AutoGenerateColumns="False" Width="50%" ShowFooter="true" ItemStyle-VerticalAlign="Top"
                                                OnRowCreated="grdRoomDtls_RowCreated">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Room Type" HeaderStyle-Width="20%" ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                            <%#Eval("RoomType")%>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            SubTotal
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderStyle-Width="60%" HeaderText=" (A + B) x C" DataField="NoOfRoom"
                                                        ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                                    <asp:TemplateField HeaderStyle-Width="20%" HeaderText="(&#8377;) Price" ItemStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%#String.Format("{0:c}", Eval("Price")) %>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <FooterStyle HorizontalAlign="Right" Font-Bold="true" />
                                                <HeaderStyle Font-Bold="true" />
                                                <RowStyle HorizontalAlign="Right" />
                                                <PagerStyle CssClass="paging" />
                                            </asp:GridView>
                                        </div>
                                        <div class="row">
                                            <asp:GridView ID="grdTaxDetails" runat="server" HorizontalAlign="Right" AutoGenerateColumns="False"
                                                CellPadding="0" Width="50%" ItemStyle-VerticalAlign="Top" ShowHeader="false"
                                                ShowFooter="false" OnRowCreated="grdRoomDtls_RowCreated">
                                                <Columns>
                                                    <%-- <asp:BoundField ItemStyle-Width="60%"  ItemStyle-HorizontalAlign="Right"  DataField="TaxType"></asp:BoundField>--%>
                                                    <asp:TemplateField HeaderText="Room Type" HeaderStyle-Width="60%" ItemStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%#Eval("TaxType")%>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            Total Payble Amount
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Right" DataField="TaxInPercnt">
                                                    </asp:BoundField>
                                                    <%--                <asp:BoundField ItemStyle-Width="20%" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right"  HtmlEncode="false"  DataField="TaxAmount"></asp:BoundField>--%>
                                                    <asp:TemplateField HeaderStyle-Width="20%" ItemStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%#String.Format("{0:c}", Eval("TaxAmount"))%>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <FooterStyle HorizontalAlign="Right" Font-Bold="true" />
                                                <HeaderStyle Font-Bold="True" />
                                                <PagerStyle CssClass="paging" />
                                            </asp:GridView>
                                            <asp:HiddenField ID="hdnHotelName" runat="server" />
                                            <asp:HiddenField ID="hdnHotelAddress" runat="server" />
                                            <asp:HiddenField ID="hdnHotelPhoneNo" runat="server" />
                                            <asp:HiddenField ID="hdnHotelEmail" runat="server" />
                                            <asp:HiddenField ID="hdnname" runat="server" />
                                            <asp:HiddenField ID="hdnMobileNo" runat="server" />
                                            <asp:HiddenField ID="hdnCustAddress" runat="server" />
                                            <asp:HiddenField ID="hdnEmailId" runat="server" />
                                            <asp:HiddenField ID="hdnIdentity" runat="server" />
                                            <asp:HiddenField ID="hdnIdentityType" runat="server" />
                                            <asp:HiddenField ID="hdnIdentityTypeID" runat="server" />
                                            <asp:HiddenField ID="hdnCheckInDate" runat="server" />
                                            <asp:HiddenField ID="hdnCheckOutDate" runat="server" />
                                            <asp:HiddenField ID="hiddenDiscAmt" Value="0" runat="server" />
                                            <asp:HiddenField ID="TotalAmt" Value="0" runat="server" />
                                            <asp:HiddenField ID="hdnNumTotalValue" Value="0" runat="server" />
                                            <asp:HiddenField ID="hdnState" Value="0" runat="server" />
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <%--  ========================================= START Rate Break Up    =================================================================--%>
                        <div class="modal fade bs-example-modal-lg" id="RateBreakUpModal" tabindex="-1" role="dialog"
                            aria-labelledby="myModalLabel" aria-hidden="true">
                            <div class="modal-dialog modal-lg">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <img src="<%=Page.ResolveUrl("~/img/jtdc-logo.png")%>" width="250" class="pull-left"
                                            alt="" />
                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                                            &times;</button>
                                        <%--<h4 class="modal-title pull-left" id="myModalLabel"></h4>--%>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div id="Div2" class="modal-body" runat="server">
                                        <p>
                                            <asp:Label ID="lblRateBrkp" ForeColor="Red" runat="server" Text=" NB :- Tax = Tax (Price+Extra Person Price) * No of Days"></asp:Label>
                                        </p>
                                        <asp:GridView ID="GrdRateBreakUp" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered"
                                            HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="GrdRateBreakUp_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#">
                                                    <ItemTemplate>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Room Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRoomType" runat="server" Text='<%# Eval("RoomTypeName") %>'></asp:Label>
                                                        <asp:Label ID="lblRoomId" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                                        <asp:HiddenField ID="hdnNoOfExtraPerson" runat="server" Value='<%# Eval("RoomID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Check In Date" DataField="CheckinDate"></asp:BoundField>
                                                <asp:BoundField HeaderText="Check Out Date" DataField="CheckOutDate"></asp:BoundField>
                                                <asp:BoundField HeaderText="No Of Days" DataField="NoOfDay"></asp:BoundField>
                                                <%-- <asp:BoundField HeaderText="Price Per Day" ItemStyle-HorizontalAlign="Right" DataField="Price">
                                            </asp:BoundField>--%>
                                                <asp:BoundField HeaderText="Price Per Day (in &#8377;)" DataFormatString="{0:#,0.00}"
                                                    HtmlEncode="false" DataField="PricePerDay"></asp:BoundField>
                                                <%--<asp:BoundField HeaderText="Extra Person Rate" DataField="ExtraPersonRate"></asp:BoundField>--%>
                                                <asp:BoundField HeaderText="Extra Person (in &#8377;)" DataFormatString="{0:#,0.00}"
                                                    HtmlEncode="false" DataField="ExtraPersonRate"></asp:BoundField>
                                                <asp:BoundField HeaderText="No of Extra Person" DataField="NoOfPerson"></asp:BoundField>
                                                <asp:BoundField HeaderText="Amount (in &#8377;)" DataFormatString="{0:#,0.00}" HtmlEncode="false"
                                                    DataField="Amount"></asp:BoundField>
                                                <asp:BoundField HeaderText="Tax Type" Visible="false" DataField="TaxType"></asp:BoundField>
                                                <asp:TemplateField HeaderText="Tax Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTaxType" runat="server" Text='<%#Eval("TaxType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblTTaxType" Text="Total Tax" runat="server"></asp:Label>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <%-- <asp:BoundField HeaderText="Tax Amount" DataField="TotalAmount"></asp:BoundField>--%>
                                                <%--<asp:BoundField HeaderStyle-CssClass="text-right" HeaderText="Tax Amount (in &#8377;)"
                                                        DataFormatString="{0:#,0.00}" HtmlEncode="false" ItemStyle-HorizontalAlign="Right"
                                                        DataField="TotalAmount"></asp:BoundField>--%>
                                                <asp:TemplateField HeaderText="Tax Amount (in &#8377;)">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalAmount" runat="server" Text='<%#Eval("TotalAmount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblTTotalAmount" runat="server"></asp:Label>
                                                    </FooterTemplate>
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
                                    <div class="modal-footer">
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--  ========================================= End Rate Break Up     =================================================================--%>
                    </div>
                </asp:Panel>
                <asp:UpdatePanel runat="server" ID="upnl1">
                    <ContentTemplate>
                        <div class="row" id="divchk" runat="server">
                            <asp:CheckBox ID="chkTerms" runat="server" Font-Bold="true" Style="margin-left: 5px"
                                Font-Size="Medium" ForeColor="Black" AutoPostBack="true" Text=" &nbsp;" OnCheckedChanged="chkTerms_CheckedChanged" />
                            I have read and agree to the <a target="_blank" title="Terms & Conditions" id="aacTerms"
                                runat="server">Terms & Conditions</a> with <a target="_blank" title="Privacy Policy"
                                    id="aacPrivecy" runat="server">Privacy Policy</a>.
                        </div>
                        <div class="row" style="text-align: center">
                            <asp:Button ID="btnNext" Enabled="false" CssClass="btn btn-success" runat="server"
                                OnClick="btnNext_Click" Text="Pay" />
                            <asp:Button ID="btnBack" CssClass="btn btn-success" runat="server" Text="Back" OnClientClick="return validate()"
                                OnClick="btnBack_Click" />
                            <asp:HiddenField ID="hdnBookingMode" runat="server" Value="0" />
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnNext" />
                        <asp:PostBackTrigger ControlID="btnBack" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
<script type="text/javascript" language="javascript">
    function keydown(e) {
        if ((e.which || e.keyCode) == 116 || ((e.which || e.keyCode) == 82 && ctrlKeyDown)) {
            // Pressing F5 or Ctrl+R
            e.preventDefault();
        } else if ((e.which || e.keyCode) == 17) {
            // Pressing only Ctrl
            ctrlKeyDown = true;
        }
    };
    function keyup(e) {
        // Key up Ctrl
        if ((e.which || e.keyCode) == 17)
            ctrlKeyDown = false;
    };
    function validate() {
        if (!confirm('Are you sure you want to go Back?')) {
            return false;
        }
        else {
            return true;
        }
    }
    $('document').ready(function () {
        loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');
        $(document).on("keydown", keydown);
        $(document).on("keyup", keyup);
        //Right-click disable
        $(document).bind("contextmenu", function (e) {
            e.preventDefault();
        });
        //Disable key press F12
        $(document).keydown(function (e) {
            if (e.which === 123) {
                return false;
            }
        });
    });

    function pageLoad() {
        groupTable($('#GrdRateBreakUp tr:has(td)'), 0, 7);

        $('#GrdRateBreakUp .deleted').remove();

    }

</script>
</html>
