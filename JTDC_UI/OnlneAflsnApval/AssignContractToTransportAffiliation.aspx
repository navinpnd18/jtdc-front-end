<%--#region Page Info
//**********************************************************************************************
// File Name             : AssignContractToTransportAffiliation.aspx
// Description           : This Page used to Assign Contract Period for Transport Affiliation
// Created by            : Subhashree Chinaray
// Created on            : 26/12/2016
// Modification History  :
//                         <CR no.>    <Date>        <Modified by>        <Modification Summary>' 
//Function Name          :  
// Procedures Used       : USP_JTDC_AFF_MANAGE_TRANSPORT_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_AssignContractToTransportAffiliation" CodeFile="AssignContractToTransportAffiliation.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Assign Contract To Transport Affiliation";
        backMe = true;

    </script>
    <style>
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="udpupdocu" runat="server">
        <ContentTemplate>
            <div class="table-responsive">
                <h4 class="modal-title" id="H1">
                    Assign Contract
                </h4>
                <div class="well well-sm custom_color">
                    <div class="addTable">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                            <tr id="trAction2" runat="server">
                                <td style="width: 12%; vertical-align: top; font-weight: bolder">
                                    Contract From
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="width: 12%; vertical-align: top;">
                                    <div class="input-group" style="width: 200px">
                                        <asp:TextBox ID="txtContractStrted" runat="server" style="cursor:pointer" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                        </span><span class="requireed">*</span>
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
                            <tr id="tr1" runat="server">
                                <td style="width: 12%; vertical-align: top; font-weight: bolder">
                                    Contract To
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="width: 12%; vertical-align: top;">
                                    <div class="input-group" style="width: 200px">
                                        <asp:TextBox ID="txtContractEnded" runat="server" style="cursor:pointer" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                        </span><span class="requireed">*</span>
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
                                <td style="width: 10%; vertical-align: top; font-weight: bolder">
                                    Remark
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="vertical-align: top;" colspan="4">
                                    <asp:TextBox ID="txtActionInfo" runat="server" MaxLength="500" Width="200px" onkeyup="return textedit(txtAddress);"
                                        Rows="3" TextMode="MultiLine"></asp:TextBox>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: left;">Maximum 500 characters are allowed.</span></div>
                                    <%--<asp:TextBox class="form-control" ID="txtActionInfo" runat="server" TextMode="MultiLine"
                                TabIndex="12"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                            <asp:HiddenField ID="HiddenField6" runat="server" />--%>
                                </td>
                            </tr>
                        </table>
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnSub" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                        OnClick="btnSub_Click" />
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click"
                                        Text="Cancel" />
                                         <asp:HiddenField ID="hdnTransporterEmail" runat="server" />
                                    <asp:HiddenField ID="hdnTransporterMob" runat="server" />
                                    <asp:HiddenField ID="hdnTransporterApplNo" runat="server" />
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
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpupdocu"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript">


        function pageLoad() {


            $("#mainContent_txtActionInfo").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtActionInfo'), 500, 'Span2');

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });



            $('#mainContent_btnSub').on('click', function () {


                if (!BlankTextBox('mainContent_txtContractStrted', 'Contract Started')) {

                    return false;
                };
                if (!CheckLessDate('mainContent_txtContractStrted', 'Contract Started')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtContractEnded', 'Contract Ended')) {

                    return false;
                };
                if (!CompareDateRange('mainContent_txtContractStrted', 'mainContent_txtContractEnded', 'Contract Started', 'Contract Ended')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtActionInfo')) {

                    return false;
                };



                if (!confirm('Are you sure you want to Submit?')) {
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

        }

    </script>
</asp:Content>
