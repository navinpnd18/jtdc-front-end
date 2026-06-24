

<%@ page language="C#" autoeventwireup="true" inherits="Login" CodeFile="Login.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Login - Jharkhand Tourism Development Corporation Ltd.</title>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta charset="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!-- Bootstrap -->
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="css/font-awesome.min.css" />
    <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Open+Sans:400,300" />
    <link href="css/custom.css" rel="stylesheet" />
    <script src="js/jquery-3.5.1.min.js" type="text/javascript" language="javascript"></script>
    <%--<script type="text/javascript" src="js/jquery-1.10.2.min.js" language="javascript"></script>--%>
    <script type="text/javascript" src="js/bootstrap.min.js"></script>
    <script src="<%=Page.ResolveUrl("~/Console/jscript48/Validator.js")%>" type="text/javascript"></script>
    <script src="<%=Page.ResolveUrl("~/Console/scripts/md5.js")%>" type="text/javascript"></script>
    <!--[if lte IE 8]>
        <script src="js/html5shiv.js"></script>
        <script src="js/respond.min.js"></script>
<![endif]-->
    <%--<style>
        .bg_img
        {
            /*background: url(img/LoginBgCenter.png) center top no-repeat;*/
        }
    </style>--%>
    <script type="text/javascript">
        function onload() {
            var login = document.getElementById("hidmsg").value;
            //alert(document.getElementById("hidmsg"));
            //alert(document.getElementById("hidmsg").value);
            if (login != "") {
                alert(login);

            }
            document.getElementById("txtUserID").focus();

        }

        //First Special characters Or White space are not allowed
        function IsSpecialCharacter1stPalce(cntr) {
            var strValue = $('#' + cntr).val();
            // alert(strValue);
            if (strValue != "") {
                var FistChar = strValue.charAt(0);
                if (/^[a-zA-Z0-9]*$/.test(FistChar) == false) {
                    alert('Special characters Or White space are not allowed at first place !!!');
                    $('#' + cntr).focus();
                    return false;
                } else { return true; }
                return true;
            }
            else
                return true;
        }
        function validation() {
            // debugger;
          
            var str2;
            var slt;
            // alert((document.getElementById("UserName").value));
            //            slt = randomtext();

            slt = '<%=ViewState["salt"].ToString() %>';

            document.getElementById("hidSlt").value = slt;
            str2 = hex_md5(document.getElementById("txtPassword").value).toUpperCase() + slt;

         
            if (!blankFieldValidation('txtUserID', 'User Id')) {
                document.getElementById("txtUserID").focus();
                return false;
            }
           
            if (!IsSpecialCharacter1stPalce('txtUserID')) {
                return false;
            };
            if (!chkSingleQuote('txtUserID')) {
                return false;
            }
            if (!blankFieldValidation('txtPassword', 'Password')) {
                document.getElementById("txtPassword").focus();
                return false;
            }
            if (!chkSingleQuote('txtPassword')) {
                return false;
            }
            if (document.getElementById("txtPassword").value != "") {
              
                document.getElementById("hdnPassword").value = hex_md5(str2).toUpperCase();
                document.getElementById("txtPassword").value = hex_md5(str2).toUpperCase();
            }
            
            if (!blankFieldValidation('txtRandno', 'Captcha')) {
                document.getElementById("txtRandno").focus();
                return false;
            }
            // alert(document.getElementById("hdnPassword").value);
        }

        function randomtext() {

            var the_number = Math.floor(Math.random() * 500);
            return (the_number)
        }

    </script>
