<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="addItemSubCategory.aspx.cs" Inherits="addItemSubCategory" %>
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Item Sub Category"


        function pageLoad() {
            $("#mainContent_txtDescription").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDescription'), 400, 'Span2');
        }

        function validate() {

            if (!ValidateDropdown('mainContent_ddItemCategory', 'Item Category')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtItemSubCategory', 'Item Sub Category')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtItemSubCategory')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtDescription', 'Description')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtDescription')) {
                return false;
            };

       
            if (document.getElementById('mainContent_hdnId').value == "0") {
                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if (document.getElementById('mainContent_hdnId').value != "0") {
                if (!confirm('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }
            }

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-md-2 col-sm-3">
                        Item Category Name</label>
                    <div class="col-md-4 col-sm-6">
                        <asp:DropDownList ID="ddItemCategory" CssClass="form-control" runat="server" 
                            TabIndex="1">
                            <asp:ListItem Value="0">-- Select --</asp:ListItem>
                            
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-md-2 col-sm-3">
                        Item Sub Category Name</label>
                    <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="txtItemSubCategory" CssClass="form-control" runat="server" 
                            MaxLength="64" TabIndex="2"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="txtItemSubCategoryE" runat="server" TargetControlID="txtItemSubCategory" FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). "></cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-md-2 col-sm-3">
                        Description</label>
                    <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" TextMode="MultiLine"
                            Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500" 
                            TabIndex="3"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="txtDescriptionE" runat="server" TargetControlID="txtDescription" FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). "></cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </div>
                    </div>
                    
            <div class="form-group">
                <div class="col-sm-6 col-md-offset-2 col-sm-offset-3">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        OnClick="Submit_Click" TabIndex="4"  OnClientClick="return validate();" />
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" 
                        Text="Reset" onclick="btnReset_Click" TabIndex="5" />
                    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                </div>
            </div>
        </div>
    </div>
    </div>
</asp:Content>
