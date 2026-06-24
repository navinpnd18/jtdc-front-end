<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addVehicleDetails" CodeFile="addVehicleDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Add Vehicle Details";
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
                         <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" 
                                TabIndex="1" onselectedindexchanged="ddlCategory_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="0">--Select--</asp:ListItem> 
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                            
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" >
                            Sub-Category Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                          <asp:DropDownList ID="ddlSubCat" runat="server" CssClass="form-control" TabIndex="2">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>  
                            </asp:DropDownList>
                            <span class="requireed">*</span> 
                        </div>
                        </div>
                        <div class="form-group">  
                        <label class="col-sm-2 control-label no-padding-right" >
                            Model</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                         <asp:TextBox ID="txtModel" CssClass="form-control" runat="server" TabIndex="3" MaxLength="10"></asp:TextBox>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtModel"
                                                                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=" -.,@#$^&*()_">
                                                                        </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                            
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" >
                            Vehicle Type</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                          <asp:DropDownList ID="ddlVehiclType" runat="server" CssClass="form-control" TabIndex="4">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="1">Ac</asp:ListItem>
                                <asp:ListItem Value="2">Non-Ac</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                            
                        </div>
                        </div>
                        <div class="form-group">
                         <label class="col-sm-2 control-label no-padding-right" >
                            Seating Capacity</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                           <asp:TextBox ID="txtAccmo" CssClass="form-control" runat="server" TabIndex="5" MaxLength="2"></asp:TextBox>
                           <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtAccmo"
                                                                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=" ">
                                                                        </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                            
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" >
                             Fuel Type</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                         <asp:DropDownList ID="ddlFuleType" runat="server" CssClass="form-control" TabIndex="6">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="1">Diesel</asp:ListItem>
                                <asp:ListItem Value="2">LPG</asp:ListItem>
                                <asp:ListItem Value="3">Petrol</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                            
                        </div>
                        </div>
                        <div class="form-group">
                 <label class="col-sm-2 control-label no-padding-right" >
                            Upload Photo</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                          <asp:FileUpload ID="FleUpLdVertualTour" runat="server" onChange="return previewFile();" TabIndex="7" CssClass="form-control"/>
                        <asp:HiddenField ID="hdnImage" runat="server" Value="0"/>
                        <div id="dvPreview" runat="server">
                            <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" />
                        </div><span class="requireed">*</span>
                           
                            <asp:Label ID="Label1" runat="server" Text="( Upload Only jpg, jpeg or png files & file size must be within 15 MB )"
                                ForeColor="Red"></asp:Label> 
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" >
                             Description</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                         <asp:TextBox ID="txtDesc" CssClass="form-control" runat="server" TextMode="MultiLine" TabIndex="8"
                                Rows="3" MaxLength="500"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtDesc"
                                                                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=" ,/.-">
                                                                        </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span> <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">
                                                                        Maximum 500 characters are allowed.</span></div>
                            
                        </div>
                        </div>
                <div class="form-group">
                <asp:UpdatePanel runat="server" ID="udpButton">
                <ContentTemplate>
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="9" onclick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="10" onclick="btnReset_Click" />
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

          
            if ($("#mainContent_hdnImage").val() == "0") {

                $("#mainContent_dvPreview").hide();

            }

            else {

                $("#mainContent_dvPreview").show();
            }


        });


     
        function pageLoad() {
            //$("#mainContent_dvPreview").hide();

            if ($("#mainContent_hdnImage").val() == "0") {

                $("#mainContent_dvPreview").hide();

            }

            else {

                $("#mainContent_dvPreview").show();
            }


            $("#mainContent_txtDesc").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDesc'), 500, 'Span2');

            $("#mainContent_btnReset").click(function (e) {

                return ResetConfirm();
            });
            $("#mainContent_btnSubmit").click(function (e) {

                if (!ValidateDropdown('mainContent_ddlCategory', 'Category Name')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlSubCat', 'Sub-Category Name')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtModel', 'Model')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtModel')) {
                    return false;
                };
                //            if (!MinimumLengthValidation('mainContent_txtModel', 3)) {
                //                return false;
                //            }
                if (!ValidateDropdown('mainContent_ddlVehiclType', 'Vehicle Type')) {
                    return false;
                };

                //            if (!MinimumLengthValidation('mainContent_txtVehiclNo', 3)) {
                //                return false;
                //            }
                if (!BlankTextBox('mainContent_txtAccmo', 'Seating Capacity')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtAccmo')) {
                    return false;
                };
              
                if (!ValidateDropdown('mainContent_ddlFuleType', 'Fuel Type')) {
                    return false;
                };
                if (document.getElementById('mainContent_hdnImage').value == "0") {
                    if ($('#mainContent_FleUpLdVertualTour').get(0).files.length == 0) {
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
                return Confirm();
            });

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
        function checkForFileType1(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['pdf', 'doc', 'docx'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose pdf,doc,docx file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }

        function chkFileSize(id, sizeInKb, sizeInMb, type) {
            var message = '';
            if (type == 1) {
                message = 'File size exceeds ' + sizeInKb + 'KB.';

                var fileSize_inKB = Math.round(($("#" + id)[0].files[0].size / 1024));

                if (fileSize_inKB > sizeInKb) {


                    alert(message);
                    $("#" + id).val('');
                    $("#" + id).focus();
                    //scrollToPosition(id);
                    return false;
                }

                else 
                {
                    return true;
                }




            }
            else
            
             {

                
                 message = 'File size exceeds ' + sizeInMb + 'MB.';
                
                 var fileSize_inMB = Math.round(($("#" + id)[0].files[0].size / (1024*1024)));

               

                 if (fileSize_inMB > sizeInMb) {


                     alert(message);
                     $("#" + id).val('');
                     $("#" + id).focus();
                     //scrollToPosition(id);
                     return false;

                 }
                 else 
                 {
                     return true;
                 }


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

                    if (!chkFileSize('mainContent_FleUpLdVertualTour', 1, 15, 2)) {
                      
                        return false;

                    }
                    reader.onloadend = function () {
                        preview.src = reader.result;
                    }

                    if (file) {

                        $("#mainContent_dvPreview").show();

                        reader.readAsDataURL(file);

                    }
                    else
                      {

                         
                        $("#mainContent_dvPreview").hide();
                        //preview.src = "";
                    }
                }
                else {
                    $("#mainContent_dvPreview").hide();
                    //preview.src = "";
                }
            }
            else if (Type == '2') {
                $("#mainContent_dvPreview").hide();
                //preview.src = "";
                return checkForFileType1(FuControl);
            }
            else {
                $("#mainContent_dvPreview").hide();
                //preview.src = "";
                return checkForFileType1(FuControl);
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

        
    </script>
</asp:Content>
