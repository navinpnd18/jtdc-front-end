<%@ page language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="DocumentCategory" CodeFile="DocumentCategory.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Document Category";
        indicate = true;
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
    <asp:UpdatePanel ID="u1" runat="server">
        <ContentTemplate>
            <div class="table-responsive">
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="150">
                                Category Name
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:TextBox ID="txtCategory" CssClass="form-control" runat="server"></asp:TextBox>
                                <span class="requireed">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Descrption
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" TextMode="MultiLine"
                                    Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                                (Maximum&nbsp;
                                <asp:Label ID="lblDesc" runat="server" Text="400" ForeColor="Red"></asp:Label>
                                &nbsp; characters allowed)
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="16" OnClick="btnSubmit_Click" />
                        <asp:HiddenField ID="hdnfldSub" runat="server" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" OnClick="btnReset_Click" />
                    </div>
                </div>
                <div class="form-group">
                    <div style="float: right" id="divPagingShow" runat="server">
                        <span class="text-muted">Results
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
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <div id="viewTable" class="table-responsive">
                                    <asp:GridView ID="grdDocuments" runat="server" AutoGenerateColumns="false" DataKeyNames="CatgoryId"
                                        Width="100%" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="40px">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CatgoryName" HeaderText="Catgory Name" />
                                            <asp:BoundField DataField="Description" HeaderText="Description" />
                                            <asp:TemplateField HeaderText="Edit">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" ToolTip="Edit" runat="server" OnClick="lnkEdit_Click"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                </i></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Delete">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkDelete" ToolTip="Delete" runat="server" ForeColor="Red" Font-Bold="true"
                                                        OnClick="lnkDelete_Click" OnClientClick="return confirm('Are you sure you want to Delete?')">X</asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                            <uc1:Pagingnation ID="uclPager" runat="server" />
                            <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            var elem = $("#mainContent_lblDesc");
            $("#mainContent_txtDescription").limiter(400, elem);

        });

        $("#mainContent_btnSubmit").click(function (e) {


            if (!BlankTextBox('mainContent_txtCategory', 'Category Name')) {
                return false;
            };

            if ($("#mainContent_hdnfldSub").val() == "") {
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                if (!confirm('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        });
        

    </script>
</asp:Content>
