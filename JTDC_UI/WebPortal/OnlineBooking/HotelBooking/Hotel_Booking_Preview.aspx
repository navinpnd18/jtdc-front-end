<%@ page language="C#" autoeventwireup="true" inherits="JTDC_UI.WebPortal.OnlineBooking.HotelBooking.Hotel_Booking_Preview" CodeFile="Hotel_Booking_Preview.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Hotel Booking</title>
    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
    <script src="../../js/custom.js" type="text/javascript"></script>
    <script src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap.min.js")%>" type="text/javascript"></script>

    <style type="text/css">
        .emClass
        
        {
            margin-top:50px;
        }
    </style>
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone" id="divFirst" runat="server">
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <!--/Navigation end-->
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container">
                <%--<div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="marginb-15">
                </div>--%>
                <div class="row">
                    <div class="col-sm-12">
                        <div class="text-danger pd-10">
                            <p class="text-center emClass" id="Pem" runat="server" >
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
                                <li><a href="#" title="Terms & Condition"><span>Terms & Condition</span></a></li>
                                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="marginb-15">
                    <h3 class="heading-text">
                        Booking Information</h3>
                    <div class="row">
                        <div class="col-lg-8 col-md-8 col-sm-8 col-xs-12 no-padding table-responsive">
                            <table class="table table-striped table-bordered table-hover ">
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
                        </div>
                        <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12 no-padding">
                            <table class="table table-striped table-bordered table-hover table-responsive">
                                <tbody>
                                    <tr>
                                        <td width="140px">
                                            <h4 class="pab-amnt">
                                                Payable Amount</h4>
                                        </td>
                                        <td>
                                            <h4 class="pab-amnt">
                                                <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label></h4>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <h3 class="heading-text">
                        Hotel Information</h3>
                    <div class="row">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding table-responsive">
                            <table class="table table-striped table-bordered table-hover ">
                                <tbody>
                                    <tr>
                                        <td width="25%">
                                            <asp:Literal ID="ltrlHotelName" runat="server"></asp:Literal>
                                        </td>
                                        <td width="25%">
                                            <asp:Literal ID="ltrlAddress" runat="server"></asp:Literal>
                                        </td>
                                        <td width="25%">
                                            Phone No :
                                            <asp:Literal ID="ltrlPhoneNo" runat="server"></asp:Literal>
                                        </td>
                                        <td>
                                            Email ID :
                                            <asp:Literal ID="ltrlEmail" runat="server"></asp:Literal><asp:HiddenField ID="hdnIdentityTypeId"
                                                runat="server" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <h3 class="heading-text">
                        Primary Guest Details</h3>
                    <div class="row">
                        <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                            <div class="bg-well">
                                <div class="form-group">
                                    <label class="col-sm-4 control-label no-padding-right" for="">
                                        Primary Guest Name
                                        <asp:HiddenField ID="hiddenDiscAmt" Value="0" runat="server" />
                                        <asp:HiddenField ID="TotalAmt" Value="0" runat="server" />
                                    </label>
                                    <div class="col-sm-6">
                                        <span class="colon">:</span>
                                        <asp:Label ID="lblname" runat="server" Text="" CssClass="mrgn-top-4"></asp:Label>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-4 control-label no-padding-right" for="txtMobileNo">
                                        Mobile No</label>
                                    <div class="col-sm-6">
                                        <span class="colon">:</span>
                                        <asp:Label ID="txtMobileNo" runat="server" Text="" CssClass="mrgn-top-4"></asp:Label>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-4 control-label no-padding-right" for="ddlIdentity">
                                        Identity Type</label>
                                    <div class="col-sm-6">
                                        <span class="colon">:</span>
                                        <asp:Label ID="txtIdentityType" runat="server" Text="" CssClass="mrgn-top-4"></asp:Label>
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
                                        Primary Guest Address</label>
                                    <div class="col-sm-6">
                                        <span class="colon">:</span>
                                        <asp:Label ID="txtCustAddress" runat="server" Text="--" CssClass="mrgn-top-4"></asp:Label>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-4 control-label no-padding-right" for="txtEmailId">
                                        Email Id</label>
                                    <div class="col-sm-6">
                                        <span class="colon">:</span>
                                        <asp:Label ID="txtEmailId" runat="server" Text="" CssClass="mrgn-top-4"></asp:Label>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-4 control-label no-padding-right" for="txtIdentity">
                                        Identity No</label>
                                    <div class="col-sm-6">
                                        <span class="colon">:</span>
                                        <asp:Label ID="txtIdentity" runat="server" Text="" CssClass="mrgn-top-4"></asp:Label>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">
                        </div>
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
                    <h3 class="heading-text">
                        Booking Information</h3>
                    <div runat="server" id="divNote" style="text-align: right; font-weight: bold">
                        * Note :- (A : Price Per Night) , (B : Price Per Extra Person) , (C : No Of Nights),
                        (D : No.Of Extra Person)</div>
                    <div class="bg-white">
                        <asp:HiddenField ID="hdnDiscount" Value="0" runat="server" />
                        
                        <div class="table-responsive">
                        <asp:GridView ID="grdRoomDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" CssClass="table table-bordered table-responsive"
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
                                <asp:BoundField HeaderText="No.of Children" HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Right"
                                    DataField="child"></asp:BoundField>
                                <asp:BoundField HeaderText="Age(Child1)" HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Right"
                                    DataField="Age1"></asp:BoundField>
                                <asp:BoundField HeaderText="Age(Child2)" HeaderStyle-Width="8%" ItemStyle-HorizontalAlign="Right"
                                    DataField="Age2"></asp:BoundField>
                                <asp:BoundField HeaderText="Extra Person" HeaderStyle-Width="12%" DataField="ExtraPerson">
                                </asp:BoundField>
                                <asp:BoundField HeaderText="No. Of Extra Person" HeaderStyle-Width="12%" DataField="NoOfExtraPerson">
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Extra Bed" HeaderStyle-Width="8%" Visible="false" DataField="ExtraBed">
                                </asp:BoundField>
                                <asp:BoundField HeaderText="B (Per Night) (in &#8377;)" DataFormatString="{0:c}"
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
						</div>
                        <div class="row">
                            <div class="col-lg-7 col-md-7 col-sm-7 col-xs-12 no-padding col-sm-offset-5">
                                <asp:GridView ID="grdAmountCalc" ViewStateMode="Enabled" runat="server" HorizontalAlign="Right"
                                    AutoGenerateColumns="False" Width="100%" ShowFooter="true" ItemStyle-VerticalAlign="Top"
                                    OnRowCreated="grdRoomDtls_RowCreated" CssClass="table table-bordered no-btm-margin table-responsive">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Room Type" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <%#Eval("RoomType")%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                SubTotal
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderStyle-Width="50%" HeaderText=" (A + (B X D)) x C" DataField="NoOfRoom"
                                            ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                        <asp:TemplateField HeaderStyle-Width="20%" HeaderText="Price (in &#8377;) " ItemStyle-HorizontalAlign="Right">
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
                                <asp:GridView ID="grdTaxDetails" runat="server" HorizontalAlign="Right" AutoGenerateColumns="False"
                                    Width="100%" ItemStyle-VerticalAlign="Top" ShowHeader="false" ShowFooter="false"
                                    OnRowCreated="grdRoomDtls_RowCreated" CssClass="table table-bordered table-responsive no-btm-margin no-bottom-border">
                                    <Columns>
                                        <%-- <asp:BoundField ItemStyle-Width="60%"  ItemStyle-HorizontalAlign="Right"  DataField="TaxType"></asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Room Type" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <%#Eval("TaxType")%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                Total Payble Amount
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--    <asp:BoundField ItemStyle-Width="50%" ItemStyle-HorizontalAlign="Right" DataField="TaxInPercnt">
                                        </asp:BoundField>--%>
                                        <%--                <asp:BoundField ItemStyle-Width="20%" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right"  HtmlEncode="false"  DataField="TaxAmount"></asp:BoundField>--%>
                                        <asp:TemplateField HeaderStyle-Width="20%" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <%#String.Format("{0:c}", Eval("TaxAmount"))%>
                                            </ItemTemplate>
                                            <ItemStyle Width="130px" />
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle HorizontalAlign="Right" Font-Bold="true" />
                                    <HeaderStyle Font-Bold="True" />
                                    <PagerStyle CssClass="paging" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
                <%--  ========================================= START Rate Break Up    =================================================================--%>
                <div class="modal fade bs-example-modal-lg" id="RateBreakUpModal" tabindex="-1" role="dialog"
                    aria-labelledby="myModalLabel" aria-hidden="true">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <img src="<%=Page.ResolveUrl("~/img/jtdc-logo.png")%>" width="250" 
                                    alt="" />
                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                                    &times;</button>
                                <%--<h4 class="modal-title pull-left" id="myModalLabel"></h4>--%>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div id="Div2" class="modal-body" runat="server">
                                <p>
                                    <asp:Label ID="lblRateBrkp" ForeColor="Red" runat="server" Text=" NB :- Tax Amount = ((Price+Extra Person Price) * Tax %) * No of Days   "></asp:Label>
                                </p>
                                 <div class="table-responsive">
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
                            </div>
                            <div class="modal-footer">
                            </div>
                        </div>
                    </div>
                </div>
                <%--  ========================================= End Rate Break Up     =================================================================--%>
                <div class="row">
                    <asp:LinkButton ID="lnkRateBreakUp" Font-Underline="false" CssClass="btn btn-success"
                        href="#RateBreakUpModal" data-toggle="modal" runat="server">Rate Break Up</asp:LinkButton>
                    <asp:Button ID="btnNext" CssClass="btn btn-success" runat="server" Text="Next" OnClick="btnNext_Click" />
                    <asp:Button ID="btnBack" CssClass="btn btn-success" runat="server" Text="Back" OnClientClick="return validate()"
                        OnClick="btnBack_Click" />
                    <asp:HiddenField ID="hdnBookingMode" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnState" Value="0" runat="server" />
                </div>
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
        groupTable($('#GrdRateBreakUp tr:has(td)'), 0, 9);

        $('#GrdRateBreakUp .deleted').remove();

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

 
</script>
</html>
