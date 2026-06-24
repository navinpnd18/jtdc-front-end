<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_HotelBooking_ExtendedBooking" CodeFile="ExtendedBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <form id="form2" runat="server">
    <style type="text/css">
        .datepicker.dropdown-menu
        {
            z-index: 99999 !important;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
   <%-- <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnl1">
        <ProgressTemplate>
            <div class="modal12345">
                <div class="center">
                    <b>Processing.....</b>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>--%>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <%--<div id="main-slider-in">
        <img src="../../images/hotelbooking-banner-small.jpg" alt="" width="100%" class="slider-img" />
    </div>--%>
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
                                        <li><a href="#" class="active" title="Hotel Booking"><span>Booking</span></a></li>
                                        <li><a href="#" title="Preview Details"><span>Preview Details</span></a></li>
                                        <li><a href="#" title="Payment"><span>Terms & Condition</span></a></li>
                                        <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                        <%--  =========================================  START  Hotel Information    =================================================================--%>
                        <%--   <div class="marginb-15">--%>
                        <h3 class="heading-text">
                            Hotel Information</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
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
                        </div>
                        <%--  ========================================= END   Hotel Information    =================================================================--%>
                        <%--  =========================================  START  Customer Information    =================================================================--%>
                        <h3 class="heading-text">
                            Customer Details</h3>
                        <div class="row">
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="">
                                            Customer Name</label>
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
                                            <asp:TextBox ID="txtMobileNo" runat="server" Text="" CssClass="form-control"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="ddlIdentity">
                                            Identity Type</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:DropDownList ID="ddlIdentity" class="form-control" runat="server">
                                                <asp:ListItem Value="1">Pan Card</asp:ListItem>
                                                <asp:ListItem Value="2">Adhar Card</asp:ListItem>
                                                <asp:ListItem Value="3">Driving License</asp:ListItem>
                                            </asp:DropDownList>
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
                                            Customer Address</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtCustAddress" runat="server" Text="" CssClass="form-control"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtEmailId">
                                            Email Id</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtEmailId" runat="server" Text="" CssClass="form-control"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtIdentity">
                                            Identity No</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtIdentity" runat="server" Text="" CssClass="form-control"></asp:TextBox>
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
                        <%--  =========================================  END  Customer Information    =================================================================--%>
                        <%--  =========================================  START previous   Booking   =================================================================--%>
                        <h3 class="heading-text">
                            Previous Booking Information</h3>
                        <div class="row">
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well set-height">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="lblCheckInDt">
                                            Booked Check-In Date</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <label class="col-sm-4 control-label no-padding-right" for="lblCheckInDt">
                                                <asp:Label ID="lblCheckInDt" runat="server" Text="Label"></asp:Label></label>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="lblCheckOutDate">
                                            Booked Check-Out Date</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <label class="col-sm-4 control-label no-padding-right" for="lblCheckOutDate">
                                                <asp:Label ID="lblCheckOutDate" runat="server" Text="Label"></asp:Label></label>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="lblRoomType">
                                            Room Type</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <label class="col-sm-4 control-label no-padding-right" for="lblRoomType">
                                                <asp:Label ID="lblRoomType" runat="server" Text="Label"></asp:Label></label>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="table-responsive">
                                        <table class="table table-striped table-bordered table-hover">
                                            <thead>
                                                <tr>
                                                    <%--<th width="100px"></th>--%>
                                                    <th width="65px" class="normal-font-style">
                                                        Adult
                                                    </th>
                                                    <th class="normal-font-style">
                                                        Child
                                                    </th>
                                                    <th class="normal-font-style" style="display: none;" id="th1">
                                                        Age (Child 1)
                                                    </th>
                                                    <th class="normal-font-style" style="display: none;" id="th2">
                                                        Age (Child 2)
                                                    </th>
                                                    <th class="normal-font-style" style="display: none;" id="th3">
                                                        Extra Person
                                                    </th>
                                                    <th class="normal-font-style" style="display: none;" id="th4">
                                                        Extra Bed
                                                    </th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <%--<td></td>--%>
                                                    <td>
                                                        <asp:Label ID="lblAdult" runat="server" Text="Label"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblChild" runat="server" Text="Label"></asp:Label>
                                                    </td>
                                                    <td id="td1" style="display: none;">
                                                        <asp:Label ID="Lblchild1" runat="server" Text="Label"></asp:Label>
                                                    </td>
                                                    <td id="td2" style="display: none;">
                                                        <asp:Label ID="Lblchild2" runat="server" Text="Label"></asp:Label>
                                                    </td>
                                                    <td id="td3" style="display: none;">
                                                        <asp:Label ID="lblExtraPersonE" runat="server" Text="Label"></asp:Label>
                                                    </td>
                                                    <td id="td4" style="display: none;">
                                                        <asp:Label ID="lblExtraBedE" runat="server" Text="Label"></asp:Label>
                                                    </td>
                                                    <%--<td><div><asp:HyperLink ID="hypChildPolicy" CssClass="text-warning check-status" NavigateUrl="#"
                                                            runat="server">Child Policy</asp:HyperLink></div></td>--%>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                    <%--  =========================================  END previous Booking and Avalibility Information    =================================================================--%>
                                </div>
                            </div>
                        
                        <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                            <div class="bg-well no-bottom-border no-btm-margin">
                                <div class="form-group no-btm-margin" style="padding-bottom: 10px;">
                                    <div class="row">
                                        <div class="col-lg-7 col-md-7 col-sm-7 col-xs-12 no-padding col-sm-offset-5">
                                            <asp:GridView ID="grdPreRoomDetails" ViewStateMode="Enabled" runat="server" HorizontalAlign="Right"
                                                AutoGenerateColumns="False" Width="100%" ShowFooter="true" ItemStyle-VerticalAlign="Top"
                                                OnRowCreated="grdRoomDtls_RowCreated" CssClass="table table-bordered table-responsive no-btm-margin no-bottom-border">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Room Type" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                            <%#Eval("RoomType")%>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            SubTotal
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderStyle-Width="50%" HeaderStyle-CssClass="text-center" HeaderText=" (A + B) x C"
                                                        DataField="NoOfRoom" ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                                    <asp:TemplateField HeaderStyle-Width="20%" HeaderText="Price (in &#8377;) " HeaderStyle-CssClass="text-right"
                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%#String.Format("{0:#,0.00}", Eval("Price"))%>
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
                                            <asp:GridView ID="grdPreCalcSumm" runat="server" HorizontalAlign="Right" AutoGenerateColumns="False"
                                                Width="100%" ItemStyle-VerticalAlign="Top" ShowHeader="false" ShowFooter="true"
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
                                                    <asp:BoundField ItemStyle-Width="50%" ItemStyle-HorizontalAlign="Right" DataField="TaxInPercnt">
                                                    </asp:BoundField>
                                                    <%--                <asp:BoundField ItemStyle-Width="20%" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right"  HtmlEncode="false"  DataField="TaxAmount"></asp:BoundField>--%>
                                                    <asp:TemplateField HeaderStyle-Width="20%" ItemStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%#String.Format("{0:#,0.00}", Eval("TaxAmount"))%>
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
                                        </div>
                                    </div>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">
                        </div>
                        </div>
                        <%--  =========================================  END previous Booking and Avalibility Information    =================================================================--%>
                        <h3 class="heading-text">
                            Booking Information</h3>
                        <div class="row">
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well set-height">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCheckInDate">
                                            Extending Check-In Date</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <div class="input-group">
                                                <asp:TextBox ID="txtECheckIn" runat="server" CssClass="form-control date-picker"
                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                            </div>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCheckOutDate">
                                            Extending Check-Out Date</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <div class="input-group">
                                                <asp:TextBox ID="txtECheckOut" runat="server" CssClass="form-control date-picker"
                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                            </div>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                        <div class="form-group">
                                            <div class="col-sm-6 col-sm-offset-4 pading-top-12">
                                                <asp:LinkButton ID="lnkdetail" CssClass="" Font-Bold="true" href="#pageModal" data-toggle="modal"
                                                    runat="server">Check Availability</asp:LinkButton></div>
                                            <div class="clearfix">
                                            </div>
                                        </div>
                                        <%--  =========================================  END  Booking and Avalibility Information    =================================================================--%>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well no-bottom-border no-btm-margin">
                                    <div class="form-group no-btm-margin" style="padding-bottom: 10px;">
                                        <label class="col-sm-4 control-label no-padding-right" for="ddlRoomType">
                                            Room Type</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:DropDownList ID="ddlRoomType" class="form-control" runat="server" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlRoomType_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Text="-Service Load Failed-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                                <div class="table-responsive">
                                    <table class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <%--<th width="100px"></th>--%>
                                                <th width="65px" class="normal-font-style">
                                                    Adult
                                                </th>
                                                <th class="normal-font-style">
                                                    Child
                                                </th>
                                                <th class="normal-font-style" style="display: none;" id="thChild1">
                                                    Age (Child 1)
                                                </th>
                                                <th class="normal-font-style" style="display: none;" id="thChild2">
                                                    Age (Child 2)
                                                </th>
                                                <th class="normal-font-style" style="display: none;" id="thexPerson">
                                                    Extra Person
                                                </th>
                                                <th class="normal-font-style" style="display: none;" id="thexBed">
                                                    Extra Bed
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <%--<td></td>--%>
                                                <td>
                                                    <asp:DropDownList ID="ddlAdult" Width="50px" class="form-control" runat="server">
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="hdnExtraPerson" Value="0" runat="server" />
                                                    <asp:HiddenField ID="hdnExtraBed" Value="0" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlChild" Width="50px" class="form-control" runat="server">
                                                        <asp:ListItem>0</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td id="tdChild1" style="display: none;">
                                                    <asp:DropDownList ID="ddlChild1" Width="50px" class="form-control" runat="server">
                                                        <asp:ListItem>0</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                        <asp:ListItem>3</asp:ListItem>
                                                        <asp:ListItem>4</asp:ListItem>
                                                        <asp:ListItem>5</asp:ListItem>
                                                        <asp:ListItem>6</asp:ListItem>
                                                        <asp:ListItem>7</asp:ListItem>
                                                        <asp:ListItem>8</asp:ListItem>
                                                        <asp:ListItem>9</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td id="tdChild2" style="display: none;">
                                                    <asp:DropDownList ID="ddlChild2" Width="50px" class="form-control" runat="server">
                                                        <asp:ListItem>0</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                        <asp:ListItem>3</asp:ListItem>
                                                        <asp:ListItem>4</asp:ListItem>
                                                        <asp:ListItem>5</asp:ListItem>
                                                        <asp:ListItem>6</asp:ListItem>
                                                        <asp:ListItem>7</asp:ListItem>
                                                        <asp:ListItem>8</asp:ListItem>
                                                        <asp:ListItem>9</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td id="tdExPerson" style="display: none;">
                                                    <asp:RadioButtonList RepeatDirection="Horizontal" Style="display: inline;" ID="rdoExtraPerson"
                                                        runat="server">
                                                        <asp:ListItem Value="1">Yes</asp:ListItem>
                                                        <asp:ListItem Value="0" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                                <td id="tdExBed" style="display: none;">
                                                    <asp:RadioButtonList ID="rdoExtraBed" runat="server" RepeatDirection="Horizontal"
                                                        Style="display: inline">
                                                        <asp:ListItem Value="1">Yes</asp:ListItem>
                                                        <asp:ListItem Value="0" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                                <%--<td><div><asp:HyperLink ID="hypChildPolicy" CssClass="text-warning check-status" NavigateUrl="#"
                                                            runat="server">Child Policy</asp:HyperLink></div></td>--%>
                                            </tr>
                                            <tr>
                                                <td colspan="8">
                                                    <div style="text-align: right;">
                                                        <asp:Button ID="btnAdd" CssClass="" Font-Bold="true" OnClick="btnAdd_Click" runat="server"
                                                            Text="Add Room" />
                                                    </div>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <%--  =========================================  END  Room Information    =================================================================--%>
                            <%--  ========================================= START Sumaary Of Room Information    =================================================================--%>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <div id="viewTable" class="table-responsive">
                                    <asp:HiddenField ID="hdnDiscount" Value="12" runat="server" />
                                    <asp:HiddenField ID="hiddenDiscAmt" Value="0" runat="server" />
                                    <asp:HiddenField ID="TotalAmt" Value="0" runat="server" />
                                    <div runat="server" id="divNote" visible="false" style="text-align: right; font-weight: bold">
                                        * Note :- (A : Price Per Night) , (B : Price Per Extra Person) , (C : No Of Nights)</div>
                                    <asp:GridView ID="grdRoomDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered"
                                        HeaderStyle-CssClass="GVHeader">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Room Type" DataField="RoomType"></asp:BoundField>
                                            <asp:BoundField HeaderText="No.of Adults" ItemStyle-HorizontalAlign="Right" DataField="Adult">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="No.of Childs" ItemStyle-HorizontalAlign="Right" DataField="child">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Age(Child1)" ItemStyle-HorizontalAlign="Right" DataField="Age1">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Age(Child2)" ItemStyle-HorizontalAlign="Right" DataField="Age2">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Extra Person" DataField="ExtraPerson"></asp:BoundField>
                                            <asp:BoundField HeaderText="Extra Bed" Visible="false" DataField="ExtraBed"></asp:BoundField>
                                            <asp:BoundField HeaderStyle-CssClass="text-right" HeaderText="B (Extra Person) (in &#8377;)"
                                                DataFormatString="{0:#,0.00}" HtmlEncode="false" ItemStyle-HorizontalAlign="Right"
                                                DataField="ExtraPersonRate"></asp:BoundField>
                                            <asp:BoundField HeaderStyle-CssClass="text-right" HeaderText="A (Per Night) (in &#8377;)"
                                                DataFormatString="{0:#,0.00}" HtmlEncode="false" ItemStyle-HorizontalAlign="Right"
                                                DataField="Price"></asp:BoundField>
                                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-Font-Bold="true" ControlStyle-CssClass="noPrint"
                                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnRemove" runat="server" Text="Remove" Font-Size="Smaller" OnClick="btnRemove_Click" />
                                                    <asp:HiddenField runat="server" ID="hiddenExtraPerson" Value='<%#Eval("ExtraPerson") %>'>
                                                    </asp:HiddenField>
                                                    <asp:HiddenField runat="server" ID="hdnSlno" Value='<%#Eval("SlNo") %>'></asp:HiddenField>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle Font-Bold="True" />
                                        <PagerStyle CssClass="paging" />
                                    </asp:GridView>
                                </div>
                                <%--  ========================================= END Sumaary Of Room Information    =================================================================--%>
                            </div>
                        </div>
                        <%--  ========================================= START Bill Calculation    =================================================================--%>
                        <div class="row">
                            <div class="col-lg-7 col-md-7 col-sm-7 col-xs-12 no-padding col-sm-offset-5">
                                <asp:GridView ID="grdAmountCalc" ViewStateMode="Enabled" runat="server" HorizontalAlign="Right"
                                    AutoGenerateColumns="False" Width="100%" ShowFooter="true" ItemStyle-VerticalAlign="Top"
                                    OnRowCreated="grdRoomDtls_RowCreated" CssClass="table table-bordered table-responsive no-btm-margin no-bottom-border">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Room Type" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <%#Eval("RoomType")%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                SubTotal
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderStyle-Width="50%" HeaderStyle-CssClass="text-center" HeaderText=" (A + B) x C"
                                            DataField="NoOfRoom" ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                        <asp:TemplateField HeaderStyle-Width="20%" HeaderText="Price (in &#8377;) " HeaderStyle-CssClass="text-right"
                                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <%#String.Format("{0:#,0.00}", Eval("Price"))%>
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
                                    Width="100%" ItemStyle-VerticalAlign="Top" ShowHeader="false" ShowFooter="true"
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
                                        <asp:BoundField ItemStyle-Width="50%" ItemStyle-HorizontalAlign="Right" DataField="TaxInPercnt">
                                        </asp:BoundField>
                                        <%--                <asp:BoundField ItemStyle-Width="20%" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right"  HtmlEncode="false"  DataField="TaxAmount"></asp:BoundField>--%>
                                        <asp:TemplateField HeaderStyle-Width="20%" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <%#String.Format("{0:#,0.00}", Eval("TaxAmount"))%>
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
                            </div>
                        </div>
                        <%--<div class="row">
                            
                        </div>
                       </div>--%>
                        <div class="row">
                            <asp:Button ID="btnShowParent" CssClass="btn btn-success" runat="server" Style="display: none"
                                OnClick="btnShow_Click" />
                        </div>
                        <%--  =====================<img src="../../images/jtdc-logo.png" />==================== END Bill Calculation    =================================================================--%>
                        <%--  ========================================= START Modal Popup    =================================================================--%>
                        <div class="modal fade bs-example-modal-lg" id="pageModal" tabindex="-1" role="dialog"
                            aria-labelledby="myModalLabel" aria-hidden="true">
                            <div class="modal-dialog modal-lg">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <img src="<%=Page.ResolveUrl("~/WebPortal/images/jtdc-logo.png")%>" width="250" class="pull-left"
                                            alt="" />
                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                                            &times;</button>
                                        <%--<h4 class="modal-title pull-left" id="myModalLabel"></h4>--%>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div id="Div1" class="modal-body" runat="server">
                                        <div class="sec-box searchbox no-border marginb-25">
                                            <table border="0" cellspacing="0" cellpadding="0">
                                                <tbody>
                                                    <tr>
                                                        <td>
                                                            Check In
                                                        </td>
                                                        <td>
                                                            <div class="input-group" style="width: 100%">
                                                                <%--<input type="text" id="TextBox1" runat="server" class="form-control date-picker12" data-date-format="dd-M-yyyy" />--%>
                                                                <asp:TextBox ID="txtCheckInSearch" runat="server" CssClass="form-control date-picker"
                                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                                            </div>
                                                        </td>
                                                        <td width="10">
                                                        </td>
                                                        <td>
                                                            Check Out
                                                        </td>
                                                        <td>
                                                            <div class="input-group" style="width: 100%">
                                                                <%--<input type="text" id="TextBox2" runat="server" class="form-control date-picker12" data-date-format="dd-M-yyyy" />--%>
                                                                <asp:TextBox ID="txtCheckOutSearch" runat="server" CssClass="form-control date-picker"
                                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                                            </div>
                                                        </td>
                                                        <td width="10">
                                                        </td>
                                                        <td width="10">
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnHide" Style="display: none" OnClick="btnHide_Click" runat="server"
                                                                Text="" />
                                                            <asp:Button ID="btnShow" runat="server" CssClass="btn btn-success btn-sm" Text="Show"
                                                                OnClick="btnShow_Click"></asp:Button>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </div>
                                        <div class="table-bordered table-striped">
                                            <asp:GridView ID="grdCheckAvailability" runat="server" AutoGenerateColumns="False"
                                                CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                                                class="table table-bordered table-responsive" DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader"
                                                OnRowDataBound="grdCheckAvailability_RowDataBound">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Sl #">
                                                        <HeaderStyle Width="55px" />
                                                        <ItemStyle Width="55px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText=" Room Type" DataField="RoomConfig"></asp:BoundField>
                                                    <asp:BoundField HeaderText="No. of Rooms" DataField="TotalRooms"></asp:BoundField>
                                                    <asp:BoundField HeaderText="No. of Rooms Available" DataField="AvailableRooms"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Price Per Day" DataField="PricePerDay"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Extra Person Rate" DataField="ExtraPersonRate"></asp:BoundField>
                                                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                                        <HeaderTemplate>
                                                            Book</HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="lnkSelect" OnClick="lnkSelect_Click" data-profileid='<%#String.Format("{0}",Eval("PropertyID"))%>'
                                                                Text="Select"></asp:LinkButton>
                                                            <asp:HiddenField ID="hdnRoomId" runat="server" Value='<%#Eval("RoomConfigID")%>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle Width="75px" />
                                                        <ItemStyle Width="75px" />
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
                                        <p>
                                            <strong>Note :</strong> Applicable Taxes extra as per Govt. order at the time of
                                            Check out.</p>
                                        <p>
                                            Tariff is subject to change without any notice
                                        </p>
                                    </div>
                                    <div class="modal-footer">
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--  ========================================= END Modal Popup    =================================================================--%>
                        <script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
                        <link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
                        <script src="../../js/jquery.scrollbox.js"></script>
                        <script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
                        <script type="text/javascript" language="javascript">


                            function checkAvailability() {
                                if ($("#txtECheckIn").val() != "" && $("#txtECheckOut").val() != "") {

                                    $("#btnHide").click();
                                }
                            }
                            function ExtraFieldChange() {

                                if ($("#hdnExtraPerson").val() == 1) {
                                    $("#tdExPerson").css("display", "");
                                    $("#thexPerson").css("display", "");
                                }
                                else {
                                    $("#tdExPerson").css("display", "none");
                                    $("#thexPerson").css("display", "none");
                                }

                                if ($("#hdnExtraBed").val() == 1) {
                                    $("#tdExBed").css("display", "");
                                    $("#thexBed").css("display", "");
                                }
                                else {
                                    $("#tdExBed").css("display", "none");
                                    $("#thexBed").css("display", "none");
                                }
                            }
                            Sys.Application.add_load(function () {


                                ExtraFieldChange();
                                loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');


                                var forbidden = ['2/25/2016', '2/24/2016']
                                $('.date-picker').datepicker({
                                    autoclose: true,
                                    todayHighlight: true
                                    //                beforeShowDay: function (Date) {
                                    //                    var curr_date = Date.getDate();
                                    //                    var curr_month = Date.getMonth() + 1;
                                    //                    var curr_year = Date.getFullYear();
                                    //                    var curr_date = curr_month + '/' + curr_date + '/' + curr_year;

                                    //                    if (forbidden.indexOf(curr_date) > -1) return false;

                                    //                }
                                })



                                $('#demo5').scrollbox({
                                    direction: 'h',
                                    distance: 450,
                                    autoPlay: false
                                });
                                $('#demo5-backward').click(function () {
                                    $('#demo5').trigger('backward');
                                });
                                $('#demo5-forward').click(function () {
                                    $('#demo5').trigger('forward');
                                });

                                $('#btnShowParent').click(function () {
                                    //                debugger;
                                    //                alert('2');
                                });

                                $("a[id*=lnkSelect]").click(function (e) {

                                    $("#pageModal").modal("hide");
                                    // return false;
                                });

                                $('.check-status').click(function () {
                                    openModal();

                                });


                                $("#ddlChild").change(function () {


                                    childChange();


                                });

                                $("#txtECheckIn").change(function () {


                                    $("#txtCheckInSearch").val($("#txtECheckIn").val());

                                    checkAvailability();
                                });

                                $("#txtECheckOut").change(function () {


                                    $("#txtCheckOutSearch").val($("#txtECheckOut").val());

                                    checkAvailability();
                                });






                                function childChange() {

                                    if ($("#ddlChild").val() == 1) {
                                        $("#thChild1").css("display", "");
                                        $("#tdChild1").css("display", "");
                                        $("#thChild2").css("display", "none");

                                        $("#tdChild2").css("display", "none");
                                    }
                                    else if ($("#ddlChild").val() == 2) {
                                        $("#thChild1").css("display", "");
                                        $("#tdChild1").css("display", "");
                                        $("#thChild2").css("display", "");

                                        $("#tdChild2").css("display", "");
                                    }
                                    else {
                                        $("#thChild1").css("display", "none");
                                        $("#tdChild1").css("display", "none");

                                        $("#thChild2").css("display", "none");

                                        $("#tdChild2").css("display", "none");
                                    }
                                }
                                childChange();
                            });



     
   

                        </script>
                        <div class="row">
                            <asp:Button ID="btnNext" CssClass="btn btn-success" runat="server" Text="Next" OnClick="btnNext_Click" />
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnNext" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
</html>
