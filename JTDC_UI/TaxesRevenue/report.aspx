<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="report.aspx.cs" Inherits="JTDC_UI.TaxesRevenue.report" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Report";
    
   
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server"><br />

  <div class="clearfix">
  </div>
   
   <div class="table-responsive" id="viewTable">
                            <table class="table table-bordered table-striped table-hover">
                                <tbody>
                                    <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="reportOnAllTaxDetails.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                                                title="Report On Tax details"><strong>Revenue wiseTax Report</strong>
                                            </a>
                                        </td>
                                    </tr>
                                     <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="reportOnCatagoryWiseTax.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"   title="Report On Cat Wise Tax details">
                                            <strong>Category wise Tax Report</strong>
                                            </a>
                                        </td>
                                    </tr>
                                      <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="Miscellaneousreport.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"   title="Report On Cat Wise Tax details">
                                            <strong>Miscellaneous Report</strong>
                                            </a>
                                        </td>
                                    </tr>
                                      <tr>
                                                    <td>
                                                        <i class="fa fa-list-alt"></i>
                                                    </td>
                                                    <td align="left">
                                                        <a href="RptAgentwiseComminsion.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"> <strong>Commission Report</strong></a>
                                                    </td>
                                                </tr>       
                                   <%--  <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="reportOnCategoryWiseTaxCollected.aspx" title="Report On Cat Wise Tax Collected details"><strong>Report On Cat Wise Tax Collected</strong>
                                            </a>
                                        </td>
                                    </tr>
                                     <tr>
                                        <td align="center" width="40">
                                           <i class="fa fa-list-alt"></i></td>
                                        <td>
                                             <a href="reportOnCategoryWiseTaxCollected.aspx"  title="Report On Date Wise Tax Collected details"><strong>Report On Date Wise Tax Collected</strong>
                                            </a></td>
                                    </tr>--%>
                                </tbody>
                            </table>
                        </div>
</asp:Content>
