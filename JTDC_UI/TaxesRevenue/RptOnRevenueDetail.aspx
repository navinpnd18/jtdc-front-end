<%--#region Page Info
//**********************************************************************************************
// File Name             : RptOnHotelRevenue.aspx
// Description           : This page View Hotel Booking Revenue Details date wise
// Created by            :  Subhashree Chinaray
// Created on            :  05/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  [USP_JTDC_Rpt_RevenueCollectionView] 
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TaxesRevenue_RptOnRevenueDetail" CodeFile="RptOnRevenueDetail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Revenue Collection";
        printMe = true;
        backMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="clearfix">
    </div>
    <div class="clearfix">
    </div>
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdTransport" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" ShowFooter="true">
            <Columns>
                <asp:BoundField HeaderText="Sl#" DataField="SlNo"></asp:BoundField>
                <asp:TemplateField HeaderText="Unit Name">
                    <ItemTemplate>
                        <asp:Label ID="lblUnitnm" runat="server" Text='<%#Eval("UnitName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Booking Ref No./Ticket No">
                    <ItemTemplate>
                        <a class="viewDetail" href="#" title='<%#Eval("BookingRefNo")%>' data-bookingid='<%#String.Format("{0}",Eval("BookingID"))%>'>
                            <%#Eval("BookingRefNo")%></a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        <asp:Label ID="lblDateHeader" runat="server" Text="Invoice Generate Date"></asp:Label>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblUnitnm" runat="server" Text='<%#Eval("FromDate") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        Total
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Amount">
                    <ItemTemplate>
                        <asp:Label ID="lblRevenue" runat="server" Text='<%#Eval("Revenue") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTRevenue" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Agent Commission">
                    <ItemTemplate>
                        <asp:Label ID="lblAgentComm" runat="server" Text='<%#Eval("AgentComision") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTAgentComm" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tax Type">
                    <ItemTemplate>
                        <asp:Label ID="lblTaxType" runat="server" Text='<%#Eval("TaxType") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tax Amount">
                    <ItemTemplate>
                        <asp:Label ID="lblTaxAmount" runat="server" Text='<%#Eval("TaxAmount") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTTaxAmount" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Tax Amount">
                    <ItemTemplate>
                        <asp:Label ID="lblTax" runat="server" Text='<%#Eval("Tax") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTTax" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="Unit Name" DataField="UnitName" FooterText="Total"></asp:BoundField>--%>
                <%-- <asp:BoundField HeaderText="Tot. Revenue Collection" DataField="Revenue"></asp:BoundField>--%>
                <%-- <asp:BoundField HeaderText="Agent Commission" DataField="AgentComision"></asp:BoundField>--%>
                <%-- <asp:BoundField HeaderText="JTDC Commission" DataField="JTDCCommsion"></asp:BoundField>--%>
                <%--   <asp:BoundField HeaderText="Tax" DataField="Tax"></asp:BoundField>--%>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <FooterStyle Font-Bold="true" />
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
        <asp:HiddenField ID="hdnFromDt" runat="server" />
        <asp:HiddenField ID="hdnToDt" runat="server" />
        <asp:HiddenField ID="hdnProId" runat="server" Value="0" />
        <asp:HiddenField ID="hdnProTypeId" runat="server" Value="0" />
        <asp:HiddenField ID="hdnYr" runat="server" />
    </div>
    <script type="text/javascript">

        function pageLoad() {
            groupTable($('#mainContent_grdTransport tr:has(td)'), 0, 6);
            groupTable($('#mainContent_grdTransport tr:has(td)'), 8, 2);
            $('#mainContent_grdTransport .deleted').remove();
            $('.viewDetail').click(function () {

                var serviceId = $('input:hidden[name$="hdnProTypeId"]').val();


                //-----------------------Hotel Booking-------------------------------------------------

                if (serviceId == '1') {
                    var location_detl_hdr = 'View Hotel Booking Details';
                    var location_detl_body_cnt = 'RptOnHotelRevenueDetail.aspx';
                    var frm_hit = 350;
                    var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
                    var thisId = $(this).attr('data-bookingid');

                    openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);

                }




                //-----------------------Vehicle Booking------------------------------------------------

                if (serviceId == '2') {

                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'RptOnVehicleRevenueDetail.aspx';
                    var frm_hit = 250;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).attr('data-bookingid'), location_detl_ftr, frm_hit);


                }


                //---------------------------Tour Package Booking-----------------------------------------------------------
                if (serviceId == '4') {

                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'RptOnTourRevenueDetail.aspx';
                    var frm_hit = 400;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?Boking=' + $(this).attr('data-bookingid'), location_detl_ftr, frm_hit);

                }
                //------------------------------Local Site Seeing Detail-------------------------------------------------------

                if (serviceId == '9') {
                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'RptOnLocalSightSeeingRevenueDetail.aspx';
                    var frm_hit = 400;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?Boking=' + $(this).attr('data-bookingid'), location_detl_ftr, frm_hit);


                }


            });

        } 
    </script>
</asp:Content>
