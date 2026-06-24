<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="MISReportBus, App_Web_misreportbus.aspx.77f6ee84" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

  <script type="text/javascript" language="javascript">

      MasterTitle = "MIS Report";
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
                                            <a href="RptonBusBookngDtl.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                                                title="Report on Date wise Bus Booking"><strong>Report on Date wise Bus Booking</strong>
                                            </a>
                                        </td>
                                    </tr>
                                    <%--<tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="RptonTransptwiseVehicleDtl.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                                                title="Report on Bus wise Booking"><strong>Report on Bus wise Booking</strong>
                                            </a>
                                        </td>
                                    </tr>--%>
                                </tbody>
                            </table>
                        </div>
			

          
 
        
</asp:Content>
