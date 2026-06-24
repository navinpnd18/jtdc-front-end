<%--#region Page Info
//**********************************************************************************************
// File Name             : LocalSightOnlineOfflineCancelRpt.aspx
// Description           : View Local Sightseeing Booking Cancel Details
// Created by            : Subhashree Chinaray
// Created on            : 19-02-2018
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       : USP_JTDC_TOUR_CANCEL_LOCAL_SITE_SEEING
// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_LocalSightOnlineOfflineCancelRpt, App_Web_localsightonlineofflinecancelrpt.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
 <script type="text/javascript">
     printMe = true;
     backMe = true;
     MasterTitle = "Local Sightseeing Booking Cancel";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
<asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <div class="searchTable">
                
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            From Date</label>
                        <div class="col-md-3 col-sm-4">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtFromdt" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                
                            </div>
                        </div>
                        <label class="col-lg-2 col-sm-2">
                            To Date</label>
                        <div class="col-md-3 col-sm-4">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtTodt" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                              
                            </div>
                        </div>
                       
                    </div>
                </div>
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Booking Type</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddlBookingType" runat="server" CssClass="form-control" TabIndex="5"
                                 >
                                 <asp:ListItem Text="Online" Value="1"></asp:ListItem>
                                 <asp:ListItem Text="Offline" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                          
                        </div>
                        <label class="col-lg-2 col-sm-2">
                            Package Name</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddlpckgName" runat="server" CssClass="form-control" TabIndex="5"
                               >
                            </asp:DropDownList>
                           
                        </div>
                         <div class="col-sm-2">
                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                OnClick="btnShow_Click" OnClientClick="return validate();" />
                        </div>
                    </div>
                </div>
            </div>
            <div style="width: inherit; height: 40px;" align="right">
                <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
                    Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;" />
                <%--       <asp:ImageButton ID="imgPdf" runat="server" ToolTip="Create PDF" ImageUrl="~/img/pdf_image.png"
                    Height="25" Width="30" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnInit="imgPdf_Init" OnClick="imgPdf_Click" />
                    
                 OnClick="img_export_Click"    --%>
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
                <%--<table>
                    <tr>
                        <td colspan="11" rowspan="2" style="text-align: center;">
                            <h5>
                                <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label></h5>
                        </td>
                    </tr>
                </table>--%>
                <div id="divReport" runat="server">
                    <asp:GridView ID="grdCatgoryDtls"  runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" AlternatingRowStyle-VerticalAlign="NotSet" OnRowDataBound="grdCatgoryDtls_RowDataBound">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    SL#
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                    <asp:HiddenField ID="HdnBookingId" runat="server" Value='<%#Eval("intBookingId") %>'>
                                    </asp:HiddenField>
                                </ItemTemplate>
                                <ItemStyle Width="5%" />
                            </asp:TemplateField>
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
                                        <%#String.Format("{0}", Eval("vchInvoiceNo"))%></a>
                                </ItemTemplate>
                                <HeaderStyle Width="75px" />
                                <ItemStyle Width="10%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Booking Type" DataField="Name">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Booking Date Time" DataField="vchcreatedOn">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Booking Amount" NullDisplayText="-" DataField="numbaseAmt">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Tax Amount" DataField="dcmTaxAmount">
                                <ItemStyle Width="12%" />
                            </asp:BoundField>
                           <%-- <asp:BoundField HeaderText="Cancellation Type" DataField="PaymentMode">
                                <ItemStyle Width="12%" />
                            </asp:BoundField>--%>
                            <asp:BoundField HeaderText="Cancellation Date Time" DataField="dtBookingDt">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Cancellation Amount" NullDisplayText="-" DataField="dcmCancellationCharges">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Refund Amount" NullDisplayText="-" DataField="numRefundAmt">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Width="10%" />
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
        function validate() {
            if (!BlankTextBox('mainContent_txtFromdt', 'From Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtTodt', 'To Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtFromdt', 'mainContent_txtTodt', 'From Date', 'To Date')) {
                return false;
            };
        }
        function pageLoad() {
            //            debugger;
            //            var today = new Date();
            //            var lastOfMonth = new Date(today.getFullYear(), today.getMonth() + 1, 0).format('dd-MMM-yyyy');
            //            var today = new Date();
            //            var firstOfMonth = new Date(today.getFullYear(), today.getMonth(), 1).format('dd-MMM-yyyy');
            //            $('#mainContent_txtFromdt').val(firstOfMonth);
            //            $('#mainContent_txtTodt').val(lastOfMonth);
            // 
            //export to excel(3)
            $("[id*=img_export]").click(function (e) {

                var msg = 'Local Sightseeing Cancellation Report' //$('[id*=lblmsg]').text();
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

            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                autoclose: true,
                dateFormat: 'dd-M-yy'
            });
            var location_detl_hdr = 'View Local Sightseeing Cancel Detail';
            var location_detl_body_cnt = 'ViewDetailCancelLocalSiteSeeing.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?Boking=" + thisId, location_detl_ftr, frm_hit);
            });


          

        }
    </script>
</asp:Content>

