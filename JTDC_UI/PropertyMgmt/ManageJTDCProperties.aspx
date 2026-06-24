<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    ValidateRequest="false" CodeFile="ManageJTDCProperties.aspx.cs" Inherits="ManageJTDCProperties" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../css/bootstrap-timepicker.css" rel="stylesheet" type="text/css" />
    <script src="../js/bootstrap-timepicker.js" type="text/javascript"></script>
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Properties"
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
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                            Unit Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtUnitName" CssClass="form-control" runat="server" TabIndex="1"
                                MaxLength="100"></asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                                FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtUnitName"
                                ValidChars=" .,()">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="ddlHeadOffice">
                            Property Type</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlPropertyType" runat="server" CssClass="form-control" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlPropertyType_SelectedIndexChanged" TabIndex="2">
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Contact Person</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtContactPerson" CssClass="form-control" runat="server" TabIndex="3"
                                MaxLength="100"></asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                FilterType="LowercaseLetters,UppercaseLetters,Custom" TargetControlID="txtContactPerson"
                                ValidChars=" ">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="txtMobileNo">
                            Mobile No</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="4"
                                MaxLength="10"></asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                                FilterType="Numbers" TargetControlID="txtMobileNo">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                            Landline Number</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtLandlineSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                                TabIndex="5" MaxLength="5"> </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                FilterType="Custom, Numbers" TargetControlID="txtLandlineSTDCode" ValidChars="-">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-2">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtContactNo" runat="server" Placeholder="Number"
                                TabIndex="6" MaxLength="6"> </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                FilterType="Custom, Numbers" TargetControlID="txtContactNo" ValidChars="-">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="txtFaxNo">
                            Fax</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtFaxSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                                TabIndex="7" MaxLength="5"> </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                                FilterType="Custom, Numbers" TargetControlID="txtFaxSTDCode" ValidChars="-">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-2">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtFaxNo" CssClass="form-control" runat="server" Placeholder="Number"
                                TabIndex="8" MaxLength="6"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                                FilterType="Custom, Numbers" TargetControlID="txtFaxNo" ValidChars="-">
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
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="txtAddress">
                            Address</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtAddress" runat="server" Rows="3" TextMode="MultiLine"
                                TabIndex="10"></asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtAddress"
                                ValidChars=" .,-">
                            </cc1:FilteredTextBoxExtender>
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
                            <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="11">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="dropDownDistrict">
                            District</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control" TabIndex="12"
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
                            <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control" TabIndex="13">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="inputPIN">
                            PIN</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtPIN" runat="server" TabIndex="14" MaxLength="6"> </asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True"
                                FilterType="Custom, Numbers" TargetControlID="txtPIN">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                    </div>
                    <%-- <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Registration No.</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtResistrationNo" runat="server" TabIndex="15"
                            MaxLength="6"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right" for="inputPIN">
                        Pan No.</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtPanNo" runat="server" TabIndex="15" MaxLength="10"
                            onkeydown='KeyDownHandler("MaskedEditExtendertxtPan");'> </asp:TextBox>
                        <span class="requireed">*</span> <span class="requireed">*</span>
                        <cc1:MaskedEditExtender ID="MaskedEditExtendertxtPan" runat="server" TargetControlID="txtPanNo"
                            Mask="LLLLL9999L" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus"
                            MaskType="None" OnInvalidCssClass="MaskedEditError" InputDirection="RightToLeft"
                            ErrorTooltipEnabled="True" PromptCharacter="" />
                        <cc1:MaskedEditValidator ID="MaskedEditValidatortxtPan" runat="server" ControlExtender="MaskedEditExtendertxtPan"
                            ControlToValidate="txtPanNo" InvalidValueMessage="Invalid PAN No. <br/>5 Letters  + 4 Numbers + 1 Letter"
                            ForeColor="Red" IsValidEmpty="True" TooltipMessage="5 Letters  + 4 Numbers + 1 Letter"
                            ValidationExpression="^[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}$"> 
                        </cc1:MaskedEditValidator>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Service Tax No.</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtServiceTaxNo" runat="server" TabIndex="15"
                            MaxLength="6"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right" for="inputPIN">
                        Labour License No.</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtLabourLicenseNo" runat="server" TabIndex="15"
                            MaxLength="6"> </asp:TextBox>
                        <span class="requireed">*</span> <span class="requireed">*</span>
                    </div>
                </div>--%>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            Snippet</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtSnippet" runat="server" TabIndex="15" MaxLength="200"
                                TextMode="MultiLine"> </asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" Enabled="True"
                                FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtSnippet"
                                ValidChars=" .,-">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                                <span id="Span1" style="color: Red; float: right;">Maximum 200 characters are allowed.</span></div>
                            <asp:HiddenField ID="hdnRemainChar1" runat="server" />
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="dropDownDistrict">
                            Latitude/Longitude</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtLatitude" runat="server" TabIndex="16" MaxLength="20"
                                Placeholder="Latitude"> </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                                FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtLatitude"
                                ValidChars=". " FilterMode="ValidChars">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-2">
                            <asp:TextBox class="form-control" ID="txtLongitude" runat="server" TabIndex="17"
                                MaxLength="20" Placeholder="Longitude"> </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                                FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtLongitude"
                                ValidChars=". " FilterMode="ValidChars">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            Show In Website</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rbtnShowInWebsite" runat="server" RepeatDirection="Horizontal"
                                TabIndex="2" AutoPostBack="True" OnSelectedIndexChanged="rbtnShowInWebsite_SelectedIndexChanged">
                                <asp:ListItem Value="0" Selected="True">Yes</asp:ListItem>
                                <asp:ListItem Value="1">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="inputPIN">
                            <div id="divBookingAvailable" runat="server">
                                Booking Available</div>
                        </label>
                        <div class="col-sm-3">
                            <span class="colon" id="spanBookingAvailable" runat="server">:</span>
                            <asp:RadioButtonList ID="rbtnBookingAvailable" runat="server" RepeatDirection="Horizontal"
                                TabIndex="2" AutoPostBack="True" OnSelectedIndexChanged="rbtnBookingAvailable_SelectedIndexChanged">
                                <asp:ListItem Value="0" Selected="True">Yes</asp:ListItem>
                                <asp:ListItem Value="1">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="form-group" id="divURLSection" runat="server">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            Booking URL</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rbtnBookingURL" runat="server" RepeatDirection="Horizontal"
                                TabIndex="2" AutoPostBack="True" OnSelectedIndexChanged="rbtnBookingURL_SelectedIndexChanged">
                                <asp:ListItem Value="0" Selected="True">Internal</asp:ListItem>
                                <asp:ListItem Value="1">External</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="inputPIN">
                            <div id="divURL" runat="server">
                                URL</div>
                        </label>
                        <div class="col-sm-3">
                            <span class="colon" id="spanURL" runat="server">:</span>
                            <asp:TextBox ID="txtURL" runat="server" class="form-control"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                     <div class="form-group">
                       <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Property Abbreviation
                        </label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtAbbreviation" runat="server" class="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <%--  <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Longitude</label>
                   
                </div>--%>
                </div>
                <div id="divChkPolyc" runat="server">
                    <h4 class="margint-35">
                        Check In/Out Policy</h4>
                    <div class="well well-sm custom_color">
                        <div class="form-horizontal">
                            <%--<div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Type</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rbtnType" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnType_SelectedIndexChanged">
                                    <asp:ListItem Value="1" Selected="True">Hourly</asp:ListItem>
                                    <asp:ListItem Value="2">Timely</asp:ListItem>
                                </asp:RadioButtonList>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                for="dropDownDistrict">
                                Time</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlTime" runat="server" CssClass="form-control" TabIndex="14">
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>--%>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right">
                                    Check In Time
                                </label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <%--<asp:RadioButtonList ID="rbtnType" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnType_SelectedIndexChanged">
                                    <asp:ListItem Value="1" Selected="True">Hourly</asp:ListItem>
                                    <asp:ListItem Value="2">Timely</asp:ListItem>
                                </asp:RadioButtonList>--%>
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
                <h4 class="margint-35">
                    Property Information Details</h4>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <div class="col-sm-12">
                                <CKEditor:CKEditorControl ID="CKEditor1" BasePath="../ckeditor/" runat="server" TabIndex="20"></CKEditor:CKEditorControl>
                                <asp:TextBox ID="TextBox1" TextMode="MultiLine" Style="display: none" runat="server"></asp:TextBox>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    TabIndex="21" OnClick="btnSubmit_Click" OnClientClick="return validate();" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="22" OnClick="btnReset_Click" OnClientClick="return Reset();" />
                                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                            </div>
                        </div>
                    </div>
                    <div class="clearfix">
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
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 400, 'Span2');
            $("#mainContent_txtSnippet").bind('input propertychange', function () {
                chkMaxLength(this, 200, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtSnippet'), 200, 'Span1');
            $('.timePick').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                $(this).prev().focus();
            });
        }
        function Reset() {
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
        function validate() {

            if (!BlankTextBox('mainContent_txtUnitName', 'Unit Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtUnitName')) {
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

            if (!BlankTextBox('mainContent_txtMobileNo', 'Mobile Number')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtMobileNo')) {
                return false;
            };
            if (!MinimumLengthValidationForNumeric('mainContent_txtMobileNo', 10)) {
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
            if (($('#mainContent_txtLandlineSTDCode').val() != '') || ($('#mainContent_txtContactNo').val() != '')) {
                if (!BlankTextBox('mainContent_txtLandlineSTDCode', 'Landline STD Code')) {
                    return false;
                };
                if (!MinimumLengthValidationForNumeric('mainContent_txtLandlineSTDCode', 5)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtContactNo', 'Landline number')) {
                    return false;
                };
                if (!MinimumLengthValidationForNumeric('mainContent_txtContactNo', 6)) {
                    return false;
                }
            }
            if (($('#mainContent_txtFaxSTDCode').val() != '') || ($('#mainContent_txtFaxNo').val() != '')) {
                if (!BlankTextBox('mainContent_txtFaxSTDCode', 'Fax STD Code')) {
                    return false;
                };
                if (!MinimumLengthValidationForNumeric('mainContent_txtFaxSTDCode', 5)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtFaxNo', 'Fax number')) {
                    return false;
                };
                if (!MinimumLengthValidationForNumeric('mainContent_txtFaxNo', 6)) {
                    return false;
                }
            }

            if (!BlankTextBox('mainContent_txtEmailId', 'Email_Id')) {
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
            if (!MinimumLengthValidationForNumeric('mainContent_txtPIN', 6)) {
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
            var BookinURLval = $('#<%= rbtnBookingURL.ClientID %> input:checked').val();
            if (BookinURLval === '1') {
                
                if (!IsSpecialCharacter1stPalce('mainContent_txtURL')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtURL', 'URL')) {
                    return false;
                };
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
