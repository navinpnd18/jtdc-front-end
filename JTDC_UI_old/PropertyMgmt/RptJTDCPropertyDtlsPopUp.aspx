<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RptJTDCPropertyDtlsPopUp.aspx.cs" Inherits="PropertyMgmt_RptJTDCPropertyDtlsPopUp" %>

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
    <h5><asp:Label ID="lblFacilityDtls" runat="server" Text="Facility Details"></asp:Label></h5>
        <div class="table-responsive">
                
                <div id="viewTable">
                    <asp:GridView ID="grdFacilityDtls" runat="server" AutoGenerateColumns="False"
                        CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                        class="table table-bordered table-responsive table-striped" HeaderStyle-CssClass="GVHeader">
                        <Columns>
                            <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Facility Title" NullDisplayText="-" DataField="PaymentOn">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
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
    <h5><asp:Label ID="lblConfigRoom" runat="server" Text="Room Configuration Details"></asp:Label></h5>
        <div class="table-responsive">
                
                <div id="Div1">
                    <asp:GridView ID="grdRoomCofigDtls" runat="server" AutoGenerateColumns="False"
                        CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                        class="table table-bordered table-responsive table-striped" HeaderStyle-CssClass="GVHeader">
                        <Columns>
                            <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Room Type" NullDisplayText="-" DataField="LeasePropertyName">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="No. Of Person Allowed" NullDisplayText="-" DataField="AgreementFrom">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Extra Person" NullDisplayText="-" DataField="AgreementTo">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Extra Bed" NullDisplayText="-" DataField="PaymentFrequency">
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
