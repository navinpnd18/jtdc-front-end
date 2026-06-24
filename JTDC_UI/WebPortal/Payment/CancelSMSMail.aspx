<%--#region Page Info
//**********************************************************************************************
// File Name             : CancelSMSMail.aspx.cs
// Description           : This page is used to send mail and sms
// Created by            : Subhashree Chinaray
// Created on            : 24/11/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                                                                                                                                   
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Payment_CancelSMSMail" CodeFile="CancelSMSMail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/WebPortal/includes/Affilationheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="~/WebPortal/includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Mail and SMS</title>
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../css/contrast.css" />
    <style type="text/css">
        .modal12345
        {
            position: fixed;
            z-index: 999;
            height: 100%;
            width: 100%;
            top: 0;
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
            -moz-opacity: 0.8;
        }
        
        .center
        {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }
        .center img
        {
            height: 128px;
            width: 128px;
        }
        .emClass
        {
            margin-top: 40px;
        }
    </style>
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnl1">
        <ProgressTemplate>
            <div class="modal12345">
                <div class="center">
                    <b>Processing.....</b>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container">
                <%--  --%>
                <!--/Navigation end-->
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="marginb-15">
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <div class="text-danger pd-10">
                        </div>
                    </div>
                </div>
                <div class="marginb-15">
                </div>
                <asp:UpdatePanel runat="server" ID="upnl1">
                    <ContentTemplate>
                        <div class="pd-10">
                        </div>
                        <div id="print-confirmed">
                            <div class="bg-white addTable table-responsive">
                                <div class="bg-white">
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <tr>
                                            <td width="10%">
                                                SMS Content
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSMSCont" runat="server" class="form-control" MaxLength="160"
                                                    TabIndex="1" TextMode="MultiLine" Height="100px"></asp:TextBox>
                                                <span class="requireed">*</span>
                                            </td>
                                            <td width="20%">
                                                Mail Content
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtEmailCont" runat="server" class="form-control" MaxLength="500"
                                                    TabIndex="2" TextMode="MultiLine" Height="100px"></asp:TextBox>
                                                <span class="requireed">*</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                
                                            </td>
                                            <td>
                                                &nbsp;
                                            </td>
                                            <td>
                                                &nbsp;
                                            </td>
                                            <td>
                                               <asp:Button ID="btnsend" runat="server" CssClass="btn btn-danger btn-sm" Text="Send"
                                                    OnClick="btnsend_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnsend" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--   <ucfooter:footer ID="footer1" runat="server" />--%>
    </form>
</body>
<script src="../js/custom-print.js" type="text/javascript"></script>
<script type="text/javascript" src="../js/jquery.scrollbox.js"></script>
<script src="../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" src="../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../css/jquery.fancybox.css" media="screen" />
<script type="text/javascript" language="javascript">
    $('document').ready(function () {

        printHeader = "Send Mail and SMS"

        $("#btnsend").click(function (e) {
            if (!BlankTextBox('txtSMSCont', 'SMS Content')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtSMSCont')) {
                return false;
            };
            if (!BlankTextBox('txtEmailCont', 'Mail Content')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtEmailCont')) {
                return false;
            };
            if (!confirm('Are you sure you want to Send?')) {
                return false;
            }
            else {
                return true;
            }

        });

    });
   
       
</script>
</html>
