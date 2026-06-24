<%--#region Page Info
//**********************************************************************************************
// File Name             : BOQDocuUpload.aspx
// Description           : This page is for Upload Bidder BOQ Document 
// Created by            : Subhashree Chinaray
// Created on            :  09/Sep/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TEN_BID_UPLOAD,USP_JTDC_TEN_BID_NEWTENDER
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Tender_BOQDocuUpload" CodeFile="BOQDocuUpload.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <script src="../../js/custom.js" type="text/javascript"></script>
<style type="text/css">
body {
	font-family: Arial;
	font-size: 10pt;
	margin-top: 2;
}
.modalBackground {
	background-color: Black;
}
.modalPopup {
	background-color: #FFFFFF;
	width: 400px;
	height: 150px;
	border: 3px solid #ec4444;
	border-radius: 12px;
	padding: 0;
}
.modalPopup .header {
	background-color: #ec4444;
	height: 30px;
	color: White;
	line-height: 30px;
	text-align: center;
	font-weight: bold;
	border-top-left-radius: 6px;
	border-top-right-radius: 6px;
	padding-top: 0px;
	margin-top: 0;
}
.modalPopup .body {
	padding: 10px;
	min-height: 50px;
	text-align: center;
	font-weight: bold;
}
.modalPopup .footer {
	padding: 0px;
}
.modalPopup .yes, .modalPopup .no {
	height: 23px;
	color: White;
	line-height: 23px;
	text-align: center;
	font-weight: bold;
	cursor: pointer;
	border-radius: 4px;
}
.modalPopup .yes {
	background-color: #ec4444;
	border: 1px solid #0DA9D0;
}
.modalPopup .no {
	background-color: #ec4444;
	border: 1px solid #5C5C5C;
}
</style>

</head>
<body>
    <form id="form1" runat="server" defaultfocus="txtTitle" defaultbutton="btnUpload">
    <div class="table table-responsive">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-1 control-label no-padding-right" for="txtMobileNo">
                    Title</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-1 control-label no-padding-right" for="txtMobileNo">
                    Upload</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:FileUpload ID="fileuploadBoqDocu" runat="server" CssClass="form-control" onchange="return previewFile();" />
                   
                    <span class="requireed">*</span>
                </div>
                
            </div>
            <div class="form-group">
                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                    <asp:Button ID="btnUpload" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        OnClientClick="return validate();" OnClick="btnUpload_Click" />
                    <asp:HiddenField ID="hidnTenderId" Value="0" runat="server" />
                    <asp:HiddenField ID="hiddnintBidderId" Value="0" runat="server" />
                    <asp:HiddenField ID="hiddnBOQDocuId" Value="0" runat="server" />
                    <asp:HiddenField ID="hdnlinkm" runat="server" />
                    <asp:HiddenField ID="hdnlinkn" runat="server" />
                    <asp:HiddenField ID="hdnbtn" runat="server" />
                    <asp:HiddenField ID="hdntab" runat="server" />
                    <asp:HiddenField ID="hdnranNum" runat="server" />
                </div>
            </div>
        </div>
    </div>
    </form>
    <script type="text/javascript" language="javascript">


        $(document).ready(function () {

        });
        function validate() {
            

            if (!BlankTextBox('txtTitle', 'Title')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtTitle')) {
                return false;
            };


            if ($('#fileuploadBoqDocu').get(0).files.length === 0) {
                alert("Please Upload a File");
                $('#fileuploadBoqDocu').focus();
                return false;
            }
            if (!confirm('Are you sure you want to Submit?')) {
                return false;
            }
            else {
                return true;
            }
        }
        function checkForFileType(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['doc', 'xlsx'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose doc,xlsx file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }
        function previewFile() {



          
            var file = document.querySelector('#<%=fileuploadBoqDocu.ClientID %>').files[0];
            var cntrl= document.querySelector('#<%=fileuploadBoqDocu.ClientID %>');
           
            var reader = new FileReader();


            if (checkForFileType(cntrl)) {
             

                //                    if (!chkFileSize('mainContent_FleUpLdVertualTour', 30, 10, 1)) {
                //                        return false;

                //                    }
                reader.onloadend = function () {

                  

                    preview.src = reader.result;
                }

                if (file) {
                  
                    reader.readAsDataURL(file);
                }
                else {
                    //                        preview.src = "";
                }
            }
            else {
                //                    preview.src = "";
            }


        }
    </script>
</body>
</html>
