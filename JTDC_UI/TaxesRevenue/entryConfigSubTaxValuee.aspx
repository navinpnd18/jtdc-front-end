<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TaxesRevenue_entryConfigSubTaxValuee" CodeFile="entryConfigSubTaxValuee.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Configure Tax Value";
    indicate = true;

    function pageLoad() {

        $("#mainContent_txtTax").blur(function () {
            makeDecimal(this);
            CheckDecimal(this);
            if (this.value == '') { this.value = '0.00'; }
        });
        $('.date-picker').datepicker({
            autoclose: true,
            todayHighlight: true
        });

        $('#mainContent_btnAddmore').click(function (e) {

            if (!ValidateDropdown('mainContent_ddRevenueHead', 'Revenue Head')) {
                return false;
            };
//            if (!ValidateDropdown('mainContent_ddRevenueitem', 'Unit Name')) {
//                return false;
//            };

            if (!ValidateDropdown('mainContent_ddlTaxType', 'Tax Type')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtSubTaxTypeNm', 'Sub Tax Type')) {
                return false;
            };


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
            if (!CheckLessDate('mainContent_txtEffectiveFrom', 'Effective From')) {

                return false;
            };
            if (!BlankTextBox('mainContent_txtEffectiveFrom', 'Effective From')) {

                return false;
            };


            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }

        });


        $("#mainContent_btnSubmit").click(function (e) {
            if (!ValidateDropdown('mainContent_ddRevenueHead', 'Revenue Head')) {
                return false;
            };

//            if (!ValidateDropdown('mainContent_ddRevenueitem', 'Unit Name')) {
//                return false;

//            };

            if (!ValidateDropdown('mainContent_ddlTaxType', ' Tax Type')) {
                return false;

            };
            var rowscount = document.getElementById("<%= grdTaxType.ClientID %>").rows.length; //$('mainContent_grdTaxType').length;


            if (rowscount == "0") {
                alert("Please Add at least one sub tax type !");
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
<div class="addTable table-responsive">
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td>
                    Select Revenue Head
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddRevenueHead" CssClass="form-control" runat="server" AutoPostBack="True"
                        OnSelectedIndexChanged="ddRevenueHead_SelectedIndexChanged" Width="300px" TabIndex="1">
                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
                <td>
                    <asp:CheckBox ID="chkViewHistory" runat="server" CssClass="form-control" Text="View History"
                        OnCheckedChanged="chkViewHistory_CheckedChanged" AutoPostBack="True" TabIndex="4"
                        Enabled="false" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblrevItem" runat="server" Text="Select Unit Name"></asp:Label>
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddRevenueitem" CssClass="form-control" runat="server" AutoPostBack="True"
                        OnSelectedIndexChanged="ddRevenueitem_SelectedIndexChanged" Width="300px" TabIndex="2">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList> <%--<span class="requireed">*</span>--%>
                </td>
            </tr>
            <tr>
                <td>
                    Select Tax Type
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:DropDownList ID="ddlTaxType" CssClass="form-control" runat="server" AutoPostBack="True"
                        Width="300px" TabIndex="3" OnSelectedIndexChanged="ddlTaxType_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList> <span class="requireed">*</span>
                </td>
            </tr>
        </table>
        <br />
        <div>
            <table cellspacing="80px">
                <tr>
                    <th>
                        Current Configuration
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
                            AutoGenerateColumns="false">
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
                                <asp:BoundField DataField="TaxType" HeaderText="Sub Tax Type" />
                                <asp:BoundField DataField="TaxInPercnt" HeaderText="Tax in (%)" />
                                <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" />
                                <%-- <asp:TemplateField HeaderText="Effective From">
                                    <ItemTemplate>
                                        <div class="input-group" style="width: 140px">
                                            <asp:TextBox ID="txtEffectiveFrom" runat="server" CssClass="form-control date-picker"
                                                data-date-format="dd-M-yyyy" Text='<%#Eval("EffectiveFrom") %>'></asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                --%>
                            </Columns>
                            <EmptyDataTemplate>
                                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                    No Records Found.
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </td>
                    <td valign="top">
                        <asp:UpdatePanel runat="server" ID="upnlViewHistory">
                            <ContentTemplate>
                                <asp:GridView ID="gvHistory" runat="server" class="table table-bordered table-condensed"
                                    Visible="false" AutoGenerateColumns="false">
                                    <RowStyle CssClass="gridrow" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" />
                                        <asp:BoundField DataField="EffectiveTo" HeaderText="Effective To" />
                                        <asp:BoundField DataField="TaxType" HeaderText="Sub Tax Type" />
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
                <th valign="top">
                    Sub Tax Type <span style="color: #FF0000">*</span>
                </th>
                <th class="noPrint" valign="top">
                    Tax(in %)<span style="color: #FF0000">*</span>
                </th>
                <th class="noPrint" valign="top">
                    Effective From<span style="color: #FF0000">*</span>
                </th>
                <th class="noPrint" width="10%">
                    &nbsp;
                </th>
            </tr>
            <tr>
                <td>
                    <asp:TextBox ID="txtSubTaxTypeNm" CssClass="form-control" TabIndex="5" runat="server"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="txtTax" CssClass="form-control" runat="server" MaxLength="2" onFocus="if(this.value == '0.00') {this.value = '';}"
                        Style="text-align: right;" Text="0.00" TabIndex="6"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtTaxE" runat="server" TargetControlID="txtTax"
                        FilterType="Numbers,Custom" ValidChars=".">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td>
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtEffectiveFrom" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy" TabIndex="7"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td class="noPrint">
                    <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                        tabindex="8" onclick="document.getElementById('mainContent_btnAddmore').click();">
                        <i class="glyphicon glyphicon-plus"></i></a>
                    <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                        Style="display: none;" OnClick="btnAddmore_Click" />

                    <asp:HiddenField ID="hdnDetailID" runat="server" Value="0" />
                </td>
            </tr>
        </table>
        <asp:GridView ID="grdTaxType" runat="server" class="table table-bordered table-condensed"
            AutoGenerateColumns="false" OnRowDeleting="grdTaxType_RowDeleting">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TaxType" HeaderText="Tax Sub Type" />
                <asp:BoundField DataField="TaxInPercnt" HeaderText="Tax in(%)" />
                <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" />
                <%-- <asp:TemplateField HeaderText="Effective From">
                    <ItemTemplate>
                        <div class="input-group" style="width: 140px">
                            <asp:TextBox ID="txtEffectiveFrom" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" Text='<%#Eval("EffectiveFrom") %>'></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                            OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                        </asp:LinkButton>
                        <%--<asp:HiddenField ID="hdnV" runat="server" Value='<%#Eval("intCategory") %>' />
                                <asp:HiddenField ID="hdnPrice" runat="server" Value='<%#Eval("intPriceId") %>' />--%>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <table>
            <tr>
                <td>
                </td>
                <td width="10" align="center">
                    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnTaxInPer" Value="0" runat="server" />
                </td>
                <td>
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        TabIndex="9" OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                        OnClick="btnReset_Click" TabIndex="10" />
                </td>
            </tr>
        </table>
    </div>
    <script type="text/javascript" language="javascript">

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

