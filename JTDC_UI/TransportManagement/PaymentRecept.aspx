<%@ page language="C#" autoeventwireup="true" inherits="PaymentRecept" CodeFile="PaymentRecept.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Money Receipt</title>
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
            height: 30px;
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
    <table class="table table-bordered">
  <tr>
    <td colspan="7"><h4>Visitor Details</h4></td>
  </tr>
  <tr>
    <td width="150">Visitor Name</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblVisitorNm" runat="server" ></asp:Label></td>
    <td width="40"></td>
    <td width="150">Visitor Address </td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblAddress" runat="server"></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Mobile No.</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblMob" runat="server"></asp:Label></td>
    <td>&nbsp;</td>
    <td width="150">Pick up From-To</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblFrom" runat="server" ></asp:Label> - <asp:Label ID="lblTo" runat="server"></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Pick up Date</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblPickUpDate" runat="server"></asp:Label></td>
    <td>&nbsp;</td>
    <td width="150">Pick up Time</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblTime" runat="server" ></asp:Label></td>
  </tr>

  <tr>
    <td colspan="7"><h4>Transporter Details</h4></td>
  </tr>
  <tr>
    <td width="150"> Name</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblTransporterNm" runat="server"></asp:Label></td>
    <td width="40"></td>
    <td width="150">Contact Person</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblContact" runat="server" ></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Address</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lbladds" runat="server" ></asp:Label></td>
    <td>&nbsp;</td>
    <td width="150">Contact No</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblContactNo" runat="server"></asp:Label></td>
  </tr>

  <tr>
    <td colspan="7"><h4>Bill Details</h4></td>
  </tr>
  <tr>
    <td width="150">Ticket No</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblTicketNo" runat="server"></asp:Label></td>
    <td>&nbsp;</td>
    <td width="150">Bill Date</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblBilldate" runat="server"></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Total Bill Amount </td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lbltotBill" runat="server"></asp:Label></td>
    <td width="40"></td>
    <td width="150">Paid Amount</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblPaidAmount" runat="server"></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Receipt No.</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblReptNo" runat="server"></asp:Label></td>
    <%--<td>&nbsp;</td>
    <td width="150">MR No.</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="Label34" runat="server" Text="KKHJ66777"></asp:Label></td>--%>
  </tr>
</table>
    </div>
    </form>
</body>
</html>
