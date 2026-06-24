<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="MISReport.aspx.cs" Inherits="MISReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
MasterTitle="MIS Report"
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
            <div class="table-responsive">
          <table class="table table-striped table-hover table-bordered">  
                                                <tr>
                                                    <td>
                                                        <i class="fa fa-list-alt"></i>
                                                    </td>
                                                    <td align="left">
                                                        <%--<a href="RptJTDCProperty.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Property Report</a>--%>
                                                        <a href="RptJTDCProperty.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Property Details Report</a>
                                                    </td>
                                                </tr>  
                                                    <tr>
                                                    <td>
                                                        <i class="fa fa-list-alt"></i>
                                                    </td>
                                                    <td align="left">
                                                        <%--<a href="RptHotelTariff.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Report on Hotel Tariff</a>--%>
                                                        <a href="RptJTDCLeaseProperty.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">On License Fee Property Details Report</a>
                                                    </td>
                                                </tr>      
                                                    <tr>
                                                    <td>
                                                        <i class="fa fa-list-alt"></i>
                                                    </td>
                                                    <td align="left">
                                                        <%--<a href="RptRoomDetails.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Report on Room Details</a>--%>
                                                        <a href="RptJTDCShoppingComplex.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Shopping Complex Details Report</a>
                                                    </td>
                                                </tr>
                                                    <tr>
                                                    <td>
                                                        <i class="fa fa-list-alt"></i>
                                                    </td>
                                                    <td align="left">
                                                        <a href="RptNxtDueLeasPrprtyPymnt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Next Payment Due Date Of On License Fee Property </a>
                                                    </td>
                                                </tr>          
                                                 <tr>
                                                    <td>
                                                        <i class="fa fa-list-alt"></i>
                                                    </td>
                                                    <td align="left">
                                                        <a href="RptNxtDueShopCmplxPymnt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Next Payment Due Date Of Shopping Complex </a>
                                                    </td>
                                                </tr>                                        
                                                </table>
            </div>
</asp:Content>
