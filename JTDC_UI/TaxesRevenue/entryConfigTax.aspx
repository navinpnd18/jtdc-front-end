<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="entryConfigTax" CodeFile="entryConfigTax.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Configure Tax";
        indicate = true;



    </script>
    <script type="text/javascript" language="javascript">
        
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="searchTable">
    <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">Select Revenue Head</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddRevenueHead" CssClass="form-control" runat="server" AutoPostBack="True"
                        OnSelectedIndexChanged="ddRevenueHead_SelectedIndexChanged" TabIndex="1">
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 col-lg-offset-1">Effective From</label>
               <div class="col-sm-3">
                    <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtEffectiveFrom" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy" TabIndex="2" ></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-1 pdl-10">
                   <div class="input-group" style="display: none">
                        <asp:TextBox ID="txtEffectiveUpto" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </div>
            </div>
    </div>
</div>
    <br />
    <table class="table table-striped table-bordered table-hover">
        <thead>
            <tr>
                <th width="40%">
                    Tax Type <span class="red-font">*</span> 
                </th>
                <th width="50%">
                    Description  <span class="red-font">*</span>
                </th>
                <th width="10%" class="noPrint">
                    &nbsp;
                </th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td valign="top">
                    <asp:TextBox ID="txtTaxType" CssClass="form-control" runat="server" 
                        Width="180px" MaxLength="100" TabIndex="3"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtTaxTypeE" runat="server" TargetControlID="txtTaxType"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                    </cc1:FilteredTextBoxExtender>
                    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                </td>
                <td>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" MaxLength="400"
                        onkeyup="return textedit(txtAddress);" Rows="3" TextMode="MultiLine" Width="300px"
                         TabIndex="4"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtDescriptionE" runat="server" TargetControlID="txtDescription"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="().,'\/ ">
                    </cc1:FilteredTextBoxExtender>
                   
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: left;">Maximum 400 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </td>
                <td class="noPrint">
                    <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                        onclick="document.getElementById('mainContent_btnAddmore').click();" tabindex="5"><i class="glyphicon glyphicon-plus">
                        </i></a>
                    <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                        Style="display: none;" OnClick="btnAddmore_Click" />
                </td>
            </tr>
        </tbody>
    </table>
    <asp:GridView ID="gvTaxConfig" runat="server" class="table table-bordered table-condensed table-striped"
        AutoGenerateColumns="False"
        OnRowDataBound="gvTaxConfig_RowDataBound">
        <RowStyle CssClass="gridrow" />
        <Columns>
            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                ItemStyle-CssClass="noPrint">
                <HeaderTemplate>
                    <asp:CheckBox ID="chkSelectAll" runat="server" />
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Sl#">
                <ItemTemplate>
                    <%#Container.DataItemIndex+1 %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="TaxType" HeaderText="Tax Type" />
            <asp:TemplateField HeaderText="Description">
                <ItemTemplate>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" MaxLength="400"
                        onkeyup="return textedit(txtAddress);" Rows="3" TextMode="MultiLine" Width="300px"
                        Text='<%#Eval("Description") %>'></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtDescriptionE" runat="server" TargetControlID="txtDescription"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                    </cc1:FilteredTextBoxExtender>
                    <asp:HiddenField ID="hdnTaxConfigID" runat="server" Value='<%#Eval("TaxConfigID") %>' />
                    <asp:HiddenField ID="hdnTaxID" runat="server" Value='<%#Eval("TaxID") %>' />
                    <asp:HiddenField ID="hdnTaxType" runat="server" Value='<%#Eval("TaxType") %>' />
                    <asp:HiddenField ID="hdnDescription" runat="server" Value='<%#Eval("Description") %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <table>
        <tr>
            <td>
            </td>
            <td width="10" align="center">
            </td>
            <td>
                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                    OnClick="btnSubmit_Click" TabIndex="6" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    OnClick="btnReset_Click" TabIndex="7" />
            </td>
        </tr>
    </table>
    <script type="text/javascript" language="javascript">

        function pageLoad() {



            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });


            $("#mainContent_txtDescription").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDescription'), 400, 'Span2');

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

                if (!BlankTextBox('mainContent_txtTaxType', 'Tax Type')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtTaxType')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDescription', 'Description')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDescription')) {
                    return false;
                };

            });


            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddRevenueHead', 'Revenue Head')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtEffectiveFrom', 'Effective From')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtEffectiveFrom', 'Effective From')) {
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

                return true;





            });





        }

    </script>
</asp:Content>
