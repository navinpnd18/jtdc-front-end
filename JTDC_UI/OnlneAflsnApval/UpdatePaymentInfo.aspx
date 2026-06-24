<%---#region Page Info
//**********************************************************************************************
// File Name             : UpdatePaymentInfo.aspx
// Description           : This page is used to upload payment info
// Created by            :  Subhashree Chinaray
// Created on            :  16/08/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="OnlneAflsnApval_UpdatePaymentInfo" CodeFile="UpdatePaymentInfo.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <title>Update Payment Info</title>
    <script src="../js/custom.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
   
        <div class="form-horizontal table table-responsive">
            <div class="addTable well well-sm custom_color">
                <div class="form-group">
                    <label class="col-sm-3 control-label no-padding-right" for="txtMobileNo">
                        Bank Reference No</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                       <asp:TextBox ID="txtbankref" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <label class="col-sm-3 control-label no-padding-right" for="txtMobileNo">
                        Transaction Reference No</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txttransactref" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
               <br />
               <br />
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnApprove" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                           OnClick="btnApprove_Click" />
                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click"
                            Text="Cancel" />
                        <asp:HiddenField ID="hdnlinkm" runat="server" />
                        <asp:HiddenField ID="hdnlinkn" runat="server" />
                        <asp:HiddenField ID="hdnbtn" runat="server" />
                        <asp:HiddenField ID="hdntab" runat="server" />
                        <asp:HiddenField ID="hdnranNum" runat="server" />
                        <asp:HiddenField ID="hdnaffilid" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
   
    </form>
    <script type="text/javascript" language="javascript">

//        $(document).ready(function () {

            $("#btnApprove").click(function (e) {

                //                var idname = $("#txtRemarks").attr('id');
                //                var editor = CKEDITOR.instances[idname];
                //                var ckValue = editor.getData().trim();

                if (!BlankTextBox('txtbankref', 'Bank Reference No')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtbankref')) {
                    return false;
                };
                if (!BlankTextBox('txttransactref', 'Transaction Reference No')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txttransactref')) {
                    return false;
                };
                if (!confirm('Are you sure you want to Update?')) {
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
//        });

      

       
    </script>
</body>
</html>
