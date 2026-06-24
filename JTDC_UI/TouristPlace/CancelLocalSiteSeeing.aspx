<%--#region Page Info
//**********************************************************************************************
// File Name             : CancelLocalSiteSeeing.aspx
// Description           : This page displays local site seeing booking history 
// Created by            :  Subhashree Chinaray
// Created on            :  30/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TOUR_CANCEL_LOCAL_SITE_SEEING]
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_CancelLocalSiteSeeing, App_Web_cancellocalsiteseeing.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Local Sightseeing Booking History";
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
            <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Booking Ref No.</label>
            <div class="col-lg-2 col-sm-4">
                <span class="colon">:</span>
                <asp:TextBox ID="txtbkgRef" CssClass="form-control" runat="server" TabIndex="1"></asp:TextBox>
                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtbkgRef"
                    FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                    ValidChars="">
                </cc1:FilteredTextBoxExtender>
                &nbsp;</div>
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
        <asp:GridView ID="grdPkg" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="LocalSitePackageId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPkg_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="85px" />
                    <ItemStyle Width="85px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Local Package Name" DataField="PackageName" ItemStyle-Width="20%">
                </asp:BoundField>
                <asp:BoundField HeaderText="Booking Type" DataField="Name" ItemStyle-Width="10%">
                </asp:BoundField>
                <asp:BoundField HeaderText="Booking Date and Time" DataField="vchcreatedOn" ItemStyle-Width="10%">
                </asp:BoundField>
                <asp:BoundField HeaderText="Booked Date" DataField="dtBookingDt" ItemStyle-Width="10%">
                </asp:BoundField>
                <asp:BoundField HeaderText="Guest Name" DataField="vchVisitorName" ItemStyle-Width="10%">
                </asp:BoundField>
                <asp:BoundField HeaderText="Departure Time" DataField="Dptime" ItemStyle-Width="20%">
                </asp:BoundField>
                <asp:BoundField HeaderText="Arrival Time" DataField="Artime" ItemStyle-Width="20%">
                </asp:BoundField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Package Cost(in Rs)</HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblcost" Text='<%#Eval("numTotalAmt") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="10%" />
                    <ItemStyle Width="10%" />
                </asp:TemplateField>
                <asp:TemplateField >
                    <HeaderTemplate>
                      Booking Ref No.</HeaderTemplate>
                    <ItemTemplate>
                        <a class="viewDetail" href="#" title="View Detail"><%#Eval("vchInvoiceNo")%></a>
                        <asp:HiddenField ID="hdnIddd" runat="server" Value='<%#Eval("intBookingId")  %>' />
                        <asp:HiddenField ID="hdnCancel" runat="server" Value='<%#Eval("intCancelStatus")  %>' />
                        <asp:HiddenField ID="hdnBookingTypeId" runat="server" Value='<%#Eval("intBookingType")  %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="50px" />
                    <ItemStyle Width="50px" />
                </asp:TemplateField>

                <asp:BoundField HeaderText="Booking Status" DataField="vchSnippet"></asp:BoundField>
                <asp:BoundField HeaderText="Cancel Status" DataField="ValidFrom"></asp:BoundField>
                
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
        $('.popUp').popover();

        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'PrintLSSInvoice.aspx'; // 'LocalSiteSeeingBookingDetail.aspx';
                var frm_hit = 400;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?Boking=' + $(this).parent().find('input:hidden[name$="hdnIddd"]').val(), location_detl_ftr, frm_hit);
            });
        });
    </script>
</asp:Content>
