<%--#region Page Info
//**********************************************************************************************
// File Name             : PrintMoneyReceipt.aspx
// Description           : This page is for print Money Receipt
// Created by            : Subhashree Chinaray
// Created on            :  25/11/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="HotelManagement_PrintMoneyReceipt" CodeFile="PrintMoneyReceipt.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
        .print-header
        {
            border-bottom: 1px solid #000;
        }
        .print-header h1
        {
            font-size: 26px;
            margin-top: 5px;
            margin-bottom: 5px;
        }
        .print-header img
        {
            height: 60px;
        }
        .print-header p
        {
            font-size: 16px;
        }
        .print-header p span
        {
            margin-left: 10px;
            padding-bottom: 2px;
            border-bottom: 1px dotted #000;
        }
        .printbody h4
        {
            margin-top: -20px;
            padding: 5px 0px 10px;
        }
        .printbody table p span
        {
            font-size: 12px;
            font-weight: 500;
        }
        .print-content p
        {
            font-size: 14px;
            font-weight: 600;
            text-align: left;
            float: left;
        }
        .print-content
        {
            margin-bottom: 50px;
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
            .print-header
            {
                border-bottom: 1px solid #000;
            }
            .print-header h1
            {
                font-size: 24px;
                margin-top: 4.4px;
                margin-bottom: 1px;
            }
            .print-header img
            {
                height: 60px;
            }
            .print-header p
            {
                font-size: 16px;
            }
            .print-header p span
            {
                margin-left: 10px;
                padding-bottom: 2px;
                border-bottom: 1px dotted #000;
            }
            .printbody h4
            {
                margin-top: -20px;
                padding: 5px 0px 10px;
            }
            .printbody table p span
            {
                font-size: 12px;
                font-weight: 500;
            }
            .print-content p
            {
                font-size: 14px;
                font-weight: 600;
                text-align: left;
                float: left;
                margin-bottom: 8px;
            }
            .print-content
            {
                margin-bottom: 50px;
            }
            .data-contrils
            {
                font-size: 14px;
                font-weight: 500;
                margin-left: 20px;
                border-bottom: 1px dotted #ddd;
                float: left;
                min-width: 163px;
                text-align: left;
            }
            .data-contrils2
            {
                min-width: 55%;
            }
            .data-contrils3
            {
                min-width: 76%;
            }
            .data-contrils4
            {
                min-width: 82%;
            }
        }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {

            numinwrd('<%=hdndrawnOn.ClientID%>', 'lblsumRs');
            numinwrd('<%=hdndrawnOn1.ClientID%>', 'lblsumRs1');
        });

        function numinwrd(ctrl, ctrlSum) {
            myString = document.getElementById(ctrl).value;

            var arr = myString.split('.');

            //var numbr = document.getElementById(ctrl).value;
            var numbr = arr[0];

            var str = new String(numbr)

            var splt = str.split(""); var 
           rev = splt.reverse();
            var once = [' Zero', ' One', ' Two', ' Three', ' Four', ' Five', ' Six', ' Seven', ' Eight', ' Nine'];
            var twos = [' Ten', ' Eleven', 'Twelve', ' Thirteen', 'Fourteen', 'Fifteen', ' Sixteen', ' Seventeen', ' Eighteen', ' Nineteen'];
            var tens = ['', 'Ten', ' Twenty', ' Thirty', ' Forty', ' Fifty', ' Sixty', ' Seventy', ' Eighty', ' Ninety'];
            numlen = rev.length; var word = new Array(); var j = 0;
            for (i = 0; i < numlen; i++) {
                switch (i) {
                    case 0: if ((rev[i] == 0) || (rev[i + 1] == 1)) {
                            word[j] = '';
                        }
                        else { word[j] = once[rev[i]]; } word[j] = word[j];
                        break;
                    case 1: abovetens();
                        break;
                    case 2: if (rev[i] == 0) { word[j] = ''; } else if ((rev[i - 1] == 0) || (rev[i - 2] == 0)) {
                            word[j] = once[rev[i]] + " Hundred ";
                        } else { word[j] = once[rev[i]] + "Hundred and"; } break;
                    case 3: if (rev[i] == 0 || rev[i + 1] == 1) {
                            word[j] = '';
                        } else { word[j] = once[rev[i]]; } if ((rev[i + 1] != 0) || (rev[i] > 0)) { word[j] = word[j] + " Thousand"; } break;
                    case 4: abovetens(); break;
                    case 5: if ((rev[i] == 0) || (rev[i + 1] == 1)) {
                            word[j] = '';
                        } else { word[j] = once[rev[i]]; } word[j] = word[j] + "Lakhs"; break;
                    case 6: abovetens(); break; case 7: if ((rev[i] == 0) || (rev[i + 1] == 1)) {
                            word[j] = '';
                        } else { word[j] = once[rev[i]]; } word[j] = word[j] + "Crore"; break;
                    case 8: abovetens(); break;
                    default: break;
                } j++;
            } function abovetens() {
                if (rev[i] == 0) { word[j] = ''; } else if (rev[i] == 1) { word[j] = twos[rev[i - 1]]; } else { word[j] = tens[rev[i]]; }
            }
            word.reverse();
            var finalw = '';
            for (i = 0; i < numlen; i++) {
                finalw = finalw + word[i];
            }
            var number1 = finalw;

            document.getElementById(ctrlSum).innerHTML = finalw + " Rupees Only";

            if (arr[1] != '00' && arr[1] != '0' && arr[1] != '') {

                var numbr = arr[1];

                var str = new String(numbr)

                var splt = str.split("");
                var rev = splt.reverse();
                var once = [' Zero', ' One', ' Two', ' Three', ' Four', ' Five', ' Six', ' Seven', ' Eight', ' Nine'];
                var twos = [' Ten', ' Eleven', 'Twelve', ' Thirteen', 'Fourteen', 'Fifteen', ' Sixteen', ' Seventeen', ' Eighteen', ' Nineteen'];
                var tens = ['', 'Ten', ' Twenty', ' Thirty', ' Forty', ' Fifty', ' Sixty', ' Seventy', ' Eighty', ' Ninety'];
                numlen = rev.length; var word = new Array(); var j = 0;
                for (i = 0; i < numlen; i++) {
                    switch (i) {
                        case 0: if ((rev[i] == 0) || (rev[i + 1] == 1)) {
                                word[j] = '';
                            }
                            else { word[j] = once[rev[i]]; } word[j] = word[j];
                            break;
                        case 1: abovetens();
                            break;
                        case 2: if (rev[i] == 0) { word[j] = ''; } else if ((rev[i - 1] == 0) || (rev[i - 2] == 0)) {
                                word[j] = once[rev[i]] + " Hundred ";
                            } else { word[j] = once[rev[i]] + " Hundred and"; } break;
                        case 3: if (rev[i] == 0 || rev[i + 1] == 1) {
                                word[j] = '';
                            } else { word[j] = once[rev[i]]; } if ((rev[i + 1] != 0) || (rev[i] > 0)) { word[j] = word[j] + " Thousand"; } break;
                        case 4: abovetens(); break;
                        case 5: if ((rev[i] == 0) || (rev[i + 1] == 1)) {
                                word[j] = '';
                            } else { word[j] = once[rev[i]]; } word[j] = word[j] + "Lakhs"; break;
                        case 6: abovetens(); break; case 7: if ((rev[i] == 0) || (rev[i + 1] == 1)) {
                                word[j] = '';
                            } else { word[j] = once[rev[i]]; } word[j] = word[j] + "Crore"; break;
                        case 8: abovetens(); break;
                        default: break;
                    } j++;
                } function abovetens() {
                    if (rev[i] == 0) { word[j] = ''; } else if (rev[i] == 1) { word[j] = twos[rev[i - 1]]; } else { word[j] = tens[rev[i]]; }
                }
                word.reverse();
                var finalw = '';
                for (i = 0; i < numlen; i++) {
                    finalw = finalw + word[i];
                }

                document.getElementById(ctrlSum).innerHTML = number1 + " rupees and " + finalw + " paisa Only";

            }


        }
        //function ctck() {
        //    var sds = document.getElementById("dum"); if (sds == null) { alert("You are using a free package.\n You are not allowed to remove the tag.\n"); } var sdss = document.getElementById("dumdiv"); if (sdss == null) { alert("You are using a free package.\n You are not allowed to remove the tag.\n"); }
        //}
        //document.onload = "ctck()";
    </script>
