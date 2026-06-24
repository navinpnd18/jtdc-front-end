<%@ page language="C#" autoeventwireup="true" inherits="HotelManagement_ResturantInvoiceDetails" CodeFile="ResturantInvoiceDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <h5>
        Resturant Invoice Details</h5>
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <div>
        <table cellpadding="0" cellspacing="0" class="table table-bordered table-striped">
             <tr>
                <td width="150">
                    Bill No.
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblBillNo" runat="server"></asp:Label>
                </td>
                <td width="150">
                    Date
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    O.R.S. No.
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
                    <asp:Label ID="lblUnit" runat="server" ></asp:Label>
                    <asp:HiddenField ID="hdnHotelID" runat="server" />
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
                <td>
                    Mobile
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblMobile" runat="server"></asp:Label>
                </td>
                <td>
                    Email ID
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblEmailID" runat="server"></asp:Label>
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
        </table>
        <asp:GridView ID="grdFoodDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" ShowFooter="true" 
            onrowdatabound="grdFoodDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <span>
                            <%#Container.DataItemIndex + 1%>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText=" Food Item " DataField="FoodItem"></asp:BoundField>
                <asp:BoundField HeaderText="Food Item Rate(in Rs.)" DataField="FoodItemRate"></asp:BoundField>
                <asp:BoundField HeaderText="No. Of Item" DataField="NoOfItem"></asp:BoundField>
                <asp:TemplateField HeaderText="No. Of Item">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("NoOfItem") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Amount(in Rs.)">
                    <ItemTemplate>
                        <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("TotalAmount") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotAmount" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Bill Date" DataField="BillDate"></asp:BoundField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
        <table cellpadding="0" cellspacing="0" class="table table-bordered table-striped">
            <tr>
                <td width="150">
                    Amount
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblBillAmount" runat="server"></asp:Label>
                </td>
                <td width="150">
                </td>
                <td width="10" align="center">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Miscllaneous Amount
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblMiscllaneousAmount" runat="server" ></asp:Label>
                </td>
                <td width="150">
                </td>
                <td width="10" align="center">
                </td>
                <td>
                </td>
            </tr>
        </table>
        <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("ReferenceNo") %>'></asp:Label>
                        (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TotalAmount") %>'></asp:Label>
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
        <br /><br /><br />
         <table cellpadding="0" cellspacing="0" class="table table-bordered table-striped">
            <tr>
                <td width="150">
                    Guests Signature
                </td>
                <td width="10" align="center">
                    
                </td>
                <td>
                   
                </td>
                <td width="150">
                </td>
                <td width="10" align="center">
                </td>
                <td align="right">
                Authorised Siganture For JTDC LTD.
                </td>
            </tr>
        </table>
    </div>
    
    </form>
</body>
</html>
