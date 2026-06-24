<%@ page language="C#" autoeventwireup="true" inherits="HotelManagement_BookingHistoryDetails" CodeFile="BookingHistoryDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html >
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
    <script type="text/javascript" language="javascript">
        $(document).ready(function() {
         groupTable($('#grdRoomDetails tr:has(td)'), 0, 10);
            groupTable($('#grdRoomDetails tr:has(td)'), 12, 1);
            $('#grdRoomDetails .deleted').remove();
            
            }); 
         
    </script>

    <style>
         .nodisplay
          {
            
              display:none;
          }
          @media print {
          
          
               .nodisplay
          {
            
              display:none;
          }
          
          }
    </style>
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
        </table>
        <h5>
            Room Booking Details</h5>
        <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="grdRoomDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <asp:Label ID="lblSlNo" runat="server" Text='<%# Eval("SlNo") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Remarks") %>'></asp:Label>
                        <asp:Label ID="lblStatus1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="Status" DataField="Remarks"></asp:BoundField>--%>
                <asp:TemplateField HeaderText=" Room Type">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomTypeName" runat="server" Text='<%# Eval("RoomTypeName") %>'></asp:Label>
                        <asp:Label ID="lblRoomTypeName1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText=" Room Type" DataField="RoomTypeName"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Room No.">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                        <asp:Label ID="lblRoomNo1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="Room No." DataField="RoomNo"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Adult">
                    <ItemTemplate>
                        <asp:Label ID="lblAdult" runat="server" Text='<%# Eval("NoOfPerson") %>'></asp:Label>
                        <asp:Label ID="lblAdult1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="Adult" DataField="NoOfPerson"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Child">
                    <ItemTemplate>
                        <asp:Label ID="lblChild" runat="server" Text='<%# Eval("NoOfChild") %>'></asp:Label>
                        <asp:Label ID="lblChild1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>--%>
                <%--  <asp:BoundField HeaderText="Price (&#8377;)" DataField="PricePerDay"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Price (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("PricePerDay") %>'></asp:Label>
                        <asp:Label ID="lblPrice1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="Extra Person" DataField="ExtraPerson"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Extra Person">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraP" runat="server" Text='<%# Eval("ExtraPerson") %>'></asp:Label>
                        <asp:Label ID="lblExtraP1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Extra Person Rate (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("Extrapersonrate") %>'></asp:Label>
                        <asp:Label ID="lblExtraPP1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Price (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                        <asp:HiddenField ID="hdnPartialCanclSts" Value='<%# Eval("NationalityType") %>' runat="server" />
                        <asp:Label ID="lblExtraPPP1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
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
        <h4 class="sml_hdng">
            Payment Details</h4>
        <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
            <RowStyle CssClass="gridrow" />
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                        (in Rs.)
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
        <asp:HiddenField ID="hdnTotalAmount" Value="0.00" runat="server" />
    </div>
    </form>
</body>
</html>
