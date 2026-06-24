<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="MISReport, App_Web_misreport.aspx.856ebdcb" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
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
                                            <a href="ReportonBookingDetails.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                                                title="Report on Booking details"><strong>Booking details </strong>
                                            </a>
                                        </td>
                                    </tr>
                                     <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="ReportonCancelationDetails.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                                                title="Report on Cancellation details"><strong>Cancellation details</strong>
                                            </a>
                                        </td>
                                    </tr>
                                     <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="ReportonRevinewCollect.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                                                title="Report On Revinew collected"><strong>Revinew collected</strong>
                                            </a>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
			

 
        
</asp:Content>
