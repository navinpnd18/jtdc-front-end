<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ViewShopPaymentModePopup.aspx.cs"
    Inherits="ViewShopPaymentModePopup" %>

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
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <h5>
        Agreement Details</h5>
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <div>
        <table cellpadding="0" cellspacing="0" class="table table-bordered table-striped">
            <tr>
                <td>
                    <strong>Shopping Complex</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblShopComplx" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <strong>Shop No.</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblShopNo" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <strong>Shop Owner</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblShopOwner" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <strong>Area (in Square Feet)</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblShopArea" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <strong>Rent (Per 1 Square Feet)</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblRntPerSqrFt" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <strong>Agreement Period</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblAgrmntPrd" runat="server" Text=""></asp:Label>
                </td>
            </tr>
             <tr>
                <td>
                    <strong>Maintenance Charges (Per 1 Square Feet)</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblMaintenanceCharges" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <strong>Corporation Tax (Per 1 Square Feet)</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblCorporationTax" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <strong>Frequency of Payments</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblPymntFrqncy" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <strong>Late Payment interest (in %)</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblLatePymntIntrstTyp" runat="server" Text=""></asp:Label>&nbsp;
                    <asp:Label ID="lblLatePymntIntrst" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <%-- <td>
                    <strong>Tax (in %)</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblSrvcTax" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>--%>
                <td>
                    <strong>Annual Incrementation (in %)</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblAnualIncrmnt" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    &nbsp;
                </td>
                <td id="Td1" runat="server">
                    <strong>Auto Alert</strong>
                </td>
                <td>
                    :
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblAutoAlrt" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr id="trAlrtMsg" runat="server">
                <td id="DaysAlrtMsg" runat="server">
                    <strong>Before how many days ?</strong>
                </td>
                <td id="MsgColon" runat="server">
                    :
                </td>
                <td id="tdDaysAlrt" runat="server" colspan="5">
                    &nbsp;<asp:Label ID="lblAlrtBfrDys" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <h5>
        <asp:Label ID="lblheading" runat="server" Text=""></asp:Label></h5>
    <div class="table-responsive">
        <div id="viewTable">
            <asp:GridView ID="grdPaymentScdulDtls" runat="server" AutoGenerateColumns="False"
                CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader">
                <Columns>
                    <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Payment Date" NullDisplayText="-" DataField="PaymentOn">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Amount(in Rs.)" NullDisplayText="-" DataField="Amount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Tax Amount(in Rs.)" NullDisplayText="-" DataField="TaxAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Maintainance Charges" NullDisplayText="-" DataField="MaintainanceAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Tax on Maintainance Charges" NullDisplayText="-" DataField="MaintainanceTaxAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Corporation Tax Amount" NullDisplayText="-" DataField="CorporationTaxAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Total Amount(in Rs.)" NullDisplayText="-" DataField="ToalAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="norecords-found">
                        No Records Found.
                    </div>
                </EmptyDataTemplate>
                <HeaderStyle Font-Bold="True" />
            </asp:GridView>
        </div>
    </div>
    </form>
</body>
</html>
