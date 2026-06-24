<%@ page language="C#" autoeventwireup="true" inherits="BusDtls" CodeFile="BusDtls.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Bus Details</title>
     <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <style type="text/css">
body {
	font-family: Arial;
	font-size: 10pt;
	margin-top: 2;
}
.modalBackground {
	background-color: Black;
}
.modalPopup {
	background-color: #FFFFFF;
	width: 400px;
	height: 150px;
	border: 3px solid #ec4444;
	border-radius: 12px;
	padding: 0;
}
.modalPopup .header {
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
.modalPopup .body {
	padding: 10px;
	min-height: 50px;
	text-align: center;
	font-weight: bold;
}
.modalPopup .footer {
	padding: 0px;
}
.modalPopup .yes, .modalPopup .no {
	height: 23px;
	color: White;
	line-height: 23px;
	text-align: center;
	font-weight: bold;
	cursor: pointer;
	border-radius: 4px;
}
.modalPopup .yes {
	background-color: #ec4444;
	border: 1px solid #0DA9D0;
}
.modalPopup .no {
	background-color: #ec4444;
	border: 1px solid #5C5C5C;
}
</style>
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->

    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'/>
    <!-- ace styles -->

    <%-- <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />--%>

</head>
<body>
    <form id="form1" runat="server">
    <div class="table-responsive">
    <table class="table table-bordered">
            <tr>
              <td width="150">Bus Name</td>
              <td width="10" align="center" >:</td>
              <td ><asp:Label ID="lblBusName" runat="server"></asp:Label> </td>
              <td width="150" >Address</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:Label ID="lblAddress" runat="server"></asp:Label>
            </td>
            </tr>
            <tr>
              <td>Mobile No.</td>
              <td align="center">:</td>
              <td><asp:Label ID="lblMob" runat="server"></asp:Label></td>
              <td>Contact Person Name </td>
              <td align="center">:</td>
              <td><asp:Label ID="lblContanct" runat="server"></asp:Label></td>
            </tr>
           <tr>
              <td width="150">Bus No</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblBusNo" runat="server"></asp:Label></td>
              <td width="150">Bus Type</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblBusType" runat="server"></asp:Label></td>
            </tr>
             <tr>
              <td width="150">No of Seats</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblNoSeats" runat="server"></asp:Label></td>
              <td width="150">Route Name</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblRouteNm" runat="server"></asp:Label></td>
            </tr>
             <tr>
              <td width="150">Block Seats</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblBlock" runat="server"></asp:Label></td>
              <td width="150">Price per KM</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblPrice" runat="server"></asp:Label></td>
            </tr>
            </table>
    </div>
    </form>
</body>
</html>
