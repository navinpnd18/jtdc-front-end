<%--#region Page Info
//**********************************************************************************************
// File Name             : AddTourCategory.aspx
// Description           : This page is for ADD AND UPDATE TOUR CATEGORY
// Created by            :  Subhashree Chinaray
// Created on            :  20/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_CATEGORY
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_AddTourCategory, App_Web_addtourcategory.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Add Tour Category";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel runat="server" ID="udpButton">
        <ContentTemplate>
            <div class="table-responsive">
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Enter Category Name (In English)</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtCategoryE" CssClass="form-control" runat="server" TabIndex="1"
                                    MaxLength="200"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtCategoryE"
                                    FilterType="Custom,LowercaseLetters,UppercaseLetters"  Enabled="True" FilterMode="ValidChars"  ValidChars=" -./">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right">
                                Enter Category Name (In Hindi)</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtCategoryH" CssClass="form-control" runat="server" TabIndex="2"
                                    MaxLength="200"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCategoryH"
                                    FilterType="Custom,Numbers" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Enter Snippet (In English)</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtSniptE" CssClass="form-control" runat="server" TextMode="MultiLine"
                                    TabIndex="4" MaxLength="2500"></asp:TextBox>
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <span id="Span1" style="color: Red; float: right;">Maximum 2500 characters are allowed.</span>
                                </div>
                            </div>
                            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right">
                                Enter Snippet (In Hindi)</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtSniptH" CssClass="form-control" runat="server" TextMode="MultiLine"
                                    TabIndex="3" MaxLength="2500"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtSniptH"
                                    FilterType="Custom,Numbers" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <span id="Span3" style="color: Red; float: right;">Maximum 2500 characters are allowed.</span>
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-2">
                                Enter Sequence No.</label>
                            <div class="col-md-4 col-sm-4">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtSeqNo" CssClass="form-control" runat="server" TabIndex="5" MaxLength="2"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtSeqNo"
                                    FilterType="Numbers" Enabled="True">
                                </cc1:FilteredTextBoxExtender>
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
            $("#mainContent_txtSniptE").bind('input propertychange', function () {
                chkMaxLength(this, 2500, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtSniptE'), 2500, 'Span2');


            $("#mainContent_txtSniptH").bind('input propertychange', function () {
                chkMaxLength(this, 2500, 'Span3');
            });
            chkMaxLength(document.getElementById('mainContent_txtSniptH'), 2500, 'Span2');


        }

        Sys.Application.add_load(function () {

            $("#mainContent_btnReset").click(function (e) {

                ResetConfirm();

            });

            $("#mainContent_btnSubmit").click(function (e) {

                if (!BlankTextBox('mainContent_txtCategoryE', 'Category Name (In English)')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtCategoryE')) {
                    return false;
                };


                if (!BlankTextBox('mainContent_txtCategoryH', 'Category Name (In Hindi)')) {
                    return false;
                };
                //                                    if (!IsSpecialCharacter1stPalce('mainContent_txtCategoryH')) {
                //                                        return false;
                //                                    };


                if (!BlankTextBox('mainContent_txtSniptE', 'Enter Snippet (In English)')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtSniptE')) {
                    return false;
                };


                if (!BlankTextBox('mainContent_txtSniptH', 'Enter Snippet (In Hindi)')) {
                    return false;
                };
                //                                    if (!IsSpecialCharacter1stPalce('mainContent_txtSniptH')) {
                //                                        return false;
                //                                    };

                if (!BlankTextBox('mainContent_txtSeqNo', 'Enter Sequence No.')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtSeqNo')) {
                    return false;
                };

                if ($('#mainContent_txtSeqNo').val() == '0') {

                    alert('Enter Sequence No. can not be ' + $('#mainContent_txtSeqNo').val() + ' ');
                    $('#txtSeqNo').focus();
                    return false;
                }

                return Confirm();
            });

        });
    </script>
</asp:Content>
