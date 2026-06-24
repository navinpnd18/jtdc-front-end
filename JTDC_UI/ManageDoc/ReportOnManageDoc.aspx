<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ReportOnManageDoc" CodeFile="ReportOnManageDoc.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Mis Report";

        printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <table border="0" cellspacing="0" cellpadding="0">
            <tbody>
                <tr>
                    <td>
                        Catagory Name
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="200">
                        <asp:DropDownList ID="ddlCatagoryNm" Width="200px" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </td>
                    <td width="15">
                        &nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnShow" CssClass="btn btn-danger btn-sm" runat="server" Text="Show"
                            OnClick="btnShow_Click" />
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <div class="table-responsive">
                    <div id="viewTable" class="table-responsive">
                        <asp:GridView ID="grdMngDocMis" runat="server" AutoGenerateColumns="False" CellPadding="0"
                            ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                            Width="100%" DataKeyNames="FileName" OnPageIndexChanging="grdMngDocMis_PageIndexChanging"
                            OnRowCommand="grdMngDocMis_RowCommand" OnRowDataBound="grdMngDocMis_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="Sl#." HeaderStyle-Width="40px">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Category Name" DataField="CatagoryName" />
                                <asp:BoundField HeaderText="Title" DataField="Title" />
                                <asp:BoundField HeaderText="File Name" DataField="FileName" />
                                <asp:BoundField HeaderText="Description" DataField="Description" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <%--<asp:UpdatePanel runat="server" ID="U1">
                                            <ContentTemplate>--%>
                                        <a id="ancDwld" runat="server" target="_blank" title="Download Document">Download
                                           </a>
                                        <asp:Label ID="lblFile" runat="server" Text="Download"></asp:Label>
                                        <%--<asp:LinkButton ID="lnkDownload" runat="server" CommandName="download" CommandArgument='<%# Eval("FileName") %>'>Download</asp:LinkButton>--%>
                                        <%--</ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="lnkDownload" />
                                            </Triggers>
                                        </asp:UpdatePanel>--%>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" VerticalAlign="Middle" CssClass="NOPRINT" />
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" CssClass="NOPRINT" />
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                    No Records Found.
                                </div>
                            </EmptyDataTemplate>
                            <HeaderStyle Font-Bold="True" />
                            <PagerSettings FirstPageText="first" LastPageText="last" PageButtonCount="4" />
                            <PagerStyle CssClass="paging noprint" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
