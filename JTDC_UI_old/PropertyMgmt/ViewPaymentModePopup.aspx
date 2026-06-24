<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ViewPaymentModePopup.aspx.cs"
    Inherits="ViewPaymentModePopup" %>

<!DOCTYPE html>
<html lang="en">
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
                    Hotel Name
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblHotel" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Licence Holder Name
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblLessee" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Agreement Period
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblAgrmntPrd" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Annual License Fee
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblAnulLcnsFee" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Frequency of Payments
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblPymntFrqncy" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Late Payment interest (in %)
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblLatePymntIntrstTyp" runat="server" Text=""></asp:Label>
                    <asp:Label ID="lblLatePymntIntrst" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <%--<td>
                    Tax (in %)
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblSrvcTax" runat="server" Text=""></asp:Label>
                </td>--%>
                <td>
                    Annual Incrementation (in %)
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblAnualIncrmnt" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Auto Alert
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblAutoAlrt" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr id="trAlert" runat="server">
                
                <td>
                    <label class="col-sm-2 control-label no-padding-right" id="lblDaysAlrt" runat="server">
                        Before how many days ?</label>
                </td>
                <td>
                    :
                </td>
                <td colspan="4">
                    <div id="divDaysAlrt" runat="server">
                        <asp:Label ID="lblAlrtBfrDys" runat="server" Text=""></asp:Label></div>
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
                     <asp:BoundField HeaderText="Tax Type" NullDisplayText="-" DataField="TaxType">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Tax Amount (in Rs.)" NullDisplayText="-" DataField="TaxAmount">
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
