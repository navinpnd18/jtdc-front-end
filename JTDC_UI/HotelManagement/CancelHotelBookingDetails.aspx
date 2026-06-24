<%@ page language="C#" autoeventwireup="true" inherits="HotelManagement_CancelHotelBookingDetails" CodeFile="CancelHotelBookingDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html>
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
    <title></title>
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
                    Booking Ref. No.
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
                    Name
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
        <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="grdRoomDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <span>
                            <%#Container.DataItemIndex + 1%>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:BoundField HeaderText="Status" DataField="Remarks"></asp:BoundField>
                <asp:BoundField HeaderText=" Room Type" DataField="RoomTypeName"></asp:BoundField>
                <asp:BoundField HeaderText="Room No." DataField="RoomNo"></asp:BoundField>
                <asp:BoundField HeaderText="No. Of Person" DataField="NoOfPerson"></asp:BoundField>
                <asp:BoundField HeaderText="Price (&#8377;)" DataField="PricePerDay"></asp:BoundField>
                 <asp:BoundField HeaderText="Extra Person" DataField="ExtraPerson"></asp:BoundField>
                <asp:TemplateField HeaderText="Extra Person Rate (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("Extrapersonrate") %>'></asp:Label>
                        <asp:HiddenField ID="hdnPartialCancel" Value='<%# Eval("NationalityType") %>' runat="server" />
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Price (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotAmount" runat="server"></asp:Label>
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
    </form>
</body>
</html>
