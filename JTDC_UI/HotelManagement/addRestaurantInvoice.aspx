<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AddRestaurantInvoice" CodeFile="AddRestaurantInvoice.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Restaurant Invoice"
//        $(function () {
//            $('#<%=btnShow.ClientID%>').click(function () {
//                $('.addTable').show();
//                return false;
//            });
//        });
    
       
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="searchTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-lg-1 col-sm-2">
                        O.R.S No.</label>
                    <div class="col-sm-4">
                        <asp:TextBox ID="txtORSNo" class="form-control" runat="server"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtORSNo"
                            FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars="">
                        </cc1:FilteredTextBoxExtender>

                    </div>
                    <div class="col-sm-2">
                        <asp:Button ID="btnShow" runat="server" Text="Show" 
                            CssClass="btn btn-success btn-sm" onclick="btnShow_Click" />
                    </div>
                </div>
            </div>
        </div>
        <div class="addTable" id="divDetails" runat="server">
            <div class="form-horizontal">
                <div class="well">
                    <div class="form-group">
                        <label for="lblCheckinDate" class="col-sm-2 control-label">
                            Check In Date</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="lblCheckinDate" class="form-control" runat="server"></asp:Label>
                        </div>
                        <label for="txtCheckoutDate" class="col-sm-2 control-label">
                            Check Out Date</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="lblCheckOutDate" class="form-control" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label for="txtCommission" class="col-sm-2 control-label">
                            Total Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label for="txtMiscllaneous" class="col-sm-2 control-label">
                            Miscllaneous (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtMiscllaneous" runat="server" MaxLength="11" TabIndex="6">
                            </asp:TextBox>
                             <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMiscllaneous"
                                    FilterMode="ValidChars" FilterType="Custom, Numbers" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnCalculateTax" runat="server" Text="Tax Calculation" 
                                CssClass="btn btn-success btn-sm" onclick="btnCalculateTax_Click" />
                        </div>
                    </div>
                    <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                        <RowStyle CssClass="gridrow" />
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("ReferenceNo") %>'></asp:Label>
                                    (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TotalAmount") %>'></asp:Label>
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
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Mode of Payment</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 100%">
                                <asp:RadioButtonList ID="rbnModeOfPayment" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="1" Selected="True">Cash</asp:ListItem>
                                    <asp:ListItem Value="2">Cheque</asp:ListItem>
                                    <asp:ListItem Value="3">DD</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Invoice Date</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtBillDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </div>
                    </div>
                    <div class="form-group" id="divIssueDate" runat="server">
                        <label class="col-lg-2 col-sm-2">
                            Issue Date</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </div>
                    </div>
                    <div class="form-group" id="divDDCheque" runat="server">
                        <label class="col-lg-2 col-sm-2">
                            Cheque/DD No.</label>
                        <div class="col-md-3 col-sm-4">
                            <div class="input-group">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtChqDDNo" runat="server" CssClass="form-control" Style="text-align: right"
                                    MaxLength="15"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                    FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Remarks</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine"
                                Height="30px" TabIndex="12"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                            <asp:HiddenField ID="hdnRemainChar" runat="server" />
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-12 text-center" style="padding-top: 10px;">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Generate"
                                TabIndex="16" onclick="btnSubmit_Click" />
                                <asp:HiddenField ID="hdnBookingID" runat="server" />
                                <asp:HiddenField ID="hdnHotelID" runat="server" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                TabIndex="17" />
                        </div>
                    </div>

                </div>
            </div>
        </div>
        <!-- Modal -->
        <asp:Label ID="lblMsg" runat="server" Visible="false" Style="height: 20px; padding: 5px;
                font-weight: bold; font-size: medium; color: silver"></asp:Label>
        </div>

        <script type="text/javascript" language="javascript">
            Sys.Application.add_load(pageLoad);
            function pageLoad() {
                $('.date-picker').datepicker({
                    autoclose: true,
                    todayHighlight: true
                });
                $("#mainContent_txtRemarks").bind('input propertychange', function () {
                    chkMaxLength(this, 400, 'Span2');
                });
                chkMaxLength(document.getElementById('mainContent_txtRemarks'), 400, 'Span2');

                $('#mainContent_divIssueDate').hide();
                $('#mainContent_divDDCheque').hide();
                $('#<%=rbnModeOfPayment.ClientID %>').change(function () {
                    if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '1') {
                        $('#mainContent_divIssueDate').hide();
                        $('#mainContent_divDDCheque').hide();
                    }
                    else {
                        $('#mainContent_divIssueDate').show();
                        $('#mainContent_divDDCheque').show();
                    }
                });
            }
            function validateSearch() {
                if (!BlankTextBox('mainContent_txtORSNo', 'O.R.S No.')) {
                    return false;
                };
            }
           
            function validateTaxCalculate() {
                if (!BlankTextBox('mainContent_txtMiscllaneous', 'Miscllaneous')) {
                    return false;
                };
            }
            function validateSubmit() {
                if (!BlankTextBox('mainContent_txtActualCheckOutDate', 'Actual Check Out Date')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtActualCheckOutTime', 'Actual Check Out Time')) {
                    return false;
                };
                if ($('#mainContent_hdnHotelID').val() == '') {
                    alert('Please Click on Calculate Total AMount button !');
                    $('#mainContent_btnGenerate').focus();
                    return false;
                }
                if (!BlankTextBox('mainContent_txtDiscount', 'Discount')) {
                    return false;
                };
                var rowscount = $(".gridrow").length;
                if (rowscount == "0") {
                    alert("Please click on Calculate Tax button first!");
                    $("#mainContent_btnTaxCalculate").focus();
                    return false;
                }
                if (!BlankTextBox('mainContent_txtBillDate', 'Invoice Date')) {
                    return false;
                };
                if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() != '1') {
                    if (!BlankTextBox('mainContent_txtIssueDate', 'Issue Date')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtChqDDNo', 'Cheque/DD No.')) {
                        return false;
                    };
                }
                if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                    return false;
                };
                if (!confirm('Are you sure you want to generate bill?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
    </script>
</asp:Content>
