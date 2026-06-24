<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="UploadPhotoVideo, App_Web_uploadphotovideo.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Upload Tour Package Photo/Video";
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
<asp:Content ID="Content2"   ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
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
                                Select Tour Type</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddltourtype" runat="server" CssClass="form-control" TabIndex="1"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddltourtype_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="2">Local SightSeeing</asp:ListItem>
                                    <asp:ListItem Value="1">Tour Package</asp:ListItem>
                                    
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                TourPackage Name</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlTourPackage" runat="server" CssClass="form-control" TabIndex="1">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group DocType" id="dvDocType" runat="server">
                            <label class="col-lg-2 col-sm-2">
                                Document Type</label>
                            <div class="col-md-3 col-sm-4">
                                <asp:DropDownList ID="ddlDocumentType" runat="server" CssClass="form-control" TabIndex="2"   onChange="return TourTypeVisible();">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                    <asp:ListItem Value="1">Photo</asp:ListItem>
                                    <asp:ListItem Value="2">Video</asp:ListItem>
                                  <%--  <asp:ListItem Value="3">Virtual Tour</asp:ListItem>--%>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-2">
                                Upload</label>
                            <div class="col-md-3 col-sm-4">
                                <asp:FileUpload ID="FleUpLdVertualTour" runat="server" onChange="return previewFile();"
                                    CssClass="form-control" TabIndex="4" />
                                <asp:HiddenField ID="hdnImage" runat="server" />
                                <div id="dvPreview" runat="server">
                                <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" />
                                </div>
                                <%--<div id="dvPreview" runat="server">
                            <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" />
                        </div>--%>
                                <span class="requireed">*</span>
                                <%--<asp:Label ID="Label1" runat="server" Text="( Upload Only jpg,jpeg,gif,png files .)"
                                    ForeColor="Red"></asp:Label>--%>
                            </div>
                        </div>
                        <div class="form-group ImgDefault">
                            <label class="col-lg-2 col-sm-2">
                                Set default</label>
                            <div class="col-md-3 col-sm-4">
                                <span class="colon">:</span>
                                <asp:CheckBox ID="chkdefalt" runat="server" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Description</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtDesc" CssClass="form-control" runat="server" TextMode="MultiLine"
                                    TabIndex="5" Rows="3" MaxLength="500"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtDesc"
                                    FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                    FilterMode="ValidChars" ValidChars=" ,/.-">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span>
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
        function checkForFileType(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['jpg', 'jpeg', 'gif', 'png'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose jpg,jpeg,gif,png file format!!!");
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
            var fileExtension = ['webm', 'mkv', 'flv', 'mp4'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose webm,mkv,flv,mp4 file format!!!");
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
            }
            else {
                message = 'File size exceeds ' + sizeInMb + 'MB.';
            }
            var fileSize_inKB = Math.round(($("#" + id)[0].files[0].size / 1024));
            if (fileSize_inKB > sizeInKb) {
                alert(message);
                //scrollToPosition(id);
                return false;
            } else {
                return true;
            }
        }


        function previewFile() {
           

            var Type = $('select#mainContent_ddlDocumentType option:selected').val();
            var preview = document.querySelector('#<%=imgUpload.ClientID %>');
            var file = document.querySelector('#<%=FleUpLdVertualTour.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=FleUpLdVertualTour.ClientID %>');
            var reader = new FileReader();
            if (Type == '1') {
              
                if (checkForFileType(FuControl)) {
                   
//                    if (!chkFileSize('mainContent_FleUpLdVertualTour', 30, 10, 1)) {
//                        return false;

//                    }
                    reader.onloadend = function () {
                     
                        preview.src = reader.result;
                    }

                    if (file) {
                       
                        reader.readAsDataURL(file);
                    } else {
//                        preview.src = "";
                    }
                }
                else {
//                    preview.src = "";
                }
            }
            else if (Type == '2') {
                //preview.src = "";
                return checkForFileType1(FuControl);
            }
            else if (Type == '3') {
                //preview.src = "";
                return checkForFileType1(FuControl);
            }
            else {
                //preview.src = "";
                return checkForFileType(FuControl);
            }
        }



        function TourTypeVisible() {
            debugger;
            var DocType = $('select#mainContent_ddlDocumentType option:selected').val();
           
            if (DocType == 1) {
                $("#mainContent_dvPreview").show();
                $(".ImgDefault").show();
            }
            else {
                $("#mainContent_dvPreview").hide();
                $(".ImgDefault").hide();
            }
        }
        function pageLoad() {
            $("#mainContent_txtDesc").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDesc'), 500, 'Span2');

            TourTypeVisible();
        }

        Sys.Application.add_load(function () {

            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddltourtype', 'Select Tour Type')) {
                    return false;
                };
                debugger;

                if (!ValidateDropdown('mainContent_ddlTourPackage', 'TourPackage Name')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlDocumentType', 'Document Type')) {
                    return false;
                };


                if (document.getElementById('mainContent_hdnImage').value == "") {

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

                return Confirm();
            });


            $("#mainContent_btnReset").click(function (e) {

                return ResetConfirm();

            });




        });
    </script>
</asp:Content>
