<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="ChangePassword.aspx.cs" Inherits="ChangePassword" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/Console/scripts/md5.js")%>"></script>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            $('#pswd_info').hide();
            $('#mainContent_txtNewPsw').keyup(function () {
            }).focus(function () {
                $('#pswd_info').show();
            }).blur(function () {
                $('#pswd_info').hide();
            });

        });
        function pageLoad() {
            $('#<%=btnSubmit.ClientID%>').click(function (e) {
                if (!BlankTextBox('<%=txtOldPsw.ClientID%>', 'Current Password')) {
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('<%=txtOldPsw.ClientID%>')) {
                    return false;
                }
                if (!BlankTextBox('<%=txtNewPsw.ClientID%>', 'New Password')) {
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('<%=txtNewPsw.ClientID%>')) {
                    return false;
                }
                if ($.trim($("#mainContent_txtOldPsw").val()) == $.trim($("#mainContent_txtNewPsw").val())) {
                    alert('New password cannot be same as Current Password !');
                    $("#mainContent_txtNewPsw").val('');
                    $("#mainContent_txtNewPsw").focus();
                    return false;

                }
                if (!MinimumLengthValidation('<%=txtNewPsw.ClientID%>', 8)) {
                    return false;
                }
                if (!checkPassword()) {
                    return false;
                }
                if (!BlankTextBox('<%=txtRetypPsw.ClientID%>', 'Confirm Password')) {
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('<%=txtRetypPsw.ClientID%>')) {
                    return false;
                }

                if ($.trim($("#mainContent_txtNewPsw").val()) != $.trim($("#mainContent_txtRetypPsw").val())) {
                    alert('New password must be same as Confirm Password !');
                    $("#mainContent_txtRetypPsw").val('');
                    return false;
                }
                var str2;
                var slt;

                slt = randomtext();
                $('#mainContent_hidSlt').val(slt);
                str2 = hex_md5($('#mainContent_txtOldPsw').val()).toUpperCase() + slt;
                $('#mainContent_txtOldPsw').val(hex_md5(str2).toUpperCase());
                return ConfirmAction('<%=btnSubmit.ClientID%>');

            });
        }
        function randomtext() {
            var the_number = Math.floor(Math.random() * 500);
            return (the_number)
        }
        function checkPassword() {
            var txtNewPsw = $('#mainContent_txtNewPsw');
            var pwdVal = txtNewPsw.val();
            var illegalChars = /[\W_]g/;
            var re = /^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$/
            if (!re.test(pwdVal)) {
                alert("The password must contain at least one uppercase letter,one lowercase letter,one numeral and one special character.");
                txtNewPsw.focus();
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="col-xs-12 bg_img">
        <div id="login-box">
            <div class="row">
                <div class="col-xs-12">
                    <div class="shadow">
                        <div class="login-box-header-blue">
                            <div id="login-logo">
                                Change Password</div>
                        </div>
                        <div id="login-box-inner">
                            <div class="input-group input-group-lg">
                                Welcome
                                <asp:Label ID="lblUsrName" runat="server" Text="" Font-Bold="true"></asp:Label>
                                <asp:HiddenField ID="hidSlt" runat="server" />
                            </div>
                            <div class="input-group input-group-lg">
                                <span class="input-group-addon"><i class="fa fa-key"></i></span>
                                <asp:TextBox ID="txtOldPsw" class="form-control" MaxLength="20" placeholder="Current Password" AutoCompleteType="disabled"
                                    onPaste="return false" TextMode="Password" ToolTip="Current Password" runat="server"></asp:TextBox>
                            </div>
                            <div class="input-group input-group-lg">
                                <span class="input-group-addon"><i class="fa fa-key"></i></span>
                                <asp:TextBox ID="txtNewPsw" runat="server" class="form-control" placeholder="New Password"
                                    MaxLength="20" AutoCompleteType="disabled" onPaste="return false" TextMode="password"
                                    ToolTip="New Password"></asp:TextBox>
                               <%-- <cc1:FilteredTextBoxExtender ID="txtNewPsw_FltrTxtBoxExtndr" runat="server" Enabled="True"
                                    TargetControlID="txtNewPsw" FilterMode="ValidChars" FilterType="UppercaseLetters,Numbers,Custom,LowercaseLetters">
                                </cc1:FilteredTextBoxExtender>--%>
                                <div id="pswd_info">
                                    <h4>
                                        Password must meet the following requirements:</h4>
                                    <ul>
                                        <li id="letter" class="invalid">At least <strong>one letter</strong></li>
                                        <li id="capital" class="invalid">At least <strong>one capital letter</strong></li>
                                        <li id="number" class="invalid">At least <strong>one number</strong></li>
                                        <li id="length" class="invalid">Be at least <strong>8 characters</strong></li>
                                    </ul>
                                </div>
                            </div>
                            <div class="input-group input-group-lg">
                                <span class="input-group-addon"><i class="fa fa-key"></i></span>
                                <asp:TextBox ID="txtRetypPsw" runat="server" class="form-control" placeholder="Confirm Password"
                                    MaxLength="20" AutoCompleteType="disabled" onPaste="return false" TextMode="password"
                                    ToolTip="Confirm Password"></asp:TextBox>
                                <%--<cc1:FilteredTextBoxExtender ID="txtRetypPsw_FltrTxtBoxExtndr" runat="server" Enabled="True"
                                    TargetControlID="txtRetypPsw" FilterMode="ValidChars" FilterType="UppercaseLetters,Numbers,Custom,LowercaseLetters"
                                    ValidChars="@_-">
                                </cc1:FilteredTextBoxExtender>--%>
                            </div>
                            <div class="row">
                                <div class="form-group">
                                    <div class="col-sm-10 col-lg-offset-2 col-sm-offset-2">
                                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                            OnClick="btnSubmit_Click" />
                                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                                            OnClick="btnReset_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
