<%--#region Page Info
//**********************************************************************************************
// File Name             : PaymentStsReport.aspx
// Description           : This page View payment status Report
// Created by            :  Subhashree Chinaray
// Created on            :  31/10/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PaymentGetwayReport
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TaxesRevenue_PaymentStsReport" CodeFile="PaymentStsReport.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Payment Status Report";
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="searchTable">
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                From Date</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <div class="input-group">
                    <asp:TextBox ID="txtFrmDt" runat="server" style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox><span
                        class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <label class="col-sm-2 control-label no-padding-right">
                To Date</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <div class="input-group">
                    <asp:TextBox ID="txtToDt" runat="server" style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox><span
                        class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="clearfix">
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Payment Type</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlpaytype" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0" Text="--All--"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <label class="col-sm-2 control-label no-padding-right">
                Payment Status</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:RadioButtonList ID="rdopaysts" RepeatDirection="Horizontal" runat="server">
                    <asp:ListItem Value="1" Text="Success" Selected="True"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Failure"></asp:ListItem>
                </asp:RadioButtonList>
            </div>
            <div class="col-lg-2 col-sm-2">
                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="View"
                    TabIndex="16" ToolTip="View" OnClick="btnShow_Click" />
                <%--<asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" TabIndex="17" OnClick="btnReset_Click" />--%>
            </div>
            <div class="clearfix">
            </div>
        </div>
    </div>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-10">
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
    <div id="viewTable">
        <div class="table-responsive">
            <asp:GridView ID="grdPayrpt" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive white-bg table-striped"
                DataKeyNames="BookingId,intPaymentId,strReferenceNo" HeaderStyle-CssClass="GVHeader"
                OnRowDataBound="grdPayrpt_RowDataBound">
                <Columns>
                    <asp:BoundField HeaderText="Sl #">
                        <HeaderStyle Width="55px" />
                        <ItemStyle Width="5%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Payment Type" DataField="AdditionalInfo7">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderStyle-CssClass="" ControlStyle-CssClass="" FooterStyle-CssClass=""
                        ItemStyle-CssClass="">
                        <HeaderTemplate>
                            Reference No</HeaderTemplate>
                        <ItemTemplate>
                            <%--<asp:LinkButton ID="lnkBtnTicket" class="btn btn-xs bigger btn-primary viewDetail" Text='<%#Eval("TicketNo")  %>' runat="server"></asp:LinkButton>--%>
                            <a class="btn btn-xs bigger btn-primary viewDetail" runat="server" href="#" title='<%#Eval("strReferenceNo")  %>'>
                                <asp:Label ID="lblref" runat="server" Text='<%#Eval("strReferenceNo")  %>'></asp:Label>
                            </a>
                            <asp:HiddenField ID="hdnBookingId" runat="server" Value='<%#Eval("BookingId")  %>' />
                            <asp:HiddenField ID="hdnSerId" runat="server" Value='<%#Eval("serviceId")  %>' />
                        </ItemTemplate>
                        <HeaderStyle Width="75px" />
                        <ItemStyle Width="75px" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Bank Transaction No" DataField="BankReferenceNo">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Transaction Date" DataFormatString="{0:dd MMM yyyy}"
                        DataField="TxnDate">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Transaction No" DataField="TxnReferenceNo">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Amount" DataField="txnAmount">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Status" DataField="ErrorDescription">
                        <ItemStyle Width="10%" />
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
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <%--&nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>--%>
    <%--  </ContentTemplate>
    </asp:UpdatePanel>--%>
    <script type="text/javascript" language="javascript">



        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            $('.viewDetail').click(function () {

                var serviceId = $(this).parent().find('input:hidden[name$="hdnSerId"]').val();


                //-----------------------Hotel Booking-------------------------------------------------

                if (serviceId == '1') {
                    var location_detl_hdr = 'View Hotel Booking Details';
                    var location_detl_body_cnt = 'HotelBookingDetail.aspx';
                    var frm_hit = 350;
                    var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
                    var thisId = $(this).parent().find('input:hidden[name$="hdnBookingId"]').val();

                    openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);

                }




                //-----------------------Vehicle Booking------------------------------------------------

                if (serviceId == '2') {

                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'VehicleBookingDetail.aspx';
                    var frm_hit = 250;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val(), location_detl_ftr, frm_hit);


                }


                //---------------------------Tour Package Booking-----------------------------------------------------------
                if (serviceId == '4') {

                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'TourPackageBookingDetail.aspx';
                    var frm_hit = 400;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val(), location_detl_ftr, frm_hit);

                }
                //------------------------------Local Site Seeing Detail-------------------------------------------------------

                if (serviceId == '9') {
                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'LocalSiteSeeingBookingDetail.aspx';
                    var frm_hit = 400;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?Boking=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val(), location_detl_ftr, frm_hit);


                }


                //----------------------RTI Detail------------------------------------------------------------------------------
                if (serviceId == '5') {
                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'RTIDetail.aspx';
                    var frm_hit = 400;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?RTIId=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val(), location_detl_ftr, frm_hit);


                }
                //----------------------Hotel Affiliation Detail------------------------------------------------------------------------------
                if (serviceId == '6') {
                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'HotelAffiliationDetail.aspx';
                    var frm_hit = 850;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?intpropertyid=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val(), location_detl_ftr, frm_hit);


                }
                //----------------------Transport Affiliation Detail------------------------------------------------------------------------------
                if (serviceId == '7') {
                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'TransportAffiliationDetail.aspx';
                    var frm_hit = 1000;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?intpropertyid=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val(), location_detl_ftr, frm_hit);

                }

                if (serviceId == '8') {
                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'AgentAffiliationDetail.aspx';
                    var frm_hit = 550;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?intpropertyid=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val(), location_detl_ftr, frm_hit);

                }

            });
        }

    </script>
</asp:Content>
