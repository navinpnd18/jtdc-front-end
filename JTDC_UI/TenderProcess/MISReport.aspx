<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="MISReport, App_Web_misreport.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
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
                                                        <a href="RptTenderReport.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Placewise Tender Report</a>
                                                    </td>
                                                </tr>  
                                                    <tr>
                                                    <td>
                                                        <i class="fa fa-list-alt"></i>
                                                    </td>
                                                    <td align="left">
                                                        <a href="RptBidderReport.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">Report on Bidders for the Tender</a>
                                                    </td>
                                                </tr> 
                                                                                 
                                                </table>
            </div>
</asp:Content>
