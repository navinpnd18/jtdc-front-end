<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="addItemCategory.aspx.cs" Inherits="addItemCategory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   
<script type="text/javascript">
    indicate = true;
    MasterTitle = "Item Category"

    function pageLoad() {
        $("#mainContent_txtDescription").bind('input propertychange', function () {
            chkMaxLength(this, 500, 'Span2');
        });
        chkMaxLength(document.getElementById('mainContent_txtDescription'), 500, 'Span2');
    }
    function validate() {
        if (!BlankTextBox('mainContent_txtItemCategoryName', 'Item Category Name')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('mainContent_txtItemCategoryName')) {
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
                        <label class="col-lg-2 col-sm-3">Item Category Name</label>
                        <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="txtItemCategoryName" CssClass="form-control" runat="server" 
                                MaxLength="64" TabIndex="1"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="txtItemCategoryNameE" runat="server" TargetControlID="txtItemCategoryName" FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). "></cc1:FilteredTextBoxExtender>
                        <span class="requireed"> *</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3">Description</label>
                        <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" 
                                TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" 
                                MaxLength="500" TabIndex="2"></asp:TextBox>
                                  <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtDescription" FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). "></cc1:FilteredTextBoxExtender>
                        <span class="requireed"> *</span>
                         <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                        <asp:HiddenField ID="hdnRemainChar" runat="server" />
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-2 col-sm-offset-3">
                        <asp:Button ID="btnSubmit" cssClass="btn btn-success btn-sm" runat="server" 
                                Text="Submit" onclick="btnSubmit_Click" OnClientClick="return validate();" 
                                TabIndex="3"/>
                        <asp:Button ID="btnReset" cssClass="btn btn-danger btn-sm" runat="server" 
                                Text="Reset" onclick="btnReset_Click" TabIndex="4" /> 
                            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                        </div>
                    </div>
              </div>
                
              </div>
            </div>

</asp:Content>
