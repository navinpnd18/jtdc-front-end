<%--#region Page Info
//**********************************************************************************************
// File Name             :  MnthWiseHotelOcupncyRptChild.aspx
// Description           :  This page display visitor detail on selected date and hotel 
// Created by            :  Swapan Banerjee
// Created on            :  20/Aug/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PRO_HOTEL_BOOKING_REPORT
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" enableeventvalidation="false" inherits="HotelManagement_MnthWiseHotelOcupncyRptChild" CodeFile="MnthWiseHotelOcupncyRptChild.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Month wise hotel Occupancy";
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
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div style="width: inherit; height: 40px;" align="right">
                <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
                    Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnClick="img_export_Click" />
                <%--<asp:ImageButton ID="imgPdf" runat="server" ToolTip="Create PDF" ImageUrl="~/img/pdf_image.png"
                    Height="25" Width="30" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnInit="imgPdf_Init" OnClick="imgPdf_Click" />--%>
            </div>
            <div class="clearfix">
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
                        <asp:ListItem Value="1">All</asp:ListItem>
                    </asp:DropDownList>
                </span>
                <asp:HiddenField ID="hdnTotalCount" runat="server" />
            </div>
            <div id="viewTable" class="table-responsive">
                <div id="divReport" runat="server">
                    <h5>
                        <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label></h5>
                    <asp:GridView ID="grdUnitwiseHtl" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdUnitwiseHtl_RowDataBound">
                        <Columns>
                            <asp:BoundField HeaderText="Sl #">
                                <HeaderStyle Width="3%" />
                                <ItemStyle Width="3%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Booked By" DataField="CustomerName">
                                <ItemStyle Width="20%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Checkin Date" DataField="CheckinDate">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Checkout Date" DataField="CheckOutDate">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    Booking Refrerence No.</HeaderTemplate>
                                <ItemTemplate>
                                    <a href="#" class="viewDetail" data-bookingid='<%#String.Format("{0}",Eval("BookingID"))%>'>
                                        <%#String.Format("{0}", Eval("BookingRefNo"))%></a>
                                </ItemTemplate>
                                <HeaderStyle Width="150px" />
                                <ItemStyle Width="150px" />
                            </asp:TemplateField>
                              <asp:BoundField HeaderText="No. of Room Booked" DataField="TotalNoOfRoom">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
                             <asp:BoundField HeaderText="Booking Date & Time" DataField="BillDate">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
                             <asp:BoundField HeaderText="Booking Source" DataField="PaymentMode">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
                             <asp:BoundField HeaderText="Total Amount" DataField="TotalAmount">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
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
            <asp:HiddenField ID="hdnHtlnm" runat="server" Value="0" />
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
        Sys.Application.add_load(pageLoad);
        function pageLoad() {

            var location_detl_hdr = 'Month wise hotel Occupancy';
            var location_detl_body_cnt = 'HotelBookingDetails.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);
            });

        }
        $(document).ready(function () {

            var location_detl_hdr = 'Month wise hotel Occupancy';
            var location_detl_body_cnt = 'HotelBookingDetails.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);
            });

        });
    </script>
</asp:Content>
