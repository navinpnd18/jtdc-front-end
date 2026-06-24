<%--#region Page Info
//***************************************************************************************************************
// File Name             : RefundSalesAgent.aspx
// Description           : This page is used to refund sales agent security
// Created by            :  Subhashree Chinaray
// Created on            :  06/02/2018
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  [USP_JTDC_AFF_MANAGE_AGENT_Profile_AFFILIATION]
// ***************************************************************************************************************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_RefundSalesAgent" CodeFile="RefundSalesAgent.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Refund Sales Agent Security";
        backMe = true;
        indicate = true;   
    </script>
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
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Application No.
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblApplId" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Sales Agent Name
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblSalesAgent" runat="server" Text=""></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Contract From
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblContractFrom" runat="server" Text=""></asp:Label></div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Contract To
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblContractTo" runat="server" Text=""></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Refund Amount
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblRefAmt" runat="server" Text=""></asp:Label></div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            
                        </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                                Mode of Refund</label>
                            <div class="col-lg-3 col-sm-4">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rdbModPymnt" TabIndex="24" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="true" OnSelectedIndexChanged="rdbModPymnt_SelectedIndexChanged">
                                    <asp:ListItem Value="1" Text="&nbsp;Cash&nbsp" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="&nbsp;Cheque&nbsp"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="&nbsp;DD&nbsp"></asp:ListItem>
                                </asp:RadioButtonList>
                               <%--  <span class="requireed">*</span>--%>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <div class="form-group" runat="server" id="trIssueDt">
                            <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                                Issue Date</label>
                            <div class="col-lg-3 col-sm-4">
                                <span class="colon">:</span>
                                <div class="input-group">
                                    <asp:TextBox ID="txtIssueDate" TabIndex="25" runat="server" Style="cursor: pointer;"
                                        CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div><span class="requireed">*</span>
                                <div class="clearfix">
                                </div>
                            </div>
                        </div>
                        <div class="form-group" id="trChqDDNo" runat="server">
                            <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                                Cheque/DD No.</label>
                            <div class="col-lg-3 col-sm-4">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtChqDDNo" runat="server" TabIndex="26" CssClass="form-control"
                                    MaxLength="6"></asp:TextBox><span class="requireed">*</span>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                    FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <div class="clearfix">
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                                Remarks
                            </label>
                            <div class="col-lg-6 col-sm-9">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtRemark" runat="server" CssClass="form-control" MaxLength="500"
                                    Rows="5" TextMode="MultiLine"></asp:TextBox>
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-3 col-lg-offset-2 col-sm-offset-3">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click"
                                    Text="Cancel" />
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
        </Triggers>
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
    <script type="text/javascript" language="javascript">

        function pageLoad() {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $("#mainContent_txtRemark").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemark'), 500, 'Span2');

            $("#mainContent_btnSubmit").click(function (e) {
                if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "1") {
                    if (!BlankTextBox('<%=txtIssueDate.ClientID%>', 'Issue Date')) {
                        return false;
                    }
                    if (!CheckGreaterDate('<%=txtIssueDate.ClientID%>', 'Issue Date')) {
                        return false;
                    }
                    if (!BlankTextBox('<%=txtChqDDNo.ClientID%>', 'Cheque/DD No.')) {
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
                if (!BlankTextBox('mainContent_txtRemark', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRemark')) {
                    return false;
                };

               


                if (!confirm('Are you sure you want to refund ?')) {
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



        Sys.Application.add_load(function () {



        });
    </script>
</asp:Content>
