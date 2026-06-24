<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/DefaultMaster.Master" CodeFile="BookingHistory.aspx.cs" Inherits="HotelManagement_BookingHistory" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Booking History";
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
  <%--   <div class="searchTable">
          <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2">
                   From Date</label>
                <div class="col-md-3 col-sm-4">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtChkIn" runat="server" CssClass="form-control date-picker" style="cursor:pointer" data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            <span class="requireed">*</span>

                    </div>
                </div>
                <label class="col-lg-2 col-sm-2">
                    To Date</label>
                <div class="col-md-3 col-sm-4">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtChkOut" runat="server" CssClass="form-control date-picker"  style="cursor:pointer" data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            <span class="requireed">*</span>

                    </div>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" OnClientClick="return validate();" />
                </div>
            </div>
        </div>
    </div>   --%>
    <div class="searchTable">
          <div class="form-horizontal">
            <div class="form-group">
               <label class="col-lg-1 col-sm-1">
                   From Date</label>
                <div class="col-md-2 col-sm-1">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtChkIn" runat="server" CssClass="form-control date-picker" style="cursor:pointer" data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                         <%--    <span class="requireed">*</span>  --%>

                    </div>
                </div>
                <label class="col-lg-1 col-sm-1">
                    To Date</label>
                <div class="col-md-2 col-sm-1">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtChkOut" runat="server" CssClass="form-control date-picker"  style="cursor:pointer" data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        <%--     <span class="requireed">*</span>   --%>
                    </div>
                </div>  <label class="col-lg-1 col-sm-1"> Booking Ref. No.</label>
                <div class="col-md-2 col-sm-1">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="bookRefno" runat="server" CssClass="form-control"></asp:TextBox>
                      <%--   <span class="requireed">*</span>  --%>
                    </div>
                </div>  
                <div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" OnClientClick="return validate();" />
                </div>   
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
        <asp:GridView ID="grdBookingHistory" runat="server" AutoGenerateColumns="False"
            CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
            class="table table-bordered table-responsive" DataKeyNames="BookingID,PropertyID"
            HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdBookingHistory_RowDataBound" OnSelectedIndexChanged="grdBookingHistory_SelectedIndexChanged">
            <Columns>
                <asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Booking Ref. No." HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <ItemTemplate>
                        <a class="viewDetail" href="#" title="View Detail"
                            data-bookingid='<%#String.Format("{0}",Eval("BookingID"))%>'><%#Eval("BookingRefNo")%></a>
                    </ItemTemplate>
                </asp:TemplateField>
                  <asp:BoundField HeaderText="Hotel Name" NullDisplayText="-" DataField="PropertyName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Customer Name" NullDisplayText="-" DataField="CustomerName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                 <asp:BoundField HeaderText="Check In Date" NullDisplayText="-" DataField="CheckinDate">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                 <asp:BoundField HeaderText="Check Out Date" NullDisplayText="-" DataField="CheckOutDate">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Booking Type" NullDisplayText="-" DataField="Remarks">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Booking Amount" NullDisplayText="-" DataField="TotalAmount">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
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
      <%--  function validate() {
            if (!BlankTextBox('mainContent_txtChkIn', 'Check In Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkOut', 'Check Out Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtChkIn', 'mainContent_txtChkOut', 'Check In Date', 'Check Out Date')) {
                return false;
            };  --%>
        }
        function pageLoad() {

            var location_detl_hdr = 'View Hotel Booking Details';
            var location_detl_body_cnt = 'PrintBookingHistoryDetail.aspx'; //'BookingHistoryDetails.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);
            });
        }

    </script>
</asp:Content>
