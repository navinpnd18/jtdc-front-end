<%--#region Page Info
//**********************************************************************************************
// File Name             : AddPickUpPointMaster.aspx
// Description           : This page add pickup point
// Created by            : Subhashree Chinaray
// Created on            :  03/10/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
                                                                                                                                 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_PICKUPPOINT
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_AddPickUpPointMaster, App_Web_addpickuppointmaster.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
  <%--  <link href="../css/bootstrap-timepicker.css" rel="stylesheet" type="text/css" />
    <script src="../js/bootstrap-timepicker.js" type="text/javascript"></script>--%>
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Add PickUp Master"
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
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <asp:UpdatePanel ID="udpFacility" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2">
                                PickUp Point</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtPickUp" CssClass="form-control" runat="server" TabIndex="1" MaxLength="100"></asp:TextBox>
                                <span class="requireed">*</span>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                    FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtPickUp"
                                    ValidChars=" .,-_">
                                </cc1:FilteredTextBoxExtender>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">
                                PickUp Time</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <div class="input-group">
                                    <asp:TextBox CssClass="form-control timePick" Style="cursor: pointer;" ID="txtPickUpTime"
                                        runat="server" TabIndex="2"></asp:TextBox>
                                    <div class="input-group-addon">
                                        <span class="glyphicon glyphicon-time"></span>
                                    </div>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12 col-lg-offset-2 col-sm-offset-2" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    OnClick="btnSubmit_Click" TabIndex="3" OnClientClick="return validate();" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="4" OnClick="btnReset_Click" OnClientClick="return Reset();" />
                                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpFacility"
            runat="server">
            <ProgressTemplate>
                <div class="divWaiting">
                    <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                    <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $('.timePick').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                            $(this).prev().focus();
                        });

            $('.input-group-addon').click(function () {
                $(this).prev('.timePick').focus();
                $(this).focusNextInputField();
            });
        }
        function validate() {
            if (!BlankTextBox('mainContent_txtPickUp', 'PickUp Point')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPickUp')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtPickUpTime', 'PickUp Time')) {
                return false;
            };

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
        function Reset() {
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
      
    </script>
</asp:Content>
