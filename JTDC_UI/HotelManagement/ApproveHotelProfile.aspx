<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ApproveHotelProfile" CodeFile="ApproveHotelProfile.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
//        printMe = true;
        MasterTitle = "Approve Hotel Profile" 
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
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
    <div id="Div1" class="table-responsive">
        <asp:GridView ID="grdApproveProfile" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive table-striped  white-bg"
            DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdApproveProfile_RowDataBound">
            <Columns>
             <%--   <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                    </ItemTemplate>
                    <HeaderStyle Width="35px" />
                    <ItemStyle Width="35px" />
                </asp:TemplateField>--%>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Unit Name" DataField="UnitName"></asp:BoundField>
                <asp:BoundField HeaderText="Contact Person" DataField="ContactPerson"></asp:BoundField>
                <asp:BoundField HeaderText="Mobile No." DataField="MobileNo" HeaderStyle-Width="150px"></asp:BoundField>
                <%--<asp:TemplateField>
                <HeaderTemplate>Property Details</HeaderTemplate>
                <ItemTemplate>
                <asp:Literal ID="ltrDetails" runat="server" Text='<%# Eval("PropertyDetails") %>'></asp:Literal>
                </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        View</HeaderTemplate>
                    <ItemTemplate>
                        <a href="#" class="viewDetail" data-profileid='<%#String.Format("{0}",Eval("UpdateProfileID"))%>'>
                            View Profile</a>
                    </ItemTemplate>
                    <HeaderStyle Width="105px" />
                    <ItemStyle Width="105px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Approve</HeaderTemplate>
                    <ItemTemplate>
                        <a href="#" class="viewDetail1" data-profileid='<%#String.Format("{0}",Eval("UpdateProfileID"))%>'>
                            Approve Profile</a>
                    </ItemTemplate>
                    <HeaderStyle Width="150px" />
                    <ItemStyle Width="150px" />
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
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });

            var location_detl_hdr = 'View Hotel Profile Details';
            var location_detl_body_cnt = 'HotelProfileDetails.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-ProfileID');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?PId=" + thisId, location_detl_ftr, frm_hit);
            });
            var location_detl_hdr1 = 'Approve Hotel Profile';
            var location_detl_body_cnt1 = 'HotelProfileApprove.aspx';
            var frm_hit1 = 350;
            var location_detl_ftr1 = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail1').click(function () {
                var thisId = $(this).attr('data-ProfileID');
                //alert('<%= Request.QueryString["linkm"].ToString() %>');
                var x = '&linkm=<%= Request.QueryString["linkm"].ToString() %>&linkn=<%= Request.QueryString["linkn"].ToString() %>&btn=<%= Request.QueryString["btn"].ToString() %>&tab=<%= Request.QueryString["tab"].ToString() %>';
                //                alert(x);
                openPageModal(location_detl_hdr1, location_detl_body_cnt1 + "?PId=" + thisId + x, location_detl_ftr1, frm_hit1);
            });
        }
        $(document).ready(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });
            var location_detl_hdr = 'View Hotel Profile Details';
            var location_detl_body_cnt = 'HotelProfileDetails.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-ProfileID');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?PId=" + thisId, location_detl_ftr, frm_hit);
            });
            var location_detl_hdr1 = 'Approve Hotel Profile';
            var location_detl_body_cnt1 = 'HotelProfileApprove.aspx';
            var frm_hit1 = 350;
            var location_detl_ftr1 = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail1').click(function () {
                var thisId = $(this).attr('data-ProfileID');
                //alert('<%= Request.QueryString["linkm"].ToString() %>');
                var x = '&linkm=<%= Request.QueryString["linkm"].ToString() %>&linkn=<%= Request.QueryString["linkn"].ToString() %>&btn=<%= Request.QueryString["btn"].ToString() %>&tab=<%= Request.QueryString["tab"].ToString() %>';
                //                alert(x);
                openPageModal(location_detl_hdr1, location_detl_body_cnt1 + "?PId=" + thisId + x, location_detl_ftr1, frm_hit1);
            });
        });
    </script>
</asp:Content>
