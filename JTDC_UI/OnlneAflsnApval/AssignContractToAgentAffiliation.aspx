<%--#region Page Info
//****************************************************************************************************************
// File Name             :  AssignContractToAgentAffiliation.aspx
// Description           :  This page used to Assign Contract Period for Agent Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  26/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_AssignContractToAgentAffiliation" CodeFile="AssignContractToAgentAffiliation.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Assign Contract To Sales Agent Affiliation";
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
                <h4 class="modal-title" id="H2">
                    Payment Details
                </h4>
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Amount
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder">
                                Payment Status
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblPaymentsts" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Bank Ref. No.
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblbnkRefNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                Transaction Ref. No.
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lbltrancRefNo" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Transaction Date
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblTransdate" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                &nbsp;
                            </td>
                            <td width="20%" style="width: 0%">
                                &nbsp;
                            </td>
                            <td width="20%" style="width: 5%">
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
                <h4 class="modal-title" id="H1">
                    Assign Contract</h4>
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0" width="100%">
                        <tr>
                            <td style="width: 5%; vertical-align: top; font-weight: bolder">
                                Contract From
                            </td>
                            <td style="width: 1%; vertical-align: top;">
                                :
                            </td>
                            <td style="width: 10%; vertical-align: top;">
                                <div class="input-group" style="width: 200px">
                                    <asp:TextBox ID="txtContractStrted" Style="cursor: pointer" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                    </span><span class="requireed">*</span>
                                </div>
                            </td>
                            <td style="width: 1%; vertical-align: top; font-weight: bolder">
                                &nbsp;
                            </td>
                            <td style="width: 1%; vertical-align: top">
                                &nbsp;
                            </td>
                            <td style="width: 10%">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 5%; vertical-align: top; font-weight: bolder">
                                Contract To
                            </td>
                            <td style="width: 1%; vertical-align: top;">
                                :
                            </td>
                            <td style="width: 10%; vertical-align: top;">
                                <div class="input-group" style="width: 200px">
                                    <asp:TextBox ID="txtContractEnded" Style="cursor: pointer" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                    </span><span class="requireed">*</span>
                                </div>
                            </td>
                            <td style="width: 1%; vertical-align: top; font-weight: bolder">
                            </td>
                            <td style="width: 1%; vertical-align: top">
                                &nbsp;
                            </td>
                            <td style="width: 10%">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 5%; vertical-align: top; font-weight: bolder">
                                Remark
                            </td>
                            <td style="width: 1%; vertical-align: top;">
                                :
                            </td>
                            <td style="vertical-align: top;" colspan="4">
                                <asp:TextBox ID="txtActionInfo" runat="server" MaxLength="500" onkeyup="return textedit(txtAddress);"
                                    Rows="3" TextMode="MultiLine" Width="200px"></asp:TextBox>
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
                                <asp:Button ID="btnSub" CssClass="btn btn-success btn-sm" runat="server" Text="Assign/Verify"
                                    OnClick="btnSub_Click" />
                                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click"
                                    Text="Cancel" />
                                <asp:HiddenField ID="hdnAgentEmail" runat="server" />
                                <asp:HiddenField ID="hdnAgentMob" runat="server" />
                                <asp:HiddenField ID="hdnAgentApplNo" runat="server" />
                                <asp:HiddenField ID="hdnAgentName" runat="server" />
                                <asp:HiddenField ID="hdnAgentAddrss" runat="server" />
                                <asp:HiddenField ID="hdnAgentId" Value="0" runat="server" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </ContentTemplate>
      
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

                if (!BlankTextBox('mainContent_txtContractStrted', 'Contract From')) {

                    return false;
                };
                if (!CheckLessDate('mainContent_txtContractStrted', 'Contract From')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtContractEnded', 'Contract To')) {

                    return false;
                };
                if (!CompareDateRange('mainContent_txtContractStrted', 'mainContent_txtContractEnded', 'Contract Started', 'Contract Ended')) {
                    return false;
                };


                if (!IsSpecialCharacter1stPalce('mainContent_txtActionInfo')) {

                    return false;
                };



                if (!confirm('Are you sure it is verified and want to assign contract ?')) {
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
