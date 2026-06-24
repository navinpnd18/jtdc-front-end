<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addMiscellaniousRevenue" CodeFile="addMiscellaniousRevenue.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Miscellaneous Revenue";
        indicate = true;
        //Validation
    </script>
    <script type="text/javascript">

        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            $("#mainContent_txtRemarks").bind('input description', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 400, 'Span2');
            $("#mainContent_txtAmount").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });


            $("#mainContent_btnAddmore").click(function (e) {
                if (!BlankTextBox('mainContent_txtRevenue', 'Revenue')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtRevenue')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtAmount', 'Amount')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtAmount')) {
                    return false;
                };
                if ($("#mainContent_txtAmount").val() == '0.00') {
                    alert('Amount can not be zero');
                    $("#mainContent_txtAmount").focus();
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDate', 'Date')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtDate')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtDate', 'Date')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                    return false;
                };
            });


            $("#mainContent_btnSubmit").click(function (e) {
                var rowscount = $(".gridrow").length;
                if (rowscount == "0" && $('#<%=hdnId.ClientID%>').val() == "0") {
                    alert("Please Add at least one detail !");
                    $("#mainContent_ancAddMore").focus();
                    return false;
                }
                if (parseInt($('#<%=hdnId.ClientID%>').val()) > 0 && !ValidateControls()) {
                    return false;
                }
                if ($("#mainContent_hdnId").val() == '0') {
                    if (!confirm('Are you sure you want to Save?')) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
                else {
                    if (!confirm('Are you sure you want to Update?')) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            });

        }

        function ValidateControls() {
            var txtRevenue = document.getElementById('<%= txtRevenue.ClientID %>');
            var txtDate = document.getElementById('<%= txtDate.ClientID %>');
            var txtAmount = document.getElementById('<%= txtAmount.ClientID %>');
            var txtRemarks = document.getElementById('<%= txtRemarks.ClientID %>');
            var now = new Date();
            now = now.format('dd-MMM-yyyy');
            if (txtRevenue.value == '') {
                alert('Please enter Revenue !');
                txtRevenue.focus();
                return false;
            }
            else if (txtAmount.value == '') {
                alert('Please enter amount!');
                txtAmount.focus();
                return false;
            }
            else if (txtDate.value == '') {
                alert('Please enter date!');
                txtDate.focus();
                return false;
            }
            //            else if (txtDate < now) {
            //                alert('Date cannot be less than current date!');
            //                txtDate.focus();
            //                return false;
            //            }

            else if (txtRemarks.value == '') {
                alert('Please enter Remarks!');
                txtRemarks.focus();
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <table class="table table-striped table-bordered table-hover">
        <thead>
            <tr>
                <th width="20%">
                    Revenue <span class="red-font">*</span>
                </th>
                <th width="10%">
                    Amount
                </th>
                <th width="20%">
                    Date
                </th>
                <th width="20%">
                    Remark <span class="red-font">*</span>
                </th>
                <th width="10%" class="noPrint">
                    &nbsp;
                </th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td valign="top">
                    <asp:TextBox ID="txtRevenue" CssClass="form-control" runat="server" MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtRevenueE" runat="server" TargetControlID="txtRevenue"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtAmount" CssClass="form-control" runat="server" onKeyup="CheckSpecialCharacter(this);"
                        onkeypress="return onlyDotsAndNumbers(this,event);" onFocus="if(this.value == '0.00') {this.value = '';}"
                        MaxLength="7" Text="0.00"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtAmountE" runat="server" TargetControlID="txtAmount"
                        FilterType="Numbers,Custom" ValidChars=".">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td>
                    <div class="input-group" style="width: 100%; vertical-align: top;">
                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td>
                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500"
                        onkeyup="return textedit(txtAddress);" Rows="3" TextMode="MultiLine"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtRemarksE" runat="server" TargetControlID="txtRemarks"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="().,'\/ ">
                    </cc1:FilteredTextBoxExtender>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </td>
                <td class="noPrint">
                    <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                        onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                        </i></a>
                    <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                        Style="display: none;" OnClick="btnAddmore_Click" />
                </td>
            </tr>
        </tbody>
    </table>
    <asp:GridView ID="gvMiscRev" runat="server" class="table table-bordered table-condensed"
        AutoGenerateColumns="False">
        <RowStyle CssClass="gridrow" />
        <Columns>
            <asp:TemplateField HeaderText="Sl#">
                <ItemTemplate>
                    <%#Container.DataItemIndex+1 %>
                    <asp:HiddenField ID="hdnTaxConfigID" runat="server" Value='<%#Eval("TaxConfigID") %>' />
                    <asp:HiddenField ID="hdnTaxID" runat="server" Value='<%#Eval("TaxID") %>' />
                    <asp:HiddenField ID="hdnTaxType" runat="server" Value='<%#Eval("TaxType") %>' />
                    <asp:HiddenField ID="hdnDescription" runat="server" Value='<%#Eval("Description") %>' />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Revenue" HeaderText="Revenue" />
            <asp:BoundField DataField="RevAmount" HeaderText="Amount" />
            <asp:BoundField DataField="Date" HeaderText="Date" />
            <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
        </Columns>
    </asp:GridView>
    <table>
        <tr>
            <td>
                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                    OnClick="btnSubmit_Click" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    OnClick="btnReset_Click" />
                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
            </td>
        </tr>
    </table>
    <script type="text/javascript">
      
       



        


    </script>
</asp:Content>
