<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="CommissionPaymentHistroy" CodeFile="CommissionPaymentHistroy.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Payment History";
    printMe = true;
    indicate = true;
    </script>
    <style type="text/css">
        #mainContent_lblShowText
        {
            margin: 20px auto;
            text-align: center;
            display: block;
            color: #989898;
            font-family: Verdana;
            font-size: 20px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Authority Type</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlAuthorityType" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlAuthorityType_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-lg-1 col-sm-2">
                    Authority</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlAuthority" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlAuthority_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
    </div>
    <div>
        <asp:Label ID="lblShowText" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divViewInvoiceDtls" runat="server">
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
            <asp:GridView ID="grdInvoiceDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader">
                <Columns>
                    <asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Date" NullDisplayText="-" DataField="EffectOn">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Mode of Payment" NullDisplayText="-" DataField="EffectTo">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Payment Amount" NullDisplayText="-" DataField="CommissionConfigDetails">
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
                <PagerStyle CssClass="paging" />
            </asp:GridView>
        </div>
        <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    </div>
    <script type="text/javascript" language="javascript">
        //        $(document).ready(function () {
        window.onload = function () {
            $('#mainContent_ddlAuthorityType_chzn_anc').focus();
        }
        function pageLoad() {
            $(function () {
                $('#<%=ddlAuthorityType.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAuthority.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
        }
    </script>
</asp:Content>
