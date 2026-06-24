<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Tender_ChangePassword" CodeFile="ChangePassword.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc2" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />    
    <title>Change Password - Change Password</title>
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!--HEADER BEGINS-->   
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
     <script language="javascript" type="text/javascript" src="../../Console/scripts/Validator.js"></script>
	<script type="text/javascript" src="../js/md5.js"></script>
	<script language="javascript" type="text/javascript">
	    function validation() {
        debugger;
	        if (!blankFieldValidation('txtOldPsw', 'Old Password')) {
	            document.getElementById("txtOldPsw").focus();
	            return false;
	        }
	        if (!chkSingleQuote('txtOldPsw')) {
	            return false;
	        }
	        if (!blankFieldValidation('txtNewPsw', 'New Password')) {
	            document.getElementById("txtNewPsw").focus();
	            return false;
	        }
	        if (document.getElementById("txtOldPsw").value == document.getElementById("txtNewPsw").value) {
	            alert('New password cannot be same as old password !');
	            document.getElementById("txtNewPsw").value = "";
	            return false;
	        }
	        if (!MinlengthValidation('txtNewPsw', 'New Password', '8')) {
	            return false;
	        }
	        if (!checkPassword()) {
	            return false;
	        }
	        if (!chkSingleQuote('txtNewPsw')) {
	            return false;
	        }
	        if (!blankFieldValidation('txtRetypPsw', 'Retype Password')) {
	            document.getElementById("txtNewPsw").focus();
	            return false;
	        }
	        if (!chkSingleQuote('txtRetypPsw')) {
	            return false;
	        }

	        if (!PasswordValidation('txtNewPsw', 'txtRetypPsw', 'New Password', 'Retype Password')) {
	            document.getElementById("txtRetypPsw").value = "";
	            return false;
	        }
	        var str2;
	        var slt;

	        slt = randomtext();
	        document.getElementById("hidSlt").value = slt;
	        str2 = hex_md5(document.getElementById("txtOldPsw").value).toUpperCase() + slt;
	        document.getElementById("txtOldPsw").value = hex_md5(str2).toUpperCase();
	    }
	    function randomtext() {
	        var the_number = Math.floor(Math.random() * 500);
	        return (the_number)
	    }
	    function checkPassword() {
	        var txtNewPsw = document.getElementById("txtNewPsw");
	        var pwdVal = txtNewPsw.value;
	        var illegalChars = /[\W_]g/;
	        var re = /^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$/
	        if (!re.test(pwdVal)) {
	            alert("The password must contain at least one uppercase letter,one lowercase letter,one numeral and one special character.");
	            txtNewPsw.focus();
	            return false;
	        }
	        else {
	            return true;
	        }
	    }
	    $(document).ready(function () {
	        $('#lnkPrevPage').click(function () {
	            window.history.go(-1);
	        }); //.attr('href',document.referrer);
	    });
  		</script>
</head>
<body class="no-skin">
 <ucheader:header id="header1" runat="server" />
<div class="main-container" id="main-container">
        <script type="text/javascript">
            try { ace.settings.check('main-container', 'fixed') } catch (e) { }
        </script>
        
        <div class="main-content">
            <form id="Form1" enctype="multipart/form-data"  runat="server" defaultbutton="btnSubmit" defaultfocus="txtTitle">
            <asp:ScriptManager ID="ScrptMgr" runat="server" EnableViewState="true">
            </asp:ScriptManager>
            
            <div class="clearfix"> </div>
          <div class="inner-content pdnone">
        <div class="bg-ltgary pd-35">
              <div class="container tourpkg-container alter-colm">
            <div class="page-content">
                  <div class="row">
                <div class="col-sm-6 col-sm-offset-3"> 
                      <!--<div id="loadComponents">
                        </div>
                        <div class="hr hrLine">
                        </div>-->
                      <div class="form-horizontal">
                    <div id="UpdatePannelDiv">
                          <div id="midRightArea">
                        <div id="container">
                        <div class="text-center margin-20"> <h3>Set Your New Password</h3> <br />
                                  <asp:HiddenField ID="hidSlt" runat="server" /> &nbsp; <asp:Label ID="lblUserName" runat="server" Text="" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="well">
                              <div class="form-group">
                            
                            <label class="col-sm-3 col-xs-12 control-label noside-padding  col-sm-offset-2">Old Password</label>
                            <div class="col-sm-5 col-xs-12">
                                  <asp:TextBox ID="txtOldPsw" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                                  <span class="requirred">*</span></div>
                            <div class="clearfix"></div>
                          </div>
                              <div class="form-group">
                            
                            <label class="col-sm-3 col-xs-12 control-label noside-padding  col-sm-offset-2">New Password</label>
                            <div class="col-sm-5 col-xs-12">
                                  <asp:TextBox ID="txtNewPsw" runat="server" TextMode="Password" CssClass="form-control" 
                                                    onblur="blockspecialchar_first(this);" MaxLength="50" ToolTip="Password must have 1 digit,1 special character,1 upper & lower case letter and cannot contain [%$#!()'<>] chars"></asp:TextBox>
                                                     <cc2:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtNewPsw"
                                                                    FilterMode="ValidChars" FilterType="UppercaseLetters,Numbers,Custom,LowercaseLetters" ValidChars="@_-">
                                                                </cc2:FilteredTextBoxExtender>
                                  <span class="requirred">*</span></div>
                            <div class="clearfix"></div>
                          </div>
                              <div class="form-group">
                            <label class="col-sm-3 col-xs-12 control-label noside-padding col-sm-offset-2">Retype Password</label>
                            <div class="col-sm-5 col-xs-12">
                                  <asp:TextBox ID="txtRetypPsw" runat="server" TextMode="Password" CssClass="form-control" onblur="blockspecialchar_first(this);" MaxLength="50"></asp:TextBox>
                                                     <cc2:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtRetypPsw"
                                                                    FilterMode="ValidChars" FilterType="UppercaseLetters,Numbers,Custom,LowercaseLetters" ValidChars="@_-">
                                                                </cc2:FilteredTextBoxExtender>
                                  <span class="requirred">*</span></div>
                            <div class="clearfix"></div>
                          </div>
                              <div class="form-group">
                            <div class="col-sm-6 col-xs-12 col-sm-offset-5">
                                  <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary btn-xs" TabIndex="5" onclick="btnSubmit_Click1" />
                                                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="button" TabIndex="5" onclick="btnReset_Click" Visible="false" /> Or 
                                                      <a id="lnkPrevPage" href="#" class="btn btn-link btn-xs linkBtn">Cancel</a>
                                                    <asp:Label ID="lblMsg" runat="server" Text="" STYLE="color:Red"></asp:Label>
                                </div>
                            <div class="clearfix"></div>
                          </div>
                            </div>
                                        
                                   	  </div>
                      </div>
                        </div>
                  </div>
                      <div class="clearfix"> </div>
                    </div>
              </div>
                </div>
          </div>
            </div>
      </div>
        </form>
  </div>
    </div>
            
  
</body>
</html>
