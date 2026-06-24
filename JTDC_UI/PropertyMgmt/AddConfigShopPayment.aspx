<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="AddConfigShopPayment.aspx.cs" Inherits="AddConfigShopPayment" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Payment Configuration";
        indicate = true;
        function pageLoad() {
            $(function () {
                $('#<%=ddlShopingComplx.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlShop.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlShopOwner.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAlotForYr.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAlotForMonth.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlLatePymntIntrst.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAlrtBfrDays.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            $('#<%=btnGenerate.ClientID%>').click(function (e) {
                if (!ValidateDropdown('<%=ddlShopingComplx.ClientID%>', 'Shopping Complex')) {
                    $('#mainContent_ddlShopingComplx_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlShop.ClientID%>', 'Shop No.')) {
                    $('#mainContent_ddlShop_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlShopOwner.ClientID%>', 'Shop Owner')) {
                    $('#mainContent_ddlShopOwner_chzn_anc').focus();
                    return false;
                }
                if (!BlankTextBox('<%=txtTotalArea.ClientID%>', 'Area (in Square Feet)')) {
                    return false;
                }
                if (!BlankTextBox('<%=txtRntPerSqrFt.ClientID%>', 'Rent (Per 1 Square Feet)')) {
                    return false;
                }
                if ($('#mainContent_txtRntPerSqrFt').val() == '0.00') {
                    alert('Rent can not be Zero');
                    $('#mainContent_txtRntPerSqrFt').focus();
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
                if (!ValidateDropdown('<%=ddlLatePymntIntrst.ClientID%>', 'Late Payment interest (in %)')) {
                    $('#mainContent_ddlLatePymntIntrst_chzn_anc').focus();
                    return false;
                }
                if ($("#<%=ddlLatePymntIntrst.ClientID%>").val() != "0") {
                    if (!BlankTextBox('<%=txtLatePymntIntrst.ClientID%>', 'Late Payment interest (in %)')) {
                        return false;
                    }
                }

                //                if ($('#mainContent_txtSrvcTax').val().indexOf('.') != -1) {
                //                    if ((($('#mainContent_txtSrvcTax').val()).match(/\./g).length) > 1) {
                //                        alert('Please enter valid value');
                //                        $('#mainContent_txtSrvcTax').focus()
                //                        return false;
                //                    }
                //                }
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
        function Count(num) {
            var intnum = num.value;
            if (intnum.lastIndexOf('.') < 0) {
                if (parseInt(intnum.length) > 4) {
                    var txtFieldVal = intnum;
                    var txtMaxTextSize = txtFieldVal.substr(0, 4);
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
                if (parseInt(txtText.length) > 4) {
                    var txtTextSize = txtText.substr(0, 4);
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
    <asp:Panel ID="Pnl" runat="server" DefaultButton="btnGenerate">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="row">
                    <div class="col-sm-6 col-xs-12">
                        <div class="form-group">
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Shopping Complex</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlShopingComplx" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlShopingComplx_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Shop Owner</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlShopOwner" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Area (in Square Feet)</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtTotalArea" Style="text-align: right" runat="server" MaxLength="10"
                                    CssClass="form-control"> </asp:TextBox>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Rent (Per 1 Square Feet)</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtRntPerSqrFt" runat="server" Style="text-align: right" MaxLength="7"
                                    CssClass="form-control" onBlur="Count(this);"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtRntPerSqrFt" runat="server" TargetControlID="txtRntPerSqrFt"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Maintenance Charges (Per 1 Square Feet)</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtMaintenance" runat="server" Style="text-align: right" MaxLength="7"
                                    CssClass="form-control" onBlur="Count(this);"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMaintenance"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Frequency of Payments</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rdbFrqOfPymnt" runat="server" RepeatColumns="2" RepeatDirection="Horizontal"
                                    RepeatLayout="Flow">
                                    <asp:ListItem Value="1" Text="&nbsp;Monthly&nbsp" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="&nbsp;Quarterly&nbsp"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="&nbsp;HalfYearly&nbsp"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="&nbsp;Yearly&nbsp"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <%-- <div class="form-group">
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Tax (in %)</label>
                            <div class="col-sm-6">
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
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Auto Alert</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rdbAutoAlrt" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="true" RepeatLayout="Flow" OnSelectedIndexChanged="rdbAutoAlrt_SelectedIndexChanged">
                                    <asp:ListItem Value="1" Text="Yes" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="No"></asp:ListItem>
                                </asp:RadioButtonList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group" id="divAlert" runat="server">
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Before how many days ?</label>
                            <div class="col-sm-6">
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
                    </div>
                    <div class="col-sm-6 col-xs-12">
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Shop No.</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlShop" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlShop_SelectedIndexChanged">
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
                            <label class="col-sm-4 control-label no-padding-right">
                                Agreement From</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <div class="input-group" style="cursor: pointer;">
                                    <asp:TextBox ID="txtAgrmntFromDate" runat="server" CssClass="form-control date-picker"
                                        Style="cursor: pointer;" AutoPostBack="true" data-date-format="dd-M-yyyy" OnTextChanged="txtAgrmntFromDate_TextChanged"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Allotment For Year and Month
                            </label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <div class="col-sm-6 pdlt0">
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
                                        <asp:ListItem Value="11">11 Yr</asp:ListItem>
                                        <asp:ListItem Value="12">12 Yr</asp:ListItem>
                                        <asp:ListItem Value="13">13 Yr</asp:ListItem>
                                        <asp:ListItem Value="14">14 Yr</asp:ListItem>
                                        <asp:ListItem Value="15">15 Yr</asp:ListItem>
                                        <asp:ListItem Value="16">16 Yr</asp:ListItem>
                                        <asp:ListItem Value="17">17 Yr</asp:ListItem>
                                        <asp:ListItem Value="18">18 Yr</asp:ListItem>
                                        <asp:ListItem Value="19">19 Yr</asp:ListItem>
                                        <asp:ListItem Value="20">20 Yr</asp:ListItem>
                                        <asp:ListItem Value="21">21 Yr</asp:ListItem>
                                        <asp:ListItem Value="22">22 Yr</asp:ListItem>
                                        <asp:ListItem Value="23">23 Yr</asp:ListItem>
                                        <asp:ListItem Value="24">24 Yr</asp:ListItem>
                                        <asp:ListItem Value="25">25 Yr</asp:ListItem>
                                        <asp:ListItem Value="26">26 Yr</asp:ListItem>
                                        <asp:ListItem Value="27">27 Yr</asp:ListItem>
                                        <asp:ListItem Value="28">28 Yr</asp:ListItem>
                                        <asp:ListItem Value="29">29 Yr</asp:ListItem>
                                        <asp:ListItem Value="30">30 Yr</asp:ListItem>
                                        <asp:ListItem Value="31">31 Yr</asp:ListItem>
                                        <asp:ListItem Value="32">32 Yr</asp:ListItem>
                                        <asp:ListItem Value="33">33 Yr</asp:ListItem>
                                        <asp:ListItem Value="34">34 Yr</asp:ListItem>
                                        <asp:ListItem Value="35">35 Yr</asp:ListItem>
                                        <asp:ListItem Value="36">36 Yr</asp:ListItem>
                                        <asp:ListItem Value="37">37 Yr</asp:ListItem>
                                        <asp:ListItem Value="38">38 Yr</asp:ListItem>
                                        <asp:ListItem Value="39">39 Yr</asp:ListItem>
                                        <asp:ListItem Value="40">40 Yr</asp:ListItem>
                                        <asp:ListItem Value="41">41 Yr</asp:ListItem>
                                        <asp:ListItem Value="42">42 Yr</asp:ListItem>
                                        <asp:ListItem Value="43">43 Yr</asp:ListItem>
                                        <asp:ListItem Value="44">44 Yr</asp:ListItem>
                                        <asp:ListItem Value="45">45 Yr</asp:ListItem>
                                        <asp:ListItem Value="46">46 Yr</asp:ListItem>
                                        <asp:ListItem Value="47">47 Yr</asp:ListItem>
                                        <asp:ListItem Value="48">48 Yr</asp:ListItem>
                                        <asp:ListItem Value="49">49 Yr</asp:ListItem>
                                        <asp:ListItem Value="50">50 Yr</asp:ListItem>
                                        <asp:ListItem Value="51">51 Yr</asp:ListItem>
                                        <asp:ListItem Value="52">52 Yr</asp:ListItem>
                                        <asp:ListItem Value="53">53 Yr</asp:ListItem>
                                        <asp:ListItem Value="54">54 Yr</asp:ListItem>
                                        <asp:ListItem Value="55">55 Yr</asp:ListItem>
                                        <asp:ListItem Value="56">56 Yr</asp:ListItem>
                                        <asp:ListItem Value="57">57 Yr</asp:ListItem>
                                        <asp:ListItem Value="58">58 Yr</asp:ListItem>
                                        <asp:ListItem Value="59">59 Yr</asp:ListItem>
                                        <asp:ListItem Value="60">60 Yr</asp:ListItem>
                                        <asp:ListItem Value="61">61 Yr</asp:ListItem>
                                        <asp:ListItem Value="62">62 Yr</asp:ListItem>
                                        <asp:ListItem Value="63">63 Yr</asp:ListItem>
                                        <asp:ListItem Value="64">64 Yr</asp:ListItem>
                                        <asp:ListItem Value="65">65 Yr</asp:ListItem>
                                        <asp:ListItem Value="66">66 Yr</asp:ListItem>
                                        <asp:ListItem Value="67">67 Yr</asp:ListItem>
                                        <asp:ListItem Value="68">68 Yr</asp:ListItem>
                                        <asp:ListItem Value="69">69 Yr</asp:ListItem>
                                        <asp:ListItem Value="70">70 Yr</asp:ListItem>
                                        <asp:ListItem Value="71">71 Yr</asp:ListItem>
                                        <asp:ListItem Value="72">72 Yr</asp:ListItem>
                                        <asp:ListItem Value="73">73 Yr</asp:ListItem>
                                        <asp:ListItem Value="74">74 Yr</asp:ListItem>
                                        <asp:ListItem Value="75">75 Yr</asp:ListItem>
                                        <asp:ListItem Value="76">76 Yr</asp:ListItem>
                                        <asp:ListItem Value="77">77 Yr</asp:ListItem>
                                        <asp:ListItem Value="78">78 Yr</asp:ListItem>
                                        <asp:ListItem Value="79">79 Yr</asp:ListItem>
                                        <asp:ListItem Value="80">80 Yr</asp:ListItem>
                                        <asp:ListItem Value="81">81 Yr</asp:ListItem>
                                        <asp:ListItem Value="82">82 Yr</asp:ListItem>
                                        <asp:ListItem Value="83">83 Yr</asp:ListItem>
                                        <asp:ListItem Value="84">84 Yr</asp:ListItem>
                                        <asp:ListItem Value="85">85 Yr</asp:ListItem>
                                        <asp:ListItem Value="86">86 Yr</asp:ListItem>
                                        <asp:ListItem Value="87">87 Yr</asp:ListItem>
                                        <asp:ListItem Value="88">88 Yr</asp:ListItem>
                                        <asp:ListItem Value="89">89 Yr</asp:ListItem>
                                        <asp:ListItem Value="90">90 Yr</asp:ListItem>
                                        <asp:ListItem Value="91">91 Yr</asp:ListItem>
                                        <asp:ListItem Value="92">92 Yr</asp:ListItem>
                                        <asp:ListItem Value="93">93 Yr</asp:ListItem>
                                        <asp:ListItem Value="94">94 Yr</asp:ListItem>
                                        <asp:ListItem Value="95">95 Yr</asp:ListItem>
                                        <asp:ListItem Value="96">96 Yr</asp:ListItem>
                                        <asp:ListItem Value="97">97 Yr</asp:ListItem>
                                        <asp:ListItem Value="98">98 Yr</asp:ListItem>
                                        <asp:ListItem Value="99">99 Yr</asp:ListItem>
                                        <asp:ListItem Value="100">100 Yr</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-6 pdrt0">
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
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Agreement To</label>
                            <div class="col-sm-6">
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
                            <label class="col-sm-4 col-lg-4 control-label no-padding-right">
                                Corporation Tax (Per 1 Square Feet)</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtCorporationTax" runat="server" Style="text-align: right" MaxLength="7"
                                    CssClass="form-control" onBlur="Count(this);"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCorporationTax"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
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
                                <asp:TextBox ID="txtLatePymntIntrst" runat="server" MaxLength="5" Style="text-align: right"
                                    CssClass="form-control" onBlur="CheckDecimal(this);"> </asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtLatePymntIntrst" runat="server" TargetControlID="txtLatePymntIntrst"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-4 control-label no-padding-right">
                                Annual Incrementation (in %)</label>
                            <div class="col-sm-6">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtAnualIncremnt" CssClass="form-control" runat="server" Style="text-align: right"
                                    onBlur="CheckDecimal(this);" MaxLength="5"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtAnualIncremnt" runat="server" TargetControlID="txtAnualIncremnt"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="form-group" id="divGnrtCntrl" runat="server">
                    <div class="col-sm-8 col-sm-offset-2 col-lg-offset-2">
                        <asp:Button ID="btnGenerate" runat="server" Text="Generate Payment Schedule" CssClass="btn btn-success btn-sm"
                            OnClick="btnGenerate_Click" />
                    </div>
                </div>
                <div id="divPymntSdulDtls" runat="server">
                    <h2>
                        Payment Schedule Details</h2>
                    <asp:GridView ID="grdPymntScheduleDtls" runat="server" AutoGenerateColumns="False"
                        CellPadding="0" ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader">
                        <Columns>
                            <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                    <asp:HiddenField ID="hdnTaxID" runat="server" Value='<%#Eval("TaxID")%>' />
                                    <asp:HiddenField ID="hdnTaxPercentage" runat="server" Value='<%#Eval("TaxPercentage")%>' />
                                    <asp:HiddenField ID="hdnMaintainanceTaxID" runat="server" Value='<%#Eval("MaintainanceTaxID")  %>' />
                                    <asp:HiddenField ID="hdnMaintainanceTaxType" runat="server" Value='<%#Eval("MaintainanceTaxType")  %>' />
                                    <asp:HiddenField ID="hdnMaintainanceTaxPercentage" runat="server" Value='<%#Eval("MaintainanceTaxPercentage")  %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Payment Date" NullDisplayText="-" DataField="PaymentOn">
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
                            <asp:BoundField HeaderText="Maintainance Charges" NullDisplayText="-" DataField="MaintainanceAmount">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Tax on Maintainance Charges" NullDisplayText="-" DataField="MaintainanceTaxAmount">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Corporation Tax Amount" NullDisplayText="-" DataField="CorporationTaxAmount">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Total Amount(in Rs.)" NullDisplayText="-" DataField="ToalAmount">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                            </asp:BoundField>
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
                        <%--<asp:HiddenField ID="hdnId" runat="server" Value="0" />--%>
                    </div>
                </div>
                <asp:UpdateProgress ID="updateProgress" runat="server">
                    <ProgressTemplate>
                        <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0;
                            right: 0; left: 0; z-index: 9999999; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';
                            filter: alpha(opacity=50); -moz-opacity: 0.5; opacity: 0.5; background-color: #000;">
                            <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/img/LoadingNew.gif"
                                AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed;
                                top: 10%; left: 40%;" />
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
