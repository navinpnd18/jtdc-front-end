<%@ page language="C#" autoeventwireup="true" inherits="OnlneAflsnApval_GenerateCertificate" CodeFile="GenerateCertificate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
    <![endif]-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <style>
        .btn-pint
        {
            color: #fff;
            background-color: #5bc0de;
            border-color: #46b8da;
        }
        
        .parent
        {
            text-align: center;
            margin-top: 50px;
            width: 90%;
            margin: 10px auto;
            border: 3px solid #000;
            padding: 30px 30px;
            margin-bottom: 50px;
        }
        .topprint
        {
            text-align: right;
            width: 60%;
            margin: auto;
        }
        .topprint a
        {
            padding: 0px 10px;
            font-size: 22px;
        }
        .middlecontent
        {
            float: left;
            padding-left: 58px;
        }
        .middlecontent h3
        {
            color: #d83131;
            margin: 0;
            font-size: 20px;
        }
        .middlecontent h5
        {
            color: #d83131 !important;
            margin: 10px;
            font-weight: normal;
            font-size: 15px;
        }
        .contentdiv
        {
            background: url(../img/background_logo5.png) no-repeat center;
            text-align: left;
        }
        .contentdiv h1
        {
            color: #1e70a5;
            font-size: 30px;
            margin: 40px 0px 30px 0px;
            text-decoration: underline;
            text-align: center;
        }
        .contentdiv h4
        {
            font-weight: normal;
            font-size: 23px;
            line-height: 40px;
            margin: 65px 0px;
        }
        .leftsection
        {
            float: left;
            text-align: left;
            font-size: 17px;
        }
        .rightsection
        {
            float: right;
            text-align: left;
            font-size: 17px;
        }
        .btn-info, .btn-info:focus
        {
            background-color: #57b5e3 !important;
            border-color: #57b5e3;
            padding: 4px 10px;
        }
        .clearfix
        {
            clear: both;
        }
        
        .leftlogo
        {
            float: left;
            width: 68px;
        }
        .rightlogo
        {
            float: right;
            width: 170px;
        }
        .contentdiv span
        {
            border-bottom: 1px dashed #a7a6a6;
            padding-bottom: 0px;
        }
        
        
        
        @media print
        {
            .print-container
            {
                border: 3px solid #000;
                padding: 20px;
            }
            .noPrint
            {
                display: none;
            }
            .leftlogo
            {
                float: left;
                width: 40px;
            }
            .rightlogo
            {
                float: right;
                width: 120px;
            }
            .middlecontent
            {
                float: left;
                padding-left: 30px;
            }
            .contentdiv
            {
                background: url(../img/background_logo5.png) no-repeat center;
                text-align: left;
            }
        
        
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="clearfix">
    </div>
    <a href="javascript:void(0);" onclick="window.print();" title="Click here to take Print"
        class="btn btn-sm btn-info noPrint" style="float: right"><i class="fa fa-print btn-pint">
        </i></a>
    <br />
    <div class="parent">
        <div class="row">
            <div class="col-sm-3">
                <img src="../img/jtdclogo-new1.png" class="logo leftlogo" title="Jharkhand Tourism Development Corporation">
            </div>
            <div class="col-sm-6">
                <div class="middlecontent">
                    <h3>
                        Jharkhand Tourism Development Corporation Ltd</h3>
                    <h5>
                        A Govt. of Jharkhand Undertaking</h5>
                    <h5>
                        (Tourist Complex, 5, Mahatma Gandhi Marg Ranchi-834001)</h5>
                </div>
            </div>
            <div class="col-sm-3">
                <img src="../img/Dept_of_tourism_L.png" class="logo rightlogo" title="Jharkhand Tourism Development Corporation">
            </div>
        </div>
        <div class="clearfix">
        </div>
        <div class="contentdiv">
            <h1>
                CERTIFICATE
            </h1>
            <div class="leftsection">
                <p>
                    <strong>Acknowledgment No: <span>
                        <asp:Label ID="lblApplNo" Font-Bold="True" runat="server"></asp:Label></span>
                    </strong>
                </p>
                <p>
                    <strong>Certificate No: <span>
                        <asp:Label ID="lblCertNo" Font-Bold="True" runat="server"></asp:Label></span></strong>
                </p>
            </div>
            <div class="rightsection">
                <p>
                    <strong>Date : <span>
                        <asp:Label ID="lblAppldt" Font-Bold="True" runat="server"></asp:Label></span></strong></p>
                <p>
                    <strong>Date of Issue : <span>
                        <asp:Label ID="lblIssueDt" Font-Bold="True" runat="server"></asp:Label></span></strong></p>
            </div>
            <div class="clearfix">
            </div>
            <h4>
                <strong>This is to certify that,
                    <br />
                    M/s. <span>
                        <asp:Label ID="lblAgentName" Font-Bold="True" runat="server"></asp:Label></span>
                    is Authorized Sales Agent of </strong>Jharkhand Tourism Development Corporation
                Ltd. (JTDCL) <strong>for booking of JTDCL Properties, Rooms, Tour Packages and Transports
                    for a period from Date
                    <asp:Label ID="lblContractFrom" Font-Bold="true" runat="server" Text=""></asp:Label>
                    to Date
                    <asp:Label ID="lblContractTo" Font-Bold="true" runat="server" Text=""></asp:Label>
                </strong>
            </h4>
            <div class="leftsection">
                <p>
                    <strong>Place: </strong>Ranchi, Jharkhand</p>
                <p>
                    <strong>Date : </strong><span>
                        <asp:Label ID="lbldt" Font-Bold="True" runat="server"></asp:Label></span>
                </p>
            </div>
            <div class="rightsection">
                <p>
                    &nbsp;
                </p>
                <p>
                    <strong>Authorised Signatory JTDC LTD.</strong></p>
            </div>
            <div class="clearfix">
            </div>
        </div>
    </div>
    </form>
</body>
</html>
