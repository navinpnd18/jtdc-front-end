<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="MakeCommissionPayment" CodeFile="MakeCommissionPayment.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Make Payment";
        printMe = true;
        indicate = true;
    </script>
    <style type="text/css">
        #mainContent_lblShowText
        {
            margin: 20px auto;
            text-align: center;
            display: block;
            color: #989898;
            font-family: Verdana;
            font-size: 20px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Authority Type</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlAuthorityType" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlAuthorityType_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-lg-1 col-sm-2">
                    Authority</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlAuthority" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlAuthority_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
    </div>
    <div>
        <asp:Label ID="lblShowText" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divPaymentDetails" runat="server">
    <h4>
            <asp:Label ID="lblheading" runat="server" Text=""></asp:Label>
        </h4>
        <div id="viewTable" class="table-responsive">
            <asp:GridView ID="grdInvoiceDtls" runat="server" AutoGenerateColumns="False" CellPadding="0" DataKeyNames="CommissionConfigId,Year,Month,AmountToBePaid"
                ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader">
                <Columns>
                     <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                            </asp:TemplateField>
                    <asp:BoundField HeaderText="Period" NullDisplayText="-" DataField="EffectOn">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <%--<asp:BoundField HeaderText="Booking Amount" NullDisplayText="-" DataField="BookingAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>--%>
                     <asp:BoundField HeaderText="Commission Amount" NullDisplayText="-" DataField="CommissionAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Previous Payable Amount" NullDisplayText="-" DataField="PreviousDueAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Total Paid Amount" NullDisplayText="-" DataField="TotalAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Total Payable Amount" NullDisplayText="-" DataField="AmountToBePaid">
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
            </asp:GridView>
        </div>
        <div  runat="server" id="divPymntModeDtls">
         <div class="form-horizontal">
            <div class="row">
                <div class="col-lg-12 col-sm-12 col-xs-12">
                    <div class="form-group">
                        <label class="col-sm-3 col-lg-2 control-label no-padding-right">
                            Mode of Payment</label>
                        <div class="col-sm-6">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rdbModPymnt" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal"
                                AutoPostBack="true" OnSelectedIndexChanged="rdbModPymnt_SelectedIndexChanged">
                                <asp:ListItem Value="1" Text="Cash&nbsp" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Cheque&nbsp"></asp:ListItem>
                                <asp:ListItem Value="3" Text="DD&nbsp"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group" runat="server" id="trIssueDt">
                        <label class="col-sm-3 col-lg-2 control-label no-padding-right">
                            Issue Date</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group" id="trChqDDNo" runat="server">
                        <label class="col-sm-3 col-lg-2 control-label no-padding-right">
                            Cheque/DD No.</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtChqDDNo" runat="server" CssClass="form-control" Style="text-align: right"
                                MaxLength="6"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                FilterMode="ValidChars" FilterType="Custom, Numbers">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-3 col-lg-2 control-label no-padding-right">
                            Payment Date</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtPymntDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-3 col-lg-2 control-label no-padding-right">
                            Payment Amount</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtAmount" runat="server" MaxLength="10" CssClass="form-control"
                                onBlur="Count(this);" Style="text-align: right" onfocus="if (this.value == '0.00') {this.value = '';}"
                                value="0.00"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="Flt_txtAmount" runat="server" TargetControlID="txtAmount"
                                ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="form-group">
            <div class="col-sm-10 col-sm-offset-3 col-lg-offset-2" style="padding-top: 10px;">
                <asp:Button ID="btnPay" CssClass="btn btn-success btn-sm" runat="server" Text="Pay" OnClick="btnPay_Click" />
                <asp:Button ID="btnCancel" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
            </div>
        </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">
        //        $(document).ready(function () {
        window.onload = function () {
            $('#mainContent_ddlAuthorityType_chzn_anc').focus();
        }
        function pageLoad() {
            $(function () {
                $('#<%=ddlAuthorityType.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAuthority.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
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
        function formatCurrency(num) {
            var intnum = num.value;
            intnum = isNaN(intnum) || intnum === '' || intnum === null ? 0.00 : intnum;
            num.value = parseFloat(intnum).toFixed(2);
        }	
    </script>
</asp:Content>
