<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RptonRevenueColl" CodeFile="RptonRevenueColl.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Total Revenue Collection";
        printMe = true;
        backMe = true;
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
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12 form-horizontal">
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Property Type</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Year</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlFinYear" runat="server" CssClass="form-control" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlFinYear_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                From Date</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%;">
                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                To Date</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%;">
                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="col-sm-1">
                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                    OnClick="btnShow_Click" />
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <div style="float: right;" id="divPagingShow" runat="server">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged"
                AutoPostBack="true">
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
        <asp:GridView ID="grdTransport" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="grdTransport_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="Sl#" DataField="SlNo"></asp:BoundField>
                <asp:TemplateField HeaderText="Unit Name">
                    <ItemTemplate>
                        <%--<asp:Label ID="lblUnitnm" runat="server" Text='<%#Eval("UnitName") %>'></asp:Label>--%>
                        <asp:LinkButton ID="LinkUnitNm" Font-Underline="false" runat="server" ToolTip='<%#Eval("UnitName") %>'
                            PostBackUrl='<%# "~/TaxesRevenue/RptOnRevenueDetail.aspx?PropertyId="+Eval("PropertyID")+ "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] %>'><%#Eval("UnitName") %></asp:LinkButton>
                    </ItemTemplate>
                    <FooterTemplate>
                        Total
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Revenue(Including Tax)">
                    <ItemTemplate>
                        <asp:Label ID="lblRevenue" runat="server" Text='<%#Eval("Revenue") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTRevenue" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Agent Commission">
                    <ItemTemplate>
                        <asp:Label ID="lblAgentComm" runat="server" Text='<%#Eval("AgentComision") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTAgentComm" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tax Type">
                    <ItemTemplate>
                        <asp:Label ID="lblTaxType" runat="server" Text='<%#Eval("TaxType") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTTaxType" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tax Amount">
                    <ItemTemplate>
                        <asp:Label ID="lblTaxAmount" runat="server" Text='<%#Eval("TaxAmount") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTTaxAmount" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Tax Amount">
                    <ItemTemplate>
                        <asp:Label ID="lblTax" runat="server" Text='<%#Eval("Tax") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTTax" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Revenue(Excluding Tax)">
                    <ItemTemplate>
                        <asp:Label ID="lblGrandRevenue" runat="server" Text='<%#Eval("TotalRevenue") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotalRevenue" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <FooterStyle Font-Bold="true" />
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {
            groupTable($('#mainContent_grdTransport tr:has(td)'), 0, 4);
            groupTable($('#mainContent_grdTransport tr:has(td)'), 6, 2);
            $('#mainContent_grdTransport .deleted').remove();
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

        });
        $('.viewDetail').click(function () {
            var location_detl_hdr = 'View details';
            var location_detl_body_cnt = 'ReportViewDetails.aspx';
            var frm_hit = 250;
            var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
            openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnID"]').val(), location_detl_ftr, frm_hit);
        });
        $("#mainContent_btnShow").click(function (e) {
            if (!BlankTextBox('mainContent_txtFromDate', 'From Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtToDate', 'To Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtFromDate', 'mainContent_txtToDate', 'From From', 'To UpTo')) {
                return false;
            };
        });
    </script>
</asp:Content>
