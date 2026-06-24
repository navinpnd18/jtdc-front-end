<%--#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingHistory.aspx
// Description           : This page is to view Hotel booking History
// Created by            : Subhashree Chinaray
// Created on            :  05/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  [USP_JTDC_GET_BOOKING_HISTORY]
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_HotelBookingHistory" CodeFile="HotelBookingHistory.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        indicate = "true";
        MasterTitle = "Hotel Booking History"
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
    <asp:UpdatePanel ID="udpHotelBookingDetails" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">

                <div class="form-horizontal">
                    <div class="form-group">
                         <label class="col-lg-1 col-sm-1">
                            Agent :</label>
                        <div class="col-md-2 col-sm-2">
                            <asp:DropDownList ID="ddlAgnt" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                        </div>
                        <div class="form-group">
                        <label class="col-lg-1 col-sm-1">
                            From Date</label>
                        <div class="col-md-2 col-sm-2">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtFromDate"  runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </div>
                        <label class="col-lg-1 col-sm-1">
                            To Date</label>
                        <div class="col-md-2 col-sm-2">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </div>
                        <label class="col-lg-1 col-sm-1">
                            Booking Ref. No. :</label>
                        <div class="col-md-1 col-sm-1">
                            <asp:TextBox class="form-control" ID="txtBookingNo" runat="server"> </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtBookingNo"
                                FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-1">
                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                OnClick="btnShow_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="clearfix">
            </div>
            <div style="float: right" id="divPagingShow" runat="server" class="margin-10">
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
                <asp:GridView ID="grdPkgbookingHistory" runat="server" AutoGenerateColumns="False"
                    CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                    class="table table-bordered table-responsive" DataKeyNames="intBookingId" HeaderStyle-CssClass="GVHeader"
                    OnRowDataBound="grdPkgbookingHistory_RowDataBound" >
                    <Columns>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="50px" />
                            <ItemStyle Width="50px" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Hotel Name" DataField="HotelName"></asp:BoundField>
                        <asp:BoundField HeaderText="Booking Date" DataField="BookingDate"></asp:BoundField>
                        <asp:BoundField HeaderText="Booking Ref No" DataField="BookingRefNo"></asp:BoundField>
                        <asp:BoundField HeaderText="Amount" DataField="TotalAmount"></asp:BoundField>
                        <asp:BoundField HeaderText="Payment Status" DataField="PaymentStatus"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Details</HeaderTemplate>
                            <ItemTemplate>
                                <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                                    class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                                <asp:HiddenField ID="hdnIddd" runat="server" Value='<%#Eval("intBookingId")  %>' />
                            </ItemTemplate>
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                        <%-- <asp:BoundField HeaderText="Cancel Status" DataField="intCancelStatus"></asp:BoundField>--%>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" Visible="false">
                            <HeaderTemplate>
                                Cancel Booking</HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="anchAction" Font-Underline="false" Text="Cancel" runat="server" OnClick="Action_Click" CommandName='<%#Eval("intBookingId") %>'
                                    ToolTip="Cancel" ><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
                                <asp:HiddenField ID="hdnCancelSts" runat="server" Value='<%#Eval("intCancelStatus")  %>' />
                                <asp:HiddenField ID="hdnExtendSts" runat="server" Value='<%#Eval("intExtendStatus")  %>'>
                                </asp:HiddenField>
                            </ItemTemplate>
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-CssClass="" ControlStyle-CssClass="" FooterStyle-CssClass=""
                            ItemStyle-CssClass="" Visible="false">
                            <HeaderTemplate>
                                Extended Booking</HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="anchActionExtend" Font-Underline="false" Text="Cancel" runat="server"  OnClick="Extend_Click" CommandName='<%#Eval("intBookingId")+","+Eval("CheckInDate")+","+Eval("CheckOutDate")+","+Eval("intHoteId")+","+Eval("CustomerId") %>'
                                    ToolTip="Extend"><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
                                <asp:HiddenField ID="hdnCheckinDt" runat="server" Value='<%#Eval("CheckInDate")  %>' />
                            </ItemTemplate>
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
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
                <asp:Label  ID="lblTotalBooking" style="font-size: 16px;color: blue;font-weight: bold;" runat="server" ></asp:Label>
            </div>
            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpHotelBookingDetails"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $('.viewDetail').click(function () {

                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'HotelBookingHistoryDetail.aspx';
                var frm_hit = 750;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnIddd"]').val() + '&Csts=' + $(this).parent().find('input:hidden[name$="hdnCancelSts"]').val(), location_detl_ftr, frm_hit);
            });
        });

        Sys.Application.add_load(function () {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
           
            $('.viewDetail').click(function () {

               
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'HotelBookingHistoryDetail.aspx';
                var frm_hit = 750;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnIddd"]').val() + '&Csts=' + $(this).parent().find('input:hidden[name$="hdnCancelSts"]').val(), location_detl_ftr, frm_hit);
            });
           
        });
    </script>
</asp:Content>
