<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="RptJTDCShoppingComplex.aspx.cs" Inherits="PropertyMgmt_RptJTDCShoppingComplex" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Lease Property Details"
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Shopping Complex</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShopingComplx" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlShopingComplx_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-lg-1 col-sm-2">
                    Shop No.</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShop" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <div style="float: right" id="divPagingShow" runat="server">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdShopComplxDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive table-striped"
            DataKeyNames="" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdShopComplxDtls_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Shopping Complex Name" NullDisplayText="-" DataField="ShoppingComplexName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Shop No." NullDisplayText="-" DataField="ShopNo">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Owner Name" NullDisplayText="-" DataField="ShopOwnerName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Mobile No." NullDisplayText="-" DataField="MobileNo">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Email Id" NullDisplayText="-" DataField="EmailId">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Agreement Period" NullDisplayText="-" DataField="AgreementPeriod">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Agreement Status" NullDisplayText="-" DataField="DueDate">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Payment Schedule Details" HeaderStyle-CssClass="noPrint"
                    ItemStyle-CssClass="noPrint">
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewSchDetail" href="#" title="View Payment Schedule Detail"
                            data-paymentconfigid='<%#String.Format("{0}",Eval("PaymentConfigId"))%>'><i class="ace-icon fa fa-eye icon-only bigger-110">
                            </i></a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Payment History" HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewHistDetail" href="#" title="View Payment History Detail"
                            data-propertyid='<%#String.Format("{0}",Eval("ShoppingComplexId"))%>' data-shopid='<%#String.Format("{0}",Eval("ShopId"))%>'
                            data-licenseid='<%#String.Format("{0}",Eval("ShopOwnerShipId"))%>'><i class="ace-icon fa fa-eye icon-only bigger-110">
                            </i></a>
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
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <script type="text/javascript" language="javascript">
        //        $(document).ready(function () {
        window.onload = function () {
            $('#mainContent_ddlShopingComplx_chzn_anc').focus();
        }
        function pageLoad() {
            $(function () {
                $('#<%=ddlShopingComplx.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlShop.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            var location_PaySchdetl_hdr = 'View Payment Schedule Details';
            var location_PaySchdetl_body_cnt = 'RptShoppingComplexPaymentSchedulePopUp.aspx';
            var frm_hit = 350;
            var location_PaySchdetl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewSchDetail').click(function () {
                var thisId = $(this).attr('data-PaymentConfigId');
                openPageModal(location_PaySchdetl_hdr, location_PaySchdetl_body_cnt + "?ConFgDtlId=" + thisId, location_PaySchdetl_ftr, frm_hit);
            });
            var location_PayHistdetl_hdr = 'View Payment History Details';
            var location_PayHistdetl_body_cnt = 'RptShoppingComplexPaymentHistoryPopUp.aspx';
            var location_PayHistdetl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewHistDetail').click(function () {
                var thisId = $(this).attr('data-PropertyId');
                var ShpId = $(this).attr('data-ShopId');
                var LncsId = $(this).attr('data-LicenseId');
                openPageModal(location_PayHistdetl_hdr, location_PayHistdetl_body_cnt + "?ComplxId=" + thisId + "&ShpId=" + ShpId + "&LicnsId=" + LncsId, location_PayHistdetl_ftr, frm_hit);
            });
        }
    </script>
</asp:Content>
