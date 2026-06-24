<%--'******************************************************************************
//' File Name             :   ReportonCancelCounterBookingPart1.aspx
//' Description           :   View Hotel Wise Monthly Booking Cancel by User through Counter
//' Created by            :   Sonasri Tripathy
//' Created On            :   07-Mar-2017 
//' Modification History  :
//'                           <CR no.>                      <Date>                <Modified by>                        <Modification Summary>'                                                         
//'
//' Register File Name    :   
//' Style sheet           :   
//' JavaScript            :    
//'**************************************************************************************/--%>

<%@ page language="C#" autoeventwireup="true" enableeventvalidation="false" masterpagefile="~/DefaultMaster.Master" inherits="HotelManagement_ReportonCancelCounterBookingPart1" CodeFile="ReportonCancelCounterBookingPart1.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Hotel Wise Monthly Counter Booking Cancel";
    </script>
    <style type="text/css">
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
        }
        .form-group .input-group .input-group-addon span
        {
            line-height: 16px;
        }
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="clearfix">
    </div>
    <div>
    </div>
    <%--<div class="table-responsive">
        <h5>
            <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label></h5>
    </div>--%>
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div style="width: inherit; height: 40px;" align="right">
                <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
                    Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                     />
            <%--    <asp:ImageButton ID="imgPdf" runat="server" ToolTip="Create PDF" ImageUrl="~/img/pdf_image.png"
                    Height="25" Width="30" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnInit="imgPdf_Init" OnClick="imgPdf_Click" />
                    
                    OnClick="img_export_Click"--%>
            </div>
            <div style="float: right" id="divPagingShow" runat="server">
                <span class="text-muted">
                    <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                    -
                    <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                    of
                    <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
                    <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                        <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                        <asp:ListItem Value="20">20</asp:ListItem>
                        <asp:ListItem Value="50">50</asp:ListItem>
                        <asp:ListItem Value="100">100</asp:ListItem>
                        <asp:ListItem Value="500">500</asp:ListItem>
                    </asp:DropDownList>
                </span>
                <asp:HiddenField ID="hdnTotalCount" runat="server" />
            </div>
            <div id="viewTable" class="table-responsive">
            <table>
                    <tr>
                        <td colspan="11" rowspan="2" style="text-align: center;">
                            <h5>
                                <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label></h5>
                        </td>
                    </tr>
                </table>
                <div id="divReport" runat="server">
                    <asp:GridView ID="grdCatgoryDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    SL #
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                    <asp:HiddenField ID="HdnBookingId" runat="server" Value='<%#Eval("intBookingId") %>'>
                                    </asp:HiddenField>
                                </ItemTemplate>
                                <ItemStyle Width="5%" />
                            </asp:TemplateField>
                            <%--<asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>--%>
                            <asp:BoundField HeaderText="Hotel Name" NullDisplayText="-" DataField="UnitName">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Customer Name" DataField="RoomConfig">
                                <ItemStyle Width="12%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Date and Time of Booking" DataField="CheckedInTime">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="CheckIn date" NullDisplayText="-" DataField="FromDate">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="CheckOut date" NullDisplayText="-" DataField="ToDate">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Width="10%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderStyle-CssClass="" ControlStyle-CssClass="" FooterStyle-CssClass=""
                                ItemStyle-CssClass="">
                                <HeaderTemplate>
                                    Booking Ref No</HeaderTemplate>
                                <ItemTemplate>
                                    <%--<asp:LinkButton ID="lnkBtnTicket" class="btn btn-xs bigger btn-primary viewDetail" Text='<%#Eval("TicketNo")  %>' runat="server"></asp:LinkButton>--%>
                                    <%-- <a class="" href="#" title="View Detail">
                            <asp:Label ID="lblBookingRef" runat="server" Text='<%#Eval("vchBookingRefNo")  %>'></asp:Label>
                        </a>--%>
                                    <a href="#" class="viewDetail" data-bookingid='<%#String.Format("{0}",Eval("intBookingId"))%>'>
                                        <%#String.Format("{0}", Eval("vchBookingRefNo"))%></a>
                                </ItemTemplate>
                                <HeaderStyle Width="75px" />
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="No. of Room Booked" DataField="TotalRooms">
                                <ItemStyle Width="8%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Booking Source" DataField="BookingAvail">
                                <ItemStyle Width="8%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Booked By" ItemStyle-Width="12%">
                                <ItemTemplate>
                                    <asp:Label ID="lblExtraPersonName" runat="server" Text='<%#Eval("PriceRange") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTExtraPersonName" runat="server" Text="Total"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="" DataField="CheckedOutTime">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="norecords-found">
                                No Records Found.
                            </div>
                        </EmptyDataTemplate>
                        <HeaderStyle Font-Bold="True" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
                </div>
            </div>
            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {

            //export to excel(3)
            $("[id*=img_export]").click(function (e) {

                var msg = $('[id*=lblmsg]').text();
                var Postfix = msg;
                //creating a temporary HTML link element (they support setting file names)
                var a = document.createElement('a');
                //getting data from our div that contains the HTML table
                var data_type = 'data:application/vnd.ms-excel';
                var table_div = document.getElementById('viewTable');
                var table_html = table_div.outerHTML.replace(/ /g, '%20');
                a.href = data_type + ', ' + table_html;
                //setting the file name
                a.download = Postfix + '.xls';
                //triggering the function
                a.click();
                //just in case, prevent default behaviour
                e.preventDefault();
            });

        });
        function pageLoad() {

            var location_detl_hdr = 'View Hotel Booking Cancel through Counter';
            var location_detl_body_cnt = 'ReportonCancelCounterBookingPart1.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);
            });

