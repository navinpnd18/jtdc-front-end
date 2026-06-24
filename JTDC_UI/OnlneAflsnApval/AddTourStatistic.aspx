<%--#region Page Info
//**********************************************************************************************
// File Name             : AddTourStatistic.aspx
// Description           : This page is for Adding Tourist Statistic 
// Created by            :  Subhashree Chinaray
// Created on            :  23/01/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Tour_Statistic
// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_AddTourStatistic" CodeFile="AddTourStatistic.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Add Tourism Statistic";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
<asp:UpdatePanel runat="server" ID="udpButton">
        <ContentTemplate>
            <div class="table-responsive">
                <div class="addTable">
                    <div class="form-horizontal">
                    <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Month</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlMnth" TabIndex="1" class="form-control" runat="server">
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                               
                            </div>
                            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right">
                                Year</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlYr" TabIndex="2" class="form-control" runat="server">
                                </asp:DropDownList>
                               
                                <span class="requireed">*</span>
                              
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Domestic Visitor</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtDomestic" TabIndex="3" CssClass="form-control" runat="server" 
                                    MaxLength="5"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtDomestic"
                                    FilterType="Numbers"  Enabled="True" FilterMode="ValidChars"  >
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right">
                                International Visitor</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtinter" TabIndex="4" CssClass="form-control" runat="server" 
                                    MaxLength="5"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtinter"
                                    FilterType="Numbers"  Enabled="True" FilterMode="ValidChars"  >
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        
                       
                        <div class="form-group">
                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit"  CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    TabIndex="5" OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="6" OnClick="btnReset_Click" />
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
            $("#mainContent_btnReset").click(function (e) {

                ResetConfirm();

            });
            $("#mainContent_btnSubmit").click(function (e) {

                if (!ValidateDropdown('mainContent_ddlMnth', 'Month')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlYr', 'Year')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDomestic', 'Domestic Visitor')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDomestic')) {
                    return false;
                };


                if (!BlankTextBox('mainContent_txtinter', 'International Visitor')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtinter')) {
                    return false;
                };


                return Confirm();
            });


        }

      
    </script>
</asp:Content>

