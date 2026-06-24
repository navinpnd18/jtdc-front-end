<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ViewTndrDoc, App_Web_viewtndrdoc.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Publish Tender";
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
    <%--<asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>--%>
    <%--    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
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
                <td>
                    Attachment Category
                </td>
                <td align="center">
                    :
                </td>
                <td width="190">
                    <asp:DropDownList ID="ddlAtchmentCat" runat="server" CssClass="form-control" TabIndex="14">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="1">Tender Notification</asp:ListItem>
                        <asp:ListItem Value="2">Tender Document</asp:ListItem>
                        <asp:ListItem Value="3">Private Tender Document</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                <td>
                    <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                        OnClick="btnShow_Click" />
                </td>
            </tr>
        </table>
    </div>
    <div style="float: right" id="divPagingShow" runat="server">
        Results <span class="text-muted">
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
    <div>
        <div id="viewTable" class="table-responsive">
            <asp:GridView ID="grdTndrDoc" runat="server" AutoGenerateColumns="False" CellPadding="0"
                EmptyDataText="No Record Found!" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                Width="100%" DataKeyNames="UploadDocId" OnRowCommand="grdTndrDoc_RowCommand"
                OnRowDataBound="grdTndrDoc_RowDataBound">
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
                    <%-- <asp:BoundField HeaderText="Tender No." DataField="TenderNo" />
                            <asp:BoundField HeaderText="Work No" DataField="WorkNo" />--%>
                    <asp:BoundField HeaderText="Document Name" DataField="AttachMntNm" />
                    <%--<asp:BoundField HeaderText="File Name" DataField="UploadFile" />--%>
                    <asp:TemplateField HeaderText="File Name">
                        <ItemTemplate>
                            <%--<a id="ancDwld" runat="server" target="_blank" title="Download Document"><%#Eval("UploadFile")%>
                            </a>
                            <asp:Label ID="lblFile" runat="server" Text='<%#Eval("UploadFile") %>'></asp:Label>--%>
                            <asp:LinkButton ID="DownloadLnk" OnClick="Download_Click" class="btn  btn-xs bigger btn-info"
                                CommandName='<%#Eval("UploadFile") %>' Font-Underline="false" runat="server"
                                ToolTip="Download Link"><%# Eval("UploadFile")%></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                        ItemStyle-CssClass="noprint">
                        <HeaderTemplate>
                            Action
                        </HeaderTemplate>
                        <%--<ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="download" CommandArgument='<%# Eval("UploadFile") %>'>Download</asp:LinkButton>
                                   
                                    </ItemTemplate>--%>
                        <ItemTemplate>
                            <a class="btn btn-xs bigger btn-primary" href="../TenderProcess/AddTndrDoc.aspx?TNID=<%# DataBinder.Eval(Container.DataItem,"UploadDocId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=176"
                                title="View Detail"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                </i></a>
                        </ItemTemplate>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle CssClass="noPrint"></HeaderStyle>
                        <ItemStyle CssClass="noprint"></ItemStyle>
                    </asp:TemplateField>
                </Columns>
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
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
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
    </script>
</asp:Content>
