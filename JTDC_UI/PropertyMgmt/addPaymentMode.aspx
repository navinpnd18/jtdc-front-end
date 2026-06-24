<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="addPaymentMode.aspx.cs" Inherits="addPaymentMode" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        //     MasterTitle = "Add Payment Mode";
        MasterTitle = "Add Payment Configuration";
        indicate = true;
        window.onload = function () {
            $('#mainContent_ddlHotel_chzn_anc').focus();
        }
        function pageLoad() {
            $(function () {
                //$('#<%=ddlHotel.ClientID%>').chosen({ no_results_text: 'No Facilities found for ' });
                $('#<%=ddlHotel.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlLessee.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAlotForYr.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAlotForMonth.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlLatePymntIntrst.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAlrtBfrDays.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            $('#<%=btnGenerate.ClientID%>').click(function (e) {
                if (!ValidateDropdown('<%=ddlHotel.ClientID%>', 'Property')) {
                    $('#mainContent_ddlHotel_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlLessee.ClientID%>', 'Licence Holder')) {
                    $('#mainContent_ddlLessee_chzn_anc').focus();
                    return false;
                }
                if (!BlankTextBox('<%=txtAgrmntFromDate.ClientID%>', 'Agreement From')) {
                    return false;
                }
                if (($("#<%=ddlAlotForYr.ClientID%>").val() == "0") && ($("#<%=ddlAlotForMonth.ClientID%>").val() == "0")) {
                    alert('Please Select either Allotment For Year or Month or both ');
                    $('#mainContent_ddlAlotForYr_chzn_anc').focus();
                    return false;
                }
                if (!BlankTextBox('<%=txtAgrmntToDate.ClientID%>', 'Agreement To')) {
                    return false;
                }
                if (!CompareDateRange('<%=txtAgrmntFromDate.ClientID%>', '<%=txtAgrmntToDate.ClientID%>', 'Agreement From', 'Agreement To')) {
                    return false;
                }
                if ($('#mainContent_txtAmount').val() == '0.00') {
                    alert('Annual License Fee can not be Zero');
                    $('#mainContent_txtAmount').focus();
                    return false;
                }

                if (!ValidateDropdown('<%=ddlLatePymntIntrst.ClientID%>', 'Late Payment interest (in %)')) {
                    $('#mainContent_ddlLatePymntIntrst_chzn_anc').focus();
                    return false;
                }
                if ($("#<%=ddlLatePymntIntrst.ClientID%>").val() != "0") {
                    if (!BlankTextBox('<%=txtLatePymntIntrst.ClientID%>', 'Late Payment interest (in %)')) {
                        return false;
                    }
                }

                if ($('#mainContent_txtSrvcTax').val().indexOf('.') != -1) {
                    if ((($('#mainContent_txtSrvcTax').val()).match(/\./g).length) > 1) {
                        alert('Please enter valid value');
                        $('#mainContent_txtSrvcTax').focus()
                        return false;
                    }
                }
                //                if ($('#mainContent_txtSrvcTax').val() == "0" || $('#mainContent_txtSrvcTax').val() == "0.00") {
                //                    alert('Service Tax can not be Zero.Please configure service tax !!!')
                //                    //$('#mainContent_txtSrvcTax').focus()
                //                    return false;
                //                }
                if (!BlankTextBox('<%=txtAnualIncremnt.ClientID%>', 'Annual Incrementation (in %)')) {
                    return false;
                }
                if ($('#mainContent_txtAnualIncremnt').val().indexOf('.') != -1) {
                    if ((($('#mainContent_txtAnualIncremnt').val()).match(/\./g).length) > 1) {
                        alert('Please enter valid value');
                        $('#mainContent_txtAnualIncremnt').focus()
                        return false;
                    }
                }
                if ($("#<%=rdbAutoAlrt.ClientID%>").find(":checked").val() == "1") {
                    if (!ValidateDropdown('<%=ddlAlrtBfrDays.ClientID%>', 'Before how many days ?')) {
                        $('#mainContent_ddlAlrtBfrDays_chzn_anc').focus();
                        return false;
                    }
                }

            });
            $("#<%=rdbAutoAlrt.ClientID%>").change(function () {
                if ($(this).val() != "1") {
                    $('#mainContent_ddlAlrtBfrDays').val("0");
                }
            });
            $("#<%=ChkModifySts.ClientID%>").change(function () {
                if ($(this).is(':checked')) {
                    if (!confirm('Are you sure you want to modify the Payment schedule ')) {
                        $('[id$=ChkModifySts]').prop('checked', false);
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            });
            $("#mainContent_btnDraft").click(function (e) {
                return ConfirmAction('<%=btnDraft.ClientID%>')
            });
            $("#mainContent_btnSubmit").click(function (e) {
                return ConfirmAction('<%=btnSubmit.ClientID%>')
            });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });


            }
            function validateDtlEntry() {
                if (!BlankTextBox('<%=txtDueDate.ClientID%>', 'Due Date')) {
                return false;
            }
            if (!BlankTextBox('<%=txtPaymentAmt.ClientID%>', 'Payment Amt')) {
                return false;
            }
        }
        function Count(num) {
            var intnum = num.value;
            if (intnum.lastIndexOf('.') < 0) {
                if (parseInt(intnum.length) > 7) {
                    var txtFieldVal = intnum;
                    var txtMaxTextSize = txtFieldVal.substr(0, 7);
                    num.value = txtMaxTextSize;
                    formatCurrency(num);
                    return false;
                }
                else {
                    formatCurrency(num);
                    return true;
                }
            }
            else {
                var txtText = intnum.substring(0, intnum.lastIndexOf('.'))
                if (parseInt(txtText.length) > 7) {
                    var txtTextSize = txtText.substr(0, 7);
                    num.value = txtTextSize;
                    formatCurrency(num);
                    return false;

                }
                else {
                    formatCurrency(num);
                    return true;
                }

            }
        }
        function CheckDecimal(num) {
            var intnum = num.value;
            if (intnum.indexOf('.') != -1) {
                if (intnum.lastIndexOf('.') < 0) {
                    if (parseInt(intnum.length) > 2) {
                        var txtFieldVal = intnum;
                        var txtMaxTextSize = txtFieldVal.substr(0, 2);
                        num.value = txtMaxTextSize;
                        formatCurrency(num);
                        return false;
                    }
                    else {
                        formatCurrency(num);
                        return true;
                    }
                }
                else {
                    var txtText = intnum.substring(0, intnum.lastIndexOf('.'))
                    if (parseInt(txtText.length) > 2) {
                        var txtTextSize = txtText.substr(0, 2);
                        num.value = txtTextSize;
                        formatCurrency(num);
                        return false;

                    }
                    else {
                        formatCurrency(num);
                        return true;
                    }

                }
            }
        }
        function formatCurrency(num) {
            var intnum = num.value;
            intnum = isNaN(intnum) || intnum === '' || intnum === null ? 0.00 : intnum;
            num.value = parseFloat(intnum).toFixed(2);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="row">
                    <div class="col-lg-6 col-sm-6 col-xs-12">
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Property</label>
                            <div class="col-sm-6 col-lg-6">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlHotel" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlHotel_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group" runat="server" id="divInfo">
                            <label class="col-sm-4 control-label no-padding-right">
                                Information Related To Agreement</label>
                            <div class="col-sm-6 col-lg-6">
                                <div id="divInfoDtls" runat="server">
                                </div>
                            </div>

                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">Agreement From</label>
                            <div class="col-sm-6 col-lg-6">
                                <span class="colon">:</span>
                                <div class="input-group" style="cursor: pointer;">
                                    <asp:TextBox ID="txtAgrmntFromDate" runat="server" CssClass="form-control date-picker" Style="cursor: pointer;"
                                        AutoPostBack="true" data-date-format="dd-M-yyyy" OnTextChanged="txtAgrmntFromDate_TextChanged"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Agreement To</label>
                            <div class="col-sm-6 col-lg-6">
                                <span class="colon">:</span>
                                <div class="input-group">
                                    <asp:TextBox ID="txtAgrmntToDate" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Frequency of Payments</label>
                            <div class="col-sm-6 col-lg-6">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rdbFrqOfPymnt" runat="server" RepeatDirection="Horizontal"
                                    RepeatLayout="Flow">
                                    <asp:ListItem Value="1" Text="&nbsp;Monthly&nbsp" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="&nbsp;Quarterly&nbsp"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="&nbsp;HalfYearly&nbsp"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="&nbsp;Yearly&nbsp"></asp:ListItem>
                                </asp:RadioButtonList>
                                <%--<span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <%--  <div class="form-group">
                    <label class="col-sm-4 control-label no-padding-right">
                                Tax (in %)</label>
                            <div class="col-sm-6 col-lg-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtSrvcTax" CssClass="form-control" runat="server" Style="text-align: right"
                                    onBlur="CheckDecimal(this);" MaxLength="5"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtSrvcTax" runat="server" TargetControlID="txtSrvcTax"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                    </div>--%>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Auto Alert</label>
                            <div class="col-sm-6 col-lg-6">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rdbAutoAlrt" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="true" RepeatLayout="Flow" OnSelectedIndexChanged="rdbAutoAlrt_SelectedIndexChanged">
                                    <asp:ListItem Value="1" Text="&nbsp;Yes" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="&nbsp;No"></asp:ListItem>
                                </asp:RadioButtonList>

                            </div>

                        </div>
                        <div id="divAlert" class="form-group" runat="server">
                            <label class="col-sm-4 control-label no-padding-right">
                                Before how many days ?</label>
                            <div class="col-sm-6 col-lg-6">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlAlrtBfrDays" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="1">1 Day</asp:ListItem>
                                    <asp:ListItem Value="2">2 Days</asp:ListItem>
                                    <asp:ListItem Value="3">3 Days</asp:ListItem>
                                    <asp:ListItem Value="4">4 Days</asp:ListItem>
                                    <asp:ListItem Value="5">5 Days</asp:ListItem>
                                    <asp:ListItem Value="6">6 Days</asp:ListItem>
                                    <asp:ListItem Value="7">7 Days</asp:ListItem>
                                    <asp:ListItem Value="8">8 Days</asp:ListItem>
                                    <asp:ListItem Value="9">9 Days</asp:ListItem>
                                    <asp:ListItem Value="10">10 Days</asp:ListItem>
                                    <asp:ListItem Value="11">11 Days</asp:ListItem>
                                    <asp:ListItem Value="12">12 Days</asp:ListItem>
                                    <asp:ListItem Value="13">13 Days</asp:ListItem>
                                    <asp:ListItem Value="14">14 Days</asp:ListItem>
                                    <asp:ListItem Value="15">15 Days</asp:ListItem>
                                    <asp:ListItem Value="16">16 Days</asp:ListItem>
                                    <asp:ListItem Value="17">17 Days</asp:ListItem>
                                    <asp:ListItem Value="18">18 Days</asp:ListItem>
                                    <asp:ListItem Value="19">19 Days</asp:ListItem>
                                    <asp:ListItem Value="20">20 Days</asp:ListItem>
                                    <asp:ListItem Value="21">21 Days</asp:ListItem>
                                    <asp:ListItem Value="22">22 Days</asp:ListItem>
                                    <asp:ListItem Value="23">23 Days</asp:ListItem>
                                    <asp:ListItem Value="24">24 Days</asp:ListItem>
                                    <asp:ListItem Value="25">25 Days</asp:ListItem>
                                    <asp:ListItem Value="26">26 Days</asp:ListItem>
                                    <asp:ListItem Value="27">27 Days</asp:ListItem>
                                    <asp:ListItem Value="28">28 Days</asp:ListItem>
                                    <asp:ListItem Value="29">29 Days</asp:ListItem>
                                    <asp:ListItem Value="30">30 Days</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>

                        <div class="form-group" id="divGnrtCntrl" runat="server" style="display: none;">
                            <div class="col-sm-8 col-lg-offset-4 col-sm-offset-4" style="padding-top: 10px;">
                                <asp:Button ID="btnGenerate" runat="server" Text="Generate Payment Schedule" CssClass="btn btn-success btn-sm"
                                    OnClick="btnGenerate_Click" />
                                <%--<asp:HiddenField ID="hdnId" runat="server" Value="0" />--%>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-6 col-sm-6 col-xs-12">
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Licence Holder</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlLessee" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Allotment For Year & Month</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>

                                <asp:DropDownList ID="ddlAlotForYr" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlAlotForYr_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Year--</asp:ListItem>
                                    <asp:ListItem Value="1">1 Yr</asp:ListItem>
                                    <asp:ListItem Value="2">2 Yr</asp:ListItem>
                                    <asp:ListItem Value="3">3 Yr</asp:ListItem>
                                    <asp:ListItem Value="4">4 Yr</asp:ListItem>
                                    <asp:ListItem Value="5">5 Yr</asp:ListItem>
                                    <asp:ListItem Value="6">6 Yr</asp:ListItem>
                                    <asp:ListItem Value="7">7 Yr</asp:ListItem>
                                    <asp:ListItem Value="8">8 Yr</asp:ListItem>
                                    <asp:ListItem Value="9">9 Yr</asp:ListItem>
                                    <asp:ListItem Value="10">10 Yr</asp:ListItem>
                                    <asp:ListItem Value="15">15 Yr</asp:ListItem>
                                    <asp:ListItem Value="20">20 Yr</asp:ListItem>
                                    <asp:ListItem Value="25">25 Yr</asp:ListItem>
                                    <asp:ListItem Value="30">30 Yr</asp:ListItem>
                                    <asp:ListItem Value="35">35 Yr</asp:ListItem>
                                    <asp:ListItem Value="1040">40 Yr</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:DropDownList ID="ddlAlotForMonth" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlAlotForMonth_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select Month--</asp:ListItem>
                                    <asp:ListItem Value="1">1 Month</asp:ListItem>
                                    <asp:ListItem Value="2">2 Month</asp:ListItem>
                                    <asp:ListItem Value="3">3 Month</asp:ListItem>
                                    <asp:ListItem Value="4">4 Month</asp:ListItem>
                                    <asp:ListItem Value="5">5 Month</asp:ListItem>
                                    <asp:ListItem Value="6">6 Month</asp:ListItem>
                                    <asp:ListItem Value="7">7 Month</asp:ListItem>
                                    <asp:ListItem Value="8">8 Month</asp:ListItem>
                                    <asp:ListItem Value="9">9 Month</asp:ListItem>
                                    <asp:ListItem Value="10">10 Month</asp:ListItem>
                                    <asp:ListItem Value="11">11 Month</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Perf. Security Exp Date
                            </label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <div class="input-group" style="cursor: pointer;">
                                    <asp:TextBox ID="txtPerfExpDate" runat="server" CssClass="form-control date-picker" Style="cursor: pointer;"
                                        AutoPostBack="true" data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Perf. Security Remarks</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtPerRemarks" runat="server" MaxLength="500" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-group" style="display: none;">
                            <label class="col-sm-4 control-label no-padding-right">
                                Annual License Fee</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtAmount" Text="0" runat="server" MaxLength="10" CssClass="form-control"
                                    onBlur="Count(this);" Style="text-align: right" onfocus="if (this.value == '0.00') {this.value = '';}"
                                    value="0"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtAmount" runat="server" TargetControlID="txtAmount"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>

                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Late Payment interest (in %)</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlLatePymntIntrst" runat="server" AutoPostBack="true" CssClass="form-control"
                                    OnSelectedIndexChanged="ddlLatePymntIntrst_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="1">Monthly</asp:ListItem>
                                    <asp:ListItem Value="2">Yearly</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="txtLatePymntIntrst" runat="server" MaxLength="5" CssClass="form-control"
                                    Style="text-align: right" onBlur="CheckDecimal(this);"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtLatePymntIntrst" runat="server" TargetControlID="txtLatePymntIntrst"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div style="display: none;">
                            <label class="col-sm-4 control-label no-padding-right">
                                Annual Incrementation (in %)</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtAnualIncremnt" Text="0" CssClass="form-control" runat="server" Style="text-align: right"
                                    onBlur="CheckDecimal(this);" MaxLength="5"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtAnualIncremnt" runat="server" TargetControlID="txtAnualIncremnt"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-md-12">
                        <div class="form-group">
                            <div class="card" style="background-color: #fff!important;" id="Div1" runat="server">
                                <div class="card-header" style="background: #57b5e3!important;">
                                    <label style="font-size: 15px;"><b>Payment Schedule Entry</b></label>
                                </div>
                                <div class="card-body">
                                    <table class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <th>Payment Date<span style="color: #FF0000">*</span>
                                                </th>
                                                <th>Amount(in Rs.)<span style="color: #FF0000">*</span>
                                                </th>
                                                <th>Tax Type<span style="color: #FF0000">*</span>
                                                </th>
                                                <th>Tax<span style="color: #FF0000">*</span>
                                                </th>
                                                <th>Total Amount(in Rs.)<span style="color: #FF0000">*</span>
                                                </th>
                                                <th>Action
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <div class="input-group">
                                                        <asp:TextBox ID="txtDueDate" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtPaymentAmt" AutoPostBack="true" OnTextChanged="txtDueAmt_TextChanged" MaxLength="10" Width="80%" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtPaymentAmt"
                                                        FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td>
                                                    <asp:HiddenField runat="server" ID="hfTaxId" Value="0" />
                                                    <asp:HiddenField runat="server" ID="hfTaxPer" Value="0" />

                                                    <asp:TextBox ReadOnly="true" ID="txtTaxType" MaxLength="10" Width="80%" runat="server" CssClass="form-control"></asp:TextBox>

                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTaxAmt" ReadOnly="true" MaxLength="10" Width="80%" runat="server" CssClass="form-control"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTotalAmt" ReadOnly="true" MaxLength="10" Width="80%" runat="server" CssClass="form-control"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnAddMore" CssClass="btn btn-primary btn-sm"
                                                        runat="server" Text="Add" OnClientClick="return validateDtlEntry();" OnClick="btnAddmore_Click" TabIndex="10" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                    <%--    <div style="height: auto; overflow: auto;">
                                        <asp:GridView ID="gvSchedule" runat="server" class="table table-bordered table-responsive"
                                            AutoGenerateColumns="false">
                                             <RowStyle CssClass="gridrow" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                               
                                                <asp:BoundField DataField="dtDueDate" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Payment Date" />
                                                <asp:BoundField DataField="dcDueAmt" HeaderText="Amount(in Rs.)" />
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfPaymentSchedule" Value='<%#Eval("inPaymentSchedule") %>'></asp:HiddenField>

                                                        <asp:LinkButton ID="imgBtnUpdate" CommandName="Update" runat="server" ToolTip="Edit"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                                                        <asp:LinkButton ID="imgbtnDelete" CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete this record?');" runat="server" ToolTip="Delete"><i class="btn btn-xs bigger btn-danger ace-icon fa fa-trash-o icon-only bigger-110"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>--%>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix"></div>

                <div class="col-lg-12 col-sm-12 col-xs-12">

                    <div id="divPymntSdulDtls" runat="server">
                        <h2>Payment Schedule Details</h2>
                        <asp:GridView ID="grdPymntScheduleDtls" runat="server" AutoGenerateColumns="False"
                            CellPadding="0" ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive table-striped"
                            HeaderStyle-CssClass="GVHeader" OnRowDeleting="grdGeneralMember_RowDeleting">
                            <Columns>
                                <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex + 1%>
                                        <asp:HiddenField ID="hdnTaxID" runat="server" Value='<%#Eval("TaxID")%>' />
                                        <asp:HiddenField ID="hdnTaxPercentage" runat="server" Value='<%#Eval("TaxPercentage")%>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Payment Date" DataFormatString="{0:dd-MMM-yyyy}" NullDisplayText="-" DataField="PaymentDate">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Amount(in Rs.)" NullDisplayText="-" DataField="Amount">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Tax Type" NullDisplayText="-" DataField="TaxType">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Tax" NullDisplayText="-" DataField="TaxAmount">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Total Amount(in Rs.)" NullDisplayText="-" DataField="ToalAmount">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="imgBtnUpdate" CommandName="Update" runat="server" ToolTip="Edit"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                                        <asp:LinkButton ID="imgbtnDelete" CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete this record?');" runat="server" ToolTip="Delete"><i class="btn btn-xs bigger btn-danger ace-icon fa fa-trash-o icon-only bigger-110"></i></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                    No Records Found.
                                </div>
                            </EmptyDataTemplate>
                            <HeaderStyle Font-Bold="True" />
                            <PagerStyle CssClass="paging" />
                        </asp:GridView>
                    </div>
                    <div class="form-group" id="btnCntrl" runat="server">
                        <div class="col-sm-12 text-left" style="padding-top: 10px;">
                            <asp:CheckBox ID="ChkModifySts" runat="server" AutoPostBack="true" OnCheckedChanged="ChkModifySts_CheckedChanged" />
                            <strong>Do you want to modify the Payment schedule</strong>
                        </div>
                        <div class="col-sm-12 text-center" style="padding-top: 10px;">
                            <asp:Button ID="btnDraft" CssClass="btn btn-success btn-sm" runat="server" Text="Save As Draft"
                                OnClick="btnDraft_Click" />
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnDiscard" CssClass="btn btn-danger btn-sm" runat="server" Text="Discard"
                                OnClick="btnDiscard_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:UpdateProgress ID="updateProgress" runat="server">
            <ProgressTemplate>
                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0; right: 0; left: 0; z-index: 9999999; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)'; filter: alpha(opacity=50); -moz-opacity: 0.5; opacity: 0.5; background-color: #000;">
                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/img/LoadingNew.gif"
                        AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed; top: 10%; left: 40%;" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
</asp:Content>
