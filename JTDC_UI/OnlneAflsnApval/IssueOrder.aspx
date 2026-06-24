<%--#region Page Info
//**********************************************************************************************
// File Name             :  IssueOrder.aspx
// Description           :  This page is used to display Issue Order Against Agency Requested Form 
// Created by            :  Subhashree Chinaray
// Created on            :  2/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="OnlneAflsnApval_IssueOrder" CodeFile="IssueOrder.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    <title></title>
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
</head>
<body>
    <form id="Form1" runat="server">
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <br />
    <br />
    <div class="print-container">
        <%-- <div class="print-header">
            <img src="../img/jtdclogo.png" class="pull-left" />
            <center>
                <h1>
                   Government of Jharkhand </h1>
                <small>Directorate of Tourism</small>
               <%-- <p>Tourisim Corporation
                    </p>--%>
        <%-- </center>
            <div class="clearfix">
            </div>--%>
        <div class="printbody">
            <div class="table-responsive" id="Div1">
                <%-- <table width="100%">
                    <tr>
                        <td colspan="12">
                            <p style="padding-top: 15px;">
                                <span class="pull-right">Office Order No : </span>
                                <br />
                                <span class="pull-right">Dated :
                                    </span></p>
                            <h4>
                                <center>
                                    <u>Office Order</u></center>
                            </h4>
                        </td>
                    </tr>
                </table>--%>
                <div style="text-align:center; font-weight:bold">
                    
                    <asp:Label ID="Label1" runat="server" Text="Government Of Jharkhand"></asp:Label>
                    <br />
                    <asp:LinkButton ID="LinkButton1" Font-Underline="true" ForeColor="Black" runat="server">Directorate Of Tourism</asp:LinkButton>
                        
                </div>
              
                <div style="font-weight:bold">
                    Office Order No :
                    <asp:Label ID="lblSlno"  runat="server"></asp:Label>
                    <br />
                    Dated :
                    <asp:Label ID="lbldate"  runat="server"></asp:Label>
                </div>
               <br />
                <br />
                <h4>
                    <center>
                        <u>Office Order</u></center>
                </h4>

                <div>
                    <p>
                        For the departmental recognition of
                        <asp:Label ID="lblCustomerName" Font-Bold="true" runat="server"></asp:Label>
                        have deputed for inspection and submission of inspection report.
                    </p>
                </div>
                <br />
                <br />
                
                <%-- <div  style="font-weight:bold; text-align:center; text-decoration:underline">MONEY RECEIPT</div>--%>
                <table width="100%">
                    <tr>
                        <td>
                            <p class="pull-right">
                                Director Tourism</p>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    <%--  </div>--%>
    </form>
</body>
</html>
