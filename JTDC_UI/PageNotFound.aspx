<%@ page language="C#" autoeventwireup="true" inherits="PageNotFound" CodeFile="PageNotFound.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 <title>Jharkhand Tourism Development Corporation Ltd.</title>
    <link href="css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="css/custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="js/bootstrap.min.js" type="text/javascript"></script>
    <style type="text/css">
        body { background-color:#f7f7f7;}
        .navbar { height:75px;}
        .error-bg { margin-top:100px; background-color:#ffffff; border:1px solid #ddd; padding:15px;}
        .error-bg p { line-height:24px; margin-top:2px; font-size: 14px; margin-bottom:20px;}
        .error-bg img {float:left; margin-right: 30px; width:150px;}
        p.sessionTxt strong { font-size: 21px; color: #3B64DE; line-height: 50px;}
        .error-bg p a { color: #EC4444; font-weight:bold;}
        .error-bg p a:hover { text-decoration:none; color: #3B64DE; }
    </style>

</head>
<body>
    <form id="form1" runat="server">
    <div id="navbar" class="navbar navbar-default">
        <div class="navbar-container" id="navbar-container">
            <button type="button" class="navbar-toggle menu-toggler pull-left" id="menu-toggler">
                <span class="sr-only">Toggle sidebar</span> <span class="icon-bar"></span><span class="icon-bar">
                </span><span class="icon-bar"></span>
            </button>
            <div class="navbar-header pull-left mrgn_020">
                <a class="navbar-brand">
                    <img src="img/jtdclogo.png" height="60">
                </a>
            </div>
            <div class="pull-left text_logo">
                <h1>
                    Jharkhand Tourism Development Corporation Ltd.</h1>
                <small>Govt. of Jharkhand</small>
            </div>
            
        </div>
    </div>
    <div class="container">
    <div class="row">
        <div class="col-xs-12">
          <!-- PAGE CONTENT BEGINS -->
          <div class="col-md-8 col-md-offset-2 error-bg">
          	<img src="img/Error-Generic.jpg"  />
            <p class="sessionTxt">
            	<strong>An Error Has Occurred</strong><br />There is a problem with the resource you are looking for.<br />This error has been logged. If you have additional information regarding what may have caused this error, please contact our <a href="javascript:void();" title="Administrator">Administrator</a>.
                <%--An unexpected error occurred on our website. <br />The website administrator has been notified.--%>
            </p>


            <a class="btn btn-primary" href="Login.aspx">
                Login
                <i class="ace-icon fa fa-arrow-right"></i>
            </a>
            <div class="clearfix"></div>
          </div>
          <!-- PAGE CONTENT ENDS -->
        </div>
        <!-- /.col -->
      </div>
    </div>
    </form>
</body>
</html>
