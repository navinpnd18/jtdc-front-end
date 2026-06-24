<%--#region Page Info
//**********************************************************************************************
// File Name             : VehicleBookingHistory.aspx
// Description           : This page is displaying vehicle booking history
// Created by            : Subhashree Chinaray
// Created on            :  03/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_VehicleBookingHistory" CodeFile="VehicleBookingHistory.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Vehicle Booking History";
        printMe = true;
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
    <asp:UpdatePanel ID="udpupdocu" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        Ticket No./Booking Ref No.</label>
                    <div class="col-lg-2 col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtbookingRef" CssClass="form-control" runat="server" TabIndex="1"
                            MaxLength="20"></asp:TextBox>
                        <cc1:filteredtextboxextender id="FilteredTextBoxExtender7" runat="server" targetcontrolid="txtbookingRef"
                            filtertype="Numbers,LowercaseLetters,UppercaseLetters" enabled="True" filtermode="ValidChars" validchars="">
                        </cc1:filteredtextboxextender>
                    </div>
                    <div class="col-sm-1">
                        <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                            OnClick="btnShow_Click" />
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
                    class="table table-bordered table-responsive" DataKeyNames="BookingId" HeaderStyle-CssClass="GVHeader"
                    OnRowDataBound="grdPkgbookingHistory_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="50px" />
                            <ItemStyle Width="50px" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="From" DataField="LocationFrom"></asp:BoundField>
                        <asp:BoundField HeaderText="To" DataField="LocationTo"></asp:BoundField>
                        <asp:BoundField HeaderText="Booking Date" DataField="BooknigDate"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="" ControlStyle-CssClass="" FooterStyle-CssClass=""
                            ItemStyle-CssClass="">
                            <HeaderTemplate>
                                Ticket No</HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:LinkButton ID="lnkBtnTicket" class="btn btn-xs bigger btn-primary viewDetail" Text='<%#Eval("TicketNo")  %>' runat="server"></asp:LinkButton>--%>
                                <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail">
                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("TicketNo")  %>'></asp:Label>
                                </a>
                                <asp:HiddenField ID="hdnBookingId" runat="server" Value='<%#Eval("BookingId")  %>' />
                                <asp:HiddenField ID="hdnCancelStsTcket" runat="server" Value='<%#Eval("ModeOfPayment")  %>' />
                            </ItemTemplate>
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Amount" DataField="TotAmount"></asp:BoundField>
                        <%--  <asp:BoundField HeaderText="Ticket No" DataField="TicketNo"></asp:BoundField>--%>
                        <asp:BoundField HeaderText="PickUp date" DataField="PickUpDate"></asp:BoundField>
                        <asp:BoundField HeaderText="PickUp Time" DataField="PickUpTime"></asp:BoundField>
                        <asp:BoundField HeaderText="Visit Status" DataField="PickUpTime"></asp:BoundField>
                        <%--  <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
        <HeaderTemplate> Print Ticket</HeaderTemplate>
        <ItemTemplate> <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"> <i class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
          <asp:HiddenField ID="hdnIddd" runat="server" Value='<%#Eval("BookingId")  %>'/>
        </ItemTemplate>
        <HeaderStyle Width="75px" />
        <ItemStyle Width="75px"  />
     
      </asp:TemplateField>--%>
                        <%-- <asp:BoundField HeaderText="Cancel Status" DataField="intCancelStatus"></asp:BoundField>--%>
                        <asp:TemplateField HeaderStyle-CssClass="" ControlStyle-CssClass="" FooterStyle-CssClass=""
                            ItemStyle-CssClass="">
                            <HeaderTemplate>
                                Cancel Booking
                            </HeaderTemplate>
                            <ItemTemplate>
                            <%--PostBackUrl='<%# "~/AgentMgmt/VehicleBookingCancellation.aspx?CId="+Eval("BookingId")+"&linkm=G2&linkn=94&tab=286&btn=163"%>'--%>
                                <asp:LinkButton ID="anchAction" Font-Underline="false" Text="Cancel" runat="server" OnClick="Action_Click" CommandName='<%#Eval("BookingId") %>'
                                    ToolTip="Cancel" ><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
                                <asp:HiddenField ID="hdnCancelSts" runat="server" Value='<%#Eval("ModeOfPayment")  %>' />
                            </ItemTemplate>
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-CssClass="" ControlStyle-CssClass="" FooterStyle-CssClass=""
                            ItemStyle-CssClass="">
                            <HeaderTemplate>
                                Extended Booking</HeaderTemplate>
                            <ItemTemplate>
                            <%--PostBackUrl='<%# "~/AgentMgmt/VehicleBookingExtended.aspx?BId="+Eval("BookingId")+"&linkm=G2&linkn=94&tab=286&btn=163"%>'--%>

                                <asp:LinkButton ID="anchActionExtend" Font-Underline="false" Text="Cancel" runat="server" OnClick="Extend_Click" CommandName='<%#Eval("BookingId") %>'
                                    ToolTip="Extend" ><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
                                <asp:HiddenField ID="hdnCancelStsExtended" runat="server" Value='<%#Eval("ModeOfPayment")  %>' />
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
            </div>
            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpupdocu"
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
            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'VehicleBookingDetail.aspx';
                var frm_hit = 750;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val() + '&Csts=' + $(this).parent().find('input:hidden[name$="hdnCancelStsTcket"]').val(), location_detl_ftr, frm_hit);
            });


        });

        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'VehicleBookingDetail.aspx';
                var frm_hit = 750;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnBookingId"]').val() + '&Csts=' + $(this).parent().find('input:hidden[name$="hdnCancelStsTcket"]').val(), location_detl_ftr, frm_hit);
            });




        });
    </script>
</asp:Content>
