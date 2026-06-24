<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RestaurantBillView" CodeFile="RestaurantBillView.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Restaurant Bill" 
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
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2">
                    O.R.S No.</label>
                <div class="col-md-3 col-sm-4">
                    <asp:DropDownList ID="ddlBookNo" runat="server" CssClass="form-control" 
                        TabIndex="5" AutoPostBack="True" 
                        onselectedindexchanged="ddlBookNo_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <%-- <div class="col-sm-2">
                    <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                </div>--%>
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
    <div id="viewTable">
        <asp:GridView ID="grdFoodDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" DataKeyNames="ResturantBillID">
            <RowStyle CssClass="gridrow" />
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
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <span>
                            <%#Container.DataItemIndex + 1%>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Food Item" DataField="FoodItem"></asp:BoundField>
                <asp:BoundField HeaderText="Item Rate" DataField="FoodItemRate"></asp:BoundField>
                <asp:BoundField HeaderText="No. of Items" DataField="NoOfItem"></asp:BoundField>
                <asp:BoundField HeaderText="Total Amount" DataField="TotalAmount"></asp:BoundField>
                <asp:BoundField HeaderText="Date" DataField="BillDate"></asp:BoundField>
                <asp:BoundField HeaderText="Remarks" DataField="Remarks"></asp:BoundField>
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
    <asp:Button ID="btnDelete" runat="server" Text="Delete" 
        CssClass="btn btn-danger btn-sm" onclick="btnDelete_Click" />
        <script type="text/javascript" language="javascript">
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
                        return;
                    }
                    if (!confirm('Are you sure you want to Delete?')) {
                        return false;
                    }
                    else {
                        return true;
                    }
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
            });
    </script>
</asp:Content>
