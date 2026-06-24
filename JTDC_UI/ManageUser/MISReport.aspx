<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ManageUser_MISReport, App_Web_misreport.aspx.e68e7b2d" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "MIS Report"
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="table-responsive">
        <table class="table table-striped table-hover table-bordered">
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="NotificRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Upload Notification Document Details</a>
                </td>
            </tr>
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="EmplyDirectoryRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Employee Directory Details</a>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
