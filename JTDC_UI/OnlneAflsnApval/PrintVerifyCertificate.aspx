<%--#region Page Info
//**********************************************************************************************
// File Name             : PrintVerifyCertificate.aspx
// Description           : This page is used to Print Approve Certificate
// Created by            :  Subhashree Chinaray
// Created on            :  17/08/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>
<%@ page language="C#" autoeventwireup="true" inherits="OnlneAflsnApval_PrintVerifyCertificate" CodeFile="PrintVerifyCertificate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!--HEADER BEGINS-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'>
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <title>Print Approval Certificate</title>
    </head>
    <style>
        .print-container
        {
            border: 3px solid #000;
            padding: 19px;
        }
       
        .data-contrils
        {
            font-size: 14px;
            font-weight: 500;
            margin-left: 20px;
            border-bottom: 1px dotted #ddd;
            float: left;
            min-width: 217px;
            text-align: left;
        }
        .data-contrils2
        {
            min-width: 61%;
        }
        .data-contrils3
        {
            min-width: 79.5%;
        }
        .data-contrils4
        {
            min-width: 84.7%;
        }
        
        @media print
        {
            .print-container
            {
                border: 3px solid #000;
                padding: 20px;
            }
            
        }
    </style>
<body>
    <form id="form1" runat="server">
 <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <br />
    <br />

    <div class="print-container">
<div>
    <asp:Label ID="Label3" runat="server" Font-Bold="true" Text="From"></asp:Label>
<br />
Director Tourism, Ranchi
</div>
<br />
<div> <asp:Label ID="Label4" runat="server" Font-Bold="true" Text="To"></asp:Label>
<br />
M/s <asp:Label ID="lblOrgname" runat="server" Text=""></asp:Label>
<br />
<asp:Label ID="lblOrgAddress" runat="server" Text=""></asp:Label>
</div>
<br />
Subject: For Departmental Recognizaiton of M/S <asp:Label ID="lblOrg" runat="server" Text=""></asp:Label> , <asp:Label ID="lblAddrs" runat="server" Text=""></asp:Label> .
<br />
<br />
Sir,
<br />
<br />
With above mentioned subject, inspection report and recommendation of departmental officer <asp:Label ID="Label1" Font-Bold="true" runat="server" Text=""></asp:Label>, <asp:Label ID="Label2" Font-Bold="true" runat="server" Text=""></asp:Label>, 
        <asp:Label ID="lblRegdNo" Font-Bold="true" runat="server" Text=""></asp:Label> has recognized for the period of <asp:Label ID="lblContractFrom" Font-Bold="true" runat="server" Text=""></asp:Label> to <asp:Label ID="lblContractTo" Font-Bold="true" runat="server" Text=""></asp:Label>.

<br />
In comply of above mentioned order the following point will be followed strongly-
<br /><br />
<ol>
<li>
Monthly Tourist Report should be submitting in first week of every month for previous month to  to Directorate of Tourism Government of Jharkhand.
</li>
<li>In case of change of office address, information should be provided immediately to Department of Tourism Government of Jharkhand.</li>
<li>A copy of the annual renewal of the contract have to forwarded to the directorate of tourism government of Jharkhand.</li>
<li>Annual Profit and Loss Report should be submitted to directorate of tourism government of Jharkhand .</li>

</ol>
Addition to the above condition department officials will do on-spot inspection and Department reserves the right to cancel the registration.
<br />
<br />

<table width="100%">
                    <tr>
                        <td>
                            <p class="pull-right">
                                You’re faithfully </p>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <p class="pull-right">
                                Authorized Signature
                                Directorate of Tourism,
                                Ranchi </p>
                        </td>
                    </tr>
                </table>

</div>
    </form>
</body>
</html>
