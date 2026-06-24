<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="CommitteSetupView, App_Web_committesetupview.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Committe Set Up"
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
    <script src="../js/custom.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
              <%--  <label class="col-sm-2">
                    Tender No.</label>--%>
                <%-- <div class="col-sm-4">
                            <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" TabIndex="5">
                                                                                                      
                                    </asp:DropDownList>--%>
                <%--  <span class="requireed"> *</span>--%>
                <table><tr>
                    <td>
                        Tender No.
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td width="190">
                        <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged"
                            AutoPostBack="true">
                        </asp:DropDownList>
                    </td>
                    <td>
                        Work No.
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td width="190">
                        <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="14">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <%--</div>--%>
                    <td>
                        <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                            OnClick="btnShow_Click" />
                    </td>
                    </tr></table>
            </div>
        </div>
    </div>
   
    <div style="float: right" id="divPagingShow" runat="server">
        <span class="text-muted">
            Results  <asp:Literal ID="litStart" runat="server">1</asp:Literal>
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
    <div>
        <div id="viewTable" class="table-responsive">
            <asp:GridView ID="grdComteSetup" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                HeaderStyle-CssClass="GVHeader" Width="100%" DataKeyNames="commitsetid">
                <Columns>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                        ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSelectSingle" class="RowCheck" runat="server" />
                        </ItemTemplate>
                        <HeaderStyle Width="35px" />
                        <ItemStyle Width="35px" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sl #">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Work No." DataField="WorkNo" />
                    <asp:BoundField HeaderText="Committe Members" DataField="Status" />
                    <asp:BoundField HeaderText="Description" DataField="commitdesc" />
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                        ItemStyle-CssClass="noprint">
                        <HeaderTemplate>
                            Action
                        </HeaderTemplate>
                        <%-- <ItemTemplate>
                                        <asp:LinkButton ID="lnkDownload" runat="server" CommandName="download" CommandArgument='<%# Eval("FileName") %>'>Download</asp:LinkButton>
                                   
                                    </ItemTemplate>--%>
                        <ItemTemplate>
                            <%--<a class="btn btn-xs bigger btn-primary" href="../TenderProcess/CommitteSetup.aspx?CID=<%# DataBinder.Eval(Container.DataItem,"commitsetid") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>"
                                title="View Detail"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                </i></a>--%>

                                <asp:LinkButton ID="Edit" runat="server" OnClick="Action_Click" ToolTip="Action" CommandName='<%#Eval("commitsetid") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                        </ItemTemplate>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle CssClass="noPrint"></HeaderStyle>
                        <ItemStyle CssClass="noprint"></ItemStyle>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                        No Records Found.
                    </div>
                </EmptyDataTemplate>
                <HeaderStyle Font-Bold="True" />
                <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="4" />
                <PagerStyle CssClass="paging" />
            </asp:GridView>
        </div>
        <div style="float: right;" class="noPrint" id="divPaging" runat="server">
            <uc1:Pagingnation ID="uclPager" runat="server" />
            <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
        </div>
    </div>
    <asp:Button ID="btnDelete" CssClass="btn btn-danger btn-sm" runat="server" Text="Delete"
        OnClick="btnDelete_Click" />
    <script type="text/javascript" language="javascript">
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
        $("#mainContent_btnDelete").click(function (e) {
            if (!CheckBeforeDelete('mainContent_grdComteSetup', 1)) {
                return false;
            }
            //            if (!confirm('Are you sure you want to Delete?')) {
            //                return false;
            //            }
            else {
                return true;
            }

        });
    </script>
</asp:Content>
