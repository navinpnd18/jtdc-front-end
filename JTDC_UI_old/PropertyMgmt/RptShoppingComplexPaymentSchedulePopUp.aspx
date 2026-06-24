<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RptShoppingComplexPaymentSchedulePopUp.aspx.cs"
    Inherits="PropertyMgmt_RptShoppingComplexPaymentSchedulePopUp" %>

<!DOCTYPE html>
<html lang="en">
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
    <title>Jharkhand Tourism Development Corporation Ltd.</title>
</head>
<body>
    <form id="form1" runat="server">
    <h5>
        Agreement Details</h5>
    <div class="form-horizontal">
        <div class="well well-sm custom_color">
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Shopping Complex</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblShopComplx" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2 control-label no-padding-right">
                    Shop No.</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblShopNo" runat="server" Text=""></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Shop Owner</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblShopOwner" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2 control-label no-padding-right">
                    Area (in Square Feet)</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblShopArea" runat="server" Text=""></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Rent (Per 1 Square Feet)</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblRntPerSqrFt" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2 control-label no-padding-right">
                    Agreement Period</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblAgrmntPrd" runat="server" Text=""></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Frequency of Payments</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblPymntFrqncy" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2 control-label no-padding-right">
                    Late Payment interest (in %)</label>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:Label ID="lblLatePymntIntrstTyp" runat="server" Text=""></asp:Label>
                </div>
                <div class="col-sm-2">
                    <asp:Label ID="lblLatePymntIntrst" runat="server" Text=""></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Service Tax</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblSrvcTax" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2 control-label no-padding-right">
                    Annual Incrementation (in %)</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblAnualIncrmnt" runat="server" Text=""></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Auto Alert</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblAutoAlrt" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2 control-label no-padding-right" id="lblDaysAlrt" runat="server">
                    Before how many days ?</label>
                <div class="col-sm-4" id="divDaysAlrt" runat="server">
                    <span class="colon">:</span>
                    <asp:Label ID="lblAlrtBfrDys" runat="server" Text=""></asp:Label>
                </div>
            </div>
        </div>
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
                    <asp:BoundField HeaderText="Total Amount(in Rs.)" NullDisplayText="-" DataField="ToalAmount">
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