</head>
<body class="login_bg" onload="onload();">
    <form id="form1" runat="server" defaultbutton="LoginButton" autocomplete="off">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="siteTitle">
        <div class="text-center">
            <img src="img/jtdclogo.png" title="Jharkhand Tourism Development Corporation Ltd"
                height="70px" alt="Jharkhand Tourism Development Corporation" />
        </div>
        <h1 class="text-center" title="Jharkhand Tourism Development Corporation Ltd.">
            Jharkhand Tourism Development Corporation Ltd.
        </h1>
    </div>
    <div class="col-xs-12 bg_img">
        <div id="login-box">
            <div class="row">
                <div class="col-xs-12">
                    <div class="shadow">
                        <div class="login-box-header-blue">
                            <div id="login-logo">
                                Authorised users only</div>
                        </div>
                        <div>
                            </div>
                        <div id="login-box-inner">
                        <div class="input-group input-group-lg">
                        <asp:Label ID="lblAttemp" ForeColor="Red" runat="server" Text=""></asp:Label></div>
                            <div class="input-group input-group-lg">
                                <span class="input-group-addon"><i class="fa fa-user"></i></span>
                                <asp:TextBox ID="txtUserID" onfocus="this.removeAttribute('readonly');" class="form-control" placeholder="Username" ToolTip="Username"
                                    runat="server"></asp:TextBox>
                            </div>
                            <div class="input-group input-group-lg">
                                <span class="input-group-addon"><i class="fa fa-key"></i></span>
                                <asp:TextBox ID="txtPassword"  runat="server"  class="form-control" placeholder="Password"
                                    TextMode="password" onfocus="this.removeAttribute('readonly');" readonly="true" ToolTip="Password"></asp:TextBox>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                            <div class="input-group input-group-lg">
                                <span class="input-group-addon">
                                    <asp:ImageButton ID="imgbtnRefresh" runat="server" ToolTip="Refresh" ImageUrl="~/img/Refresh.gif"
                                        OnClick="imgbtnRefresh_Click" Height="20px" /></span>
                                <div class="form-control" style="width:45%;">
                                    <asp:Image ID="imgCapcha" runat="server" AlternateText="code" /></div>
                                    
                                    
                                    
                                <asp:TextBox class="form-control" ID="txtRandno" Style="height: 45px; width:48%; float:right;" runat="server"
                                    onPaste="return false" autocomplete="off"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" TargetControlID="txtRandno"
                                    runat="server" FilterType="Custom,Numbers,LowercaseLetters,UppercaseLetters"
                                    ValidChars="" InvalidChars="<>![]#`'?;">
                                </cc1:FilteredTextBoxExtender>
                           
                            </div>
                            </ContentTemplate>
                            </asp:UpdatePanel>
                            
                            
                            <div>
                                &nbsp;
                            </div>
                            <div class="row">
                                <div class="col-xs-4">
                                    <!--<a href="#"  class="btn btn-success col-xs-12" id="loginBtn">Login</a>-->
                                     <%-- <asp:Button ID="LoginButton" runat="server" class="btn btn-success col-xs-12" OnClientClick=" validation();"
                                        OnClick="Login1_Authenticate" Text="Log In" ValidationGroup="Login1" />--%>
                                    <asp:Button ID="LoginButton" runat="server" class="btn btn-success col-xs-12"
                                        OnClick="Login1_Authenticate" Text="Log In" ValidationGroup="Login1" />
                                </div>
                                <div class="col-xs-8">
                                    <a href="ForgotPasswordDept.aspx" id="login-forget-link">Forgot Password?</a>
                                  
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="loginfooter">
            Copyright © <%=DateTime.Now.Year.ToString() %> JTDC, Jharkhand, All Rights Reserved</div>
    </div>
    <div>
        <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="txtUserID"
            ErrorMessage="User Name is required." ToolTip="User Name is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="txtPassword"
            ErrorMessage="Password is required." ToolTip="Password is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="CaptchRequired" runat="server" ControlToValidate="txtRandno"
            ErrorMessage="Captch is required." ToolTip="Captch is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
        <asp:HiddenField ID="hdnPassword" runat="server" />
        <asp:HiddenField ID="hidSlt" runat="server" />
        <asp:HiddenField ID="hidmsg" runat="server" />
    </div>
    </form>
</body>
</html>
