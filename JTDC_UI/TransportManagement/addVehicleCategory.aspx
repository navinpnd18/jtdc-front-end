<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addVehicleCategory" CodeFile="addVehicleCategory.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Add Category";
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
                 <label class="col-sm-2 control-label no-padding-right" >
                            Category Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                           <asp:TextBox ID="txtCategoryNm" CssClass="form-control" runat="server" TabIndex="1" MaxLength="32"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtCategoryNm"
                                                                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".-(), ">
                                                                        </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                            
                        </div>
                        </div>
                        <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Description</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtDescp" CssClass="form-control" runat="server" TextMode="MultiLine" TabIndex="2" Rows="3" MaxLength="500"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtDescp"
                                                                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=" .(),-/">
                                                                        </cc1:FilteredTextBoxExtender>
                    <span class="requireed"> *</span>
                      <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">
                                                                        Maximum 500 characters are allowed.</span></div>
                        </div>
                 </div>
                
              
              <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" 
                            Text="Submit" TabIndex="3" onclick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="4" onclick="btnReset_Click" />
                            <asp:HiddenField ID="hdnId" runat="server" Value="0"/>
                    </div>
                </div>
            </div>
            </div>
   </div>
<script type="text/javascript" language="javascript">

    $(document).ready(function () {

    });
    function Confirm() {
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
    function pageLoad() {
        $("#mainContent_txtDescp").bind('input propertychange', function () {
            chkMaxLength(this, 500, 'Span2');
        });
        chkMaxLength(document.getElementById('mainContent_txtDescp'), 500, 'Span2');

        $("#mainContent_btnReset").click(function (e) {

             return ResetConfirm();
         });

     }

     function ResetConfirm() {
         if (document.getElementById('mainContent_hdnId').value == "0") {
             if (!confirm('Are you sure you want to Reset?')) {
                 return false;
             }
             else {
                 return true;
             }
         }
         else if (document.getElementById('mainContent_hdnId').value != "0") {
             if (!confirm('Are you sure you want to Cancel?')) {
                 return false;
             }
             else {
                 return true;
             }
         }
     }


    $("#mainContent_btnSubmit").click(function (e) {

        if (!BlankTextBox('mainContent_txtCategoryNm', 'Category Name')) {
            return false;
        };

        if (!IsSpecialCharacter1stPalce('mainContent_txtCategoryNm')) {
            return false;
        };
        if (!MinimumLengthValidation('mainContent_txtCategoryNm', 3)) {
            return false;
        }
        if (!BlankTextBox('mainContent_txtDescp', 'Description')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('mainContent_txtDescp')) {
            return false;
        };
        return Confirm();
    });


</script>

</asp:Content>
