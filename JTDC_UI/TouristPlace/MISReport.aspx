<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="reportOnTouristManagement, App_Web_misreport.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Tourist Report";
    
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
                        <a href="reportOnTourPackage.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report on Tour Package"><strong>Report on Tour Package</strong> </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="reportOnTourPackageBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report on Tour Package Booking"><strong>Report on Tour Package Booking</strong>
                        </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="RPTConsolidated.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report on Consolidation of Tour Package Booking"><strong>Report on Consolidation
                                of Tour Package Booking</strong> </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="TourPackageOnlineOfflineCancelRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report on Tour Package Booking Cancel"><strong>Report on Tour Package Booking
                                Cancel</strong> </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="reportOnLocalSitePackage.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report On Local Sightseeing"><strong>Report On Local Sightseeing</strong>
                        </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="reportOnLocalSitePackageBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report On Local Sightseeing Booking"><strong>Report On Local Sightseeing Booking</strong>
                        </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="LocalRPTConsolidated.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report on Consolidation of Local Sightseeing Booking"><strong>Report on Consolidation
                                of Local Sightseeing Booking</strong> </a>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="40">
                        <i class="fa fa-list-alt"></i>
                    </td>
                    <td>
                        <a href="LocalSightOnlineOfflineCancelRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>"
                            title="Report on Local Sightseeing Booking Cancel"><strong>Report on Local Sightseeing Booking Cancel</strong> </a>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</asp:Content>
