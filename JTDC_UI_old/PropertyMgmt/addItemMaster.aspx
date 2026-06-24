<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="addItemMaster.aspx.cs" Inherits="addItemMaster" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
    indicate = true;
    MasterTitle = "Item Master"


    
    function validate() {
        if (!ValidateDropdown('mainContent_ddItemCategory', 'Item Category')) {
            return false;
        };
       
        if (!BlankTextBox('mainContent_txtItemName', 'Item Name')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('mainContent_txtItemName')) {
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
                        <label class="col-md-3 col-sm-4">Item Category Name</label>
                        <div class="col-md-4 col-sm-6">
                        <asp:DropDownList ID="ddItemCategory" CssClass="form-control" runat="server" 
                                AutoPostBack="True" 
                                onselectedindexchanged="ddItemCategory_SelectedIndexChanged" TabIndex="1">
                            <asp:ListItem Value="0">-- Select --</asp:ListItem>
                           
                        </asp:DropDownList>
                        <span class="requireed"> *</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-3 col-sm-4">Item Sub Category Name</label>
                        <div class="col-md-4 col-sm-6">
                        <asp:DropDownList ID="ddItemSubCategory" CssClass="form-control" runat="server" 
                                TabIndex="2">
                            <asp:ListItem Value="0">-- Select --</asp:ListItem>
                            
                        </asp:DropDownList>
                        <span class="requireed"> *</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-3 col-sm-4">Item Name</label>
                        <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="txtItemName" CssClass="form-control" runat="server" MaxLength="64" 
                                TabIndex="3"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="txtItemNameE" runat="server" TargetControlID="txtItemName" FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). "></cc1:FilteredTextBoxExtender>
                        <span class="requireed"> *</span>
                        </div>
                    </div>
                    <div class="form-group">
                    <div class="col-sm-6 col-md-offset-3 col-sm-offset-4">
                    <asp:Button ID="btnSubmit" cssClass="btn btn-success btn-sm" runat="server" 
                            Text="Submit" OnClientClick="return validate();" 
                            onclick="btnSubmit_Click" TabIndex="4" />
                      <asp:Button ID="btnReset" cssClass="btn btn-danger btn-sm" runat="server" 
                            Text="Reset" onclick="btnReset_Click" TabIndex="5" />
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                    </div>
                    </div>
              </div>

              
              </div>
            </div>

</asp:Content>
