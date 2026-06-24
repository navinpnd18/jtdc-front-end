<%--
#region Page Info
//**********************************************************************************************
// File Name             : AddTransportDriver.aspx
// Description           : This page add Category
// Created by            :  Subhashree Chinaray
// Created on            :  01/09/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TransportManagement_AddTransportDriver" CodeFile="AddTransportDriver.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Add Driver";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Driver Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtDriverNm" CssClass="form-control" runat="server" TabIndex="1"
                            MaxLength="50"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtDriverNm"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters " Enabled="True" FilterMode="ValidChars"
                            ValidChars=" .-/">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Mobile No</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtMobile" CssClass="form-control" runat="server" TabIndex="1" MaxLength="10"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMobile"
                            FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Vehicle No</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtVehicleNo" CssClass="form-control"  runat="server" TabIndex="1"
                            MaxLength="10"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtVehicleNo"
                            FilterType="UppercaseLetters, LowercaseLetters,Numbers" Enabled="True" FilterMode="ValidChars"
                            ValidChars=" ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="3" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="4" OnClick="btnReset_Click" />
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
    </div>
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

        $("#mainContent_btnSubmit").click(function (e) {

            if (!BlankTextBox('mainContent_txtDriverNm', 'Driver Name')) {
                return false;
            };

            if (!IsSpecialCharacter1stPalce('mainContent_txtDriverNm')) {
                return false;
            };
            if (!MinimumLengthValidation('mainContent_txtDriverNm', 3)) {
                return false;
            }
            if (!BlankTextBox('mainContent_txtMobile', 'Mobile')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtMobile')) {
                return false;
            };
            if (!MinimumLengthValidation('mainContent_txtMobile', 10)) {
                return false;
            }
            if (!BlankTextBox('mainContent_txtVehicleNo', 'Mobile')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtVehicleNo')) {
                return false;
            };
            if (!MinimumLengthValidation('mainContent_txtVehicleNo', 8)) {
                return false;
            }
            return Confirm();
        });
    </script>
</asp:Content>
