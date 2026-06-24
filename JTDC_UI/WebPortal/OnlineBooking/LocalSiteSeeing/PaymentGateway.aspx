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
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="WebPortal_OnlineBooking_LocalSiteSeeing_PaymentGateway" CodeFile="PaymentGateway.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
<asp:HiddenField ID="hdnRegistrationId" runat="server" />
    <asp:HiddenField ID="hdnintLevelDetailId" runat="server" />
    <asp:HiddenField ID="hdnBoking" runat="server" />
    <asp:HiddenField ID="hdnTourPkgId" runat="server" />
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
</asp:Content>

