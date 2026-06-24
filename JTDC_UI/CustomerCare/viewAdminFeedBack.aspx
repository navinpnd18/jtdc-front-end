<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewAdminFeedBack" CodeFile="viewAdminFeedBack.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Feedback Details";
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
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Enter Token No.</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:TextBox ID="txtTokenNo" PlaceHolder="Token No" runat="server" CssClass="form-control"></asp:TextBox>
                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtTokenNo"
                    FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                </cc1:FilteredTextBoxExtender>
            </div>
            <div class="col-sm-2">
                <asp:Button ID="btnshow" class="btn btn-success btn-sm" runat="server" Text="Show"
                    OnClick="btnshow_Click" />
            </div>
            <div class="clearfix">
            </div>
        </div>
    </div>
    <div style="width: inherit; height: 40px;" align="right">
        <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
            Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;" />
    </div>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-15">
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
    <div class="table-responsive">
        <div id="viewTable">
            <asp:GridView ID="grdFeedback" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-striped table-responsive white-bg"
                DataKeyNames="FeedbackId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdFeedback_RowDataBound">
                <Columns>
                    <asp:BoundField HeaderText="Sl #">
                        <HeaderStyle Width="55px" />
                        <ItemStyle Width="5%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Token No" DataField="TokenId">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Feedback Provided by" DataField="Name">
                        <HeaderStyle Width="10%" />
                        <ItemStyle Width="12%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Email Id" DataField="EmailId">
                        <ItemStyle />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Phone" DataField="Phone">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Feedback
                        </HeaderTemplate>
                        <ItemTemplate>
                            <a class="viewDetail" href="#" title="View Detail">
                                <asp:Label ID="lblfeedbk" runat="server" Text='<%#Eval("Subjectt") %>'></asp:Label>
                            </a>
                            <asp:HiddenField ID="hdnFeedback" Value='<%#Eval("TokenId") %>' runat="server" />
                        </ItemTemplate>
                        <ItemStyle Width="20%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" DataField="CreatedOn">
                        <ItemStyle Width="20%" />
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
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <asp:HiddenField ID="csrfval" runat="server" />
    <script type="text/javascript">

        $('.popUp').popover();

        $(document).ready(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });
        });
        Sys.Application.add_load(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });

            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'FeedbackDetail.aspx';
                var frm_hit = 100;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                openPageModal(location_detl_hdr, location_detl_body_cnt + '?TokenId=' + $(this).parent().find('input:hidden[name$="hdnFeedback"]').val(), location_detl_ftr, frm_hit);
            });

            $("#mainContent_btnDelete").click(function (e) {

                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Delete');
                    e.preventDefault();
                    return;
                }
                if (!confirm('Are you sure you want to Delete?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
            $("[id*=img_export]").click(function (e) {


                var a = document.createElement('a');

                var data_type = 'data:application/vnd.ms-excel';
                var table_div = document.getElementById('viewTable');
                var table_html = table_div.outerHTML.replace(/ /g, '%20');

                a.href = data_type + ', ' + table_html;
                a.download = 'Feedback Report' + '.xls';
                a.click();
                e.preventDefault();
            });
        });

    
    </script>
</asp:Content>
