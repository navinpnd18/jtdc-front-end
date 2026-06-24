<%--#region Page Info
//**********************************************************************************************
// File Name             : Permission_Msg.aspx
// Description           : This page is used to allow permission,send sms and email for profile edit of sales agent  
// Created by            :  Subhashree Chinaray
// Created on            :  05/12/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_Profile_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_Permission_Msg" CodeFile="Permission_Msg.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="updSubmit" runat="server">
        <ContentTemplate>
            <div class="table-responsive">
                <h4 class="modal-title" id="H1">
                    Allow Permission</h4>
                <div class="well well-sm custom_color">
                    <div class="addTable">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%">                            
                            <tr id="trAction4" runat="server">
                                <td style="width: 10%; vertical-align: top; font-weight: bolder">
                                    SMS Content
                                </td>
                                <td id="Td1" runat="server" style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td id="Td2" style="vertical-align: top;" runat="server">
                                    <asp:TextBox ID="txtSmsContent" Width="200px" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    <asp:Label ID="Label1" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                    <div class="chrtr_lmt">
                                        <span id="Span1" style="color: Red; float: left;">Maximum 162 characters are allowed.</span></div>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 10%; vertical-align: top; font-weight: bolder">
                                    Mail Content
                                </td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="vertical-align: top;">
                                    <asp:TextBox ID="txtEmailContent" runat="server" MaxLength="500" onkeyup="" Rows="3"
                                        TextMode="MultiLine" Width="200px"></asp:TextBox>
                                    <asp:Label ID="Label3" runat="server" Text="*" ForeColor="Red"></asp:Label>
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
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click" OnClientClick="return confirm('Are you sure want to cancel?');"
                                        Text="Cancel" />
                                    <asp:HiddenField ID="hdnApplicationNo" runat="server" />
                                    <asp:HiddenField ID="hdnMobileNo" runat="server" />
                                    <asp:HiddenField ID="hdnAgentEmail" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="updSubmit"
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

            $("#mainContent_txtSmsContent").bind('input propertychange', function () {
                chkMaxLength(this, 162, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtSmsContent'), 162, 'Span1');




            $("#mainContent_txtEmailContent").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtEmailContent'), 500, 'Span2');

            $('#mainContent_btnSub').on('click', function () {

                if (!BlankTextBox('mainContent_txtSmsContent', 'SMS Content')) {

                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtSmsContent')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtEmailContent', 'Mail Content')) {

                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtEmailContent')) {
                    return false;
                };
                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }

            });


        }
    </script>
</asp:Content>
