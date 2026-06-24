<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ManageUser_AddNotification" CodeFile="AddNotification.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Add Notification Category"
        function pageLoad() {
            $("#mainContent_txtDescrp").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            $('#<%=btnSubmit.ClientID%>').click(function (e) {
                if (!BlankTextBox('<%=txtCategory.ClientID%>', 'Category Name')) {
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('<%=txtCategory.ClientID%>')) {
                    return false;
                }
                if ($("#mainContent_txtDescrp").val() != "") {
                    if (!IsSpecialCharacter1stPalce('<%=txtDescrp.ClientID%>')) {
                        return false;
                    }
                }
                return ConfirmAction('<%=btnSubmit.ClientID%>')
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
 <asp:Panel ID="Pnl" runat="server" DefaultButton="btnSubmit">
    <div class="form-horizontal">
        <div class="addTable">
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Category Name</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtCategory" CssClass="form-control" runat="server" MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtCategory_FltrTxtBoxExtndr" runat="server" Enabled="True"
                        TargetControlID="txtCategory" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters"
                        ValidChars="&.-() ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Description</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtDescrp" CssClass="form-control" runat="server" TextMode="MultiLine">
                    </asp:TextBox>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span>
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-sm-10 col-sm-offset-2" style="padding-top: 10px;">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                        OnClick="btnReset_Click" />
                </div>
            </div>
        </div>
    </div>
    </asp:Panel>
</asp:Content>
