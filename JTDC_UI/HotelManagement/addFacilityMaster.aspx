<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addFacilityMaster" CodeFile="addFacilityMaster.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Facility Master"
    </script>
    <style type="text/css">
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
    <asp:UpdatePanel ID="udpFacility" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2">
                        Facility Title</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtFaciTitle" CssClass="form-control" runat="server" TabIndex="1" MaxLength="50"></asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                            FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtFaciTitle"
                            ValidChars=" .,">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        Facility Description</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox runat="server" CssClass="form-control" ID="txtFacilityDesc" MaxLength="400"
                            TextMode="Multiline" Rows="6" TabIndex="2">
                        </asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                            FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtFacilityDesc"
                            ValidChars=" .,-">
                        </cc1:FilteredTextBoxExtender>
                        <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                        <asp:HiddenField ID="hdnRemainChar" runat="server" />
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
            $("#mainContent_txtFacilityDesc").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtFacilityDesc'), 400, 'Span2');
        }
        function validate() {
            if (!BlankTextBox('mainContent_txtFaciTitle', 'Facility Title')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtFaciTitle')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtFacilityDesc', 'Facility Description')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtFacilityDesc')) {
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
