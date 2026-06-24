<%--#region Page Info
//**********************************************************************************************
// File Name             : TaggingDriver.aspx
// Description           : This page View Bus details
// Created by            : Subhashree Chinaray
// Created on            :  04/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TransportManagement_TaggingDriver" CodeFile="TaggingDriver.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Tagging Driver";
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
        <div class="form-group">
            <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                Booking From</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%;">
                    <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
                <%-- <span class="requireed">*</span>--%>
            </div>
            <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                Booking To</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%;">
                    <asp:TextBox ID="txtTo" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
                <%--<span class="requireed">*</span>--%>
            </div>
            <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                Ticket No</label>
            <div class="col-lg-2 col-sm-3">
                <span class="colon">:</span>
                <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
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
        <asp:GridView ID="grdBus" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive white-bg"
            DataKeyNames="BookingId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdBus_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Visitor Name" DataField="VisitorName"></asp:BoundField>
               
                <asp:BoundField HeaderText="Category" DataField="CategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="SubCategory" DataField="SubCategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="From" DataField="LocationFrom"></asp:BoundField>
                <asp:BoundField HeaderText="To" DataField="LocationTo"></asp:BoundField>
                <asp:BoundField HeaderText="Pickup Date" DataField="PickUpDate"></asp:BoundField>
                <asp:BoundField HeaderText="Pickup Time" DataField="PickUpTime"></asp:BoundField>
               
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Ticket No</HeaderTemplate>
                    <ItemTemplate>
                        <a class="viewDetail" href="#" title="View Detail">
                            <%-- <asp:LinkButton ID="LinkButton1" runat="server" Text='<%#Eval("TicketNo") %>' class="btn btn-xs bigger btn-primary viewDetail2" href="#"></asp:LinkButton>--%>
                           <%-- <asp:Label ID="lblVisitorMob" runat="server" Text='<%#Eval("VisitorMobile") %>'></asp:Label>--%>
                            <asp:Label ID="lblVisitorMob" runat="server" Text='<%#Eval("TicketNo") %>'></asp:Label>
                        </a>
                        <asp:HiddenField ID="hdnIDTkt" runat="server" Value='<%#Eval("TicketNo") %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Transporter" DataField="TransporterName" NullDisplayText="--">
                </asp:BoundField>
                <asp:BoundField HeaderText="Driver" DataField="vchDriverName" NullDisplayText="--">
                </asp:BoundField>
              
                <asp:BoundField HeaderText="Amount" DataField="TotAmount"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Assign Driver</HeaderTemplate>
                    <ItemTemplate>
                        <%--<a id="Edit" class="btn btn-xs bigger btn-primary" href="TagDriver.aspx?SId=<%# DataBinder.Eval(Container.DataItem,"TicketNo") %>&DriverId=<%#  DataBinder.Eval(Container.DataItem,"intDriverId") %>&VisitorMob=<%#  DataBinder.Eval(Container.DataItem,"VisitorMobile") %>&PickUpdate=<%#  DataBinder.Eval(Container.DataItem,"PickUpDate") %>&PickUpTime=<%#  DataBinder.Eval(Container.DataItem,"PickUpTime") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                            <asp:LinkButton ID="Edit" OnClick="Edit_Click" CommandName='<%#Eval("TicketNo")+","+DataBinder.Eval(Container.DataItem,"intDriverId")+","+DataBinder.Eval(Container.DataItem,"VisitorMobile")+","+DataBinder.Eval(Container.DataItem,"PickUpDate")+","+DataBinder.Eval(Container.DataItem,"PickUpTime") %>'
                            Font-Underline="false" runat="server" ToolTip="Assign Driver"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>

                        <asp:HiddenField ID="hdnID" runat="server" Value='<%#Eval("TicketNo") %>' />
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
    <script type="text/javascript">
        $('document').ready(function () {

            $('.dateAddon').click(function () {
                $(this).prev('.date-picker').focus();
            });



        });
        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $('.viewDetail').click(function () {

                var location_detl_hdr = 'View Tagging Driver details';
                var location_detl_body_cnt = 'ViewTaggingDriverDetail.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnIDTkt"]').val(), location_detl_ftr, frm_hit);


            });  

        });
    </script>
</asp:Content>
