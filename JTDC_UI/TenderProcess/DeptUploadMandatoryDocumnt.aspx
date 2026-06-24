<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="DeptuploadMandatoryDocumnt" CodeFile="DeptuploadMandatoryDocumnt.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Mandatory Document";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="addTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Tender No.</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:UpdatePanel runat="server" ID="U11">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" AutoPostBack="true"
                                TabIndex="1" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="ddlTenderNo" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2">
                    Work No.</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="2">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                    Sequence No.
                </label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtSeqNo" CssClass="form-control" runat="server" TabIndex="3" MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" Enabled="True"
                        TargetControlID="txtSeqNo" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom"
                        ValidChars=".-_/ ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Attachment Name</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtAtchmentNm" CssClass="form-control" TabIndex="4" runat="server"
                        MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                        TargetControlID="txtAtchmentNm" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom"
                        ValidChars=".-_/ ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Description</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox class="form-control" ID="txtDescription" TabIndex="5" runat="server"
                        TextMode="MultiLine" Height="80px"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                        TargetControlID="txtDescription" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom"
                        ValidChars=".-_/ ">
                    </cc1:FilteredTextBoxExtender>
                    <div class="chrtr_lmt">
                        <small>Maximum Characters</small>
                        <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label>
                    </div>
                </div>
            </div>
            <asp:UpdatePanel ID="udp" runat="server">
                <ContentTemplate>
                    <div class="form-group">
                        <div class="col-sm-6 col-sm-offset-2" style="padding-top: 10px;">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                OnClick="btnSubmit_Click" TabIndex="6" />
                            <asp:HiddenField ID="hdnfldSubmit" runat="server" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                OnClick="btnReset_Click" TabIndex="7" />
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                    <asp:PostBackTrigger ControlID="btnReset" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            var elem = $("#mainContent_lblDescription");
            $("#mainContent_txtDescription").limiter(400, elem);

        });
        $("#mainContent_btnSubmit").click(function (e) {

            if (!ValidateDropdown('mainContent_ddlTenderNo', 'Tender Number')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlWorkNo', 'Work No')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtSeqNo', 'Sequence No')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtSeqNo')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtAtchmentNm', 'Attachment Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAtchmentNm')) {
                return false;
            };


            if ($("#mainContent_hdnfldSubmit").val() == "") {
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                if (!confirm('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        });

    </script>
</asp:Content>
