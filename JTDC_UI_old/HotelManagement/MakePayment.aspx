<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="MakePayment.aspx.cs" Inherits="MakePayment" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Make Payment" 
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
            <div class="table-responsive">
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="col-sm-6">
                            <div class="form-group">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    O.R.S No.</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <asp:DropDownList ID="ddlBookNo" runat="server" CssClass="form-control" TabIndex="5"
                                        AutoPostBack="True" OnSelectedIndexChanged="ddlBookNo_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    Customer Name</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtCustomerName" CssClass="form-control" runat="server" TabIndex="6"
                                        MaxLength="10"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    Amount To Be Paid</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtAmountToBePaid" CssClass="form-control" runat="server" TabIndex="6"
                                        MaxLength="11" onFocus="if(this.value == '0.00') {this.value = '';}" Style="text-align: right;"></asp:TextBox>
                                    <b>
                                        <asp:Label ID="lblRemainingPayable" runat="server" Visible="false" Style="font-style: italic;
                                            color: Green;"></asp:Label></b> <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="txtPricePerDayFilteredTextBoxExtender" runat="server"
                                        Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtAmountToBePaid"
                                        ValidChars="0123456789." />
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    Mode of Payment</label>
                                <div class="col-lg-6 col-md-6 col-sm-6">
                                    <span class="colon">:</span>
                                    <div class="input-group" style="width: 100%">
                                        <asp:RadioButtonList ID="rbnModeOfPayment" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="1" Selected="True">Cash</asp:ListItem>
                                            <asp:ListItem Value="2">Cheque</asp:ListItem>
                                            <asp:ListItem Value="3">DD</asp:ListItem>
                                            <asp:ListItem Value="4">Card Swipe</asp:ListItem>
                                            <asp:listitem value="5">Bank Transfer</asp:listitem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group" id="DivBillDate" runat="server">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    Bill Date</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtBillDate" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                            </div>
                                <div class="form-group" id="DivUpiTransactionDate" runat="server">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    Transaction Date</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtUpiTransationDate" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group" id="divIssueDate" runat="server">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    Issue Date</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                            </div>
                        
                       
                                <div class="form-group" id="divUtrNo" runat="server">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    UTR Number</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="TxtUtrno" runat="server" CssClass="form-control" Style="text-align: right"
                                        MaxLength="15"></asp:TextBox><span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtRefNo"
                                        FilterMode="ValidChars" FilterType="Custom, Numbers,UppercaseLetters,LowercaseLetters" ValidChars="/">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="form-group" id="divDDCheque" runat="server">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    Cheque/DD No.</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtChqDDNo" runat="server" CssClass="form-control" Style="text-align: right"
                                        MaxLength="15"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                        FilterMode="ValidChars" FilterType="Custom, Numbers,UppercaseLetters,LowercaseLetters">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="form-group" id="divReference" runat="server">
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right">
                                    Reference No.</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control" Style="text-align: right"
                                        MaxLength="15"></asp:TextBox><span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRefNo"
                                        FilterMode="ValidChars" FilterType="Custom, Numbers,UppercaseLetters,LowercaseLetters" ValidChars="/">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="form-group" id="divremarks" runat="server" >
                                <label class="col-lg-3 col-md-4 col-sm-4 control-label no-padding-right" for="txtAddress">
                                    Remarks</label>
                                <div class="col-lg-5 col-md-5 col-sm-6">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtRemarks" runat="server" Rows="3" TextMode="MultiLine"
                                        TabIndex="12"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtRemarks"
                                        FilterMode="ValidChars" FilterType="Custom, Numbers,UppercaseLetters,LowercaseLetters"
                                        ValidChars=" .,-_">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="col-sm-12 col-lg-offset-3 col-md-offset-4 col-sm-offset-4" style="padding-top: 10px;">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                        TabIndex="16" OnClick="btnSubmit_Click" />
                                    <asp:HiddenField ID="hdnRemainingPayable" runat="server" />
                                    <asp:HiddenField ID="hdnVisitorMob" Value="" runat="server" />
                                    <asp:HiddenField ID="hdnVisitorEmailId" Value="" runat="server" />
                                    <asp:HiddenField ID="HiddenField2" runat="server" />
                                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                        TabIndex="17" OnClick="btnReset_Click" />
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPaymentDetails_RowDataBound"
                                ShowHeader="false" ShowFooter="false">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                            <%-- <asp:Label ID="lblTaxPercentage" runat="server" Text='<%# Eval("TaxPercentage") %>'></asp:Label>%)--%>
                                            (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotal" runat="server" Text="Total Payable"></asp:Label>
                                            (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TaxAmount") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotalPayable" runat="server"></asp:Label>
                                        </FooterTemplate>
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
                        <div class="clearfix">
                        </div>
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
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#mainContent_txtAmountToBePaid").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
        }
        Sys.Application.add_load(function () {

            $('.date-picker').datepicker();

            $("#mainContent_txtRemarks").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 400, 'Span2');

            $("#mainContent_txtAmountToBePaid").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $('#mainContent_divIssueDate').hide();
            $('#mainContent_divDDCheque').hide();
            $('#mainContent_divReference').hide(); 
            $('#mainContent_divUtrNo').hide();         
            $('#mainContent_DivUpiTransactionDate').hide();
            $('#<%=rbnModeOfPayment.ClientID %>').change(function () {
                if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '1') {
                    $('#mainContent_divIssueDate').hide();
                    $('#mainContent_divDDCheque').hide();
                    $('#mainContent_divReference').hide();
                    $('#mainContent_divUtrNo').hide();
                    $('#mainContent_DivBillDate').show();                 
                    $('#mainContent_DivUpiTransactionDate').hide();
                }
                else if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '2' || $('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '3'){
                    $('#mainContent_divIssueDate').show();
                    $('#mainContent_divDDCheque').show();
                    $('#mainContent_divReference').hide();
                    $('#mainContent_divUtrNo').hide();
                    $('#mainContent_DivBillDate').show();                  
                    $('#mainContent_DivUpiTransactionDate').hide();
                }
                else if($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '4') {
                    $('#mainContent_divIssueDate').hide();
                    $('#mainContent_divDDCheque').hide();
                    $('#mainContent_divReference').show();
                    $('#mainContent_divUtrNo').hide();
                    $('#mainContent_DivBillDate').show();                 
                    $('#mainContent_DivUpiTransactionDate').hide();
                }
                else {
                    $('#mainContent_DivBillDate').hide();
                    $('#mainContent_divIssueDate').hide();
                    $('#mainContent_divDDCheque').hide();
                    $('#mainContent_divReference').hide();
                    $('#mainContent_divUtrNo').show();                  
                    $('#mainContent_DivUpiTransactionDate').show();
                }
            });
            $("#mainContent_btnSubmit").click(function (e) {

                if (!ValidateDropdown('mainContent_ddlBookNo', 'O.R.S. No')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtAmountToBePaid', 'Amount To Be Paid')) {
                    return false;
                };
                if ($("#mainContent_txtAmountToBePaid").val() == '0.00') {
                    alert('Amount to be paid can not be zero');
                    $("#mainContent_txtAmountToBePaid").focus();
                    return false;
                }
                if (parseFloat($("#mainContent_txtAmountToBePaid").val()) > parseFloat($("#mainContent_hdnRemainingPayable").val())) {
                    alert('Amount to be paid can not be greater than remaining payable amount');
                    $("#mainContent_txtAmountToBePaid").focus();
                    return false;
                }
                if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '5') {
                    if (!BlankTextBox('mainContent_txtUpiTransationDate', 'Upi Transcation Date')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_TxtUtrno', 'Utr no')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                        return false;
                    };
                    
                }
                else if (!BlankTextBox('mainContent_txtBillDate', 'Bill Date')) {
                    return false;
                }
               
                if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '2' || $('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '3') {
                    if (!BlankTextBox('mainContent_txtIssueDate', 'Issue Date')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtChqDDNo', 'Cheque/DD No.')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtChqDDNo')) {
                        return false;
                    };
                }

                if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '4') {

                    if (!BlankTextBox('mainContent_txtRefNo', 'Reference No.')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtRefNo')) {
                        return false;
                    };
                }
               if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '5') {
                    if (!Blanktextbox('maincontent_txtupitransationdate', 'Upi Transaction Date')) {
                        return false;
                    };
                    if (!Blanktextbox('maincontent_txtutrno', 'Utr no.')) {
                        return false;
                    };
                 
                }
                if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                    return false;
                }
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        });
    </script>
</asp:Content>
