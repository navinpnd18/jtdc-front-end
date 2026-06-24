<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_MISReport, App_Web_misreport.aspx.d9beddf6" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "MIS Report"
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="table-responsive" id="viewTable">
        <table class="table table-bordered table-striped table-hover">
            <tbody>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="AgentWiseBookingRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report On Agent Wise Monthly Booking"><strong>Report On Agent Wise Monthly Booking</strong>
                        </a>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</asp:Content>
