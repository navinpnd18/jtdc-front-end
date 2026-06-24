<%--#region Page Info
//**********************************************************************************************
// File Name             : eportonDailyOccupancy.aspx
// Description           : This page display report on Daily occupancy
// Created by            :  Kunja Bihari Sahoo
// Created on            :  02-Jan-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PRO_HOTEL_BOOKING_REPORT
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" enableeventvalidation="false" inherits="HotelManagement_ReportonExtendedBooking" CodeFile="ReportonExtendedBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Report on Change booking date/Booking extension";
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
        #mainContent_grdDailyOccupancy.table > thead > tr > th, .table > tbody > tr > th, .table > tfoot > tr > th, .table > thead > tr > td, .table > tbody > tr > td, .table > tfoot > tr > td
        {
            padding: 5px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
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
                                <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                            <label class="col-lg-2 col-sm-2">
                                Location</label>
                            <div class="col-md-3 col-sm-4">
                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2">
                                <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                                    OnClick="btnShow_Click" OnClientClick="return validate();" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div style="width: inherit; height: 40px;" align="right">
                <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
                    Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnClick="img_export_Click" />
        <%--        <asp:ImageButton ID="imgPdf" runat="server" ToolTip="Create PDF" ImageUrl="~/img/pdf_image.png"
                    Height="25" Width="30" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnInit="imgPdf_Init" OnClick="imgPdf_Click" />--%>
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
                <h5>
                    <asp:Label ID="lblmsg" runat="server"></asp:Label></h5>
                <div id="divReport" runat="server">
                    <asp:GridView ID="grdDailyOccupancy" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdDailyOccupancy_RowDataBound">
                        <Columns>
                            <asp:BoundField HeaderText="Sl #">
                                <HeaderStyle Width="3%" />
                                <ItemStyle Width="3%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Hotel Name" DataField="PropertyName"></asp:BoundField>
                            <asp:BoundField HeaderText="Customer Name" DataField="CustomerName"></asp:BoundField>
                            <asp:BoundField HeaderText="Booking Date Time" DataField="IssueDate"></asp:BoundField>
                            <asp:BoundField HeaderText="CheckIn Date" DataField="CheckinTime"></asp:BoundField>
                            <asp:BoundField HeaderText="Checkout Date" DataField="CheckOutTime"></asp:BoundField>
                            <asp:BoundField HeaderText="Booking Refrerence No." DataField="XMLHotelBookingDetails">
                            </asp:BoundField>
                            <asp:BoundField HeaderText="New Booking Date Time" DataField="BillDate"></asp:BoundField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    New Booking Refrerence No.</HeaderTemplate>
                                <ItemTemplate>
                                    <a href="#" class="viewDetail" data-bookingid='<%#String.Format("{0}",Eval("BookingID"))%>'>
                                        <%#String.Format("{0}", Eval("BookingRefNo"))%></a>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="New CheckIn Date" DataField="CheckinDate"></asp:BoundField>
                            <asp:BoundField HeaderText="New Checkout Date" DataField="CheckOutDate"></asp:BoundField>
                            <asp:BoundField HeaderText="No. of Room Booked" DataField="TotalNoOfRoom"></asp:BoundField>
                            <asp:BoundField HeaderText="Total Amount" DataField="TotalAmount"></asp:BoundField>
                            <asp:BoundField HeaderText="Booking Source" DataField="PaymentMode"></asp:BoundField>
                            <asp:BoundField HeaderText="Booked By" DataField="ExtraPersonName"></asp:BoundField>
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
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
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
