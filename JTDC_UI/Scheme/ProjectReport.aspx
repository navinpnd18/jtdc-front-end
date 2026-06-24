<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="Scheme_ProjectReport, App_Web_projectreport.aspx.84e9dcea" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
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
                    <%--<a href="RptJTDCProperty.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Property Report</a>--%>
                    <a href="RptSchemeReport.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Scheme Report</a>
                </td>
            </tr>
        <%--    <tr style="display:none">
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    
                    <a href="RptPhasewiseProgress.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>" >
                        Phase Wise Progress Status Report</a>
                </td>
            </tr>--%>
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <%--<a href="RptJTDCProperty.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Property Report</a>--%>
                    <a href="RptFinantialProgressReport.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Financial Progress Report</a>
                </td>
            </tr>
            <tr>
                <td> 
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <%--<a href="RptHotelTariff.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Report on Hotel Tariff</a>--%>
                    <a href="RptMonthWiseProgressReport.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Monthly Progress Report</a>
                </td>
            </tr>
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <%--<a href="RptRoomDetails.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Report on Room Details</a>--%>
                    <a href="RptMonthWiseProStatusRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Month Wise Progress Status Report</a>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
