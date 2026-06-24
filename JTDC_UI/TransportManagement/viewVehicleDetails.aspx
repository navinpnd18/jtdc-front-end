<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewVehicleDetails" CodeFile="viewVehicleDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "View Vehicle Details";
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
        <asp:UpdatePanel ID="udpSearch" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        Category Name</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlVecleCatgory" runat="server" CssClass="form-control" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlVecleCatgory_SelectedIndexChanged">
                            <asp:ListItem Value="0">--All--</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" for="ddlDistrict">
                        Sub-Category Name</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlSubCat" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">--All--</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-1">
                        <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                            OnClick="btnShow_Click" />
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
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
        <asp:GridView ID="grdCategory" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="VehicleDtlId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdCategory_RowDataBound">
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
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Category" DataField="CategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="SubCategory" DataField="SubCategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="Model" DataField="ModelNo"></asp:BoundField>
                <asp:BoundField HeaderText="Vehicle Type" DataField="VehicleTypeNm"></asp:BoundField>
                <asp:BoundField HeaderText="No of Seats" DataField="NoOfSeats"></asp:BoundField>
                <asp:BoundField HeaderText="Description" DataField="DESC"></asp:BoundField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Download Photo</HeaderTemplate>
                    <ItemTemplate>
                        <div id="divDoc" runat="server">
                          <%--  <a class="btn btn-xs bigger btn-info" id="anchView" runat="server" target="_blank"
                                title="View Photo"></a>--%>

                                
                                <asp:LinkButton ID="DownloadLnk" OnClick="Download_Click" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" runat="server" ToolTip="Download Photo">Download Link</asp:LinkButton>
                        </div>
                        <asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("Photo") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Action</HeaderTemplate>
                    <ItemTemplate>
                        <%--<a id="Edit" class="btn btn-xs bigger btn-primary" title="Edit" href="addVehicleDetails.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"VehicleDtlId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>&CatId=<%=ddlVecleCatgory.SelectedValue%>&SubCatId=<%=ddlSubCat.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        <asp:LinkButton ID="Edit" OnClick="Edit_Click" CommandName='<%#Eval("VehicleDtlId") %>'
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
        OnClick="btnDelete_Click" />
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {

            groupTable($('#mainContent_grdCategory tr:has(td)'), 2, 2);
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
        });

    </script>
</asp:Content>
