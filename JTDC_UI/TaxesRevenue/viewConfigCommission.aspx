<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewConfigCommission" CodeFile="viewConfigCommission.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "View Commission";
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
    <script type="text/javascript">
        function pageLoad() {



            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Authority Type</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddAuthorityType" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddAuthorityType_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
    </div>
    <div>
        <asp:Label ID="lblShowText" CssClass="lblShow-text" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divViewSrvcDtls" runat="server" class="margin-10">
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
            <asp:GridView ID="grdConfigComison" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                DataKeyNames="CommissionConfigId">
                <Columns>
                    <asp:TemplateField HeaderText="" HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            <asp:CheckBox runat="server" ID="chkSelectAll" ToolTip="Check All" class="noPrint" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="chkSelectSingle" ToolTip="Check" class="noPrint RowCheck" />
                        </ItemTemplate>
                        <HeaderStyle Width="4%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Booking Type" NullDisplayText="-" DataField="BookingServiceTypeName">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Commission/Sharing (in %)" NullDisplayText="-" DataField="SharingPercentage">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Effect From" NullDisplayText="-" DataField="EffectOn">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Details" HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <ItemTemplate>
                            <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"
                                data-commissionconfigid='<%#String.Format("{0}",Eval("CommissionConfigId"))%>'><i
                                    class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action" HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnEdit" runat="server" CssClass="btn btn-xs bigger btn-primary noPrint"
                                OnClick="Action_Click" ToolTip="Action" CommandArgument='<%#Eval("CommissionConfigId") %>'
                                CommandName="Edt"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                            <%--<a id="Edit" class="btn btn-xs bigger btn-primary" href="configCommission.aspx?ComsnConfigId=<%# DataBinder.Eval(Container.DataItem,"CommissionConfigId") %>&ddlAgntTyp=<%=ddAuthorityType.SelectedValue%>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        </ItemTemplate>
                    </asp:TemplateField>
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
        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger btn-sm"
            OnClick="btnDelete_Click" />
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
    <script type="text/javascript" language="javascript">
        //        $(document).ready(function () {
        window.onload = function () {
            $('#mainContent_ddAuthorityType_chzn_anc').focus();
        }
        //Sys.Application.add_load(pageLoad);
        function pageLoad() {

            var location_detl_hdr = 'View Commission Configuration Details';
            var location_detl_body_cnt = 'ViewCommissionConfigDtlsPopup.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Close</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-CommissionConfigId');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?ConFgDtlId=" + thisId, location_detl_ftr, frm_hit);
                //openPageModal_New(location_detl_hdr, location_detl_body_cnt + "?ConFgDtlId=" + thisId, location_detl_ftr, frm_hit);
            });
            $(function () {
                $('#<%=ddAuthorityType.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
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
            $("#mainContent_btnDelete").click(function (e) {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Please select record(s) you want to Delete');
                    e.preventDefault();
                    return;
                }
                return ConfirmAction('<%=btnDelete.ClientID%>')
            });
        }
    </script>
</asp:Content>
