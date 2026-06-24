<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ExplrVehicleBookngDtl" CodeFile="ExplrVehicleBookngDtl.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Explore Vehicle";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12 form-horizontal">
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                City Name</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">--All--</asp:ListItem>
                </asp:DropDownList>
                <span class="requireed">*</span>
            </div>
            <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right">
                Category Name</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"
                    AutoPostBack="true">
                    <asp:ListItem Value="0">--All--</asp:ListItem>
                </asp:DropDownList>
            </div>
            <%--<label class="col-sm-2 control-label no-padding-right">
                Transporter Name</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlTransporter" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
                <span class="requireed">*</span>
                <asp:HiddenField ID="hdnEntity" runat="server" Value="0" />
            </div>--%>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Sub-Category Name</label>
            <div class="col-sm-3">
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
            DataKeyNames="CategoryId,SubCategoryId,City,VehicleDtlId" HeaderStyle-CssClass="GVHeader"
            OnRowDataBound="grdCategory_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Category" DataField="CategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="SubCategory" DataField="SubCategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="City" DataField="CityNm"></asp:BoundField>
                <asp:BoundField HeaderText="Vehicle Type" DataField="VehicleTypeNm"></asp:BoundField>
                <asp:BoundField HeaderText="Seating Capacity" DataField="NoOfSeats"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Booking</HeaderTemplate>
                    <ItemTemplate>
                        <asp:Button ID="btnBooking" ToolTip="Book" runat="server" Text="Book" CssClass="btn btn-success btn-sm"
                            OnClick="btnBooking_Click" />
                        <asp:HiddenField ID="hdnOutTarriff" Value='<%#Eval("BankId") %>' runat="server" />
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
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {
            groupTable($('#mainContent_grdCategory tr:has(td)'), 1, 2);
            groupTable($('#mainContent_grdCategory tr:has(td)'), 4, 2);
            $('#mainContent_grdCategory .deleted').remove();


            $("#mainContent_btnShow").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlCity', 'City Name')) {
                    return false;
                };
            });
        });
        
    </script>
</asp:Content>
