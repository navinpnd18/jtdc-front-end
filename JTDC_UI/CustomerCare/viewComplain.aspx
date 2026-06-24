<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewOnlineComplain" CodeFile="viewComplain.aspx.cs" enableviewstatemac="false" enablesessionstate="True" enableeventvalidation="false" validaterequest="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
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
    <script type="text/javascript">
        MasterTitle = "View Complaint";
        printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Enter Token No.</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:TextBox ID="txtTokenId" PlaceHolder="Token No" runat="server" CssClass="form-control"></asp:TextBox>
                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtTokenId"
                    FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                </cc1:FilteredTextBoxExtender>
            </div>
            <label class="col-sm-2 control-label no-padding-right">
                Registration Date</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <div class="input-group">
                    <asp:TextBox ID="txtRegddt" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy" OnTextChanged="txtRegddt_TextChanged" AutoPostBack="True"></asp:TextBox><span
                            class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="clearfix">
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Complaint Catagory</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlCompCatg" runat="server" CssClass="form-control" onchange="return drpchange();">
                </asp:DropDownList>
            </div>
            <label class="col-sm-2 control-label no-padding-right">
                Complaint Status</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlSts" runat="server" CssClass="form-control" onchange="return drpchange();">
                </asp:DropDownList>
            </div>
            <div class="col-lg-2 col-sm-2">
                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="View"
                    TabIndex="16" OnClick="btnShow_Click" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    TabIndex="17" OnClick="btnReset_Click" />
            </div>
            <div class="clearfix">
            </div>
        </div>
    </div>
    <div style="width: inherit; height: 40px;" align="right">
        <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
            Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;" />
    </div>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-10">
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
    <div id="viewTable">
        <div class="table-responsive">
            <asp:GridView ID="grdComplaint" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive white-bg table-striped"
                DataKeyNames="ComplaintId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdComplaint_RowDataBound">
                <Columns>
                    <asp:BoundField HeaderText="Sl #">
                        <HeaderStyle Width="55px" />
                        <ItemStyle Width="5%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Token No" DataField="TokenId">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Complainant Name" DataField="ComplaintName">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Complaint Category" DataField="ComplaintCategoryName">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Complaint Date and Time" DataField="ComplaintDt">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Status" DataField="StatusName">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Location" DataField="DistName">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Action To Be Taken By
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblActionTobetakenBy" runat="server" Text=""></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Width="20%" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Action Taken By
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblActiontakenBy" runat="server" Text=""></asp:Label>
                        </ItemTemplate>
                        <ItemStyle Width="20%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            View Details
                        </HeaderTemplate>
                        <ItemTemplate>
                            <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                                class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                            <asp:HiddenField ID="hdnComId" runat="server" Value='<%#Eval("ComplaintId") %>' />
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="100px" />
                        <ItemStyle Width="5%" />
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
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <script type="text/javascript" language="javascript">

        Sys.Application.add_load(function () {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $('.viewDetail').click(function () {
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'viewComplaintPopup.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?ComId=' + $(this).parent().find('input:hidden[name$="hdnComId"]').val(), location_detl_ftr, frm_hit);
            });
            $("[id*=img_export]").click(function (e) {
                var a = document.createElement('a');
                var data_type = 'data:application/vnd.ms-excel';
                var table_div = document.getElementById('viewTable');
                var table_html = table_div.outerHTML.replace(/ /g, '%20');
                a.href = data_type + ', ' + table_html;
                a.download = 'Complain Report' + '.xls';
                a.click();
                e.preventDefault();
            });

        });

        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            $('.viewDetail').click(function () {
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'viewComplaintPopup.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?ComId=' + $(this).parent().find('input:hidden[name$="hdnComId"]').val(), location_detl_ftr, frm_hit);
            });
        }

        function drpchange() {
            $('#mainContent_txtTokenId').val('');
        }

    </script>
</asp:Content>
