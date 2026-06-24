<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Tender_TesnderStatus, App_Web_tesnderstatus.aspx.c92b18c4" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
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
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server">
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
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="row">
                    <div class="pull-right postion-btn">
                        <div class="dropdown pull-left">
                            <a href="javascript:void();" class="btn btn-info btn-sm dropdown-toggle big-font"
                                id="dropdownMenu1" data-toggle="dropdown" aria-haspopup="true" aria-expanded="true">
                                Setting <span class="caret"></span></a>
                            <ul class="dropdown-menu" aria-labelledby="dropdownMenu1">
                                <li><a href="BidderProfile.aspx" title="View Profile">View Profile</a></li>
                                <li><a href="ChangePassword.aspx" title="Change Password">Change Password</a></li>
                            </ul>
                        </div>
                        <asp:LinkButton ID="lbtnLogout" runat="server" class="btn btn-danger btn-sm pull-left marginlft-5 marginb-10 big-font"
                            OnClick="lbtnLogout_Click"><i class="fa fa-power-off"></i></asp:LinkButton>
                        <%--<a href="javascript:void();" class="btn btn-danger btn-sm pull-left mrgn-lft-5 marginb-10 big-font"><i class="fa fa-power-off"></i></a>--%>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="clearfix"></div>
                    <%--<h4 class="bg-gray pd-5 bordr-ltgray text-center">Tender Status</h4>--%>
                            <ul class="panel-list">
                                <li class="btn btn-info"><a href="openBidder.aspx"><i class="fa fa-gavel" aria-hidden="true"></i> Opened</a> </li>
                                <li class="btn btn-success"><a href="awardBidder.aspx"><i class="fa fa-trophy" aria-hidden="true"></i> Awarded</a></li>
                                <li class="btn btn-danger marginrht-0"><a href="disqualifyBidder.aspx"><i class="fa fa-times" aria-hidden="true"></i> Disqualified</a></li>
                            </ul>
                    
                    <div class="clearfix"></div>
                </div>
            </div>
        </div>
        <ucfooter:footer ID="footer" runat="server" />
        <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('BidderPages', 'glOther', 'Tender Status', '', '');
        });
   
    </script>
</body>
</html>
