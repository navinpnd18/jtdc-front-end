<%--#region Page Info
//**********************************************************************************************
// File Name             : PreCancelTourpkg.aspx
// Description           : This page is for cancel tour package booking
// Created by            : Subhashree Chinaray
// Created on            :  10/11/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_VIEWCANCELBOOKING
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_PreCancelTourpkg, App_Web_precanceltourpkg.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Cancel Package";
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        Ticket No.</label>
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
                    DataKeyNames="TourPackageId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPkg_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="85px" />
                            <ItemStyle Width="85px" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Package Name" DataField="PackageName" ItemStyle-Width="20%">
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Booking Type" DataField="TypeS" ItemStyle-Width="20%">
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Booking Date" DataField="FromDate" ItemStyle-Width="20%">
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Booked Date" DataField="bookingDt" ItemStyle-Width="20%">
                        </asp:BoundField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                Package Validity</HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDesc" Text='<%#Eval("ValidFrom") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="20%" />
                            <ItemStyle Width="30%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                Package Cost(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblcost" Text='<%#Eval("numTotalAmt") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="10%" />
                            <ItemStyle Width="10%" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Ticket No." DataField="vchTransactinNo"></asp:BoundField>
                        <asp:BoundField HeaderText="Booking Status" DataField="RoomTypeS"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Detail</HeaderTemplate>
                            <ItemTemplate>
                                <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                                    class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                                <asp:HiddenField ID="hdnIddd" runat="server" Value='<%#Eval("intBookingId")  %>' />
                            </ItemTemplate>
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Cancel Status" DataField="FromDate"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Cancel Booking</HeaderTemplate>
                            <ItemTemplate>
                                <%--<a id="anch" class="btn btn-xs bigger btn-primary" href="CancelInfo.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"intBookingId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">Cancel</a>--%>
                                <%--PostBackUrl='<%# "~/TouristPlace/CancelInfo.aspx?CId="+Eval("intBookingId")+"&linkm=G1&linkn=74&tab=252&btn=141"%>'--%>
                                <asp:LinkButton ID="anchAction" runat="server" ToolTip="Cancel Booking" OnClick="Edit_Click"
                                    CommandName='<%#Eval("intBookingId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                                <asp:HiddenField ID="hdnCancel" runat="server" Value='<%#Eval("intCancelStatus")  %>' />
                                <asp:HiddenField ID="hdnBookingTypeId" runat="server" Value='<%#Eval("intBookingType")  %>' />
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
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="UpdatePanel1"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        $('.popUp').popover();

        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                //var location_detl_body_cnt = 'BookingDetail.aspx';
                var location_detl_body_cnt = 'PrintBookingDetail.aspx';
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
