<%@ page language="C#" autoeventwireup="true" inherits="HotelManagement_ReportOnOverBooking" CodeFile="ReportOnOverBooking.aspx.cs" masterpagefile="~/DefaultMaster.Master" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Exception Report of Hotel Booking";
        printMe = true;
        backMe = true;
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
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <%--<div class="clearfix">
    </div>--%>
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="table-responsive">
                <div class="searchTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-2">
                                From Date</label>
                            <div class="col-md-3 col-sm-4">
                                <div class="input-group">
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <label class="col-lg-2 col-sm-2">
                                To Date</label>
                            <div class="col-md-3 col-sm-4">
                                <div class="input-group">
                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-2">
                                Hotel Name</label>
                            <div class="col-md-3 col-sm-4">
                                <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2">
                                <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                                    OnClick="btnShow_Click" OnClientClick="return validate();" />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div style="width: inherit; height: 40px;" align="right">
                <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
                    Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;" />
            </div>
            <div style="float: right" id="divPagingShow" runat="server">
                <span class="text-muted">
                    <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                    -
                    <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                    of
                    <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
                    <asp:DropDownList ID="ddlsize" runat="server" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged"
                        AutoPostBack="true">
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
                        <td colspan="16" rowspan="2" style="text-align: center;">
                            <h5>
                                <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label></h5>
                        </td>
                    </tr>
                </table>
                <div id="divReport" runat="server">
                    <asp:GridView ID="grdConsolidated" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" ShowFooter="true">
                        <Columns>
                            <asp:BoundField HeaderText="Sl#" DataField="SlNo"></asp:BoundField>
                            <asp:TemplateField HeaderText="Date">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text='<%#Eval("BillDate") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Hotel Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblEHotelName" runat="server" Text='<%#Eval("PropertyName") %>'></asp:Label>
                                    <asp:HiddenField ID="hdnHotelID" runat="server" Value='<%#Eval("PropertyID") %>' />
                                    <asp:HiddenField ID="hdnRoomID" runat="server" Value='<%#Eval("RoomType") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Room Type">
                                <ItemTemplate>
                                    <asp:Label ID="lblRoomType" runat="server" Text='<%#Eval("RoomTypeName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total Room">
                                <ItemTemplate>
                                    <asp:Label ID="lblTotalNoOfRoom" runat="server" Text='<%#Eval("TotalNoOfRoom") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Booked Rooms">
                                <ItemTemplate>
                                    <asp:Label ID="lblNoofBooking" runat="server" Text='<%#Eval("NoofBooking") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Block Room">
                                <ItemTemplate>
                                    <asp:Label ID="lblBlockRooms" runat="server" Text='<%#Eval("BlockRooms") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="Release Room">
                                <ItemTemplate>
                                    <asp:Label ID="lblReleaseRooms" runat="server" Text='<%#Eval("ReleaseRooms") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="Available Rooms">
                                <ItemTemplate>
                                    <asp:Label ID="lblAvailableRooms" runat="server" Text='<%#Eval("AvailableRooms") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="Exception Booking">
                                <ItemTemplate>
                                    <asp:Label ID="lblExceptionBooking" runat="server" Text='<%#Eval("ExceptionBooking") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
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


            groupTable($('#mainContent_grdConsolidated tr:has(td)'), 1, 4);
//            groupTable($('#mainContent_grdConsolidated tr:has(td)'), 5, 1);
            // groupTable($('#mainContent_grdConsolidated tr:has(td)'),9, 3);
            $('#mainContent_grdConsolidated .deleted').remove();

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            //export to excel(1)

            //     $("[id$=img_export]").click(function (e) {
            //         window.open('data:application/vnd.ms-excel,' + encodeURIComponent($('div[id$=viewTable]').html()));
            //         e.preventDefault();
            //     });

            //export to excel(2_Part1)
            //     $('[id*=img_export]').on('click', function () {
            //         ExportToExcel('grdConsolidated');
            //         location.reload();
            //     });

            //export to excel(3)
            //   $(document).ready(function () {
            //     debugger;







            $("[id*=img_export]").click(function (e) {

                //                debugger;


                //                var gridview = $('[id*=grdConsolidated]');
                //                gridview.closest('tr').each(function () {
                //                    var labelValue = $(this).find($('[id*=lblPropertyId]'))[0].innerHTML;

                //                    $(this).closest('tr')[0].style.display = 'none';

                //                });
                //              


                //getting values of current time for generating the file name
                var dt = new Date();
                var day = dt.getDate();
                var month = dt.getMonth() + 1;
                var year = dt.getFullYear();
                var hour = dt.getHours();
                var mins = dt.getMinutes();

                var msg = $('[id*=lblmsg]').text();
                var Postfix = msg;
                //                  var postfix = day + "." + month + "." + year + "_" + hour + "." + mins;
                //creating a temporary HTML link element (they support setting file names)
                var a = document.createElement('a');
                //getting data from our div that contains the HTML table
                var data_type = 'data:application/vnd.ms-excel';
                $('.myClass').each(function () {
                    $('.myClass').text('');
                }
            );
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
            //    });


        });


        // export to excel(2_Part2)    
        //    function ExportToExcel(Id) {
        //        var msg = $('[id*=lblmsg]').text();
        //        //   alert(msg);
        //        var tab_text = "<table border='2px'><tr rowspan='2'><td colspan='16' style='font-size:14.0pt; font-family:Calibri; background:LightCoral; text-align:center;'>" + msg + "</td></tr><tr style='background:BurlyWood;'>";
        //        var textRange;
        //        var j = 0;
        //        tab = document.getElementById(Id);
        //        var headerRow = $('[id*=grdConsolidated] tr:first');
        //        tab_text += headerRow.html() + '</tr><tr>';
        //        var rows = $('[id*=grdConsolidated] tr:not(:has(th))');
        //        for (j = 0; j < rows.length; j++) {
        //            if ($(rows[j]).css('display') != 'none') {
        //                tab_text = tab_text + rows[j].innerHTML + "</tr>";
        //            }
        //        }
        //        tab_text = tab_text + "</table>";
        //        tab_text = tab_text.replace(/<A[^>]*>|<\/A>/g, ""); //remove if u want links in your table
        //        tab_text = tab_text.replace(/<img[^>]*>/gi, ""); // remove if u want images in your table
        //        tab_text = tab_text.replace(/<input[^>]*>|<\/input>/gi, ""); // reomves input params
        //        var ua = window.navigator.userAgent;
        //        var msie = ua.indexOf("MSIE ");
        //        if (msie > 0 || !!navigator.userAgent.match(/Trident.*rv\:11\./))      // If Internet Explorer
        //        {
        //            txtArea1.document.open("txt/html", "replace");
        //            txtArea1.document.write(tab_text);
        //            txtArea1.document.close();
        //            txtArea1.focus();
        //            sa = txtArea1.document.execCommand("SaveAs", true, Id + ".xls");
        //        }
        //        else {                 //other browser not tested on IE 11
        //            sa = window.open('data:application/vnd.ms-excel,' + encodeURIComponent(tab_text));
        //        }
        //        return (sa);
        //    }


        function validate() {
            if (!BlankTextBox('mainContent_txtFromDate', 'From Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtToDate', 'To Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtFromDate', 'mainContent_txtToDate', 'From Date', 'To Date')) {
                return false;
            };
        }

        function pageLoad() {

            var location_detl_hdr = 'View Hotel Booking Details';
            var location_detl_body_cnt = 'HotelBookingDetails.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);
            });


        }
    </script>
</asp:Content>
