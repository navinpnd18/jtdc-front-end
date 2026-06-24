<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RptonBusBookngDtl" CodeFile="RptonBusBookngDtl.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript" language="javascript">

     MasterTitle = "Date wise Bus Booking";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    
            <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
                            <div class="form-group">
                               
                                <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                                    From Date</label>
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                     <div class="input-group" style="width: 100%;">
                                <asp:TextBox ID="txtFromDate" style="cursor:pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                    ></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            
                      
                                </div>
                                  <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                                    To Date</label>
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                    <div class="input-group" style="width: 100%;">
                                <asp:TextBox ID="txtToDate" style="cursor:pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                    ></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                                    
                                </div>
                                <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                                    Bus Name</label>
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                    <asp:DropDownList ID="ddlBus" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    </asp:DropDownList>
                                    
                                </div>
                               <div class="col-sm-1">
                                    <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" 
                                        Text="Show" onclick="btnShow_Click"/>
                                         
                                </div>
                            </div>
                            
                            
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
                                            </asp:DropDownList>
                                        </span>
                                        <asp:HiddenField ID="hdnTotalCount" runat="server" />
                                    </div>
            <div id="viewTable" class="table-responsive">
              
              <asp:GridView ID="grdTransport" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="BookingId" HeaderStyle-CssClass="GVHeader">
                                <Columns>
                                    
                                    <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Bus Name" DataField="BusName"></asp:BoundField>
                                    <asp:BoundField HeaderText="Ticket No" DataField="TicketNo"></asp:BoundField>
                                    <asp:BoundField HeaderText="PickUp Date" DataField="BookingDate"></asp:BoundField>
                                    <asp:TemplateField HeaderText="From - To">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFrom" runat="server" Text='<%# Eval("RouteFrom") %>'></asp:Label>
                                        -
                                        <asp:Label ID="lblTo" runat="server" Text='<%# Eval("RouteTo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                    
                                    <asp:BoundField HeaderText="Seat Nos" DataField="bookedSeat"></asp:BoundField>
                                    <asp:BoundField HeaderText="Booking Date" DataField="BookingRefNo"></asp:BoundField>
                                    <asp:BoundField HeaderText="Actual Amt." DataField="BusFare"></asp:BoundField>
                                    <asp:BoundField HeaderText="Discount" DataField="Discount"></asp:BoundField>
                                    <asp:BoundField HeaderText="Tax" DataField="ServiceTax"></asp:BoundField>
                                    <asp:BoundField HeaderText="Tot. Amt." DataField="AfterServiceTaxAmt"></asp:BoundField>
                                    <asp:BoundField HeaderText="Booking Status" DataField="SeatNos"></asp:BoundField>
                                      <asp:BoundField HeaderText="Booking Mode" DataField="BookingType"></asp:BoundField>
                                    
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

 <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        });
        $('.viewDetail').click(function () {
            var location_detl_hdr = 'View details';
            var location_detl_body_cnt = 'ReportViewDetails.aspx';
            var frm_hit = 250;
            var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
            openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnID"]').val(), location_detl_ftr, frm_hit);
        });
        $("#mainContent_btnShow").click(function (e) {
//            if (!BlankTextBox('mainContent_txtFromDate', 'From Date')) {
//                return false;
//            };
//            if (!BlankTextBox('mainContent_txtToDate', 'To Date')) {
//                return false;
//            };
            if (!CompareDateRange('mainContent_txtFromDate', 'mainContent_txtToDate', 'From From', 'To UpTo')) {
                return false;
            };
         });
              </script>
</asp:Content>
