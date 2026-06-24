<%--#region Page Info
//**********************************************************************************************
// File Name             : UploadCertificate.aspx
// Description           : This page is used to upload signed certificate
// Created by            :  Subhashree Chinaray
// Created on            :  16/08/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="OnlneAflsnApval_UploadCertificate" CodeFile="UploadCertificate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
    <title>Upload Certificate</title>
    <script src="../js/custom.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManager>
    <div class="table table-responsive ">
        <div class="form-horizontal addTable well well-sm custom_color">
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    File Upload</label>
                <div class="col-sm-9">
                    <span class="colon">:</span>
                    <asp:FileUpload ID="FULVerificationFile" onChange="return previewFile();" runat="server" />
                    <asp:Label ID="Label1" runat="server" Text="( Upload Only pdf, jpg, jpeg, gif, png files & file size must be within 5 MB )"
                        ForeColor="Red"></asp:Label>
                </div>
            </div>
            <div class="form-group ">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Remarks</label>
                <div class="col-sm-9">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtActionInfo" runat="server" MaxLength="500" Rows="3" TextMode="MultiLine"
                        Width="200px"></asp:TextBox>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: left;">Maximum 500 characters are allowed.</span></div>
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
                    <asp:HiddenField ID="hdnaffilid" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnAgentEmail" runat="server" />
                    <asp:HiddenField ID="hdnAgentMob" runat="server" />
                    <asp:HiddenField ID="hdnAgentApplNo" runat="server" />
                    <asp:HiddenField ID="hdnAgentName" runat="server" />
                    <asp:HiddenField ID="hdnAgentAddrss" runat="server" />
                    <asp:HiddenField ID="hdnAgentId" Value="0" runat="server" />
                </div>
            </div>
        </div>
    </div>
    </form>
    <script type="text/javascript" language="javascript">

        function pageLoad() {

            $("#txtActionInfo").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('txtActionInfo'), 500, 'Span2');

            $("#btnApprove").click(function (e) {

                //                var idname = $("#txtRemarks").attr('id');
                //                var editor = CKEDITOR.instances[idname];
                //                var ckValue = editor.getData().trim();

                if (($('#FULVerificationFile').get(0).files.length === 0)) {
                    alert("Please Upload a File !");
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
            var fileExtension = ['pdf', 'jpg', 'jpeg', 'gif', 'png'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose pdf, jpg, jpeg, gif, png file format!!!");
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
