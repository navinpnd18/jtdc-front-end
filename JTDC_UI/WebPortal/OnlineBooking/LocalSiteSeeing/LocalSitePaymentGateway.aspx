<%--
#region Page Info
//**********************************************************************************************
// File Name             :  PaymentGateway.aspx
// Description           :  Intermediate page for payment getway
// Created by            :  Subhashree Chinaray
// Created on            :  01/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion--%>

<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LocalSitePaymentGateway.aspx.cs" Inherits="WebPortal_OnlineBooking_LocalSiteSeeing_PaymentGateway" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .modal
        {
            position: fixed;
            top: 0;
            left: 0;
            background-color: White;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }
        .loading
        {
            font-family: Arial;
            font-size: 10pt;
            border: 5px solid #67CFF5;
            width: 200px;
            height: 100px;
            display: none;
            position: fixed;
            background-color: White;
            z-index: 999;
        }
        .centered
        {
            position: fixed;
            top: 30%;
            left: 50%; /* bring your own prefixes */
            transform: translate(-50%, -50%);
        }
    </style>
    <script src="../../js/script.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            // Right-click disable
            $(document).bind("contextmenu", function (e) {
                e.preventDefault();
            });
            //Disable key press F12
            $(document).keydown(function (e) {
                if (e.which === 123) {
                    return false;
                }
            });

            window.history.forward();     
        });



        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }
        $('form').live("submit", function () {
            ShowProgress();
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
   <asp:HiddenField ID="hdnRegistrationId" runat="server" />
    <asp:HiddenField ID="hdnintLevelDetailId" runat="server" />
    <asp:HiddenField ID="hdnBoking" runat="server" />
    <asp:HiddenField ID="hdnTourPkgId" runat="server" />
    <asp:HiddenField ID="HiddnTKTNo"  runat="server" />
    <div class="centered">
        <div style="font-size: large; font-style: normal; font-weight: bold; font-family: Verdana">
            Note: Do not Press Back or Reload until the transaction has not been completed.</div>
    </div>
    <asp:Button ID="btnSubmit" runat="server" Style="display: none" Text="Load Customers"
        OnClick="btnSubmit_Click" />
    <div class="loading" align="center">
        Loading. Please wait.<br />
        <br />
        <img src="../../Image/turningArrow.gif" alt="" />
    </div>
    </form>
</body>
</html>
