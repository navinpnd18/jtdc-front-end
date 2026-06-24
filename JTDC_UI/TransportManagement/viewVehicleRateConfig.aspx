<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewVehicleRateConfig" CodeFile="viewVehicleRateConfig.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "View Local Rates";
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
            <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Category Name</label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlVecleCatgory" runat="server" CssClass="form-control" TabIndex="1">
                    <asp:ListItem Value="0">--All--</asp:ListItem>
                </asp:DropDownList>
                <span class="requireed">*</span>
            </div>
            <div class="col-sm-1 col-sm-offset-1">
                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                    OnClick="btnShow_Click" TabIndex="2" />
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
    <div class="clearfix">
    </div>
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdCategory" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="TLocalTarifId" HeaderStyle-CssClass="GVHeader">
            <Columns>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                    </ItemTemplate>
                    <HeaderStyle Width="35px" />
                    <ItemStyle Width="35px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Category" DataField="CategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="Vehicle Type" DataField="VehicleTypeNm"></asp:BoundField>
                <asp:BoundField HeaderText="Upto Hr" DataField="UptoHRS"></asp:BoundField>
                <asp:BoundField HeaderText="Upto Km" DataField="UptoKMS"></asp:BoundField>
                <asp:BoundField HeaderText="Amount" DataField="Amount"></asp:BoundField>
                <asp:BoundField HeaderText="Extra Per Km" DataField="ExtraKMAmt"></asp:BoundField>
                <asp:BoundField HeaderText="Extra Per HR" DataField="ExtraHRAmt"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Details</HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                            class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                        <asp:HiddenField ID="hdnIddd" runat="server" Value='<%#Eval("LocalTarifId")  %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Action</HeaderTemplate>
                    <ItemTemplate>
                        <%--  <a id="Edit" class="btn btn-xs bigger btn-primary" title="Edit" href="addVehicleRateConfig.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"LocalTarifId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>&CatId=<%=ddlVecleCatgory.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        <asp:LinkButton ID="Edit" OnClick="Edit_Click" CommandName='<%#Eval("LocalTarifId") %>'
                            Font-Underline="false" runat="server" ToolTip="Action"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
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
    <asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Delete" ID="btnDelete"
        OnClick="btnDelete_Click" TabIndex="3" />
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {
            groupTable($('#mainContent_grdCategory tr:has(td)'), 2, 2);
            groupTable($('#mainContent_grdCategory tr:has(td)'), 7, 4);

            //         groupTable($('#mainContent_grdCategory tr:has(td)'), 6, 3);
            //         $('#mainContent_grdCategory .deleted').remove();



            $('#mainContent_grdCategory .deleted').remove();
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
                    alert('Select Record(s) Want To Delete');
                    e.preventDefault();
                    return;
                }
                if (!confirm('Are you sure you want to Delete?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
            $("#mainContent_btnShow").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlVecleCatgory', 'Category Name')) {
                    return false;
                };
            });

            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'viewVehicleRateConfigDetail.aspx';
                var frm_hit = 550;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?CId=' + $(this).parent().find('input:hidden[name$="hdnIddd"]').val(), location_detl_ftr, frm_hit);
            });
        });
             

            
    </script>
</asp:Content>
