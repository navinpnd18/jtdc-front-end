<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Tender_BidderProfile" CodeFile="BidderProfile.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    <script src="../js/custom.js" type="text/javascript"></script>
    <script src="../js/md5.js" type="text/javascript"></script>
    <script type="text/javascript">

    </script>
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server" >
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header id="header1" runat="server" />
    <!--/header end-->
    <div id="main-slider-in">
        <img src="../images/inner-banner.jpg" alt="" width="100%" class="slider-img" />
    </div>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
    <ucnavigation:navigation id="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container alter-colm">
                
                <!--/Navigation end-->
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="table-responsive">
                <div style="text-align:right">
                    <asp:LinkButton ID="lnkEditBidder" runat="server" onclick="lnkEditBidder_Click">Edit Profile</asp:LinkButton>
                   <a href="registrationBidder.aspx"></a></div>
                    <div class="viewTable">

                        <div class="form-horizontal">
                            <h4 class="pd-5 bg-gray margnbot0">
                                Vender Information</h4>
                            <div class="bg-white pd-15 marginb-25">
                                <div class="form-group">
                                    <label class="col-sm-2 " for="txtMobileNo">
                                        Nationality</label>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblNationality" runat="server" Text=""></asp:Label>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="ddlHeadOffice">
                                        Preferred Currency</label>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblCurrency" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2 " for="ddlHeadOffice">
                                        Log-in(User Id)</label>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblUserId" runat="server" Text=""></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        &nbsp; &nbsp;
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2 " for="txtEmailId">
                                        Type of Organisation</label>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblOrgType" runat="server" Text=""></asp:Label>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="txtAddress">
                                        Company Name</label>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblCName" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2 " for="dropDownDistrict">
                                        Contact Person</label>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblContactPerson" runat="server" Text=""></asp:Label>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="dropDownDistrict">
                                        Designation</label>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblDesignation" runat="server" Text=""></asp:Label>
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
                                        <asp:Label ID="lblSignCertSlNo" runat="server" TabIndex="28"> </asp:Label>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                        Certificate User Name</label>
                                    <div class="col-sm-3">
                                     <asp:Label ID="lblCertUserName" runat="server" Text=""></asp:Label>
                                       
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2 " for="inputPIN">
                                        Certificate Owner</label>
                                    <div class="col-sm-3">
                                     <asp:Label ID="lblCertOwner" runat="server" Text=""></asp:Label>
                                        
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                        Certificate Expiry Date</label>
                                    <div class="col-sm-3">
                                     <asp:Label ID="lblCertExp" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2 " for="inputPIN">
                                        Certifying Authority CA Issuer
                                    </label>
                                    <div class="col-sm-3">
                                         <asp:Label ID="lblCertAuth" runat="server" Text=""></asp:Label>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                        Certificate Class</label>
                                    <div class="col-sm-3">
                                       <asp:Label ID="lblCertClass" runat="server" Text=""></asp:Label>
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
                                        <asp:Label ID="lblCepherSlno" runat="server" Text=""></asp:Label>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="ddlHeadOffice">
                                        Certificate User Name</label>
                                    <div class="col-sm-3">
                                    <asp:Label ID="lblCepherCertUserName" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2 " for="txtMobileNo">
                                        Certificate Owner</label>
                                    <div class="col-sm-3">
                                    <asp:Label ID="lblCepherCertOwner" runat="server" Text=""></asp:Label>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="ddlHeadOffice">
                                        Cipher Certificate Expiry Date</label>
                                    <div class="col-sm-3">
                                     <asp:Label ID="lblCepherCertExp" runat="server" Text=""></asp:Label>
                                       
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2 " for="inputPIN">
                                        Certifying Authority CA Issuer
                                    </label>
                                    <div class="col-sm-3">
                                     <asp:Label ID="lblCepherCertAuth" runat="server" Text=""></asp:Label>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="inputPIN">
                                        Certificate Class</label>
                                    <div class="col-sm-3">
                                    <asp:Label ID="lblCepherCertClass" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
              
            </div>
        </div>
    </div>
    <ucfooter:footer id="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('RegistrationBidder', 'glOther', 'Registration Bidder', '', '');
            $("#btnSubmit").click(function (e) {
            });
        });
        $('.date-picker').datepicker({
            autoclose: true,
            todayHighlight: true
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
    </style>
</body>
</html>
