<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="reportFeedBackComplainRTI, App_Web_reportfeedbackcomplainrti.aspx.51d5d067" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Report";
   
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 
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
                                            <a href="statusFeedbackAndComplain.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"   title="Report On Tax details">
                                            <strong>Report On Complain</strong>
                                            </a>
                                        </td>
                                    </tr>
                                     <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="statusReportRTI.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"    title="Report On Category Wise Tax details">
                                            <strong>Report On RTI</strong>
                                            </a>
                                        </td>
                                    </tr>
                                      <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="reportOnFeedback.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"   title="Report On Cat Wise Tax details">
                                            <strong>Report On FeedBack</strong>
                                            </a>
                                        </td>
                                    </tr>
                                   <%--  <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="statusReportRTI.aspx"    title="Report On Cat Wise Tax Collected details"><strong>Report Pending Complain</strong>
                                            </a>
                                        </td>
                                    </tr>--%>
                                     
                                </tbody>
                            </table>
                        </div>



    
</asp:Content>
