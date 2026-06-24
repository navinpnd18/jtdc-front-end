<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RptLeasePropertyPaymentHistoryPopUp.aspx.cs"
    Inherits="PropertyMgmt_RptLeasePropertyPaymentHistoryPopUp" %>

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
    <title>Jharkhand Tourism Development Corporation Ltd.</title>
</head>
<body>
    <form id="form1" runat="server">
    <h5>
        <asp:Label ID="lblheading" runat="server" Text=""></asp:Label></h5>
    <div class="table-responsive">
        <div id="viewTable">
            <asp:GridView ID="grdPaymentScdulDtls" runat="server" AutoGenerateColumns="False"
                CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                class="table table-bordered table-responsive table-striped" HeaderStyle-CssClass="GVHeader">
                <Columns>
                    <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Date" NullDisplayText="-" DataField="AgreementPeriod">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Mode of Payment" NullDisplayText="-" DataField="PaymentFrequency">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Payment Amount" NullDisplayText="-" DataField="AgreementFrom">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                </Columns>
                <EmptyDataTemplate>
                    <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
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
