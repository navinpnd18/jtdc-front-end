<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="RptJTDCProperty.aspx.cs" Inherits="PropertyMgmt_RptJTDCProperty" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Property Details"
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
<div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Property Type</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlPropertyTyp" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" 
                        CssClass="btn btn-success btn-sm" onclick="btnShow_Click" />
                         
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
        <asp:GridView ID="grdPropertyDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive table-striped"
            DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" 
            onrowdatabound="grdPropertyDtls_RowDataBound"> 
            <Columns>
                 <asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Property Name" NullDisplayText="-" DataField="UnitName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Property Type" NullDisplayText="-" DataField="PropertyTypeName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Contact Person" NullDisplayText="-" DataField="ContactPerson">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Mobile No." NullDisplayText="-" DataField="MobileNo">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Email ID" NullDisplayText="-" DataField="EmailID">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Address" NullDisplayText="-" DataField="Address">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                 <asp:TemplateField HeaderText="View Details" HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <ItemTemplate>
                            <a class="btn btn-xs bigger btn-primary viewOthrDetail" href="#" title="View Detail" data-DetailsId='<%#String.Format("{0}",Eval("PropertyID"))%>'>
                                <i class="ace-icon fa fa-eye icon-only bigger-110">
                                </i>
                            </a>
                    </ItemTemplate>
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
    <asp:UpdateProgress ID="updateProgress" runat="server">
                <ProgressTemplate>
                    <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0;
                        right: 0; left: 0; z-index: 9999999; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';
                        filter: alpha(opacity=50); -moz-opacity: 0.5; opacity: 0.5; background-color: #000;">
                        <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/img/LoadingNew.gif"
                            AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed;
                            top: 10%; left: 40%;" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
     <script type="text/javascript" language="javascript">
         //        $(document).ready(function () {
         window.onload = function () {
             $('#mainContent_ddlPropertyTyp_chzn_anc').focus();
         }
         function pageLoad() {
             $(function () {
                 $('#<%=ddlPropertyTyp.ClientID%>').chosen({ allow_single_deselect: true });
                 $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
             });
             var location_detl_hdr = 'View Details';
             var location_detl_body_cnt = 'RptJTDCPropertyDtlsPopUp.aspx';
             var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
             var frm_hit = 350;
             $('.viewOthrDetail').click(function () {
                 var thisId = $(this).attr('data-DetailsId');
                 openPageModal(location_detl_hdr, location_detl_body_cnt + "?DetailsId=" + thisId, location_detl_ftr, frm_hit);
             });
         }
    </script>
</asp:Content>

