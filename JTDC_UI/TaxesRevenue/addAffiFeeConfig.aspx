<%--#region Page Info
//**********************************************************************************************
// File Name             : addAffiFeeConfig.aspx
// Description           : This page add Affiliation Fee Configuration
// Created by            :  Subhashree Chinaray
// Created on            :  07/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_Aff_ManageAffFeeConfig]
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TaxesRevenue_addAffiFeeConfig" CodeFile="addAffiFeeConfig.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Configure Affiliation Fee";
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
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpButton"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel runat="server" ID="udpButton">
        <ContentTemplate>
            <div class="table-responsive">
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Select Affiliation</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlAffil" runat="server" CssClass="form-control" TabIndex="1"
                                    AutoPostBack="True" >
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Effective From</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <div class="input-group" >
                                    <asp:TextBox ID="txtEffectFrm" runat="server" style="cursor:pointer" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                    </span>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group DocType" id="dvDocType" runat="server">
                            <label class="col-lg-2 col-sm-2">
                                Affiliation Fee</label>
                            <div class="col-md-3 col-sm-3">
                            <span class="colon">:</span>
                                <asp:TextBox ID="txtPayable" MaxLength="16" CssClass="form-control" runat="server"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtPayable"
                                    FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    TabIndex="6" OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="7" OnClick="btnReset_Click" />
                                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnCID" runat="server" Value="0" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript" language="javascript">


        function Confirm() {
            if (document.getElementById('mainContent_hdnId').value == "0") {
                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if (document.getElementById('mainContent_hdnId').value != "0") {
                if (!confirm('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        }

        function ResetConfirm() {
            if (document.getElementById('mainContent_hdnId').value == "0") {
                if (!confirm('Are you sure you want to Reset?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if (document.getElementById('mainContent_hdnId').value != "0") {
                if (!confirm('Are you sure you want to Cancel?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        }
     

        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            $("#mainContent_txtPayable").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });

            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlAffil', 'Select Affiliation')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtEffectFrm', 'Effective From')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtEffectFrm')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtEffectFrm', 'Effective From')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPayable', 'Affiliation Fee')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPayable')) {
                    return false;
                };
                return Confirm();
            });


            $("#mainContent_btnReset").click(function (e) {

                return ResetConfirm();

            });

        }

       
    </script>
</asp:Content>
