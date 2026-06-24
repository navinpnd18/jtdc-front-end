<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="entryConfigTaxValue.aspx.cs" Inherits="entryConfigTaxPercentage" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Configure Tax Value";
        indicate = true;

        function pageLoad() {
            $("#mainContent_txtPriceFrom").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $("#mainContent_txtPriceTo").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $("#mainContent_txtTax").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });
            totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
            if (totChecked == totChk) {
                $('[id$=chkSelectAll]').prop('checked', true);
            } else {
                $('[id$=chkSelectAll]').prop('checked', false);
            }



            $("#mainContent_btnAddmore").click(function (e) {
                if (!ValidateDropdown('mainContent_ddRevenueHead', 'Revenue Head')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddTaxType', 'Tax Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPriceFrom', 'Price From')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtPriceFrom')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPriceTo', 'Price To')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPriceTo')) {
                    return false;
                };
                if ($("#mainContent_txtPriceTo").val() == '0.00') {
                    alert('Price To can not be zero');
                    $("#mainContent_txtPriceTo").focus();
                    return false;
                }
                if (!CheckRange('mainContent_txtPriceFrom', 'mainContent_txtPriceTo', 'Price Range')) {
                    return false;
                };
                if ($("#mainContent_txtPriceTo").val() == $("#mainContent_txtPriceFrom").val()) {
                    alert('Please enter valid Price Range');
                    $("#mainContent_txtPriceTo").focus();
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('mainContent_txtTax')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtTax', 'Tax(in %)')) {
                    return false;
                };
                if ($("#mainContent_txtTax").val() == '0.00') {
                    alert('Tax(in %) can not be zero');
                    $("#mainContent_txtTax").focus();
                    return false;
                }
                if (!BlankTextBox('mainContent_txtEffectiveFrom', 'Effective From')) {
                    return false;
                };
                //                if (!CheckLessDate('mainContent_txtEffectiveFrom', 'Effective From')) {
                //                    return false;
                //                };
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }

            });


            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddRevenueHead', 'Revenue Head')) {
                    return false;
                };

                var rowscount = $(".gridrow").length;


                if (rowscount == "0") {
                    alert("Please Add at least one detail !");
                    $("#mainContent_ancAddMore").focus();
                    return false;
                }


                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        }
        function CheckRange(ctrl1, ctrl2, msg) {

            if (parseFloat($('#' + ctrl1).val()) > parseFloat($('#' + ctrl2).val())) {
                alert('Please enter valid' + msg);
                $('#' + ctrl1).focus();
                return false;
            }
            return true;
        }
    </script>
    <style type="text/css">
        .btn-sm {
            height: 26px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="addTable table-responsive">
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td>Select Revenue Head
                </td>
                <td>:
                </td>
                <td>
                    <asp:DropDownList ID="ddRevenueHead" CssClass="form-control" runat="server" AutoPostBack="True"
                        OnSelectedIndexChanged="ddRevenueHead_SelectedIndexChanged" Width="300px"
                        TabIndex="1">
                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td>&nbsp;
                </td>
                <td>&nbsp;
                </td>
                <td>&nbsp;
                </td>
                <td>
                    <asp:CheckBox ID="chkViewHistory" runat="server" CssClass="form-control"
                        Text="View History" OnCheckedChanged="chkViewHistory_CheckedChanged"
                        AutoPostBack="True" TabIndex="4" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblrevItem" runat="server" Text="Select Unit Name"></asp:Label>
                </td>
                <td>:
                </td>
                <td>
                    <asp:DropDownList ID="ddRevenueitem" CssClass="form-control" runat="server" AutoPostBack="True"
                        OnSelectedIndexChanged="ddRevenueitem_SelectedIndexChanged" Width="300px"
                        TabIndex="2">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="display: none">Effective Upto
                </td>
                <td style="display: none">:
                </td>
                <td>&nbsp;
                </td>
                <td style="display: none">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtEffectiveUpto" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy" ReadOnly="True" TabIndex="3"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </td>
            </tr>
        </table>
        <br />
        <div>
            <table cellspacing="80px">
                <tr>
                    <th>Current Configuration
                    </th>
                    <th align="center">
                        <asp:UpdatePanel runat="server" ID="upnlLblViewHistory">
                            <ContentTemplate>
                                <asp:Label runat="server" ID="lblViewHistory" Visible="false">History</asp:Label>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="chkViewHistory" EventName="CheckedChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </th>
                </tr>
                <tr>
                    <td valign="top">

                        <asp:GridView ID="gvTaxValue" runat="server" class="table table-bordered table-condensed"
                            AutoGenerateColumns="false" OnRowUpdating="gvTaxValue_RowUpdating" OnRowDeleting="gvTaxValue_RowDeleting"
                            OnRowDataBound="gvTaxValue_RowDataBound">
                            <RowStyle CssClass="gridrow" />
                            <Columns>
                                <%--<asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                        ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Sl#">

                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                        <%--<asp:HiddenField ID="hdnTaxValMastId" runat="server" Value='<%#Eval("TaxValMastId") %>' />--%>
                                        <asp:HiddenField ID="hdnTaxValDtlsId" runat="server" Value='<%#Eval("TaxValDtlsId") %>' />
                                        <asp:HiddenField ID="hdnTaxConfigId" runat="server" Value='<%#Eval("TaxConfigId") %>' />
                                        <asp:HiddenField ID="hdnTaxTypeId" runat="server" Value='<%#Eval("TaxTypeId") %>' />
                                        <asp:HiddenField ID="hdnTaxType" runat="server" Value='<%#Eval("TaxType") %>' />
                                        <asp:HiddenField ID="hdnPriceFrom" runat="server" Value='<%#Eval("PriceFrom") %>' />
                                        <asp:HiddenField ID="hdnPriceTo" runat="server" Value='<%#Eval("PriceTo") %>' />
                                        <asp:HiddenField ID="hdnTaxInPercnt" runat="server" Value='<%#Eval("TaxInPercnt") %>' />
                                        <asp:HiddenField ID="hdnEffectiveFrom" runat="server" Value='<%#Eval("EffectiveFrom") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TaxType" HeaderText="Tax Type" />
                                <asp:BoundField DataField="PriceFrom" HeaderText="Price From" />
                                <asp:BoundField DataField="PriceTo" HeaderText="Price To" />
                                <asp:BoundField DataField="TaxInPercnt" HeaderText="Tax in (%)" />
                                <%-- <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" />--%>
                                <asp:TemplateField HeaderText="Effective From">
                                    <ItemTemplate>
                                        <div class="input-group" style="width: 140px">
                                            <asp:TextBox ID="txtEffectiveFrom" runat="server" CssClass="form-control date-picker"
                                                data-date-format="dd-M-yyyy" Text='<%#Eval("EffectiveFrom") %>'></asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                            OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </td>

                    <td valign="top">
                        <asp:UpdatePanel runat="server" ID="upnlViewHistory">
                            <ContentTemplate>
                                <asp:GridView ID="gvHistory" runat="server"
                                    class="table table-bordered table-condensed" Visible="false"
                                    AutoGenerateColumns="false">
                                    <RowStyle CssClass="gridrow" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" />
                                        <asp:BoundField DataField="TaxType" HeaderText="Tax Type" />
                                        <asp:BoundField DataField="PriceFrom" HeaderText="Price From" />
                                        <asp:BoundField DataField="PriceTo" HeaderText="Price To" />
                                        <asp:BoundField DataField="TaxInPercnt" HeaderText="Tax in (%)" />
                                        <%-- <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" />--%>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="chkViewHistory" EventName="CheckedChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
        </div>
        <table class="table table-striped table-bordered table-hover table-responsive">
            <tr>
                <th rowspan="2" valign="top" width="30%">Tax Type
                </th>
                <th colspan="2" width="20%">Price Range
                </th>
                <th class="noPrint" rowspan="2" valign="top" width="20%">Tax(in %)
                </th>
                <th class="noPrint" rowspan="2" valign="top" width="20%">Effective From
                </th>
                <th class="noPrint" rowspan="2" width="10%">&nbsp;
                </th>
            </tr>
            <tr>
                <th>From
                </th>
                <th>To
                </th>
            </tr>
            <tr>
                <td>
                    <asp:DropDownList ID="ddTaxType" CssClass="form-control" runat="server"
                        OnSelectedIndexChanged="ddTaxType_SelectedIndexChanged" TabIndex="5">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <%--<asp:ListItem Value="1">Service</asp:ListItem>
                        <asp:ListItem Value="2">Vat</asp:ListItem>
                        <asp:ListItem Value="3">Luxury</asp:ListItem>--%>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td>
                    <asp:TextBox ID="txtPriceFrom" CssClass="form-control" runat="server" Width="80%" onFocus="if(this.value == '0.00') {this.value = '';}"
                        Style="text-align: right" Text="0.00"
                        MaxLength="7" TabIndex="6"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="txtPriceFromE" runat="server" FilterMode="ValidChars" TargetControlID="txtPriceFrom" FilterType="Numbers,Custom" ValidChars="."></cc1:FilteredTextBoxExtender>
                </td>
                <td>
                    <asp:TextBox ID="txtPriceTo" CssClass="form-control" runat="server" Width="80%" MaxLength="11" onFocus="if(this.value == '0.00') {this.value = '';}" Style="text-align: right;"
                        Text="0.00"
                        TabIndex="7"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="txtPriceToE" runat="server" TargetControlID="txtPriceTo" FilterType="Numbers,Custom" ValidChars="."></cc1:FilteredTextBoxExtender>
                </td>
                <td>
                    <asp:TextBox ID="txtTax" CssClass="form-control" runat="server" MaxLength="5" onFocus="if(this.value == '0.00') {this.value = '';}" Style="text-align: right;"
                        Text="0.00"
                        TabIndex="8"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="txtTaxE" runat="server" TargetControlID="txtTax" FilterType="Numbers,Custom" ValidChars="."></cc1:FilteredTextBoxExtender>
                </td>
                <td>
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtEffectiveFrom" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy" TabIndex="9"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </td>
                <td class="noPrint">
                    <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server" tabindex="10"
                        onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus"></i></a>
                    <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                        Style="display: none;" OnClick="btnAddmore_Click" />
                    <asp:HiddenField ID="hdnDetailID" runat="server" Value="0" />
                </td>
            </tr>
        </table>
        <table>
            <tr>
                <td></td>
                <td width="10" align="center">
                    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                </td>
                <td>
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        OnClick="btnSubmit_Click" TabIndex="11" />
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server"
                        Text="Reset" OnClick="btnReset_Click" TabIndex="12" />
                </td>
            </tr>
        </table>
    </div>
    <script type="text/javascript" language="javascript">

        function ValidateControls() {

            var ddRevenueHead = document.getElementById('<%= ddRevenueHead.ClientID %>');
            var ddRevenueitem = document.getElementById('<%= ddRevenueitem.ClientID %>');
            var ddTaxType = document.getElementById('<%= ddTaxType.ClientID %>');
            var txtEffectiveFrom = document.getElementById('<%= txtEffectiveFrom.ClientID %>');
            var txtEffectiveUpto = document.getElementById('<%= txtEffectiveUpto.ClientID %>');
            var txtPriceFrom = document.getElementById('<%= txtPriceFrom.ClientID %>');
            var txtPriceTo = document.getElementById('<%= txtPriceTo.ClientID %>');
            var txtTax = document.getElementById('<%= txtTax.ClientID %>');

            var dateFrom = new Date(txtEffectiveFrom.Value).format('dd-MMM-yyyy');;
            var dateTo = new Date(txtEffectiveUpto.Value).format('dd-MMM-yyyy');;

            if (ddRevenueHead.value == '0') {
                alert('Please select Revenue Head!');
                ddRevenueHead.focus();
                return false;
            }

            else if (!confirm('Do you want to submit')) {
                return false;
            }
            return true;


        }
        function MakeDecimal(controlId) {

            var valueA = controlId.value.split('.');
            if (valueA.length < 2 && controlId.value == '') {
                controlId.value = controlId.value + '0.00';
                return true;
            }
            else if (valueA.length < 2 && controlId.value != '') {
                controlId.value = controlId.value + '.00';
                return true;
            }
            return false;
        }
        function onlyDotsAndNumbers(txt, event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode == 46) {
                if (txt.value.indexOf(".") < 0)
                    return true;
                else
                    return false;
            }

            if (txt.value.indexOf(".") > 0) {
                var txtlen = txt.value.length;
                var dotpos = txt.value.indexOf(".");
                if ((txtlen - dotpos) > 2)
                    return false;
            }

            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

    </script>
</asp:Content>
