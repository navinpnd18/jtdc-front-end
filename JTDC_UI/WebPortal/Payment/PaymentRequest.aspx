<%@ page language="C#" autoeventwireup="true" inherits="Payment_PaymentRequest" CodeFile="PaymentRequest.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <title>Government of Jharkhand</title>
    <style>
        .paymet-details
        {
            margin: auto;
            width: 60%;
            background: #fff;
            border: 1px solid #ddd;
            margin-top: 3%;
            height:auto!important;
        }
        .paymet-heading
        {
            padding: 10px;
            background-color: #439EC9;
            color: #fff;
        }
        .paymet-heading h4
        {
            font-family: Sans-Serif;
            font-size: 18px;
            padding-top: 8px;
            margin: 2px;
        }
        .paymet-heading h4 span
        {
            font-size: 14px;
        }
        .paymet-heading img
        {
            margin-right: 10px;
            float: left;
            height: 53px;
        }
        .clr
        {
            clear: both;
        }
        .table-content
        {
            padding: 15px 15px 5px;
        }
        .table-content table
        {
            width: 100%;
            margin-bottom: 10px;
            background-color: transparent;
            border-collapse: collapse;
            border-spacing: 0;
            border: 1px solid #ddd;
            overflow-y: hidden;
            overflow-x: scroll;
            overflow: hidden;
        }
        .table-content table tr th
        {
            padding: 8px;
            line-height: 1.42857143;
            vertical-align: middle;
            border: 1px solid #ddd;
            background-color: #eee;
            font-size: 16px;
            font-family: sans-serif;
        }
        .table-content table tr td
        {
            padding: 6px;
            line-height: 1.7;
            vertical-align: middle;
            border: 1px solid #ddd;
            color: #6D6D6D;
            font-family: "Arial" ,sans-sarif;
            font-size: 14px;
            font-weight: 600;
        }
        .table-content table tr td span
        {
            font-weight: 400;
        }
        .text-red
        {
            color: #f00;
        }
        .btn
        {
            display: inline-block;
            color: #FFF !important;
            text-shadow: 0 -1px 0 rgba(0,0,0,0.25) !important;
            background-image: none !important;
            border: 5px solid #FFF;
            border-radius: 0;
            box-shadow: none !important;
            -webkit-transition: all ease .15s;
            transition: all ease .15s;
            cursor: pointer;
            vertical-align: middle;
            margin: 0;
            position: relative;
            background-color: #5cb85c !important;
            border-color: #5cb85c;
            height: 30px !important;
        }
        .float-right
        {
            float: right !important;
        }
         /*Set width for display in mobile */
         
        .setWidth
        {
            width:92%;
        }
       
    </style>
</head>
<body>
    <form id="Form1" runat="server">
    <!--Header Start-->
    <div class="paymet-details" id="divFirst" runat="server" >
        <div class="paymet-heading">
            <%--<img src="../../img/jtdclogo.png" />--%>
             <img src=" <%= ResolveUrl("~/img/jtdclogo.png") %> " />
            <h4>
                Jharkhand Tourism Development Corporation Ltd.<br />
                <span>Govt. of Jharkhand</span>
            </h4>
            <div class="clr">
            </div>
        </div>
        <div class="table-content">
            <table>
                <tr>
                    <th colspan="3">
                        <asp:Label ID="lblPaymentDetails" runat="server"></asp:Label>
                        
                    </th>
                </tr>
                <tr>
                    <td width="150">
                        Service Type
                    </td>
                    <td width="5">
                        :
                    </td>
                    <td>
                        <asp:HiddenField ID="hdnServiceId" runat="server" />
                        <asp:Label ID="lblCCode" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Payment Amount
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblTxnAmount" class="text-red" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trRefund" runat="server">
                    <td>
                        Refund Amount
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblRefundAmount" class="text-red" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trRefeNo" runat="server">
                    <td>
                        Reference No.
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblRefNo" class="text-red" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <asp:Button ID="btnMakePayment" class="btn float-right" runat="server" Text="Pay"
                            OnClick="btnMakePayment_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </form>
</body>
</html>
