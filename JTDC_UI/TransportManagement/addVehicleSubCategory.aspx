<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addVehicleSubCategory" CodeFile="addVehicleSubCategory.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<script type="text/javascript" language="javascript">
    MasterTitle = "Add Sub Category";
    indicate = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
            <div class="table-responsive">
              <div class="addTable">
              <div class="form-horizontal">
               <div class="form-group">
                 <label class="col-sm-2 control-label no-padding-right" >
                            Category Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                          <asp:DropDownList ID="ddlVecleCategory" runat="server" CssClass="form-control" TabIndex="1">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                      </asp:DropDownList>
                            <span class="requireed">*</span>
                            
                        </div>
                        </div>
                         <div class="form-group">
                 <label class="col-sm-2 control-label no-padding-right" >
                            Sub-Category Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                          <asp:TextBox ID="txtSubCat" CssClass="form-control" runat="server" TabIndex="2" MaxLength="50"></asp:TextBox>
                          <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtSubCat"
                                                                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=" ">
                                                                        </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                            
                        </div>
                        </div>

                        <div class="form-group">
                         <label class="col-sm-2 control-label no-padding-right" >
                            Upload Photo</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                          <asp:FileUpload ID="FleUpLdVertualTour" runat="server" onChange="return previewFile();" TabIndex="3" CssClass="form-control"/>
                        <asp:HiddenField ID="hdnImage" runat="server" Value="0"/>
                        <div id="dvPreview" runat="server">
                            <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" />
                        </div><span class="requireed">*</span>
                           
                            <asp:Label ID="Label1" runat="server" Text="( Upload Only jpg, jpeg or png files & file size must be within 15 MB )"
                                ForeColor="Red"></asp:Label> 
                        </div>
                        </div>
                           <div class="form-group">
                 <label class="col-sm-2 control-label no-padding-right" >
                            Description</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                          <asp:TextBox ID="txtDesc" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" TabIndex="4"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtDesc"
                                                                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=" .,-/">
                                                                        </cc1:FilteredTextBoxExtender>
                    <span class="requireed"> *</span>
                     <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">
                                                                        Maximum 500 characters are allowed.</span></div>
                            
                        </div>
                        </div>

              <div class="form-group">
               <asp:UpdatePanel runat="server" ID="udpButton">
                <ContentTemplate>
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" TabIndex="5" onclick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" onclick="btnReset_Click"
                            TabIndex="6" />
                            <asp:HiddenField ID="hdnId" runat="server" Value="0"/>
                    </div>
                      </ContentTemplate>
                    <Triggers>
                     <asp:PostBackTrigger ControlID="btnSubmit" />
                    </Triggers>
                    </asp:UpdatePanel>
                </div>
                </div>
            </div>
            </div>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("#mainContent_dvPreview").hide();
        });

        function pageLoad() {
            $("#mainContent_dvPreview").hide();
            $("#mainContent_txtDesc").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDesc'), 500, 'Span2');

            $("#mainContent_btnReset").click(function (e) {

                return ResetConfirm();

            });
        }
        function checkForFileType(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['jpg', 'png', 'jpeg'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose jpg,png,jpeg file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }
        function previewFile() {

            var Type = 1;
            var preview = document.querySelector('#<%=imgUpload.ClientID %>');
            var file = document.querySelector('#<%=FleUpLdVertualTour.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=FleUpLdVertualTour.ClientID %>');
            var reader = new FileReader();
            if (Type == '1') {
                if (checkForFileType(FuControl)) {
                    reader.onloadend = function () {
                        preview.src = reader.result;
                    }

                    if (file) {
                        $("#mainContent_dvPreview").show();
                        reader.readAsDataURL(file);
                    } else {
                        $("#mainContent_dvPreview").hide();
                        //preview.src = "";
                    }
                }
                else {
                    $("#mainContent_dvPreview").hide();
                    //preview.src = "";
                }
            }
//            else {
//                $("#mainContent_dvPreview").hide();
//                //preview.src = "";
//                return checkForFileType1(FuControl);
//            }
        }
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
        $("#mainContent_btnSubmit").click(function (e) {
       
            if (!ValidateDropdown('mainContent_ddlVecleCategory', 'Category Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtSubCat', 'Sub-Category Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtSubCat')) {
                return false;
            };
           
            if (!MinimumLengthValidation('mainContent_txtSubCat', 3)) {
                return false;
            }
            if (document.getElementById('mainContent_hdnImage').value == "0") {
                if ($('#mainContent_FleUpLdVertualTour').get(0).files.length === 0) {
                    alert("Please Upload a File");
                    $('#mainContent_FleUpLdVertualTour').focus();
                    return false;
                }
            }
            if (!BlankTextBox('mainContent_txtDesc', 'Description')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtDesc')) {
                return false;
            };
            if (!MinimumLengthValidation('mainContent_txtDesc', 3)) {
                return false;
            }
            return Confirm();
        });
</script>
</asp:Content>
