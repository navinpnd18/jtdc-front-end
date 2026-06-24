<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ManageUser_ManageVisitor" CodeFile="ManageVisitor.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Manage Visitor";
        indicate = true;
        
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Visitor Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtPackageNm" CssClass="form-control" runat="server" TabIndex="1"
                            MaxLength="50"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtPackageNm"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars=" -">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Address</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtContactDtls" runat="server" TextMode="MultiLine"
                            Rows="1" TabIndex="2" MaxLength="500"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtContactDtls"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" -,./">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Mobile No</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtMobile" MaxLength="12" class="form-control" runat="server"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtMobile"
                            FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        EmailId</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtEmail" class="form-control" runat="server"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtEmail"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars="@_.">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="6" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="7" OnClick="btnReset_Click" />
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnCID" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('ManageVisitor', 'glOther', 'ManageVisitor', '', '');
        });
        function pageLoad() {
            $("#mainContent_txtContactDtls").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtContactDtls'), 500, 'Span2');
        }
        $("#mainContent_btnSubmit").click(function (e) {




            if (!BlankTextBox('mainContent_txtPackageNm', 'Visitor Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtContactDtls', 'Address')) {
                return false;
            };

            if (!MinimumLengthValidation('mainContent_txtMobile', 10)) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtMobile', 'Mobile')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtMobile')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtEmail', 'Email-Id')) {
                return false;
            };

            if (!IsSpecialCharacter1stPalce('mainContent_txtEmail')) {
                return false;
            };
            var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
            var res = $("#mainContent_txtEmail").val();
            if ($.trim(res).length != 0) {
                if (!emailReg.test(res)) {
                    $('#mainContent_txtEmail').focus();
                    alert('Enter a valid email address.');
                    return false;
                }

            }

            if (!confirm('Are you sure you want to Update?')) {
                return false;
            }
            else {
                return true;
            }
        });
    </script>
</asp:Content>