//            //export to excel
            //    $("[id$=img_export]").click(function (e) {
            //    $('[id*=grdDailyOccupancy] tr').eq(0).attr('style', 'background-color:BurlyWood'); // For Header Row Background Color
//                window.open('data:application/vnd.ms-excel,' + encodeURIComponent($('div[id$=viewTable]').html()));
//                e.preventDefault();
//            });

 //export to excel
 //            $('[id*=img_export]').on('click', function () {
 //                ExportToExcel('grdCatgoryDtls');
 //                location.reload();
 //            });
        } 
        
//        function ExportToExcel(Id) {
//            var msg = $('[id*=lblmsg]').text();
//            //   alert(msg);
//            var tab_text = "<table border='2px'><tr rowspan='2'><td colspan='11' style='font-size:14.0pt; font-family:Calibri; background:LightCoral; text-align:center;'>" + msg + "</td></tr><tr style='background:BurlyWood;'>";
//            var textRange;
//            var j = 0;
//            tab = document.getElementById(Id);
//            var headerRow = $('[id*=grdCatgoryDtls] tr:first');
//            tab_text += headerRow.html() + '</tr><tr>';
//            var rows = $('[id*=grdCatgoryDtls] tr:not(:has(th))');
//            for (j = 0; j < rows.length; j++) {
//                if ($(rows[j]).css('display') != 'none') {
//                    tab_text = tab_text + rows[j].innerHTML + "</tr>";
//                }
//            }
//            tab_text = tab_text + "</table>";
//            tab_text = tab_text.replace(/<A[^>]*>|<\/A>/g, ""); //remove if u want links in your table
//            tab_text = tab_text.replace(/<img[^>]*>/gi, ""); // remove if u want images in your table
//            tab_text = tab_text.replace(/<input[^>]*>|<\/input>/gi, ""); // reomves input params
//            var ua = window.navigator.userAgent;
//            var msie = ua.indexOf("MSIE ");
//            if (msie > 0 || !!navigator.userAgent.match(/Trident.*rv\:11\./))      // If Internet Explorer
//            {
//                txtArea1.document.open("txt/html", "replace");
//                txtArea1.document.write(tab_text);
//                txtArea1.document.close();
//                txtArea1.focus();
//                sa = txtArea1.document.execCommand("SaveAs", true, Id + ".xls");
//            }
//            else {                 //other browser not tested on IE 11
//                sa = window.open('data:application/vnd.ms-excel,' + encodeURIComponent(tab_text));
//            }
//            return (sa);
//        }

        $(document).ready(function () {

            var location_detl_hdr = 'View Hotel Booking cancel through counter';
            var location_detl_body_cnt = 'ReportonCancelCounterBookingPart1.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);
            });

        });
    </script>
</asp:Content>

