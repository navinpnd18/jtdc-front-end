<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="PrintPaymentAcknowledgement" CodeFile="PrintPaymentAcknowledgement.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">

        MasterTitle = "Payment Receipt" 
    </script>
    <style>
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
            font-size: 26px;
            margin-top: 5px;
            margin-bottom: 5px;
        }
        .print-header img
        {
            height: 100px;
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
            padding: 5px 0px 15px;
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
            min-width: 291.5px;
            text-align: left;
        }
        .data-contrils2
        {
            min-width: 68%;
        }
        .data-contrils3
        {
            min-width: 83.6%;
        }
        .data-contrils4
        {
            min-width: 88.3%;
        }
    </style>
    <script type="text/javascript">


        function pageLoad() {

            numinwrd('<%=hdndrawnOn.ClientID%>');

            var location_detl_hdr = 'Money Receipt';
            var location_detl_body_cnt = 'PrintMoneyReceipt.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $('#mainContent_hdnpaymentId').val();

                openPageModal(location_detl_hdr, location_detl_body_cnt + "?PaymentId=" + thisId, location_detl_ftr, frm_hit);
            });


        }

        function numinwrd(ctrl) {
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
            document.getElementById('mainContent_lblsumRs').innerHTML = finalw + " Rupees Only";

            if (arr[1] != '00' && arr[1] != '0' && arr[1] != '') {

                var numbr = arr[1];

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

                document.getElementById('mainContent_lblsumRs').innerHTML = number1 + " rupees and " + finalw + " paisa Only";

            }


        }
        //function ctck() {
        //    var sds = document.getElementById("dum"); if (sds == null) { alert("You are using a free package.\n You are not allowed to remove the tag.\n"); } var sdss = document.getElementById("dumdiv"); if (sdss == null) { alert("You are using a free package.\n You are not allowed to remove the tag.\n"); }
        //}
        //document.onload = "ctck()";
    </script>
    <!-- Script by hscripts.com -->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="pull-right">
        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
            class="fa fa-print" aria-hidden="true"></i></a>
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
                    Service Tax Number :
                    <asp:Label ID="lblServiceTaxNo" Text="AABCJ4014DSD002" runat="server"></asp:Label></p>
            </center>
            <div class="clearfix">
            </div>
        </div>
        <div class="printbody">
            <div class="table-responsive" id="viewTable" style="text-align: center">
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
                    <div class="data-contrils ">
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
    <asp:HiddenField ID="hdnpaymentId" Value="0" runat="server" />
</asp:Content>
