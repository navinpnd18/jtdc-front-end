<%--#region Page Info
//**********************************************************************************************
// File Name             : VerifyOrder.aspx.cs
// Description           : This page is used to verify Order
// Created by            :  Subhashree Chinaray
// Created on            :  29/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion--%>
<%@ page language="C#" autoeventwireup="true" inherits="OnlneAflsnApval_VerifyOrder" CodeFile="VerifyOrder.aspx.cs" validaterequest="false" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'>
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <title></title>
    <script src="../js/custom.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server" defaultfocus="txtRemarks" defaultbutton="btnApprove">
    <asp:ScriptManager ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManager>
    <div class="table table-responsive ">
        <div class="form-horizontal addTable">
            <div class= "form-group addTable well well-sm custom_color" ><asp:Label ID="Label2" class="col-sm-8 control-label no-padding-right" runat="server" Text="Submit either Remark or Document"
                                ForeColor="Red"></asp:Label> </div>
                                <br />
                                <br />
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    File Upload</label>
                <div class="col-sm-9">
                    <span class="colon">:</span>
                    <asp:FileUpload ID="FULVerificationFile" onChange="return previewFile();" runat="server" />
                    
                    <asp:Label ID="Label1" runat="server" Text="( Upload Only pdf, doc or docx files & file size must be within 5 MB )"
                                ForeColor="Red"></asp:Label> 
                </div>
            </div>
            <div class="form-group ">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Remarks</label>
                <div class="col-sm-9">
                    <span class="colon">:</span>
                    <CKEditor:CKEditorControl ID="txtRemarks" BasePath="../ckeditor/" runat="server"
                TabIndex="31" MaxLength="500"></CKEditor:CKEditorControl>
                <asp:TextBox ID="TextBox1" TextMode="MultiLine" style="display:none" runat="server"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                        FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtRemarks"
                        ValidChars=" .-,\/()">
                    </cc1:FilteredTextBoxExtender>
                  
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </div>
            </div>
            <div class="form-group">
                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                    <asp:Button ID="btnApprove" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        OnClientClick="return validate();" OnClick="btnApprove_Click" />
                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click"
                                        Text="Cancel" />
                    <asp:HiddenField ID="hdnlinkm" runat="server" />
                    <asp:HiddenField ID="hdnlinkn" runat="server" />
                    <asp:HiddenField ID="hdnbtn" runat="server" />
                    <asp:HiddenField ID="hdntab" runat="server" />
                    <asp:HiddenField ID="hdnranNum" runat="server" />
                    <asp:HiddenField ID="hdnAgencyId" runat="server" Value="0" />
                </div>
            </div>
        </div>
    </div>
    </form>
    <script type="text/javascript" language="javascript">

        function pageLoad() {

            $("#btnApprove").click(function (e) {
               
                var idname = $("#txtRemarks").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();

                if (($('#FULVerificationFile').get(0).files.length === 0) && (ckValue.length === 0)) {
                    alert("Either Upload a File or Enter Remarks !");
                    $('#FULVerificationFile').focus();
                    return false;
                }
                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            });


            $("#btnCancel").click(function (e) {
               
                if (!confirm('Are you sure you want to Cancel?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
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

                else {
                    return true;
                }




            }
            else {


                message = 'File size exceeds ' + sizeInMb + 'MB.';

                var fileSize_inMB = Math.round(($("#" + id)[0].files[0].size / (1024 * 1024)));



                if (fileSize_inMB > sizeInMb) {


                    alert(message);
                    $("#" + id).val('');
                    $("#" + id).focus();
                    //scrollToPosition(id);
                    return false;

                }
                else {
                    return true;
                }


            }




        }

        function previewFile() {

            var Type = 1;

            var file = document.querySelector('#<%=FULVerificationFile.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=FULVerificationFile.ClientID %>');
            var reader = new FileReader();
            if (Type == '1') {


                if (checkForFileType(FuControl)) {

                    if (!chkFileSize('mainContent_FleUpLdVertualTour', 1, 5, 2)) {

                        return false;

                    }
                    
                   
                }
                
            }
            
            
        }
       
    </script>
</body>
</html>
