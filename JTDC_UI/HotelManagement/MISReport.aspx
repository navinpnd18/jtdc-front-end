<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="MISReport, App_Web_misreport.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "MIS Report"
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
    <div class="table-responsive">
        <table class="table table-striped table-hover table-bordered">
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="ReportOnUnitWiseOccu.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Unit Wise Occupancy </a>
                </td>
            </tr>
             <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="ReportonDailyOccupancy.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Daily Occupancy </a>
                </td>
            </tr>
             <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="ReportonOnlineBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Online Booking </a>
                </td>
            </tr>
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="ReportOnDayWiseOccu.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Date Wise Occupancy</a>
                </td>
            </tr>
           <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="HotelWiseMnthlyOcupncyRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Hotel Wise Monthly Occupancy</a>
                </td>
            </tr>
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="MnthWiseHotelOcupncyRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Month Wise Hotel Occupancy</a>
                </td>
            </tr>
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="HotelWiseMnthlyCancelRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Hotel Wise Monthly Booking Cancel</a>
                </td>
            </tr>
             <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="ReportonExtendedBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Extended Hotel Booking</a>
                </td>
            </tr>
           <%-- <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="ReportonCancelCounterBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Cancel Counter Booking</a>
                </td>
            </tr>--%>
            <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="ConsolidatedReportOfHotelBooking.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Consolidated Report of Hotel Booking</a>
                </td>
            </tr>
             <tr>
                <td>
                    <i class="fa fa-list-alt"></i>
                </td>
                <td align="left">
                    <a href="HotelWiseOnlineOfflineCancelRpt.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>">
                        Report On Hotel Wise Booking Cancel</a>
                </td>
            </tr>
        </table>
    </div>
    </div>
</asp:Content>
