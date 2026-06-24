<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="UploadPackage" CodeFile="UploadPackage.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Upload Package" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2">
                        Hotel Name</label>
                    <div class="col-sm-2">
                        <asp:DropDownList ID="DDHotelnm" runat="server" CssClass="form-control" TabIndex="5">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                            <asp:ListItem Value="1">Hotel Ratan Vihar, Dhanbad</asp:ListItem>
                            <asp:ListItem Value="2">Hotel Basuki Vihar, Dumka</asp:ListItem>
                            <asp:ListItem Value="3">Tourist Complex, Urwan</asp:ListItem>
                            <asp:ListItem Value="4">Hotel Prabhat Vihar, Netrahat</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        Package Title</label>
                    <div class="col-sm-2">
                        <asp:TextBox ID="txtPkgTtl" CssClass="form-control" runat="server" TabIndex="6" MaxLength="10"></asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2">
                        Room Type</label>
                    <div class="col-sm-2">
                        <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" TabIndex="5">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">AC Delux</asp:ListItem>
                            <asp:ListItem Value="2">Single AC</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        No. of Days</label>
                    <div class="col-sm-2">
                        <asp:TextBox ID="txtNodays" CssClass="form-control" runat="server" TabIndex="6" MaxLength="2"></asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtNodays" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <label class="col-sm-2">
                        No. of Nights</label>
                    <div class="col-sm-2">
                        <asp:TextBox ID="txtNoNights" CssClass="form-control" runat="server" TabIndex="6"
                            MaxLength="2"></asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtNoNights" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Validity From</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtValfm" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right">
                        Validity Upto</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtValUpto" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        Single Accommodation Rate</label>
                    <div class="col-sm-2">
                        <asp:TextBox ID="txtSngAcmRt" CssClass="form-control" runat="server" TabIndex="6"
                            MaxLength="4"></asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtSngAcmRt" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <label class="col-sm-2">
                        Double Accommodation Rate</label>
                    <div class="col-sm-2">
                        <asp:TextBox ID="txtDblAcmRt" CssClass="form-control" runat="server" TabIndex="6"
                            MaxLength="4"></asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtDblAcmRt" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        Extra Person Rate</label>
                    <div class="col-sm-2">
                        <asp:TextBox ID="txtExPsnRt" CssClass="form-control" runat="server" TabIndex="6"
                            MaxLength="4"></asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtExPsnRt" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                </div>
                <h4 class="sml_hdng">
                    Package Information</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <div class="col-sm-12">
                            <CKEditor:CKEditorControl ID="CKEditor1" BasePath="../ckeditor/" runat="server">
                            </CKEditor:CKEditorControl>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            OnClientClick="return addMoreValidate();" TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {

        });

        $("#mainContent_btnSubmit").click(function (e) {

            if (!ValidateDropdown('mainContent_DDHotelnm', 'Hotel Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtPkgTtl', 'Package Title')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPkgTtl')) {
                return false;
            };

            if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtNodays', 'No. of Days')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtNodays')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtNoNights', 'No. of Nights')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtNoNights')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtSngAcmRt', 'Single Accomodation Rate')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtSngAcmRt')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtDblAcmRt', 'Double Accomodation Rate')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtDblAcmRt')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtExPsnRt', 'Extra Person Rate')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtExPsnRt')) {
                return false;
            };
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        });

        
    </script>
</asp:Content>
