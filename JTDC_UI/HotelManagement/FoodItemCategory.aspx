<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="HotelManagement_FoodItemCategory" CodeFile="FoodItemCategory.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Entry Food Item Category";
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
                        <asp:TextBox ID="txtFoodItemCategory" CssClass="form-control" runat="server" MaxLength="100"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="txtFoodItemE" runat="server" TargetControlID="txtFoodItemCategory"
                            FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-12 text-center" style="padding-top: 10px;">
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                OnClientClick="return ValidationControl();" TabIndex="16" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                TabIndex="17" OnClick="btnReset_Click" />
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        $("#mainContent_btnSubmit").click(function (e) {
            if (!BlankTextBox('mainContent_txtFoodItemCategory', 'Food Item')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtFoodItemCategory')) {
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
