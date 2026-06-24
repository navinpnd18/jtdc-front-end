<%--#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingDetail.aspx
// Description           : This page Hotel Booking Detail
// Created by            :  Subhashree Chinaray
// Created on            :  31/10/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PaymentGetwayReport
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="TaxesRevenue_HotelBookingDetail" CodeFile="HotelBookingDetail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
    <title></title>
     <style>
        .nodisplay
        {
            display: none;
        }
        @media print
        {
        
        
            .nodisplay
            {
                display: none;
            }
        
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            groupTable($('#grdRoomDetails tr:has(td)'), 0, 9);
            groupTable($('#grdRoomDetails tr:has(td)'), 11, 1);
            $('#grdRoomDetails .deleted').remove();

        }); 
         
    </script>
</head>
<body>
    <form id="frm" runat="server">
    <h5>
        Hotel Booking Details</h5>
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <div>
        <table cellpadding="0" cellspacing="0" class="table table-bordered table-striped">
            <tr>
                <td width="150">
                    O.R.S. No./Booking Ref. No.
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblORSNo" runat="server"></asp:Label>
                </td>
                <td>
                    Unit
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblUnit" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Customer Name
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblName" runat="server"></asp:Label>
                </td>
                <td>
                    Address
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblAddress" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Check In Date
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblCheckInDate" runat="server"></asp:Label>
                </td>
                <td>
                    Check Out Date
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblCheckOutDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Check In Time
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblCheckInTime" runat="server"></asp:Label>
                </td>
                <td>
                    Check Out Time
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblCheckOutTime" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Transaction Date
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblTransDt" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Transaction Message
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblTmessage" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Transaction Reference No.
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblTrefNo" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Bank Reference No.
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblBRefNo" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
        <h5>
            Room Booking Details</h5>
        <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="grdRoomDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <span>
                            <asp:Label ID="lblSlNo" runat="server" Text='<%# Eval("SlNo") %>'></asp:Label>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText=" Room Type" DataField="RoomTypeName"></asp:BoundField>--%>
                 <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Remarks") %>'></asp:Label>
                        <asp:Label ID="lblStatus1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText=" Room Type">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomTypeName" runat="server" Text='<%# Eval("RoomTypeName") %>'></asp:Label>
                        <asp:Label ID="lblRoomTypeName1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--   <asp:BoundField HeaderText="Room No." DataField="RoomNo"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Room No.">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                        <asp:Label ID="lblRoomNo1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--  <asp:BoundField HeaderText="No. Of Person" DataField="NoOfPerson"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="No. Of Person">
                    <ItemTemplate>
                        <asp:Label ID="lblNoOfPerson" runat="server" Text='<%# Eval("NoOfPerson") %>'></asp:Label>
                        <asp:Label ID="lblNoOfPerson1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Extra Person">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("ExtraPerson") %>'></asp:Label>
                        <asp:Label ID="lblExtraPerson1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--   <asp:BoundField HeaderText="Price (&#8377;)" DataField="PricePerDay"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Price (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblPricePerDay" runat="server" Text='<%# Eval("PricePerDay") %>'></asp:Label>
                        <asp:Label ID="lblPricePerDay1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Extra Person Rate (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("Extrapersonrate") %>'></asp:Label>
                        <asp:Label ID="lblExtraPersoR1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Price (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                        <asp:Label ID="lblTotalP1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotAmount" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Tax Type" DataField="TaxType"></asp:BoundField>
                <asp:BoundField HeaderText="Tax Amount (&#8377;)" DataField="TotalAmount"></asp:BoundField>
                <asp:TemplateField HeaderText="Total Amt. (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblTotAmount" runat="server" Text='<%# Eval("TaxPercentage") %>'></asp:Label>
                        <asp:Label ID="Label1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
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
        <h5>
            Extra Person Details</h5>
        <asp:GridView ID="grdExtraPerson" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader">
            <Columns>
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <span>
                            <%#Container.DataItemIndex + 1%>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText=" Name" DataField="ExtraPersonName"></asp:BoundField>
                <asp:BoundField HeaderText="Age" DataField="Age"></asp:BoundField>
                <asp:BoundField HeaderText="Relation" DataField="Relation"></asp:BoundField>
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
    </form>
</body>
</html>
