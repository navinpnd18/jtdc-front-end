<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="PaymentDue.aspx.cs" Inherits="PaymentDue" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "View Payment Due";
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Hotel</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlHotel" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlHotel_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <asp:HiddenField ID="hdnHotelId" runat="server" />
                    <span class="requireed">*</span>
                </div>
                <label class="col-lg-1 col-sm-2 col-md-offset-1 col-sm-offset-1">
                    Licence Holder</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlLessee" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <asp:HiddenField ID="hdnLesseeId" runat="server" />
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-2 pdl-10">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                </div>
            </div>
        </div>
    </div>
    <div>
        <asp:Label ID="lblShowText" runat="server" Text="" CssClass="lblShow-text"></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divViewPymntHist" runat="server">
        <div id="viewTable" class="table-responsive">
            <asp:GridView ID="grdPymntDue" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive white-bg"
                DataKeyNames="PaymentConfigId,LeasePropertyId,LicenseId" HeaderStyle-CssClass="GVHeader"
                OnRowDataBound="grdPymntDue_RowDataBound" OnRowCreated="grdPymntDue_RowCreated">
                <Columns>
                    <asp:TemplateField HeaderText="" HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <%--<HeaderTemplate>
                        <asp:CheckBox runat="server" ID="chkSelectAll" ToolTip="Check All" class="noPrint" />
                    </HeaderTemplate>--%>
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="chkSelectSingle" ToolTip="Check" class="noPrint RowCheck" />
                        </ItemTemplate>
                        <HeaderStyle Width="4%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Month" NullDisplayText="-" DataField="AgreementPeriod">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Due Amount(in Rs.)" NullDisplayText="-" DataField="AnnualLicenseFee">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Int. calculated in month
                            <br />
                            <br />
                            (B)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblMonthDiff" runat="server" Text='<%#Eval("DueMonthDiff") %>' Style="text-align: right"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" BackColor="#EBEBEB" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Int. @ per month" NullDisplayText="-" DataField="InterestAmount"
                        DataFormatString="{0:0.00}">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" BackColor="#EBEBEB" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Total Amount with Interest
                            <br />
                            <br />
                            (D=A+C)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblAmtWithInt" runat="server" Text='<%#Eval("AmountWithInterest","{0:0.00}") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" BackColor="#EBEBEB" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Tax (in %)
                            <br />
                            <br />
                            (E)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblSrvcTax" runat="server" Text='<%#Eval("ServiceTax") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" BackColor="#EBEBEB" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Tax Amount
                            <br />
                            <br />
                            (F=D*E/100)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblSrvcTaxAmt" runat="server" Text='<%#Eval("ServiceTaxAmount","{0:0.00}") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" BackColor="#EBEBEB" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Amount To be paid Till Date (in Rs.)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblTotalAmountWithTax" CssClass="PayAmount" runat="server" Text='<%#Eval("TotalAmountWithTax","{0:0.00}") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle VerticalAlign="Middle" HorizontalAlign="Center" />
                        <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                        No Records Found.
                    </div>
                </EmptyDataTemplate>
                <HeaderStyle Font-Bold="True" />
            </asp:GridView>
        </div>
        <div runat="server" id="divAmtHeading">
            <table>
                <tr>
                    <td>
                        <strong>
                            <asp:Label ID="lblAmtHeading" runat="server" Text="Total Amount"></asp:Label></strong>&nbsp;
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        &nbsp;<strong><asp:Label ID="lblAmt" runat="server" Text=""></asp:Label></strong>
                    </td>
                </tr>
                <%-- <tr>
                        
                    <td></td>
                    <td></td>
                    <td><asp:Button ID="btnPay" runat="server" Text="Pay" /></td>
                    </tr>--%>
            </table>
            &nbsp;
        </div>
        <div class="addTable" runat="server" id="divToPay">
            <div class="col-sm-12">
                <asp:CheckBox ID="ChkToPay" runat="server" AutoPostBack="true" OnCheckedChanged="ChkToPay_CheckedChanged" />
                <strong>Do you want to Pay Due Amount</strong>
            </div>
            <div class="clearfix">
            </div>
            <div runat="server" id="divPaymentDetails">
                <br />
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
                                <div class="col-sm-10 col-sm-offset-3 col-lg-offset-2" style="padding-top: 10px;">
                                    <asp:Button ID="btnPay" CssClass="btn btn-success btn-sm" runat="server" Text="Pay"
                                        OnClick="btnPay_Click" />
                                    <asp:Button ID="btnCancel" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                                        OnClick="btnCancel_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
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
    <script type="text/javascript" language="javascript">
        //        $(document).ready(function () {
        function pageLoad() {
            $(function () {
                $('#<%=ddlHotel.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
                $('#<%=ddlLessee.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            $('#<%=btnShow.ClientID%>').click(function (e) {
                if (!ValidateDropdown('<%=ddlHotel.ClientID%>', 'Hotel')) {
                    $('#mainContent_ddlHotel_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlLessee.ClientID%>', 'Licence Holder')) {
                    $('#mainContent_ddlLessee_chzn_anc').focus();
                    return false;
                }
            });

            $("table[id*=mainContent_grdPymntDue] input[id*=chkSelectSingle]").click(function () {
                var totChkbox = $('.RowCheck input[type="checkbox"]').length + 1;
                var chkedchkBoxIndx = $(this).parents('tr').index()
                if ($(this).is(':checked')) {
                    for (i = 2; i < chkedchkBoxIndx; i++) {
                        if (!$("table[id*=mainContent_grdPymntDue] tr").eq(i).find('input[type="checkbox"]').is(":checked")) {
                            alert('Please select previous month Due !!!');
                            return false;
                        }

                    }
                }
                else {
                    for (i = chkedchkBoxIndx + 1; i <= totChkbox; i++) {
                        if ($("table[id*=mainContent_grdPymntDue] tr").eq(i).find('input[type="checkbox"]').is(":checked")) {
                            alert('Please deselect next month Due !!!');
                            return false;
                        }
                    }
                }
                CalculateAmount();

            });
            $("#<%=ChkToPay.ClientID%>").change(function () {
                if ($(this).is(':checked')) {
                    var chkBoxcounter = 1;
                    $('#mainContent_grdPymntDue tr:gt(0)').each(function () {
                        if ($(this).find("input[id*=chkSelectSingle]").is(':checked')) {
                            chkBoxcounter = chkBoxcounter + 1;
                        }
                    });
                    if (chkBoxcounter == 1) {
                        alert('Please select month(s) to Pay');
                        $('[id$=ChkToPay]').prop('checked', false);
                        return false;
                    }
                }
            });
            $('#<%=btnPay.ClientID%>').click(function (e) {
                if (!ValidateDropdown('<%=ddlHotel.ClientID%>', 'Hotel')) {
                    return false;
                }
                if (!ValidateDropdown('<%=ddlLessee.ClientID%>', 'Licence Holder')) {
                    return false;
                }
                if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "1") {
                    if (!BlankTextBox('<%=txtIssueDate.ClientID%>', 'Issue Date')) {
                        return false;
                    }
                    if (!BlankTextBox('<%=txtChqDDNo.ClientID%>', 'Cheque/DD No.')) {
                        return false;
                    }
                    //                    if (!checknumeric('<%=txtChqDDNo.ClientID%>')) {
                    //                        return false;
                    //                    }
                    if ($.trim($("#mainContent_txtChqDDNo").val()).length != 6) {
                        alert('Please enter 6 digit Cheque/Draft No.');
                        $('#mainContent_txtChqDDNo').focus();
                        return false;
                    }
                    if (($.trim($("#mainContent_txtChqDDNo").val()).length) == (($("#mainContent_txtChqDDNo").val()).split(/0/g).length - 1)) {
                        alert('Please enter valid Cheque/Draft No.');
                        $("#mainContent_txtChqDDNo").focus();
                        return false;
                    }
                }
                if (!BlankTextBox('<%=txtPymntDate.ClientID%>', 'Payment Date')) {
                    return false;
                }
                if (!CheckGreaterDate('<%=txtPymntDate.ClientID%>', 'Payment Date')) {
                    return false;
                }
                return ConfirmAction('<%=btnPay.ClientID%>');
            });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        }
        function CalculateAmount() {
            var TotalAmount = 0.00;
            var counter = 1;
            $('#mainContent_grdPymntDue tr:gt(0)').each(function () {
                if ($(this).find("input[id*=chkSelectSingle]").is(':checked')) {
                    TotalAmount = parseFloat(TotalAmount) + parseFloat($(this).find('.PayAmount').html());
                    counter = counter + 1;
                }
            });
            if (counter > 1) {
                //                $('#mainContent_lblAmt').html((parseFloat(TotalAmount)).toFixed(2))
                $('#mainContent_lblAmt').html((parseFloat(TotalAmount)).toFixed(2));
            }
            else {
                $('#mainContent_lblAmt').html("0.00");
            }
        }
        window.onload = function () {
            $('#mainContent_ddlHotel_chzn_anc').focus();

        }
    </script>
</asp:Content>
