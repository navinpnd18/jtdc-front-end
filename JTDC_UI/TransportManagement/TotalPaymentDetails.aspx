<%@ page language="C#" autoeventwireup="true" inherits="TotalPaymentDetails" CodeFile="TotalPaymentDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Payment History</title>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <style type="text/css">
        body
        {
            font-family: Arial;
            font-size: 10pt;
            margin-top: 2;
        }
        .modalBackground
        {
            background-color: Black;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            width: 400px;
            height: 150px;
            border: 3px solid #ec4444;
            border-radius: 12px;
            padding: 0;
        }
        .modalPopup .header
        {
            background-color: #ec4444;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
            padding-top: 0px;
            margin-top: 0;
        }
        .modalPopup .body
        {
            padding: 10px;
            min-height: 50px;
            text-align: center;
            font-weight: bold;
        }
        .modalPopup .footer
        {
            padding: 0px;
        }
        .modalPopup .yes, .modalPopup .no
        {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }
        .modalPopup .yes
        {
            background-color: #ec4444;
            border: 1px solid #0DA9D0;
        }
        .modalPopup .no
        {
            background-color: #ec4444;
            border: 1px solid #5C5C5C;
        }
    </style>
    <script type="text/javascript" language="javascript">
        PrintMe = "yes";
        </script>
         <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'/>
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <div class="table-responsive">
                            <table border="1" cellspacing="1" cellpadding="1">
                                <thead>
                                    <tr>
                                        <th>
                                            Actual Amt.
                                        </th>
                                        <th>
                                            Extra Hr taken
                                        </th>
                                        <th>
                                            Extra Hr Amt.
                                        </th>
                                        <th>
                                            Extra KM taken
                                        </th>
                                        <th>
                                            Extra KM Amt.
                                        </th>
                                        <th>
                                            Total Amt.
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblActualAmt" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblExtraHrtaken" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblExtraHrAmt" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblExtraKMtaken" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblExtraKMAmt" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblTotalAmt" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                  
                       
    </div>
    </form>
</body>
</html>
