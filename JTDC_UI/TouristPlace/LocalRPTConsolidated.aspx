<%--#region Page Info
//**********************************************************************************************
// File Name             : LocalRPTConsolidated.aspx.cs
// Description           : View Local sightseeing consolidation report 
// Created by            : Subhashree Chinaray
// Created on            : 17-Feb-2018
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_TOUR_CANCEL_LOCAL_SITE_SEEING
// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_LocalRPTConsolidated, App_Web_localrptconsolidated.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
 
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Consolidated Report of Local Sightseeing Booking";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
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
               <%-- <div id="divReport" runat="server">--%>
                    <asp:GridView ID="grdConsolidated" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        DataKeyNames="LocalSitePackageId" HeaderStyle-CssClass="GVHeader" ShowFooter="true">
                        <Columns>
                            <asp:BoundField HeaderText="Sl#" DataField="SlNo"></asp:BoundField>
                            <asp:TemplateField HeaderText="Package Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblEHotelName" runat="server" Text='<%#Eval("PackageName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Total No. of Booking History">
                                <ItemTemplate>
                                    <asp:Label ID="lblETotlBkdHis" runat="server" Text='<%#Eval("NoofBooking") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTTotlBkdHis" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>--%>
                            <asp:BoundField HeaderText="Guest Name" DataField="vchVisitorName">
                                <ItemStyle Width="20%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Date and Time of Booking">
                                <ItemTemplate>
                                    <asp:Label ID="lblEDate" runat="server" Text='<%#Eval("vchcreatedOn") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Booked Date" DataField="dtBookingDt">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
                            <asp:TemplateField >
                                <HeaderTemplate>
                                    Booking Reference No.</HeaderTemplate>
                                <ItemTemplate>
                                    <a href="#" class="viewDetail" data-bookingid='<%#String.Format("{0}",Eval("intBookingId"))%>'>
                                        <%#String.Format("{0}", Eval("vchInvoiceNo"))%></a>
                                </ItemTemplate>
                                <HeaderStyle Width="150px" />
                                <ItemStyle Width="150px" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Payment Mode" DataField="Iteration">
                                <ItemStyle Width="20%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Bank Transaction/Cheque/DD/Card Swipe No." DataField="vchTypeId">
                                <ItemStyle Width="20%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Transaction/Bill Date" DataField="dtPayment">
                                <ItemStyle Width="20%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Booking Source" DataField="Name">
                                <ItemStyle Width="20%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Booked By">
                                <ItemTemplate>
                                    <asp:Label ID="lblExtraPersonName" runat="server" Text='<%#Eval("Artime") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTExtraPersonName" runat="server" Text="Total"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total Amount">
                                <ItemTemplate>
                                    <asp:Label ID="lblTotalAmount" runat="server" Text='<%#Eval("numTotalAmt") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTTotalAmount" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tax Type">
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxType" runat="server" Text='<%#Eval("Dptime")==null?"No Tax Applicable":Eval("Dptime") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTTaxType" runat="server"></asp:Label>
                                </FooterTemplate>
                                
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tax Amount">
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxAmount" runat="server" Text='<%#Eval("numServixTaxAmt") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTTaxAmount" runat="server"></asp:Label>
                                </FooterTemplate>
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
                <%--</div>--%>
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


            groupTable($('#mainContent_grdConsolidated tr:has(td)'), 0, 12);
            //groupTable($('#mainContent_grdConsolidated tr:has(td)'), 5, 1);
            // groupTable($('#mainContent_grdConsolidated tr:has(td)'),9, 3);
            $('#mainContent_grdConsolidated .deleted').remove();

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            //export to excel(1)

            $("[id*=img_export]").click(function (e) {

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

            var location_detl_hdr = 'View Local Sightseeing Booking Details';
            var location_detl_body_cnt = 'PrintLSSInvoice.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?Boking=" + thisId, location_detl_ftr, frm_hit);
            });

        });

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

    </script>
</asp:Content>

