<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="MakePayment" CodeFile="MakePayment.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Make Payment";
        //printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12 marginb-15">
        <div class="form-group">
            <label class="col-lg-1 col-sm-2 control-label no-padding-right" for="ddlDistrict"
                style="display: none">
                Transporter</label>
            <div class="col-sm-4" style="display: none">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlTransporter" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
                <asp:HiddenField ID="hdnEntity" runat="server" Value="0" />
            </div>
            <label class="col-lg-1 col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Ticket No</label>
            <div class="col-lg-2 col-sm-3">
                <span class="colon">:</span>
                <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
                 <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtTickt"
                                FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                                ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                <span class="requireed">*</span>
            </div>
            <div class="col-lg-2 col-sm-offset-1 col-sm-3">
                <asp:Button ID="Submit" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                    OnClick="Submit_Click" /></div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <div class="table-responsive">
        <div id="div2" runat="server">
            <asp:Label ID="lblMsg" runat="server"></asp:Label></div>
        <div id="div1" runat="server">
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Ticket No</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTlt" runat="server" Font-Bold="true"></asp:Label>
                           
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right"
                            for="ddlDistrict">
                            Previous Payment History</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span> <a class="viewDetail" href="#" title="View Bill History">
                                View Bill History</a>
                        </div>
                    </div>
                </div>
            </div>
            <h4>
                Visitor Details</h4>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Name</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblVisitorName" runat="server"></asp:Label>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right"
                            for="ddlDistrict">
                            Address</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblAddress" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Mobile No.</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblMob" runat="server"></asp:Label>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right"
                            for="ddlDistrict">
                            Pick up From-To</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblFrom" runat="server"></asp:Label>
                            -
                            <asp:Label ID="lblTo" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Pick up Date</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblPickUpDate" runat="server"></asp:Label>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right"
                            for="ddlDistrict">
                            Pick up Time</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTime" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Booking Remark</label>
                        <div class="col-lg-2 col-sm-9">
                            <span class="colon">:</span>
                            <asp:Label ID="lblBookingRemark" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
            <h4>
                Transporter Details</h4>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Name</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTrns" runat="server"></asp:Label>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right"
                            for="ddlDistrict">
                            Contact Person</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblContact" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Mobile No.</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblMbl" runat="server"></asp:Label>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right"
                            for="ddlDistrict">
                            Address</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblAdds" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
            <h4>
                Bill Details</h4>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Total Bill Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTotAmt" runat="server" Style="text-align: right"></asp:Label>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right"
                            for="ddlDistrict">
                            Remaining Amount</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:Label ID="lblRemaining" runat="server" Text="Label"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Payment Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtPayAmt" MaxLength="10" runat="server" CssClass="form-control"
                                Style="text-align: right"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtPayAmt"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right"
                            for="ddlDistrict">
                            Bill Date</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtBilldate" Style="cursor: pointer" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right" for="ddlDistrict">
                            Remarks</label>
                        <div class="col-sm-7">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtRemarks" TextMode="MultiLine" runat="server" CssClass="form-control"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtRemarks"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" ,/.-">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                                <span id="Span1" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-6 col-lg-offset-2 col-sm-offset-3 pdtop-20 pdb-10" runat="server"
                            id="divToPay">
                            <asp:CheckBox ID="ChkToPay" runat="server" AutoPostBack="true" OnCheckedChanged="ChkToPay_CheckedChanged" />
                            <strong>Do you want to Pay Due Amount</strong>
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                    <div runat="server" id="divPaymentDetails">
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                                Mode of Payment
                            </label>
                            <div class="col-sm-5">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rdbModPymnt" runat="server" RepeatDirection="Horizontal"
                                    name="user-type" AutoPostBack="true" RepeatLayout="Flow" OnSelectedIndexChanged="rdbModPymnt_SelectedIndexChanged">
                                    <asp:ListItem Value="1" Text="Cash" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Cheque"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="DD"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="form-group" runat="server" id="trIssueDt">
                            <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                                Issue Date
                            </label>
                            <div class="col-lg-2 col-sm-3">
                                <span class="colon">:</span>
                                <div class="input-group">
                                    <asp:TextBox ID="txtIssueDate" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group" id="trChqDDNo" runat="server">
                            <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                                Cheque/DD No.</label>
                            <div class="col-lg-2 col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtChqDDNo" runat="server" CssClass="form-control" Style="text-align: right"
                                    MaxLength="6"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                    FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-8  col-lg-offset-2 col-sm-offset-3" style="padding-top: 10px;">
                            <asp:Button ID="btnPay" CssClass="btn btn-success btn-sm" runat="server" Text="Make Payment"
                                TabIndex="13" OnClick="btnPay_Click" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                TabIndex="14" OnClick="btnReset_Click" />
                            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnAmt" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnPickUpDate" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--<a href="#" data-toggle="modal" data-target="#Div3" class="btn btn-success btn-sm"></a>--%>
    <script type="text/javascript" language="javascript">




        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $('.viewDetail').click(function () {
                var location_detl_hdr = 'View Bill History';
                var sid = $("#mainContent_hdnId").val();
                var location_detl_body_cnt = 'PaymentHistory.aspx?SId=' + sid + '';
                var frm_hit = 330;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            });
            $("#mainContent_btnPay").click(function (e) {


                if (!BlankTextBox('mainContent_txtPayAmt', 'Payment Amount')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPayAmt')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtBilldate', 'Bill Date')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtBilldate')) {
                    return false;
                };


                if (!CompareGreaterDate('mainContent_hdnPickUpDate', 'mainContent_txtBilldate', 'Pick up Date', 'Bill Date')) {

                    return false;
                };
                if (!CheckGreaterDate('mainContent_txtBilldate', 'Bill Date')) {

                    return false;
                };
                if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                    return false;
                };
                var Amt = $("#mainContent_hdnAmt").val();
                var Value = $("#mainContent_txtPayAmt").val();
                if ((parseFloat(Value)) > (parseFloat(Amt))) {
                    alert('Please enter less amount from bill amount');
                    $("#mainContent_txtPayAmt").focus();
                    return false;
                }
                if (document.getElementById('mainContent_ChkToPay').checked == false) {
                    alert('Please choose Do you want to Pay Due Amount');
                    $("#mainContent_ChkToPay").focus();
                    return false;
                }

                if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "1") {
                    if (!BlankTextBox('mainContent_txtIssueDate', 'Issue Date')) {
                        return false;
                    }
                    if (!CompareDateRange('mainContent_txtIssueDate', 'mainContent_txtBilldate', 'Issue date', 'Bill date')) {

                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtChqDDNo', 'Cheque/DD No.')) {
                        return false;
                    }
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

                return Confirm();
            });
        });
        function OpenPopupNew(SId) {
            try {
                $('.close').removeAttr("disabled");
                $('.close').click(function (e) {
                    top.hidePageModal({ reload: true });
                });
                try { MaintainScroll(); } catch (e) { }
                var location_detl_hdr = 'Money Receipt';
                var location_detl_body_cnt = 'PaymentRecept.aspx?SId=' + SId + '';
                var frm_hit = 330;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            } catch (e) {

            }
        }
        function Confirm() {
            if (document.getElementById('mainContent_hdnId').value == "0") {
                if (!confirm('Are you sure you want to Pay?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if (document.getElementById('mainContent_hdnId').value != "0") {
                if (!confirm('Are you sure you want to Pay?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        }
        function pageLoad() {
            $("#mainContent_txtPayAmt").blur(function () {
                makeDecimal(this);
            });
            $("#mainContent_txtRemarks").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 500, 'Span1');


            $("#mainContent_Submit").click(function (e) {
                if (!BlankTextBox('mainContent_txtTickt', 'Ticket No')) {
                    return false;
                };
            });
        }
    </script>
</asp:Content>
