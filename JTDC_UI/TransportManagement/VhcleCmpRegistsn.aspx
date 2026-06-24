<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="VehicleCompanyRegistration" CodeFile="VhcleCmpRegistsn.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Transporter Registration";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>

    <h4 class="pdtop-20"> Transporter Details</h4>
        <div class="addTable">
            <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Transporter Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtTransporter" CssClass="form-control" runat="server" TabIndex="1"
                                MaxLength="50"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtTransporter"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                ValidChars=" &.">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right col-sm-offset-1" for="txtAddress">
                            Address</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2"  MaxLength="200" TabIndex="2"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtAddress"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" ./,-">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <span id="Span1" style="color: Red; float: right;">Maximum 200 characters are allowed.</span></div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Contact Person</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtContactPerson" CssClass="form-control" runat="server" TabIndex="3"
                                MaxLength="50"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtContactPerson"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                ValidChars=" .">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right col-sm-offset-1" for="txtMobileNo">
                            Mobile No</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="4" MaxLength="10"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtMobileNo"
                                FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                            Landline Number</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtLandlineSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                                TabIndex="5" MaxLength="6">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtLandlineSTDCode"
                                FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-2">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtContactNo" runat="server" Placeholder="Number"
                                TabIndex="6" MaxLength="10">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtContactNo"
                                FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" for="txtFaxNo">
                            Fax</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtFaxSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                                TabIndex="7" MaxLength="6">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtFaxSTDCode"
                                FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-2">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtFaxNo" CssClass="form-control" runat="server" Placeholder="Number"
                                TabIndex="8" MaxLength="10"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" TargetControlID="txtFaxNo"
                                FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Email Id</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtEmailId" CssClass="form-control" runat="server" TabIndex="9"
                                MaxLength="50"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtEmailId"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars="@_.">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right col-sm-offset-1" for="txtEmailId">
                            Agreement No.</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtAgrmntNo" CssClass="form-control" runat="server" TabIndex="10"
                                MaxLength="20"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtAgrmntNo"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars="/()">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Contract From</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 100%;">
                                <asp:TextBox ID="txtFrom" runat="server" style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                    TabIndex="11"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" for="txtEmailId">
                            Contract Upto</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 100%;">
                                <asp:TextBox ID="txtTo" runat="server" style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                    TabIndex="12"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            State</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="13"
                                OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" for="dropDownDistrict">
                            City</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control" TabIndex="14">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                            PIN</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtPIN" runat="server" TabIndex="15" MaxLength="6">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtPIN"
                                FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" for="txtAddress">
                            Description</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtDescp" runat="server" TextMode="MultiLine" Rows="2" MaxLength="500" TabIndex="16"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" TargetControlID="txtDescp"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" /.,">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Operation Status</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:RadioButton runat="server" ID="radioGPF" GroupName="deductionType1" Checked="true"
                                TabIndex="17"></asp:RadioButton>
                            Active
                            <asp:RadioButton runat="server" ID="radioCPS" GroupName="deductionType1" TabIndex="18">
                            </asp:RadioButton>
                            Inactive
                        </div>
                    </div>
                </div>
            </div>
            <h4 class="pdtop-20">Bank Information</h4>
                <div class="addTable">
            <div class="form-horizontal">
                
                    
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                            Account No.</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtAccountNo" MaxLength="20" runat="server"
                                TabIndex="19">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" TargetControlID="txtAccountNo"
                                FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right col-sm-offset-1" for="ddlBankName">
                            Bank Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlBankName" runat="server" CssClass="form-control" TabIndex="20">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            Branch Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtBranch" MaxLength="64" runat="server" TabIndex="21">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" TargetControlID="txtBranch"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                ValidChars=" ">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right col-sm-offset-1" for="txtIFSCCode">
                            IFSC Code</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtIFSCCode" MaxLength="15" runat="server"
                                TabIndex="22">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" TargetControlID="txtIFSCCode"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                </div>
            
            <%--</div>--%>
        </div>
        <%-- <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <a href="#" data-toggle="modal" data-target="#Div3" class="btn btn-success btn-sm">Submit</a>
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>--%>
                <div class="form-horizontal">
        <div class="form-group">
            <div class="col-sm-8 col-sm-offset-2 pd-20">
                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                    TabIndex="23" OnClick="btnSubmit_Click" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    TabIndex="24" OnClick="btnReset_Click" />
                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
            </div>
        </div> </div>

    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            $("#mainContent_btnSubmit").click(function (e) {
                if (!BlankTextBox('mainContent_txtTransporter', 'Transporter Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtTransporter')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtTransporter', 3)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtAddress', 3)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtContactPerson', 'Contact Person')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtContactPerson')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtContactPerson', 2)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtMobileNo', 'Mobile')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtMobileNo')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtMobileNo', 10)) {
                    return false;
                }
                var chkMbl = /^[789]\d{9}$/;
                if ($('#mainContent_txtMobileNo').val().trim() != '') {
                    if (!chkMbl.test($('#mainContent_txtMobileNo').val().trim())) {
                        alert("Please enter valid Mobile Number !");
                        $("#mainContent_txtMobileNo").focus();
                        return false;
                    }
                }

                if (!IsSpecialCharacter1stPalce('mainContent_txtLandlineSTDCode')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtContactNo')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtFaxSTDCode')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtFaxNo')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtEmailId', 'Email Id')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtEmailId')) {
                    return false;
                };
                var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
                var res = $("#mainContent_txtEmailId").val();
                if ($.trim(res).length != 0) {
                    if (!emailReg.test(res)) {
                        $('#mainContent_txtEmailId').focus();
                        alert('Enter a valid email address.');
                        return false;
                    }

                }
                if (!BlankTextBox('mainContent_txtAgrmntNo', 'Agreement No')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtAgrmntNo')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtAgrmntNo', 6)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtFrom', 'Contract From')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtFrom')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtTo', 'Contract UpTo')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtTo')) {
                    return false;
                };
                if (!CompareDateRange('mainContent_txtFrom', 'mainContent_txtTo', 'Contract From', 'Contract UpTo')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlCity', 'City')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPIN', 'PIN')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPIN')) {
                    return false;
                };
                if (!MinimumLengthValidationForNumeric('mainContent_txtPIN', 6)) {

                   
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('mainContent_txtDescp')) {
                    return false;
                };
                if ((document.getElementById('mainContent_radioGPF').checked == false) && (document.getElementById('mainContent_radioCPS').checked == false)) {
                    alert('Please choose Operation Status');
                    $("#mainContent_radioGPF").focus();
                    return false;
                }
                if (!BlankTextBox('mainContent_txtAccountNo', 'Account No')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtAccountNo')) {
                    return false;
                };
                if (!MinimumLengthValidationForNumeric('mainContent_txtAccountNo', 10)) {
                    return false;
                }
                if (!ValidateDropdown('mainContent_ddlBankName', 'Bank Name')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtBranch', 'Branch Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtBranch')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtBranch', 3)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtIFSCCode', 'IFSC Code')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtIFSCCode')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtIFSCCode', 11)) {
                    return false;
                }
                return Confirm();
            });
        });
        function pageLoad() {
            $("#mainContent_txtDescp").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDescp'), 500, 'Span2');
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 200, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 200, 'Span1');

        }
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
        function ShowRegdNo() {
            $('.viewDetail').click(function () {
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'Transporter.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnId"]').val(), location_detl_ftr, frm_hit);
            });
        }
        
    </script>
    
</asp:Content>
