<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="UploadDocument" CodeFile="UploadDocument.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Upload Document";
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
                    <label class="col-sm-2 control-label no-padding-right">
                        Transporter Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlTransport" runat="server" CssClass="form-control" TabIndex="1">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group DocType" id="dvDocType" runat="server">
                    <label class="col-lg-2 col-sm-2">
                        Document Type</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:DropDownList ID="ddlDocumentType" runat="server" CssClass="form-control" TabIndex="2">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                             <asp:ListItem Value="4">Additional Document</asp:ListItem>
                             <asp:ListItem Value="3">Labour License</asp:ListItem>
                              <asp:ListItem Value="2">PAN Card</asp:ListItem>
                            <asp:ListItem Value="1">Service Tax</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        Document No</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:TextBox ID="txtDocNo" CssClass="form-control" runat="server" TabIndex="3" MaxLength="10"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtDocNo"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        Upload</label>
                    <div class="col-md-3 col-sm-4">
                     
                        <asp:FileUpload ID="FleUpLdVertualTour" runat="server" onChange="return previewFile();" CssClass="form-control" TabIndex="4"/>
                       
                        <asp:Label ID="lblFileNm" runat="server" Visible="false" Text="Label"></asp:Label>
                        <br />
                        <asp:HiddenField ID="hdnImage" runat="server" />
                        <%--<div id="dvPreview" runat="server">
                            <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" />
                        </div>--%>
                        <span class="requireed">*</span>
                         <asp:Label ID="Label1" runat="server" Text="( Upload Only pdf,doc,docx files & file size must be within 15 MB )"
                                ForeColor="Red"></asp:Label>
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
                        <div class="form-group">
                         <asp:UpdatePanel runat="server" ID="udpButton">
                         <ContentTemplate>
                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    TabIndex="6" OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="7" OnClick="btnReset_Click" />
                                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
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
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {

        });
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
            if (type == 1)
             {
                message = 'File size exceeds ' + sizeInKb + 'KB.';

                var fileSize_inKB = Math.round(($("#" + id)[0].files[0].size / 1024));
                if (fileSize_inKB > sizeInKb)
                 {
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
              
                if (fileSize_inMB > sizeInMb)
                 {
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
            debugger;
            var Type = 2;
            var file = document.querySelector('#<%=FleUpLdVertualTour.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=FleUpLdVertualTour.ClientID %>');
            var reader = new FileReader();
            if (Type == '1') {
                if (checkForFileType(FuControl)) {

                    if (!chkFileSize('mainContent_FleUpLdVertualTour', 15, 15, 2)) {

                    
                        return false;

                    }
                    reader.onloadend = function () {
//                        preview.src = reader.result;
                    }

                    if (file) {
                        reader.readAsDataURL(file);
                    } else {
                        //preview.src = "";
                    }
                }
                else {
                    //preview.src = "";
                }
            }
            else if (Type == '2') {

                //preview.src = "";

            if (checkForFileType(FuControl)) {

                if (!chkFileSize('mainContent_FleUpLdVertualTour', 15, 15, 2)) {


                    return false;

                }
            }
               // return checkForFileType(FuControl);
            }
            else {
                //preview.src = "";

                if (checkForFileType(FuControl)) {


                    if (!chkFileSize('mainContent_FleUpLdVertualTour', 15, 15, 2)) {

                        
                        return false;

                    }

                }
//                return checkForFileType(FuControl);
            }
        }
      
            function pageLoad() {
                $("#mainContent_txtDesc").bind('input propertychange', function () {
                    chkMaxLength(this, 500, 'Span2');
                });
                chkMaxLength(document.getElementById('mainContent_txtDesc'), 500, 'Span2');
            }

            $("#mainContent_btnSubmit").click(function (e) {

                if (!ValidateDropdown('mainContent_ddlTransport', 'Transporter Name')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlDocumentType', 'Document Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDocNo', 'Document No')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtDocNo')) {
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
    </script>
</asp:Content>
