<%@ page title="" language="C#" autoeventwireup="true" inherits="Tender_registrationBidder" CodeFile="registrationBidder.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <title>JTDC::Web Portal</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
    <link href="../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../css/contrast.css" />
    <script src="../js/custom.js" type="text/javascript"></script>
    <script src="../../js/md5.js" type="text/javascript"></script>
    <script type="text/javascript">

    </script>
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server" defaultbutton="btnSubmit" defaultfocus="ddlNationality">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <div id="main-slider-in">
        <img src="../images/inner-banner.jpg" alt="" width="100%" class="slider-img" />
    </div>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
    <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container alter-colm">
                
                <!--/Navigation end-->
                  <a href="javascript:void();" onclick="goBack();" class="knowmore-lnk morelnk-default screenReader"
                    title="Previous" tabindex="11"><i class="fa fa-angle-left"></i></a>
              <%--  <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>--%>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>

                        <script type="text/javascript" language="javascript">
                            //                            var xPos, yPos;
                            //                            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
                            //                            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(EndRequestHandler);

                            //                            function BeginRequestHandler(sender, args) {
                            //                                xPos = $get('elementName').scrollLeft;
                            //                                yPos = $get('elementName').scrollTop;
                            //                            }

                            //                            function EndRequestHandler(sender, args) {
                            //                                $get('elementName').scrollLeft = xPos;
                            //                                $get('elementName').scrollTop = yPos;
                            //                            }
                            function randomtext() {

                                var the_number = Math.floor(Math.random() * 500);
                                return (the_number)
                            }
                            function validate() {
//                                var str2;
//                                var slt;
//                                slt = randomtext();
//                                document.getElementById("hidSlt").value = slt;
//                                document.getElementById("hdnPwd").value = "password";  //Math.floor(100000 + Math.random() * 900000);
//                                str2 = hex_md5(document.getElementById("hdnPwd").value).toUpperCase() + slt;

                                if (!ValidateDropdown('ddlNationality', 'Nationality')) {
                                    $("#ddlNationality").focus()
                                    return false;
                                }
                                if (!ValidateDropdown('ddlCurrency', 'Preferred Currency')) {
                                    $("#ddlCurrency").focus()
                                    return false;
                                }
                                if (!BlankTextBox('txtUserId', 'Log-in(User Id)')) {
                                    $("#txtUserId").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtUserId')) {
                                    return false;
                                }
                                if (!ValidateDropdown('ddlOrgType', 'Type of Organisation')) {
                                    $("#ddlOrgType").focus()
                                    return false;
                                }
                                if (!BlankTextBox('txtCName', 'Company Name')) {
                                    $("#txtCName").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCName')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtContactPerson', 'Contact Person')) {
                                    $("#txtContactPerson").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtContactPerson')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtDesignation', 'Designation')) {
                                    $("#txtDesignation").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtDesignation')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtSignCertSlNo', 'Signing Cert Serial No.')) {
                                    $("#txtSignCertSlNo").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtSignCertSlNo')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCertUserName', 'Certificate User Name')) {
                                    $("#txtCertUserName").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCertUserName')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCertOwner', 'Certificate Owner')) {
                                    $("#txtCertOwner").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCertOwner')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCertExp', 'Certificate Expiry Date')) {
                                    $("#txtCertExp").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCertExp')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCertAuth', 'Certifying Authority CA Issuer')) {
                                    $("#txtCertAuth").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCertAuth')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCertClass', 'Certificate Class')) {
                                    $("#txtCertClass").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCertClass')) {
                                    return false;
                                }
                                ////
                                if (!BlankTextBox('txtCepherSlno', 'Cipher cert serial No.')) {
                                    $("#txtCepherSlno").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCepherSlno')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCepherCertUserName', 'Certificate User Name')) {
                                    $("#txtCepherCertUserName").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCepherCertUserName')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCepherCertOwner', 'Certificate Owner')) {
                                    $("#txtCepherCertOwner").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCepherCertOwner')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCepherCertExp', 'Cipher Certificate Expiry Date')) {
                                    $("#txtCepherCertExp").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCepherCertExp')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCepherCertAuth', 'Certifying Authority CA Issuer')) {
                                    $("#txtCepherCertAuth").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCepherCertAuth')) {
                                    return false;
                                }
                                if (!BlankTextBox('txtCepherCertClass', 'Certificate Class')) {
                                    $("#txtCepherCertClass").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtCepherCertClass')) {
                                    return false;
                                }
                                if (!ValidateDropdown('ddlHintQuest', 'Hint Question')) {
                                    $("#ddlHintQuest").focus()
                                    return false;
                                }
                                if (!BlankTextBox('txtHintAns', 'Hint Answer')) {
                                    $("#txtHintAns").focus()
                                    return false;
                                }
                                if (!IsSpecialCharacter1stPalce('txtHintAns')) {
                                    return false;
                                }
                                if ($('#txtCaptchaCode').val() == "") {
                                    alert('Type the characters shown!');
                                    $('#txtCaptchaCode').focus();
                                    return false;
                                }
