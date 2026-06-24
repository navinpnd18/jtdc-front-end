<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addFoodItemCategory" CodeFile="addFoodItemCategory.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Entry Food Item";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                        Food Item Category</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlFoodItemCategory" runat="server" CssClass="form-control"
                            TabIndex="1">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                        Food Item</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtFoodItem" CssClass="form-control" runat="server" TabIndex="2"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="txtFoodItemE" runat="server" TargetControlID="txtFoodItem"
                            FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtBaseAdult">
                        Type</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:RadioButtonList ID="rbtnColorType" runat="server" RepeatDirection="Horizontal" TabIndex="3">
                            <asp:ListItem Value="1" Selected="True">Green</asp:ListItem>
                            <asp:ListItem Value="2">Red</asp:ListItem>
                            <asp:ListItem Value="3">Other</asp:ListItem>
                        </asp:RadioButtonList>
                        <span class="requireed">*</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-12 text-center" style="padding-top: 10px;">
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                OnClientClick="return ValidationControl();" TabIndex="4" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                TabIndex="5" OnClick="btnReset_Click" />
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {

        });

        $("#mainContent_btnSubmit").click(function (e) {


            if (!ValidateDropdown('mainContent_ddlFoodItemCategory', 'Food Item Category')) {
                return false;
            }

            if (!BlankTextBox('mainContent_txtFoodItem', 'Food Item')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtFoodItem')) {
                return false;
            };
            if (!confirm('Do you want to Submit?')) {
                return false;
            }

            else {
                return true;
            }
        });

               

    </script>
</asp:Content>
