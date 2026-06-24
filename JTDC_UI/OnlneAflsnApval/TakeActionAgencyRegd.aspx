<%--#region Page Info
//**********************************************************************************************
// File Name             : TakeActionAgencyRegd.aspx
// Description           : This page approves/rejects Verified Order
// Created by            :  Subhashree Chinaray
// Created on            :  02/01/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_TakeActionAgencyRegd" CodeFile="TakeActionAgencyRegd.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
 <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="updSubmit" runat="server">
        <ContentTemplate>
            <div class="table-responsive">
                <h4 class="modal-title" id="H1">
                    Take Action</h4>
                <div class="well well-sm custom_color">
                    <div class="addTable">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                            <tr id="trAction2" runat="server">
                                <td style="width: 10%; vertical-align: top; font-weight: bolder">
                                    Contract From
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="width: 5%; vertical-align: top;">
                                    <div class="input-group" style="width: 200px">
                                        <asp:TextBox ID="txtContractStrted" runat="server" TabIndex="1" Style="cursor: pointer"
                                            CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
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
                                <td style="width: 50%">
                                </td>
                            </tr>
                            <tr id="tr1" runat="server">
                                <td style="width: 5%; vertical-align: top; font-weight: bolder">
                                    Contract To
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="width: 5%; vertical-align: top;">
                                    <div class="input-group" style="width: 200px">
                                        <asp:TextBox ID="txtContractEnded" runat="server" TabIndex="2" Style="cursor: pointer"
                                            CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                        </span><span class="requireed">*</span>
                                    </div>
                                </td>
                                <td style="width: 1%; vertical-align: top; font-weight: bolder">
                                </td>
                                <td style="width: 1%; vertical-align: top">
                                    &nbsp;
                                </td>
                                <td style="width: 5%">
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
                                    <asp:TextBox ID="txtActionInfo" runat="server" MaxLength="500" Rows="3" TextMode="MultiLine"
                                        Width="200px"></asp:TextBox>
                                    <cc1:filteredtextboxextender id="FilteredTextBoxExtender11" runat="server" enabled="True"
                                        filtertype="LowercaseLetters,UppercaseLetters,Custom,Numbers" targetcontrolid="txtActionInfo"
                                        validchars=" .-,\/()">
                    </cc1:filteredtextboxextender>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: left;">Maximum 500 characters are allowed.</span></div>
                                </td>
                            </tr>
                        </table>
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnSub" CssClass="btn btn-success btn-sm" runat="server" TabIndex="3"
                                        Text="Approve" OnClick="btnSub_Click" />
                                    <asp:Button ID="btnReject" runat="server" CssClass="btn btn-danger btn-sm" TabIndex="4"
                                        Text="Reject" OnClick="btnReject_Click" />
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" TabIndex="5"
                                        OnClick="btnCancel_Click" Text="Cancel" />
                                    <asp:HiddenField ID="hdnintAgencyId" runat="server" Value="0" />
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

        $('document').ready(function () {

            $('.dateAddon').click(function () {
                $(this).prev('.date-picker').focus();
            });


        });

        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });


            $("#mainContent_txtActionInfo").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtActionInfo'), 500, 'Span2');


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



                if (!confirm('Are you sure you want to Approve?')) {
                    return false;
                }
                else {
                    return true;
                }

            });
            $('#mainContent_btnReject').on('click', function () {


                if (!BlankTextBox('mainContent_txtActionInfo', 'Remark')) {

                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtActionInfo')) {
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

        }

    </script>
</asp:Content>
