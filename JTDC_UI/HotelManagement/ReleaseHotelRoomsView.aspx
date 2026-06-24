<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="HotelManagement_ReleaseHotelRoomsView" CodeFile="ReleaseHotelRoomsView.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <%@ register src="~/UserControls/Pagingnation.ascx" tagname="Pagingnation" tagprefix="uc1" %>
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Release Hotel Rooms" 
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
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2">
                    Hotel Name</label>
                <div class="col-md-3 col-sm-4">
                    <asp:DropDownList ID="ddHotelName" runat="server" CssClass="form-control" TabIndex="5"
                        AutoPostBack="True" OnSelectedIndexChanged="ddHotelName_SelectedIndexChanged">
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-lg-2 col-sm-2">
                    Room Type</label>
                <div class="col-md-3 col-sm-4">
                    <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" OnClientClick="return validate();" />
                </div>
            </div>
        </div>
    </div>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-15">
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
        <asp:GridView ID="grdReleaseRooms" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="ReleaseID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdReleaseRooms_RowDataBound">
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
                <asp:BoundField HeaderText="Release Date" DataField="ReleaseDate"></asp:BoundField>
                <asp:BoundField HeaderText="Total Rooms" DataField="NoOfRooms"></asp:BoundField>
                <asp:BoundField HeaderText="Block Rooms" DataField="BlockRooms"></asp:BoundField>
                <asp:BoundField HeaderText="Release Rooms" DataField="ReleaseRooms"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Action</HeaderTemplate>
                    <ItemTemplate>
                        <%--          <a id="Edit" class="btn btn-xs bigger btn-primary" href="ReleaseHotelRooms.aspx?RId=<%# DataBinder.Eval(Container.DataItem,"ReleaseID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        <asp:LinkButton ID="Edit" OnClick="Edit_Click" CommandName='<%#Eval("ReleaseID") %>'
                            Font-Underline="false" runat="server" ToolTip="Action"><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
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
    <script type="text/javascript" language="javascript">
        //        Sys.Application.add_load(pageLoad);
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

            $("#mainContent_btnDelete").click(function (e) {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Delete');
                    e.preventDefault();
                    return false;
                }
                if (!confirm('Are you sure you want to Delete?')) {
                    return false;
                }
                else {
                    return true;
                }
            });

        }
        function validate() {
            if (!ValidateDropdown('mainContent_ddHotelName', 'Hotel Name')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                return false;
            };
        }
    </script>
</asp:Content>
