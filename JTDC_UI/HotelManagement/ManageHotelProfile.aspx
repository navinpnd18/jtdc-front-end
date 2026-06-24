<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" validaterequest="false" inherits="ManageHotelProfile" CodeFile="ManageHotelProfile.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Manage Hotel Profile" 
    </script>
    <style type="text/css">
        .form-group .input-group .input-group-addon span
        {
            line-height: 16px;
        }
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div>
        <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Unit Name</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlUnitName" runat="server" CssClass="form-control" AutoPostBack="True"
                                    OnSelectedIndexChanged="ddlUnitName_SelectedIndexChanged">
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                for="ddlHeadOffice">
                                Property Type</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlPropertyType" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlPropertyType_SelectedIndexChanged">
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Contact Person</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtContactPerson" CssClass="form-control" runat="server" TabIndex="2"
                                    MaxLength="100"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                    FilterType="LowercaseLetters,UppercaseLetters,Custom" TargetControlID="txtContactPerson"
                                    ValidChars=" .">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                for="ddlHeadOffice">
                                Mobile No.</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="6"
                                    MaxLength="10"></asp:TextBox>
                                <span class="requireed">*</span>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtMobileNo" ValidChars="">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                                Landline Number</label>
                            <div class="col-sm-1">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtLandlineSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                                    TabIndex="7" MaxLength="5"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtLandlineSTDCode" ValidChars="-">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:TextBox class="form-control" ID="txtContactNo" runat="server" Placeholder="Number"
                                    TabIndex="8" MaxLength="7"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtContactNo" ValidChars="-">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                for="ddlHeadOffice">
                                Fax</label>
                            <div class="col-sm-1">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtFaxSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                                    TabIndex="9" MaxLength="5"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtFaxSTDCode" ValidChars="-">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtFaxNo" CssClass="form-control" runat="server" Placeholder="Number"
                                    TabIndex="10" MaxLength="7"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtFaxNo" ValidChars="-">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                Email-Id</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtEmailId" CssClass="form-control" runat="server" TabIndex="11"
                                    MaxLength="50"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                                    FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom" TargetControlID="txtEmailId"
                                    ValidChars=".@_">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                for="ddlHeadOffice">
                                Address</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox class="form-control" ID="txtAddress" runat="server" TextMode="MultiLine"
                                    Height="30px" TabIndex="12"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                    FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtAddress"
                                    ValidChars=" .-,\/()">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                State</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="13">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                for="ddlHeadOffice">
                                District</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control" TabIndex="14"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Location</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control" TabIndex="14">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                for="ddlHeadOffice">
                                PIN</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox class="form-control" ID="txtPIN" runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                                <span class="requireed">*</span>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtPIN">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Snippet</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox class="form-control" ID="txtSnippet" runat="server" TabIndex="15" MaxLength="200"
                                    TextMode="MultiLine"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" Enabled="True"
                                    FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtSnippet"
                                    ValidChars=" .-,\/()">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                for="ddlHeadOffice">
                                Latitude/Longitude</label>
                            <div class="col-sm-1">
                                <span class="colon">:</span>
                                <asp:TextBox class="form-control" ID="txtLatitude" runat="server" TabIndex="15" MaxLength="250"
                                    Placeholder="Latitude"> </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                                FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtLatitude"
                                ValidChars=". " FilterMode="ValidChars">
                            </cc1:FilteredTextBoxExtender>
                            </div>
                            <div class="col-sm-2">
                                <asp:TextBox class="form-control" ID="txtLongitude" runat="server" TabIndex="15"
                                    Placeholder="Longitude" MaxLength="200"> </asp:TextBox>
                                     <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                                FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtLongitude"
                                ValidChars=". " FilterMode="ValidChars">
                            </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-horizontal">
                    <div id="divChkPolyc" runat="server">
                        <h4 class="margint-35">
                            Check In/Out Policy</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-horizontal">
                                <div class="form-group">
                                    <label class="col-sm-2 control-label no-padding-right">
                                        Check In Time
                                    </label>
                                    <div class="col-sm-3">
                                        <span class="colon">:</span>
                                        <div class="input-group">
                                            <asp:TextBox CssClass="form-control timePick" ID="txtChkInTime" runat="server" TabIndex="18"></asp:TextBox>
                                            <div class="input-group-addon">
                                                <span class="glyphicon glyphicon-time"></span>
                                            </div>
                                        </div>
                                        <span class="requireed">*</span>
                                    </div>
                                    <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                                        Check Out Time</label>
                                    <div class="col-sm-3">
                                        <span class="colon">:</span>
                                        <div class="input-group">
                                            <asp:TextBox CssClass="form-control timePick" ID="txtChkOutTime" runat="server" TabIndex="19"></asp:TextBox>
                                            <div class="input-group-addon">
                                                <span class="glyphicon glyphicon-time"></span>
                                            </div>
                                        </div>
                                        <span class="requireed">*</span>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <h4>
                        Property Information Details</h4>
                    <div class="well well-sm custom_color">
                        <div class="form-group">
                            <div class="col-sm-12">
                                <CKEditor:CKEditorControl ID="CKEditor1" BasePath="../ckeditor/" runat="server"></CKEditor:CKEditorControl>
                                <asp:TextBox ID="TextBox1" TextMode="MultiLine" style="display:none" runat="server"></asp:TextBox>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-12 text-center" style="padding-top: 10px;">
                            <asp:Button ID="btnUpdate" CssClass="btn btn-success btn-sm" runat="server" Text="Update"
                                TabIndex="16" OnClick="btnUpdate_Click" OnClientClick="return validate();" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                TabIndex="17" onclick="btnReset_Click" />
                            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
            runat="server">
            <ProgressTemplate>
                <div class="divWaiting">
                    <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                    <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 400, 'Span2');
            $('.timePick').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                $(this).prev().focus();
            });
        }

        function validate() {

            if (!ValidateDropdown('mainContent_ddlUnitName', 'Unit Name')) {
                return false;
            };

            if (!ValidateDropdown('mainContent_ddlPropertyType', 'Property Type')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtContactPerson', 'Contact Person')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContactPerson')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtMobileNo', 'Mobile No.')) {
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
                    alert("Please enter valid Mobile No. !");
                    $("#mainContent_txtMobileNo").focus();
                    return false;
                }
            }
            if (($('#mainContent_txtLandlineSTDCode').val() != '') || ($('#mainContent_txtContactNo').val() != '')) {
                if (!BlankTextBox('mainContent_txtLandlineSTDCode', 'Landline STD Code')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtLandlineSTDCode', 5)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtContactNo', 'Landline number')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtContactNo', 6)) {
                    return false;
                }
            }
            if (($('#mainContent_txtFaxSTDCode').val() != '') || ($('#mainContent_txtFaxNo').val() != '')) {
                if (!BlankTextBox('mainContent_txtFaxSTDCode', 'Fax STD Code')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtFaxSTDCode', 5)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtFaxNo', 'Fax number')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtFaxNo', 6)) {
                    return false;
                }
            }

            if (!BlankTextBox('mainContent_txtEmailId', 'Email-Id')) {
                return false;
            };
            if (!ValidateEmail('mainContent_txtEmailId')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlDistrict', 'District')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlLocation', 'Location')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtPIN', 'Pin')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPIN')) {
                return false;
            };
            if (!MinimumLengthValidation('mainContent_txtPIN', 6)) {
                return false;
            }
            if (!BlankTextBox('mainContent_txtSnippet', 'Snippet')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtSnippet')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtLatitude', 'Latitude')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtLatitude')) {
                return false;
            };
            if (!MinimumLengthValidation('mainContent_txtLatitude', 8)) {
                return false;
            }
            if (!BlankTextBox('mainContent_txtLongitude', 'Longitude')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtLongitude')) {
                return false;
            };
            if (!MinimumLengthValidation('mainContent_txtLongitude', 8)) {
                return false;
            }
            var idname = $("#mainContent_CKEditor1").attr('id');
            var editor = CKEDITOR.instances[idname];
            var ckValue = editor.getData().trim();
            if (ckValue.length === 0) {
                alert('Property Information Details can\'t be left blank');
                editor.focus();
                return false;
            }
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
