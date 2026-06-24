<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="bookTransport" CodeFile="bookTransport.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Book Vehicle";
        indicate = true;

     
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <h3 class="sml_hdng">
        Book Vehicle</h3>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-1 no-padding-right">
                        Transporter
                    </label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlTransporter" runat="server" style="width:100%" CssClass="form-control">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed NoMandatory">*</span>
                    </div>
                    <label class="col-sm-1  col-sm-offset-1 control-label no-padding-right">
                        Vehicle Tariff</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:RadioButton runat="server" ID="radioGPF" GroupName="deductionType1" Checked="true"
                            TabIndex="1"></asp:RadioButton>
                        Within City
                        <asp:RadioButton runat="server" AutoPostBack="true" ID="radioCPS" GroupName="deductionType1" 
                            TabIndex="2" oncheckedchanged="radioCPS_CheckedChanged">
                        </asp:RadioButton>
                        Out Station <span class="requireed">*</span>
                    </div>
                </div>


                <h6 class="sml_hdng">
                    Booking Details</h6>
                <div class="form-group">
                    <label class="col-sm-1 col-sm-2 control-label no-padding-right">
                        Vehicle Category</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:Label ID="lblCatNm" runat="server" Text="Label"></asp:Label>
                    </div>
                    <label class="col-sm-1 col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                        Vehicle Type</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:Label ID="lblVehicleType" runat="server" Text="Label"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-1 col-sm-2 control-label no-padding-right">
                        Pickup Date</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%;">
                            <asp:TextBox ID="txtPickUpDate" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" TabIndex="3"></asp:TextBox>
                            <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                            </span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-1 col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                        Pickup Time</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <%--<div class="input-group timepicker">
                            <asp:TextBox ID="txtPickUpTime" AutoPostBack="true" runat="server" Style="cursor: pointer" class="form-control input-small timepicker1"
                                TabIndex="4" ontextchanged="txtPickUpTime_TextChanged"></asp:TextBox>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>--%>
                        <div class="input-group">
                            <asp:TextBox ID="txtPickUpTime" runat="server" Style="cursor: pointer" class="form-control input-small timepicker1"
                                TabIndex="4"></asp:TextBox>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-1 col-sm-2 control-label no-padding-right">
                        Pickup From</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtPickUpFrom" CssClass="form-control" runat="server" TabIndex="5"
                            MaxLength="25"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtPickUpFrom"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-1 col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                        Pickup To</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtPickUpTo" CssClass="form-control" runat="server" TabIndex="6"
                            MaxLength="25"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtPickUpTo"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-1 col-sm-2 control-label no-padding-right">
                        KM</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtKM" CssClass="form-control" runat="server" TabIndex="7" MaxLength="10"
                            Style="text-align: right"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtKM"
                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-1 col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                        Duration</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlHRS" runat="server" CssClass="form-control" TabIndex="8">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">1Hr</asp:ListItem>
                            <asp:ListItem Value="2">2HR</asp:ListItem>
                            <asp:ListItem Value="3">3HR</asp:ListItem>
                            <asp:ListItem Value="4">4HR</asp:ListItem>
                            <asp:ListItem Value="5">5HR</asp:ListItem>
                            <asp:ListItem Value="6">6HR</asp:ListItem>
                            <asp:ListItem Value="7">7HR</asp:ListItem>
                            <asp:ListItem Value="8">8HR</asp:ListItem>
                            <asp:ListItem Value="9">9HR</asp:ListItem>
                            <asp:ListItem Value="10">10HR</asp:ListItem>
                            <asp:ListItem Value="11">11HR</asp:ListItem>
                            <asp:ListItem Value="12">12HR</asp:ListItem>
                            <asp:ListItem Value="13">13HR</asp:ListItem>
                            <asp:ListItem Value="14">14HR</asp:ListItem>
                            <asp:ListItem Value="15">15HR</asp:ListItem>
                            <asp:ListItem Value="16">16HR</asp:ListItem>
                            <asp:ListItem Value="17">17HR</asp:ListItem>
                            <asp:ListItem Value="18">18HR</asp:ListItem>
                            <asp:ListItem Value="19">19HR</asp:ListItem>
                            <asp:ListItem Value="20">20HR</asp:ListItem>
                            <asp:ListItem Value="21">21HR</asp:ListItem>
                            <asp:ListItem Value="22">22HR</asp:ListItem>
                            <asp:ListItem Value="23">23HR</asp:ListItem>
                            <asp:ListItem Value="24">24HR</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <h6 class="sml_hdng">
                    Visitor Details</h6>
                <div class="form-group">
                    <label class="col-sm-1 col-sm-2 control-label no-padding-right">
                        Name</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtVisitorNm" CssClass="form-control" runat="server" TabIndex="9"
                            MaxLength="50"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtVisitorNm"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars=" .">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-1 col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                        Mobile</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtMobile" CssClass="form-control" runat="server" TabIndex="10"
                            MaxLength="10"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtMobile"
                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-1 col-sm-2 control-label no-padding-right">
                        Address</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" Rows="3" TextMode="MultiLine"
                            TabIndex="11" MaxLength="100"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtAddress"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ,/.-">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-1 col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                        Remarks</label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtRemarks" CssClass="form-control" runat="server" Rows="3" TextMode="MultiLine"
                            TabIndex="12" MaxLength="100"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtRemarks"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ,/.-">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                            <span id="Span1" style="color: Red; float: right;">Maximum 100 characters are allowed.</span></div>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 col-lg-offset-1 col-sm-offset-2" style="padding-top: 10px;">
                        <asp:Button ID="btnBook" CssClass="btn btn-success btn-sm" runat="server" Text="Book"
                            TabIndex="13" OnClick="btnBook_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="14" OnClick="btnReset_Click" />
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnEntity" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnOutStnConfig" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">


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

            $('.timepicker1').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                $(this).prev().focus();
            });

            $('.input-group-addon').click(function () {
                $(this).prev('.timepicker1').focus();
                $(this).focusNextInputField();
            });


            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                autoclose: true,
                dateFormat: 'dd-M-yy'


            });
            $('.dateAddon').click(function () {
                $(this).prev('.date-picker').focus();
                $(this).focusNextInputField();
            });

            $("#mainContent_txtRemarks").bind('input propertychange', function () {
                chkMaxLength(this, 100, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 100, 'Span1');

            //            $("#mainContent_txtKM").blur(function () {
            //                makeDecimal(this);
            //            });

            $("#mainContent_btnBook").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlTransporter', 'Transporter')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPickUpDate', 'Pickup Date')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPickUpDate')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtPickUpDate', 'Pickup Date')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPickUpTime', 'Pickup Time')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPickUpTime')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPickUpFrom', 'Pickup From')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPickUpFrom')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPickUpTo', 'Pickup To')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPickUpTo')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtKM', 'KM')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtKM')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlHRS', 'Duration')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtVisitorNm', 'Visitor Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtVisitorNm')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtMobile', 'Mobile')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtMobile')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtMobile', 10)) {
                    return false;
                }
                var chkMbl = /^[789]\d{9}$/;
                if ($('#mainContent_txtMobile').val().trim() != '') {
                    if (!chkMbl.test($('#mainContent_txtMobile').val().trim())) {
                        alert("Please enter valid Mobile Number !");
                        $("#mainContent_txtMobile").focus();
                        return false;
                    }
                }
                if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                    return false;
                };

                return Confirm();
            });

        }
    </script>
</asp:Content>