//                                if (document.getElementById("hdnPwd").value != "") {
//                                    document.getElementById("hdnPassword").value = hex_md5(str2).toUpperCase();
//                                    document.getElementById("hdnPwd").value = document.getElementById("hdnPassword").value;
//                                }
                                if (!confirm('Are you sure you want to Save?')) {
                                    return false;
                                }
                                else {
                                    return true;
                                }
                            }
                        
                        
                        </script>
                        <div class="table-responsive">
                            <div class="addTable">
                                <div class="form-horizontal">
                                    <h4 class="pd-5 bg-gray margnbot0">
                                        Vender Information</h4>
                                    <div class="bg-white pd-15 marginb-25">
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="txtMobileNo">
                                                Nationality</label>
                                            <div class="col-sm-3">
                                                <asp:DropDownList ID="ddlNationality" runat="server" CssClass="form-control" TabIndex="20">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1" Selected="True">Indian</asp:ListItem>
                                                </asp:DropDownList>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="ddlHeadOffice">
                                                Preferred Currency</label>
                                            <div class="col-sm-3">
                                                <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="form-control" TabIndex="21">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1" Selected="True">Indian Rupee(INR)</asp:ListItem>
                                                </asp:DropDownList>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="ddlHeadOffice">
                                                Log-in(User Id)</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox ID="txtUserId" CssClass="form-control" runat="server" TabIndex="22" MaxLength="100"></asp:TextBox>
                                                <asp:HiddenField ID="hdnPwd" runat="server" />
                                                <asp:HiddenField ID="hdnPassword" runat="server" />
                                                <asp:HiddenField ID="hidSlt" runat="server" />
                                                <asp:HiddenField ID="hidmsg" runat="server" />
                                                <span class="requirred">*</span>
                                                <div class="chrtr_lmt">
                                                    <small><span><strong>Eg(Ravi123)</strong></span>
                                                        <br />
                                                        <span><strong>(No Special characters like %$# ! & @ )</strong></span> </small>
                                                </div>
                                            </div>
                                            <div class="col-sm-3">
                                                &nbsp; &nbsp;
                                                <asp:Button ID="btnCheckAvailability" CssClass="btn btn-success btn-sm" runat="server"
                                                  TabIndex="23"  Text="Check Availability"  OnClick="btnCheckAvailability_Click" />
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="txtEmailId">
                                                Type of Organisation</label>
                                            <div class="col-sm-3">
                                                <asp:DropDownList ID="ddlOrgType" runat="server" CssClass="form-control" TabIndex="24">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1" Selected="True">Individual</asp:ListItem>
                                                </asp:DropDownList>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="txtAddress">
                                                Company Name</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox ID="txtCName" CssClass="form-control" runat="server" TabIndex="25" MaxLength="20"></asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="dropDownDistrict">
                                                Contact Person</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox ID="txtContactPerson" CssClass="form-control" runat="server" TabIndex="26"
                                                    MaxLength="20"></asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="dropDownDistrict">
                                                Designation</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox ID="txtDesignation" CssClass="form-control" runat="server" TabIndex="27"
                                                    MaxLength="20"></asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                    </div>
                                    <h4 class="pd-5 bg-gray margnbot0">
                                        Update Digital Signing Certificate Serial No. from USB token</h4>
                                    <div class="bg-white pd-15 marginb-25">
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="inputPIN">
                                                Signing Cert Serial No.</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox class="form-control" ID="txtSignCertSlNo" runat="server" TabIndex="28"
                                                    MaxLength="6"> </asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                                Certificate User Name</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox class="form-control" ID="txtCertUserName" runat="server" TabIndex="29"
                                                    MaxLength="6"> </asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="txtCertOwner">
                                                Certificate Owner</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox class="form-control" ID="txtCertOwner" runat="server" TabIndex="30"
                                                    MaxLength="6"> </asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                                Certificate Expiry Date</label>
                                            <div class="col-sm-3">
                                                <div class="input-group" style="width: 100%">
                                                    <asp:TextBox ID="txtCertExp" onkeypress="return false;" runat="server" CssClass="form-control date-picker" TabIndex="31"
                                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                                </div>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="inputPIN">
                                                Certifying Authority CA Issuer
                                            </label>
                                            <div class="col-sm-3">
                                                <asp:TextBox class="form-control" ID="txtCertAuth" runat="server" TabIndex="32" MaxLength="6"> </asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                                Certificate Class</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox class="form-control" ID="txtCertClass" runat="server" TabIndex="33"
                                                    MaxLength="6"> </asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                    </div>
                                    <h4 class="pd-5 bg-gray margnbot0">
                                        Update Digital Cipher Certificate Serial No. from USB token</h4>
                                    <div class="bg-white pd-15 marginb-25">
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="txtMobileNo">
                                                Cipher cert serial No.</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox ID="txtCepherSlno" CssClass="form-control" runat="server" TabIndex="34"
                                                    MaxLength="100"></asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="ddlHeadOffice">
                                                Certificate User Name</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox ID="txtCepherCertUserName" CssClass="form-control" runat="server" TabIndex="35"
                                                    MaxLength="100"></asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="txtMobileNo">
                                                Certificate Owner</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox ID="txtCepherCertOwner" CssClass="form-control" runat="server" TabIndex="36"
                                                    MaxLength="100"></asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="ddlHeadOffice">
                                                Cipher Certificate Expiry Date</label>
                                            <div class="col-sm-3">
                                                <div class="input-group" style="width: 100%">
                                                    <asp:TextBox ID="txtCepherCertExp" onkeypress="return false;" runat="server" CssClass="form-control date-picker"
                                                      TabIndex="37"  data-date-format="dd-M-yyyy"></asp:TextBox>
                                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                                </div>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="inputPIN">
                                                Certifying Authority CA Issuer
                                            </label>
                                            <div class="col-sm-3">
                                                <asp:TextBox class="form-control" ID="txtCepherCertAuth" runat="server" TabIndex="38"
                                                    MaxLength="6"> </asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                                Certificate Class</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox class="form-control" ID="txtCepherCertClass" runat="server" TabIndex="39"
                                                    MaxLength="6"> </asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                    </div>
                                    <h4 class="pd-5 bg-gray margnbot0">
                                        Hint Question and Answer will be used for forget password facility</h4>
                                    <div class="bg-white pd-15 marginb-25">
                                        <div class="form-group">
                                            <label class="col-sm-2 " for="inputPIN">
                                                Hint Question
                                            </label>
                                            <div class="col-sm-3">
                                                <asp:DropDownList ID="ddlHintQuest" runat="server" CssClass="form-control" TabIndex="40">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1">Your First School Name</asp:ListItem>
                                                </asp:DropDownList>
                                                <span class="requirred">*</span>
                                            </div>
                                            <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                                Hint Answer</label>
                                            <div class="col-sm-3">
                                                <asp:TextBox class="form-control" ID="txtHintAns" runat="server" TabIndex="41" MaxLength="6"> </asp:TextBox>
                                                <span class="requirred">*</span>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <div class="col-sm-4">
                                                <i>Type the characters you see in the picture below*:</i>
                                            </div>
                                            <div class="col-sm-1 ">
                                                <asp:TextBox ID="txtCaptchaCode" runat="server" class="form-control" MaxLength="6" TabIndex="42"></asp:TextBox>
                                                <%--<input id="CaptchaCode" name="CaptchaCode" type="text" class="form-control" maxlength="6" />--%>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:Image ID="CaptchaImage" runat="server" />
                                                <%--<img id="CaptchaImage" alt="Web Form Code" title="Anti-spam web forms" src="http://www.SnapHost.com/captcha/WebForm.aspx?id=497K9KFKQL28&ImgType=2" />--%>
                                                <asp:LinkButton ID="lbtnchangecaptcha" runat="server" OnClick="lbtnchangecaptcha_Click" TabIndex="43"><span style="font-size: 12px;">
                                            <img src="../images/refresh.png" width="26" height="26" alt="" /></span></asp:LinkButton>
                                                <%--  <a href="#" onclick="return ReloadCaptchaImage('CaptchaImage');"><span style="font-size: 12px;">
                                            <img src="../images/refresh.png" width="26" height="26" alt="" /></span></a>--%>
                                            </div>
                                            <!--<table border="0" cellpadding="0" cellspacing="0">
                  <tr valign="top">
                    <td><i>Type the characters you see in the picture below*:</i>
                      <input id="CaptchaCode" name="CaptchaCode" type="text" style="width: 80px; border: 1px solid #999999;"
                                    maxlength="6" /></td>
                    <td><a href="http://www.SnapHost.com"> <img id="CaptchaImage" alt="Web Form Code" title="Anti-spam web forms" style="margin-left: 20px;
                                        border: 1px solid #999999" src="http://www.SnapHost.com/captcha/WebForm.aspx?id=497K9KFKQL28&ImgType=2" /></a> <br />
                      <a href="#" onclick="return ReloadCaptchaImage('CaptchaImage');"><span style="font-size: 12px;"> reload image</span></a></td>
                  </tr>
                </table>-->
                                        </div>
                                        <div class="form-group">
                                            <div class="col-sm-3 col-sm-offset-2">
                                                <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
                                                <cc1:ModalPopupExtender ID="MsgPopup" runat="server" DropShadow="false" PopupControlID="Panel4"
                                                    TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
                                                </cc1:ModalPopupExtender>
                                                <cc1:ModalPopupExtender ID="ConfirmPopup" runat="server" DropShadow="false" PopupControlID="Panel1"
                                                    TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
                                                </cc1:ModalPopupExtender>
                                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Create Profile"
                                                    TabIndex="44" OnClick="btnSubmit_Click" OnClientClick="return validate();" />
                                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                                    TabIndex="45" OnClick="btnReset_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <asp:Panel ID="Panel4" runat="server" CssClass="modalPopup" Style="display: none"
                            Width="350px">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <asp:LinkButton ID="LinkButton5" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                                    <h4 class="modal-title" id="H3">
                                        Message</h4>
                                </div>
                                <div class="modal-body">
                                    <div width="100%" height="70px">
                                        <asp:Label ID="lblMessage" runat="server" Font-Size="12px"></asp:Label></div>
                                    <br />
                                    <div align="center">
                                        <asp:Button ID="btnOk" runat="server" Text="Ok" class="btn btn-xs bigger btn-primary"
                                            OnClick="btnOk_Click" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" Width="350px" Style="display: none">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <asp:LinkButton ID="LinkButton1" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                                    <h4 class="modal-title" id="H1">
                                        Confirm Message</h4>
                                </div>
                                <div class="modal-body">
                                    <div width="100%" height="70px">
                                        <asp:Label ID="lblConfirmMsg" runat="server" Font-Size="12px"></asp:Label></div>
                                    <br />
                                    <div align="center">
                                        <asp:Button ID="btnYes" runat="server" Text="Ok" class="btn btn-xs bigger btn-primary"
                                            OnClick="btnYes_Click" />&nbsp;
                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="btn btn-xs bigger btn-primary" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                    </ContentTemplate>
                    <Triggers>
                        <%--<asp:PostBackTrigger ControlID="btnCheckAvailability" />
                        <asp:PostBackTrigger ControlID="btnSubmit" />
                        <asp:PostBackTrigger ControlID="btnReset" />
                         <asp:PostBackTrigger ControlID="btnOk" />
                          <asp:PostBackTrigger ControlID="btnYes" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('RegistrationBidder', 'glOther', 'Registration Bidder', '', '');
        });
        $('.date-picker').datepicker({
            autoclose: true,
            todayHighlight: true
        });

       
    </script>
    
</body>
</html>
