<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RestaurantBill" CodeFile="RestaurantBill.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Restaurant Bill" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        O.R.S. No.</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:DropDownList ID="ddlBookingORSNo" runat="server" CssClass="form-control" TabIndex="5"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlBookingORSNo_SelectedIndexChanged">
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        Customer Name</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:TextBox ID="txtCustomerName" CssClass="form-control" runat="server" TabIndex="6"
                            MaxLength="10"></asp:TextBox>
                    </div>
                </div>
                <div class="table-responsive">
                    <table class="table table-striped table-bordered table-hover">
                        <thead>
                            <tr>
                                <th>
                                    Food Item
                                </th>
                                <th>
                                    Item Rate
                                </th>
                                <th width="10%">
                                    No of Items
                                </th>
                                <th>
                                    Total Amount
                                </th>
                                <th>
                                    Date
                                </th>
                                <th width="30%">
                                    Remarks
                                </th>
                                <th class="noPrint">
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlItemType" runat="server" CssClass="form-control" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddlItemType_SelectedIndexChanged">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:Label ID="lblItemRate" runat="server"></asp:Label>
                                </td>
                                <td width="10%">
                                    <asp:TextBox ID="txtNoOfItems" CssClass="form-control" runat="server" TabIndex="6"
                                        MaxLength="2" AutoPostBack="True" OnTextChanged="txtNoOfItems_TextChanged"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True"
                                        FilterType="Custom,Numbers" TargetControlID="txtNoOfItems" ValidChars=".">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtTotalAmount" CssClass="form-control" runat="server" TabIndex="6"
                                        MaxLength="10" ReadOnly="true"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                        FilterType="Custom,Numbers" TargetControlID="txtTotalAmount" ValidChars=".">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td width="200">
                                    <div class="input-group" style="width: 100%">
                                        <asp:TextBox ID="txtBillDate" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </td>
                                <td>
                                    <asp:TextBox class="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine"
                                        Height="30px" TabIndex="12"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                        FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtRemarks"
                                        ValidChars=" .-,\/()">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                                </td>
                                <td class="noPrint">
                                    <%--<a class="btn btn-xs bigger btn-primary" title="Add More" id="ancAddMore" runat="server"
                                        onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="fa fa-plus">
                                        </i>Add Food Details </a>--%>
                                    <asp:Button ID="btnAddmore" OnClick="btnAddmore_Click" OnClientClick="return validateAddMore();"
                                        CssClass="btn btn-xs bigger btn-primary" runat="server" Text="Add Food Details" 
                                        TabIndex="11" />
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div id="viewTable">
                    <asp:GridView ID="grdFoodDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" OnRowDeleting="grdFoodDetails_RowDeleting" OnRowUpdating="grdFoodDetails_RowUpdating">
                        <RowStyle CssClass="gridrow" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sl.#">
                                <ItemTemplate>
                                    <span>
                                        <%#Container.DataItemIndex + 1%>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Food Item" DataField="FoodItem"></asp:BoundField>
                            <asp:BoundField HeaderText="Item Rate" DataField="FoodItemRate"></asp:BoundField>
                            <asp:BoundField HeaderText="No. Of Items" DataField="NoOfItem"></asp:BoundField>
                            <asp:BoundField HeaderText="Total Amount" DataField="TotalAmount"></asp:BoundField>
                            <asp:BoundField HeaderText="Date" DataField="BillDate"></asp:BoundField>
                            <asp:BoundField HeaderText="Remarks" DataField="Remarks"></asp:BoundField>
                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                        CommandName="Update" OnClientClick="return confirm('Are you sure you want to edit ?')">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                        CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete ?')">
                                                 <i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                    <asp:HiddenField ID="hdnFoodItemid" runat="server" Value='<%# Eval("FoodItemCatId") %>' />
                                    <asp:HiddenField ID="hdnFoodItem" runat="server" Value='<%# Eval("FoodItem") %>' />
                                    <asp:HiddenField ID="hdnFoodItemRate" runat="server" Value='<%# Eval("FoodItemRate") %>' />
                                    <asp:HiddenField ID="hdnNoOfItem" runat="server" Value='<%# Eval("NoOfItem") %>' />
                                    <asp:HiddenField ID="hdnTotalAmount" runat="server" Value='<%# Eval("TotalAmount") %>' />
                                    <asp:HiddenField ID="hdnBillDate" runat="server" Value='<%# Eval("BillDate") %>' />
                                    <asp:HiddenField ID="hdnRemarks" runat="server" Value='<%# Eval("Remarks") %>' />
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
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:HiddenField ID="hdnPropertyID" runat="server" />
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="16" OnClientClick="return validateSubmit();" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" OnClick="btnReset_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        Sys.Application.add_load(pageLoad);
        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $('.timepicker1').timepicker();
            $("#mainContent_txtRemarks").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 400, 'Span2');
        }
        function validateAddMore() {
            if (!ValidateDropdown('mainContent_ddlItemType', 'Food Item')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtNoOfItems', 'No. Of Items')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtTotalAmount', 'Total Amount')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtBillDate', 'Date')) {
                return false;
            };
            if (!CheckGreaterDate('mainContent_txtBillDate', 'Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                return false;
            };
        }
        function validateSubmit() {
            if (!ValidateDropdown('mainContent_ddlBookingORSNo', 'O.R.S. No')) {
                return false;
            };
            var rowscount = $(".gridrow").length;
            if (rowscount == "0") {
                alert("Please click on Add Food Details button first!");
                $("#mainContent_ancAddMore").focus();
                return false;
            }
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        }


    </script>
</asp:Content>
