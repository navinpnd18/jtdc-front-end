<%--#region Page Info
//**********************************************************************************************
// File Name             : ViewCancelBookingDetail.aspx.cs
// Description           : This page print Tour Package Booking cancel
// Created by            :  Subhashree Chinaray
// Created on            :  10/11/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_TourPackage,USP_JTDC_Tour_DynamicPayment
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="TouristPlace_ViewCancelBookingDetail, App_Web_viewcancelbookingdetail.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'>
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <script src="../js/custom.js" type="text/javascript"></script>
    <title>Print Cancel Booking Detail</title>
</head>
<body>
    <form id="form1" runat="server">
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <br />
    <br />
    <table cellpadding="0" cellspacing="0" class="table table-bordered table-striped">
        <tr style="height: 15px;">
            <th colspan="4">
                <h5 class="margin0 pull-left" style="font-size: 15px;">
                    Booking Details:</h5>
            </th>
        </tr>
        <tr>
            <td>
                Booking No.
            </td>
            <td>
                <asp:Label ID="lblInvNo" runat="server" Text=""></asp:Label>
            </td>
            <td>
                Booking Date and Time
            </td>
            <td>
                <asp:Label ID="lblbkgdt" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                Guest Name
            </td>
            <td>
                <asp:Label ID="lblName" runat="server" Text=""></asp:Label>
            </td>
            <td>
                Address
            </td>
            <td>
                <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                Duration of Tour Package
            </td>
            <td>
                <asp:Label ID="lblTourDuration" runat="server" Text=""></asp:Label>
            </td>
            <td>
                PickUp Point
            </td>
            <td>
                <asp:Label ID="lblPick" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                Mode Of Payment
            </td>
            <td>
                <asp:Label ID="lblModePay" runat="server"></asp:Label>
            </td>
            <td>
                DD/Cheque/Card Swipe/Transaction No.
            </td>
            <td>
                <asp:Label ID="lblCardNo" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                Booking Type
            </td>
            <td>
                <asp:Label ID="lblBkgType" runat="server"></asp:Label>
            </td>
            <td id="tdCancl" runat="server">
                Cancel Status
            </td>
            <td id="tdCancll" runat="server">
                <asp:Label ID="lblCancelSts" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                Booking Status
            </td>
            <td>
                <asp:Label ID="lblBookingSts" runat="server"></asp:Label>
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
    </table>
    <asp:GridView ID="grdVehicleDetails" runat="server" class="table table-bordered table-responsive"
        AutoGenerateColumns="false" DataKeyNames="intTourPackageId">
        <Columns>
            <asp:TemplateField HeaderText="Sl#">
                <ItemTemplate>
                    <%#Eval("slno") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="vchCategory" HeaderText="Vehicle Type" />
            <asp:BoundField DataField="intNoOfNight" HeaderText="No of Vehicles" />
            <%--   <asp:BoundField DataField="vchRoomType" HeaderText="Seat No" />--%>
            <asp:TemplateField HeaderText="Bus Seat No(s)">
                <ItemTemplate>
                    <asp:Label ID="lblSEatNo" runat="server" Text='<%#Eval("intSeatNo").ToString()=="0"?" ":Eval("intSeatNo") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="intAdult" HeaderText="Adult(9+Year)" />
            <%-- <asp:BoundField DataField="intChild" HeaderText="Child(0-9 Year)" />--%>
            <asp:TemplateField HeaderText="Child(0-9 Year)">
                <ItemTemplate>
                    <asp:Label ID="lblchild" runat="server" Text='<%#Eval("intChild").ToString()=="0"?" ":Eval("intChild") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <%--  <asp:BoundField DataField="intExtPax" HeaderText="Ext. Pax." />--%>
            <asp:TemplateField HeaderText="Ext. Pax.">
                <ItemTemplate>
                    <asp:Label ID="lblExtPax" runat="server" Text='<%#Eval("intExtPax").ToString()=="0"?" ":Eval("intExtPax") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="intRoomNo" HeaderText="No of Rooms" />
        </Columns>
    </asp:GridView>
    <h5 class="heading-text">
        Accomodation Details :</h5>
    <asp:GridView ID="grvAccomm" runat="server" class="table table-bordered table-responsive"
        AutoGenerateColumns="false" DataKeyNames="intTourPackageId">
        <Columns>
            <asp:TemplateField HeaderText="Sl#">
                <ItemTemplate>
                    <%#Container.DataItemIndex+1 %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="vchBookingRefNo" HeaderText="Booking RefNo" />
            <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
            <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
            <asp:BoundField DataField="intNoOfNight" HeaderText="No of Room(s)" />
            <asp:BoundField DataField="dtmCheckIn" HeaderText="CheckIn Date" />
            <asp:BoundField DataField="dtmCheckOut" HeaderText="CheckOut Date" />
        </Columns>
    </asp:GridView>
    <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
        HeaderStyle-CssClass="GVHeader">
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>
                    Payment Detail
                </HeaderTemplate>
                <ItemTemplate>
                    <%-- <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("vchInvoiceNo") %>'></asp:Label>--%>
                    <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                </HeaderTemplate>
                <ItemTemplate>
                    <%-- <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("numbaseAmt") %>'></asp:Label>--%>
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
    </form>
</body>
<script type="text/javascript" language="javascript">

    $('document').ready(function () {

        groupTable($('#grdVehicleDetails tr:has(td)'), 0, 3);
        //        groupTable($('#grdVehicleDetails tr:has(td)'), 7, 1);
        $('#grdVehicleDetails .deleted').remove();
    });
</script>
</html>
