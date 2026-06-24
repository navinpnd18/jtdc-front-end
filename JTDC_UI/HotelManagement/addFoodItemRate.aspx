<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addFoodItemRate" CodeFile="addFoodItemRate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Entry Food Rate";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="form-horizontal">
            <div class="searchTable">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                        Select Hotel</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddSelectHotel" runat="server" CssClass="form-control" TabIndex="5"
                            AutoPostBack="True" OnSelectedIndexChanged="ddSelectHotel_SelectedIndexChanged">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                        Food Item Category</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlFoodItemCategory" runat="server" CssClass="form-control"
                            TabIndex="5" AutoPostBack="True" OnSelectedIndexChanged="ddlFoodItemCategory_SelectedIndexChanged">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
            <div id="viewTable" class="table-responsive">
                <asp:GridView ID="gvFoodItemCategory" runat="server" AutoGenerateColumns="False"
                    CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                    class="table table-bordered table-responsive" DataKeyNames="FoodItemCatId" HeaderStyle-CssClass="GVHeader"
                    OnRowDataBound="gvFoodItemCategory_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Food Item Category Name" DataField="FoodItem">
                            <ItemStyle Width="40%" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                            ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Item Rate
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox ID="txtItemRate" runat="server" CssClass="itemrate" Text='<%#Eval("FoodItemRate") %>'
                                    OnBlur="return MakeDecimal(this);" onKeyup="CheckSpecialCharacter(this);" onkeypress="return onlyDotsAndNumbers(this,event);"
                                    MaxLength="7" />
                                <cc1:FilteredTextBoxExtender ID="txtItemRateE" runat="server" TargetControlID="txtItemRate"
                                    FilterType="Numbers,Custom" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>
                            </ItemTemplate>
                            <ItemStyle Width="30%" />
                            <FooterStyle CssClass="noPrint"></FooterStyle>
                            <HeaderStyle Width="35px" />
                            <ItemStyle Width="35px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                            ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Available
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                <asp:HiddenField ID="hdnFoodItemCatId" runat="server" Value='<%#Eval("FoodItemCatId") %>' />
                                <asp:HiddenField ID="hdnFoodItemRateId" runat="server" Value='<%#Eval("FoodItemRateId") %>' />
                                <asp:HiddenField ID="hdnStatus" runat="server" Value='<%#Eval("Status") %>' />
                            </ItemTemplate>
                            <ItemStyle Width="30%" />
                            <FooterStyle CssClass="noPrint"></FooterStyle>
                            <HeaderStyle Width="35px" />
                            <ItemStyle Width="35px" />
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
        </div>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <div class="form-group">
        <div class="col-sm-12 text-center" style="padding-top: 10px;">
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                OnClientClick="return ValidationControl();" TabIndex="16" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                TabIndex="17" OnClick="btnReset_Click" />
            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {

        });
        function pageLoad() {
            $("#mainContent_btnSubmit").click(function (e) {

                if (!ValidateDropdown('mainContent_ddSelectHotel', 'Select Hotel')) {
                    return false;
                }
                if (!ValidateDropdown('mainContent_ddlFoodItemCategory', 'Food Item Category')) {
                    return false;
                }
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Add');
                    e.preventDefault();
                    return;
                }
                if (!confirm('Do you want to Submit?')) {
                    return false;
                }

                else {
                    return true;
                }

            });


        }

        function MakeDecimal(controlId) {

            var valueA = controlId.value.split('.');
            if (valueA.length < 2 && controlId.value == '') {
                controlId.value = controlId.value + '0.00';
                return true;
            }
            else if (valueA.length < 2 && controlId.value != '') {
                controlId.value = controlId.value + '.00';
                return true;
            }
            return false;
        }
        function onlyDotsAndNumbers(txt, event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode == 46) {
                if (txt.value.indexOf(".") < 0)
                    return true;
                else
                    return false;
            }

            if (txt.value.indexOf(".") > 0) {
                var txtlen = txt.value.length;
                var dotpos = txt.value.indexOf(".");
                if ((txtlen - dotpos) > 2)
                    return false;
            }

            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

    </script>
</asp:Content>
