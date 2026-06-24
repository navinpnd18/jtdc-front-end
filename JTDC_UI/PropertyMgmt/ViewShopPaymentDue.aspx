<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="ViewShopPaymentDue.aspx.cs" Inherits="ViewShopPaymentDue" %>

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
                <label class="col-sm-2">
                    Shopping Complex</label>
                <div class="col-lg-2 col-md-3 col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShopCmplx" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlShopCmplx_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <asp:HiddenField ID="hdnShopComplxId" runat="server" />
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-1 col-lg-offset-1 col-sm-offset-0">
                    Shop No.</label>
                <div class="col-lg-2 col-md-3 col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShop" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlShop_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <asp:HiddenField ID="hdnShopId" runat="server" />
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2">
                    Shop Owner</label>
                <div class="col-lg-2 col-md-3 col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShopOwner" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <asp:HiddenField ID="hdnShopOwnerId" runat="server" />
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
        <asp:Label ID="lblShowText" CssClass="lblShow-text" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divViewPymntHist" runat="server">
        <div id="viewTable" class="table-responsive">
            <asp:GridView ID="grdPymntDue" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive white-bg"
                DataKeyNames="PaymentConfigId,ShoppingComplexId,ShopId,ShopOwnerShipId" HeaderStyle-CssClass="GVHeader"
                OnRowDataBound="grdPymntDue_RowDataBound" OnRowCreated="grdPymntDue_RowCreated">
                <Columns>
                    <asp:TemplateField HeaderText="" HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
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
                    <asp:BoundField HeaderText="Due Amount(in Rs.)" NullDisplayText="-" DataField="ShopRent">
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
                            Tax @ (in %)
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
                           Maintainance Charges(Including Tax)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblMaintainanceChargesWithTax"  runat="server" Text='<%#Eval("MaintainanceCharges","{0:0.00}") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle VerticalAlign="Middle" HorizontalAlign="Center" />
                        <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
                    </asp:TemplateField>
                     <asp:TemplateField>
                        <HeaderTemplate>
                           Corporation Tax 
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblorporationTax"  runat="server" Text='<%#Eval("CorporationTaxCharges","{0:0.00}") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle VerticalAlign="Middle" HorizontalAlign="Center" />
                        <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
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
                    <div class="norecords-found">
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
            </table>
        </div>
        <div class="col-sm-12 text-left" style="padding-top: 10px;" runat="server" id="divToPay">
            <asp:CheckBox ID="ChkToPay" runat="server" AutoPostBack="true" OnCheckedChanged="ChkToPay_CheckedChanged" />
            <strong>Do you want to Pay Due Amount</strong>
        </div>
        <div runat="server" id="divPaymentDetails">
            <table border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td>
                        Mode of Payment
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:RadioButtonList ID="rdbModPymnt" runat="server" RepeatDirection="Horizontal"
                            AutoPostBack="true" RepeatLayout="Flow" OnSelectedIndexChanged="rdbModPymnt_SelectedIndexChanged">
                            <asp:ListItem Value="1" Text="&nbsp;Cash&nbsp" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="2" Text="&nbsp;Cheque&nbsp"></asp:ListItem>
                            <asp:ListItem Value="3" Text="&nbsp;DD&nbsp"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr runat="server" id="trIssueDt">
                    <td>
                        Issue Date
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <div class="input-group" style="width: 50%;">
                            <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr id="trChqDDNo" runat="server">
                    <td>
                        Cheque/DD No.
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtChqDDNo" Width="208px" runat="server" CssClass="form-control"
                            Style="text-align: right" MaxLength="6"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                            FilterMode="ValidChars" FilterType="Custom, Numbers">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        Payment Date
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <div class="input-group" style="width: 50%;">
                            <asp:TextBox ID="txtPymntDate" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td width="20%">
                    </td>
                    <td width="1%">
                    </td>
                    <td width="30%">
                        <asp:Button ID="btnPay" CssClass="btn btn-success btn-sm" runat="server" Text="Pay"
                            OnClick="btnPay_Click" />
                        <asp:Button ID="btnCancel" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                            OnClick="btnCancel_Click" />
                    </td>
                </tr>
            </table>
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
                $('#<%=ddlShopCmplx.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlShop.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlShopOwner.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            $('#<%=btnShow.ClientID%>').click(function (e) {
                if (!ValidateDropdown('<%=ddlShopCmplx.ClientID%>', 'Shopping Complex')) {
                    $('#mainContent_ddlShopCmplx_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlShop.ClientID%>', 'Shop No')) {
                    $('#mainContent_ddlShop_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlShopOwner.ClientID%>', 'Shop Owner')) {
                    $('#mainContent_ddlShopOwner_chzn_anc').focus();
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
                if (!ValidateDropdown('<%=ddlShopCmplx.ClientID%>', 'Shopping Complex')) {
                    $('#mainContent_ddlShopCmplx_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlShop.ClientID%>', 'Shop No')) {
                    $('#mainContent_ddlShop_chzn_anc').focus();
                    return false;
                }
                if (!ValidateDropdown('<%=ddlShopOwner.ClientID%>', 'Shop Owner')) {
                    $('#mainContent_ddlShopOwner_chzn_anc').focus();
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
                return ConfirmAction('<%=btnPay.ClientID%>')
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
