<%@ page title="" language="C#" autoeventwireup="true" inherits="BidderLogin" CodeFile="BidderLogin.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../includes/headerNew.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC::Web Portal</title>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
    <link href="../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../css/contrast.css" />
    <script src="../../js/md5.js" type="text/javascript"></script>
    <script src="../../js/custom.js" type="text/javascript"></script>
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

        function validation() {
               debugger;
            //   alert("hiii");
            var str2;
            var slt;
            // alert((document.getElementById("UserName").value));
            slt = randomtext();
            document.getElementById("hidSlt").value = slt;
            str2 = hex_md5(document.getElementById("txtPassword").value).toUpperCase() + slt;
            if (document.getElementById("txtUserID").value == "") {
                alert('User Id should not be left blank!')
                $("#txtUserID").focus()
                return false;
            }
//            if (!BlankTextBox('txtUserID', 'User Id')) {
//                $("#txtUserID").focus()
//                return false;
//            }
//            if (!IsSpecialCharacter1stPalce('txtUserID')) {
//                return false;
//            };
            if (document.getElementById("txtPassword").value == "") {
                alert('Password should not be left blank!')
                $("#txtPassword").focus()
                return false;
            }

            if (document.getElementById("txtPassword").value != "") {
                document.getElementById("hdnPassword").value = hex_md5(str2).toUpperCase();
                document.getElementById("txtPassword").value = document.getElementById("hdnPassword").value;
            }
            // alert(document.getElementById("hdnPassword").value);
        }

        function randomtext() {

            var the_number = Math.floor(Math.random() * 500);
            return (the_number)
        }

    </script>
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
   <ucheader:header ID="header" runat="server" />
    <!--/header end-->
    <div id="main-slider-in">
        <img src="../images/inner-banner.jpg" alt="Jharkhand Tourism Development Corporation" width="100%" class="slider-img" />
    </div>
    <div class="clearfix"></div>
    <div class="inner-content pdnone">
    <ucnavigation:navigation ID="navigation" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container alter-colm">
               
                <!--/Navigation end-->
                <a href="javascript:void();" onclick="goBack();" class="knowmore-lnk morelnk-default screenReader"
                    title="Previous"><i class="fa fa-angle-left"></i></a>
                <div class="text-center hdr-bg marginb-25">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                 <div class="tender-login"><img src="../images/icon-eTender.png" /> <h3>Authorized Person Only</h3></div>
                <div class="alter-colm">
                    <div class="row registration">
                        <div class="col-sm-12">
                            <!-- Nav tabs -->
                            <div class="row">
                                <div class="col-sm-6 col-sm-offset-3 col-lg-4 col-lg-offset-4">
                                    <ul class="nav nav-tabs">
                                        <li class="active"><a href="#signin" data-toggle="tab">Sign In</a></li>
                                        <li><a href="/JTDC_UI/WebPortal/Tender/registrationBidder.aspx" >Sign Up</a></li>
                                    </ul>
                                    <div class="tab-content bg-white box-shadow">
                                        <div role="tabpanel" class="tab-pane active" id="signin">
                                            <div class="pd-10">
                                                <div class="form-group">
                                                    <label for="exampleInputPassword1">
                                                        User Name <span class="text-danger">*</span></label>
                                                    <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="form-group">
                                                    <label for="exampleInputFile">
                                                        Password <span class="text-danger">*</span></label>
                                                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-success" Text="Login"
                                                    OnClick="btnLogin_Click" />
                                                <%--  <a href="OnlineBooking/HotelBook.aspx" target="_blank" class="btn btn-success">Login</a>--%>
                                                &nbsp;
                                                <asp:HyperLink ID="HyperLink1" NavigateUrl="ForgotPassword.aspx" runat="server" CssClass="text-warning">Forgot Password</asp:HyperLink>
                                                <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="txtUserID"
                                                    ErrorMessage="User Name is required." ToolTip="User Name is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
                                                <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="txtPassword"
                                                    ErrorMessage="Password is required." ToolTip="Password is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
                                                <asp:HiddenField ID="hdnPassword" runat="server" />
                                                <asp:HiddenField ID="hidSlt" runat="server" />
                                                <asp:HiddenField ID="hidmsg" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
                    <cc1:modalpopupextender id="MsgPopup" runat="server" dropshadow="false" popupcontrolid="Panel4"
                        targetcontrolid="lnkFake" backgroundcssclass="modalBackground">
        </cc1:modalpopupextender>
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
                                    <asp:Button ID="btnOk" runat="server" Text="Ok" class="btn btn-xs bigger btn-primary" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    </form>
</body>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('Login', 'glOther', 'Login', '', '');
    });
</script>
<style>
    body
    {
        margin: 0px;
    }
    #modalPage
    {
        display: none;
        position: absolute;
        width: 100%;
        height: 100%;
        top: 0px;
        left: 0px;
    }
    .modalBackground
    {
        filter: Alpha(Opacity=40);
        -moz-opacity: 0.4;
        opacity: 0.4;
        width: 100%;
        height: 100%;
        background-color: #999999;
        position: absolute;
        z-index: 500;
        top: 0px;
        left: 0px;
    }
    .modalContainer
    {
        position: absolute;
        width: 300px;
        left: 50%;
        top: 50%;
        z-index: 750;
    }
    .modal
    {
        background-color: white;
        border: solid 4px black;
        position: relative;
        top: -150px;
        left: -150px;
        z-index: 1000;
        width: 300px;
        height: 300px;
        padding: 0px;
    }
    .modalTop
    {
        width: 292px;
        background-color: #000099;
        padding: 4px;
        color: #ffffff;
        text-align: right;
    }
    .modalTop a, .modalTop a:visited
    {
        color: #ffffff;
    }
    .modalBody
    {
        padding: 10px;
    }
	.registration { margin-top:30px; margin-bottom:25px;}
	.navigation { height:42px;}
	.knowmore-lnk { margin-top:-34px;}
</style>
</html>
