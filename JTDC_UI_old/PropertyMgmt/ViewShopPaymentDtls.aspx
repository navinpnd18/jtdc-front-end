<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="ViewShopPaymentDtls.aspx.cs" Inherits="ViewShopPaymentDtls" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "View Payment Details";
        printMe = true;
    </script>
    <style type="text/css">
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Shopping Complex</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShopCmplx" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlShopCmplx_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 col-md-offset-1 col-sm-offset-1">
                    Shop No.</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShop" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlShop_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2">
                    Shop Owner</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShopOwner" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-2 pdl-10">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                </div>
            </div>
        </div>
    </div>
    <div>
        <asp:Label ID="lblShowText" CssClass="lblShow-text" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divViewPymntHist" runat="server">
        <div id="viewTable" class="table-responsive">
            <asp:Label ID="lblheading" runat="server" Text=""></asp:Label>
            <br />
            <asp:GridView ID="grdPymntHistDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive white-bg table-striped"
                HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPymntHistDtls_RowDataBound"
                ShowFooter="true">
                <Columns>
                    <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Date" NullDisplayText="-" DataField="MobileNo">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Mode of Payment" NullDisplayText="-" DataField="Address">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Payment Amount" NullDisplayText="-" DataField="EmailId">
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
                <PagerStyle CssClass="paging" />
            </asp:GridView>
        </div>
        <asp:UpdateProgress ID="updateProgress" runat="server">
            <ProgressTemplate>
                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0;
                    right: 0; left: 0; z-index: 9999999; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';
                    filter: alpha(opacity=50); -moz-opacity: 0.5; opacity: 0.5; background-color: #000;">
                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/img/LoadingNew.gif"
                        AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed;
                        top: 10%; left: 40%;" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <script type="text/javascript" language="javascript">
        //        $(document).ready(function () {
        function pageLoad() {
            $(function () {
                $('#<%=ddlShopCmplx.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlShop.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlShopOwner.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            $('#<%=btnShow.ClientID%>').click(function (e) {
                if (!ValidateDropdown('<%=ddlShopCmplx.ClientID%>', 'Shopping Complex')) {
                    $('#mainContent_ddlShopCmplx_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlShop.ClientID%>', 'Shop No.')) {
                    $('#mainContent_ddlShop_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlShopOwner.ClientID%>', 'Shop Owner')) {
                    $('#mainContent_ddlShopOwner_chzn_anc').focus();
                    return false;
                }
            });
        }
        window.onload = function () {
            $('#mainContent_ddlShopCmplx_chzn_anc').focus();
        }
    </script>
</asp:Content>