</head>
<body>
    <form runat="server">
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <br />
    <br />
    <div class="print-container">
        <div class="print-header">
            <img src="../img/jtdclogo.png" class="pull-left" />
            <center>
                <h1>
                    Jharkhand Tourism Development Corporation Ltd.</h1>
                <small>A Govt. of Jharkhand Undertaking</small>
                <p>
                    Unit :
                    <asp:Label ID="lblUnit" runat="server"></asp:Label></p>
                <p runat="server" id="PServiceTax">
                    <asp:Label ID="lblServiceTaxNo" Text="" runat="server"></asp:Label></p>
            </center>
            <div class="clearfix">
            </div>
        </div>
        <div class="printbody">
            <div class="table-responsive" id="viewTable">
                <table width="100%">
                    <tr>
                        <td colspan="12">
                            <p style="padding-top: 15px;">
                                <span class="pull-right">Sl No.<asp:Label ID="lblSlno" runat="server"></asp:Label></span>
                                <br />
                                <span class="pull-right">Date :
                                    <asp:Label ID="lbldate" runat="server"></asp:Label></span></p>
                            <h4>
                                <center>
                                    <u>Money Receipt</u></center>
                            </h4>
                        </td>
                    </tr>
                </table>
                <div class="print-content">
                    <p>
                        Received with thanks from Mr/Mrs/M/s
                    </p>
                    <div class="data-contrils data-contrils2">
                        <asp:Label ID="lblCustomerName" runat="server"></asp:Label></div>
                    <div class="clearfix">
                    </div>
                    <p>
                        By Cash/Card Swipe/Cheque/Draft No.(subject to realization)
                    </p>
                    <div class="data-contrils">
                        <asp:Label ID="lbldraftNo" runat="server"></asp:Label></div>
                    <div class="clearfix">
                    </div>
                    <p>
                        Dated
                    </p>
                    <div class="data-contrils">
                        <asp:Label ID="lblBillDate" runat="server"></asp:Label></div>
                    <p>
                        drawn on Rs
                    </p>
                    <div class="data-contrils">
                        <asp:Label ID="lbldrawnOn" runat="server"></asp:Label>
                        <asp:HiddenField ID="hdndrawnOn" Value="0" runat="server" />
                        <asp:HiddenField ID="hdndrawnPaisa" Value="0" runat="server" />
                    </div>
                    <div class="clearfix">
                    </div>
                    <p>
                        the sum of Rupees
                    </p>
                    <div class="data-contrils data-contrils3">
                        <asp:Label ID="lblsumRs" runat="server"></asp:Label></div>
                    <div class="clearfix">
                    </div>
                    <p>
                        in as full / part / advance on account of our ORS/Booking No.
                    </p>
                    <div class="data-contrils">
                        <asp:Label ID="lblORSNo" runat="server"></asp:Label></div>
                    <div class="clearfix">
                    </div>
                </div>
                <%-- <div  style="font-weight:bold; text-align:center; text-decoration:underline">MONEY RECEIPT</div>--%>
                <table width="100%">
                    <tr>
                        <td>
                            <p class="pull-right">
                                Authorised Signature For JTDC LTD.</p>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    <br />
    <div class="print-container">
        <div class="print-header">
            <img src="../img/jtdclogo.png" class="pull-left" />
            <center>
                <h1>
                    Jharkhand Tourism Development Corporation Ltd.</h1>
                <small>A Govt. of Jharkhand Undertaking</small>
                <p>
                    Unit :
                    <asp:Label ID="lblUnit1" runat="server"></asp:Label></p>
                <p runat="server" id="PServiceTax1">
                    <asp:Label ID="lblServiceTax1" Text="" runat="server"></asp:Label>
                </p>
            </center>
            <div class="clearfix">
            </div>
        </div>
        <div class="printbody">
            <div class="table-responsive" id="Div1">
                <table width="100%">
                    <tr>
                        <td colspan="12">
                            <p style="padding-top: 15px;">
                                <span class="pull-right">Sl No.<asp:Label ID="lblSlno1" runat="server"></asp:Label></span>
                                <br />
                                <span class="pull-right">Date :
                                    <asp:Label ID="lbldate1" runat="server"></asp:Label></span></p>
                            <h4>
                                <center>
                                    <u>Money Receipt</u></center>
                            </h4>
                        </td>
                    </tr>
                </table>
                <div class="print-content">
                    <p>
                        Received with thanks from Mr/Mrs/M/s
                    </p>
                    <div class="data-contrils data-contrils2">
                        <asp:Label ID="lblCustomerName1" runat="server"></asp:Label></div>
                    <div class="clearfix">
                    </div>
                    <p>
                        By Cash/Card Swipe/Cheque/Draft No.(subject to realization)
                    </p>
                    <div class="data-contrils">
                        <asp:Label ID="lbldraftNo1" runat="server"></asp:Label></div>
                    <div class="clearfix">
                    </div>
                    <p>
                        Dated
                    </p>
                    <div class="data-contrils">
                        <asp:Label ID="lblBillDate1" runat="server"></asp:Label></div>
                    <p>
                        drawn on Rs
                    </p>
                    <div class="data-contrils">
                        <asp:Label ID="lbldrawnOn1" runat="server"></asp:Label>
                        <asp:HiddenField ID="hdndrawnOn1" Value="0" runat="server" />
                        <asp:HiddenField ID="hdndrawnPaisa1" Value="0" runat="server" />
                    </div>
                    <div class="clearfix">
                    </div>
                    <p>
                        the sum of Rupees
                    </p>
                    <div class="data-contrils data-contrils3">
                        <asp:Label ID="lblsumRs1" runat="server"></asp:Label></div>
                    <div class="clearfix">
                    </div>
                    <p>
                        in as full / part / advance on account of our ORS/Booking No.
                    </p>
                    <div class="data-contrils">
                        <asp:Label ID="lblORSNo1" runat="server"></asp:Label></div>
                    <div class="clearfix">
                    </div>
                </div>
                <%-- <div  style="font-weight:bold; text-align:center; text-decoration:underline">MONEY RECEIPT</div>--%>
                <table width="100%">
                    <tr>
                        <td>
                            <p class="pull-right">
                                Authorised Signature For JTDC LTD.</p>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
