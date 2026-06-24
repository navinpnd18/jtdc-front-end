<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="HotelAffiliationAction" CodeFile="HotelAffiliationAction.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Hotel Affiliation Action ";
        backMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:UpdatePanel ID="updSubmit" runat="server">
        <ContentTemplate>
            <div class="table-responsive">
                <h4 class="modal-title" id="H1">
                    Take Action</h4>
                <div class="well well-sm custom_color">
                    <div class="addTable">
                        <div>
                            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" Text="Please Configure Hotel Affiliation
            Fee ."></asp:Label></div>
                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                            <tr>
                                <td style="width: 15%; font-weight: bolder">
                                    Approve/Reject Date
                                </td>
                                <td style="width: 1%" valign="top">
                                    :
                                </td>
                                <td style="width: 10%" valign="top">
                                    <div class="input-group" style="width: 200px">
                                        <asp:TextBox ID="txtApprovedt" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                        </span>
                                    </div>
                                </td>
                                <td style="width: 1%; font-weight: bolder">
                                    &nbsp;
                                </td>
                                <td style="width: 1%">
                                    &nbsp;
                                </td>
                                <td style="width: 50%">
                                    &nbsp;
                                </td>
                            </tr>
                          <%--  <tr>
                                <td style="width: 12%; vertical-align: top; font-weight: bolder">
                                    Contract From
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="width: 10%; vertical-align: top;">
                                    <div class="input-group" style="width: 200px">
                                        <asp:TextBox ID="txtContractStrted" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon dateAddon"><i class="fa fa-calendar
            bigger-110"></i></span>
                                    </div>
                                </td>
                                <td style="width: 1%; vertical-align: top; font-weight: bolder">
                                    &nbsp;
                                </td>
                                <td style="vertical-align: top">
                                    &nbsp;
                                </td>
                                <td style="width: 10%">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 12%; vertical-align: top; font-weight: bolder">
                                    Contract To
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="width: 10%; vertical-align: top;">
                                    <div class="input-group" style="width: 200px">
                                        <asp:TextBox ID="txtContractEnded" runat="server" CssClass="form-control
            date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon
            dateAddon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </td>
                                <td style="width: 1%; vertical-align: top; font-weight: bolder">
                                    &nbsp;
                                </td>
                                <td style="vertical-align: top">
                                    &nbsp;
                                </td>
                                <td style="width: 10%">
                                </td>
                            </tr>--%>
                            <tr>
                                <td style="width: 10%; vertical-align: top; font-weight: bolder">
                                    Payable
                                </td>
                                <td id="Td1" runat="server" style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td id="Td2" style="vertical-align: top;" runat="server" width="15%">
                                    <asp:TextBox ID="txtPayable" Width="200px" placeholder="0.00" runat="server" onFocus="if(this.value == '0.00') {this.value = '';}"></asp:TextBox>
                                    <asp:Label ID="Label2" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtPayable"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td style="width: 1%; vertical-align: top; font-weight: bolder">
                                    &nbsp;
                                </td>
                                <td style="vertical-align: top">
                                    &nbsp;
                                </td>
                                <td style="width: 10%">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 10%; vertical-align: top; font-weight: bolder">
                                    Remark
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="vertical-align: top;" colspan="4">
                                    <asp:TextBox ID="txtActionInfo" runat="server" Width="200px" MaxLength="500" onkeyup="return textedit(txtAddress);"
                                        Rows="3" TextMode="MultiLine"></asp:TextBox>
                                    <asp:Label ID="Label1" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: left;">Maximum 500 characters are allowed.</span></div>
                                    <%--<asp:TextBox class="form-control" ID="txtActionInfo"
            runat="server" TextMode="MultiLine" TabIndex="12"></asp:TextBox> <span class="requireed">*</span>
            <div class="chrtr_lmt"> <small>Maximum Characters <input size="3" value="400" name="text_num"
            readonly="readonly" class="remaining" /></small></div> <asp:HiddenField ID="HiddenField6"
            runat="server" />--%>
                                </td>
                            </tr>
                        </table>
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnSub" CssClass="btn btn-success btn-sm" runat="server" Text="Approve"
                                        OnClick="btnSub_Click" />
                                    <asp:Button ID="btnReject" runat="server" CssClass="btn btn-danger btn-sm" Text="Reject"
                                        OnClick="btnReject_Click" />
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn
            btn-danger btn-sm" OnClick="btnCancel_Click" Text="Cancel" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSub" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">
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
        $('document').ready(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            //            $('.dateAddon').click(function () {
            //                $(this).prev('.date-picker').focus();
            //            });


        });

        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });


            $('#mainContent_btnSub').on('click', function () {

                if (!BlankTextBox('mainContent_txtApprovedt', 'Approve/Reject Date')) {

                    return false;
                };
                if (!CheckLessDate('mainContent_txtApprovedt', 'Approve/Reject Date')) {
                    return false;
                };

//                if (!BlankTextBox('mainContent_txtContractStrted', 'Contract Started')) {

//                    return false;
//                };

//                if (!CheckLessDate('mainContent_txtContractStrted', 'Contract Started')) {
//                    return false;
//                };
//                if (!BlankTextBox('mainContent_txtContractEnded', 'Contract Ended')) {

//                    return false;
//                };

                if ($('#mainContent_txtPayable').val() == '0' || $('#mainContent_txtPayable').val() == '0.00') {
                    alert('Payable can not be left blank');
                    return false;
                }
                if (!BlankTextBox('mainContent_txtPayable', 'Payable')) {

                    return false;
                };


                if (!BlankTextBox('mainContent_txtActionInfo', 'Remark')) {

                    return false;
                };


//                if (!CompareDateRange('mainContent_txtContractStrted', 'mainContent_txtContractEnded', 'From date', 'To date')) {
//                    return false;
//                };

                if (!confirm('Are you sure you want to Approve?')) {
                    return false;
                }
                else {
                    return true;
                }

            });


            $('#mainContent_btnReject').on('click', function () {


                if (!BlankTextBox('mainContent_txtApprovedt', 'Approve/Reject Date')) {

                    return false;
                };
                if (!CheckLessDate('mainContent_txtApprovedt', 'Approve/Reject Date')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtActionInfo', 'Remark')) {

                    return false;
                };

                if (!confirm('Are you sure you want to Reject?')) {
                    return false;
                }
                else {
                    return true;
                }




            });

            $('#mainContent_btnCancel').on('click', function () {

                if (!confirm('Are you sure you want to Cancel?')) {
                    return false;
                }
                else {
                    return true;
                }

            });



        });




        function pageLoad() {


            $("#mainContent_txtActionInfo").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtActionInfo'), 500, 'Span2');

            $("#mainContent_txtPayable").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });


            //            $("#mainContent_txtPayable").blur(function () {
            //                MakeDecimal(this);
            //            });
        }

    </script>
</asp:Content>
