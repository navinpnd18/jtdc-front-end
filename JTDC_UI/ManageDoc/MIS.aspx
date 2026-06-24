<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="MIS, App_Web_mis.aspx.311fbf7c" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Mis Report";

//    printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive" id="viewTable">
                            <table class="table table-bordered table-striped table-hover">
                                <tbody>
                                    <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="ReportOnManageDoc.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                                                title="Report on Manage Document"><strong>Report on List of Document</strong>
                                            </a>
                                        </td>
                                    </tr>
                                     
                                </tbody>
                            </table>
                        </div>
</asp:Content>
