<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="MISReport.aspx.cs" Inherits="MISReport2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "MIS Reports";
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive" id="viewTable">
        <table class="table table-bordered table-striped table-hover">
            <tbody>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="RptonHotelAffili.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="View Private Hotels"><strong>Report on hotel affiliation</strong>
                        </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="RptonTransportAffili.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="View Private Transporter"><strong>Report on transport affiliation</strong>
                        </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="RptonAgentAffili.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="View Private Agent"><strong>Report on sales agent affiliation</strong>
                        </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="AgentCommissionRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Agent Transaction"><strong>Agent Commission Report</strong>
                        </a>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</asp:Content>
