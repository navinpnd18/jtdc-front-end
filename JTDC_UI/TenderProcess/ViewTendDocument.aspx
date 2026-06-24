<%@ page title="" masterpagefile="~/DefaultMaster.Master" language="C#" autoeventwireup="true" enableeventvalidation="false" inherits="ViewTendDocument, App_Web_viewtenddocument.aspx.8a32ac66" trace="true" tracemode="SortByCategory" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Tender Document";

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <%-- <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
            <div >
                <table border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            Tender No.
                        </td>
                        <td align="center">
                            :
                        </td>
                        <td width="190">
                            <asp:DropDownList ID="ddl" runat="server" AutoPostBack="true" 
                             OnSelectedIndexChanged="ddl_SelectedIndexChanged">
                                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                <asp:ListItem Value="20">20</asp:ListItem>
                                <asp:ListItem Value="50">50</asp:ListItem>
                                <asp:ListItem Value="100">100</asp:ListItem>
                                <asp:ListItem Value="500">500</asp:ListItem>
                            </asp:DropDownList>
                          <%--  <asp:DropDownList ID="ddl" runat="server" OnSelectedIndexChanged="ddlTenderNoEvent"
                                AutoPostBack="true">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>--%>
                        </td>
                        <td>
                            Work No.
                        </td>
                        <td align="center">
                            :
                        </td>
                        <td width="190">
                            <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" AutoPostBack="true"
                                TabIndex="14" onselectedindexchanged="ddlWorkNo_SelectedIndexChanged">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                 <asp:ListItem Value="1">--V--</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            Attachment Category
                        </td>
                        <td align="center">
                            :
                        </td>
                        <td width="190">
                            <asp:DropDownList ID="ddAtchmentCat" runat="server" CssClass="form-control" TabIndex="14">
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
            <div class="text-right">
                Results
            </div>
            <div style="float: right" id="divPagingShow" runat="server">
                <span class="text-muted">
                    <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                    -
                    <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                    of
                    <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
                    <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true">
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
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" Width="100%" DataKeyNames="UploadDocId">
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
                            <asp:BoundField HeaderText="Tender No." DataField="TenderNo" />
                            <asp:BoundField HeaderText="Work No" DataField="WorkNo" />
                            <asp:BoundField HeaderText="Document Name" DataField="AttachMntNm" />
                            <asp:BoundField HeaderText="File Name" DataField="UploadFile" />
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noprint">
                                <HeaderTemplate>
                                    Action
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%--<a class="btn btn-xs bigger btn-primary" href="../TenderProcess/AddTenderDocument.aspx?TNID=<%# DataBinder.Eval(Container.DataItem,"UploadDocId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=176"
                                        title="View Detail"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                        </i></a>--%>
                                         <asp:LinkButton ID="Edit" runat="server" OnClick="Action_Click" ToolTip="Action" CommandName='<%#Eval("UploadDocId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                                </ItemTemplate>
                                <FooterStyle CssClass="noPrint"></FooterStyle>
                                <HeaderStyle CssClass="noPrint"></HeaderStyle>
                                <ItemStyle CssClass="noprint"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <%--<EmptyDataTemplate>
                                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                    No Records Found.
                                </div>
                            </EmptyDataTemplate>--%>
                        <HeaderStyle Font-Bold="True" />
                        <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="4" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
                </div>
                <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                    <%--<uc1:Pagingnation ID="uclPager" runat="server" />--%>
                    <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                </div>
            </div>
            <asp:Button ID="btnDelete" CssClass="btn btn-danger btn-sm" runat="server" Text="Delete" />
       <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
