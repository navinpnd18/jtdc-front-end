<%@ page language="C#" autoeventwireup="true" inherits="ArchiveTransporterDtls" CodeFile="ArchiveTransporterDtls.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Transporter Details</title>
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
              <td width="150">Transporter Name</td>
              <td width="10" align="center" >:</td>
              <td ><asp:Label ID="lblTransporter" runat="server" Text=" "></asp:Label> </td>
              <td width="150" >Address</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:Label ID="lblAddress" runat="server" Text=" "></asp:Label>,State-
                <asp:Label ID="lblState" runat="server" Text=" "></asp:Label>,City-
                <asp:Label ID="lblCity" runat="server" Text=" "></asp:Label>,Pin-
                <asp:Label ID="lblPin" runat="server" Text=" "></asp:Label>,
            </td>
            </tr>
            <tr>
              <td>Mobile No.</td>
              <td align="center">:</td>
              <td><asp:Label ID="lblMob" runat="server" Text=" "></asp:Label></td>
              <td>Contact Person Name </td>
              <td align="center">:</td>
              <td><asp:Label ID="lblContactPerson" runat="server" Text=" "></asp:Label></td>
            </tr>
            <tr>
              <td>Phone No</td>
              <td align="center">:</td>
              <td><asp:Label ID="lblPhone" runat="server" Text=" "></asp:Label></td>
              <td>FAX </td>
              <td align="center">:</td>
              <td><asp:Label ID="lblFax" runat="server" Text=" "></asp:Label></td>
            </tr>
           <tr>
              <td width="150">Registation No</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblRegistationNo" runat="server" Text=" "></asp:Label></td>
              <td width="150">Operation Status</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblOperationStatus" runat="server" Text=" "></asp:Label></td>
            </tr>
             <tr>
              <td width="150">Bank Name</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblBankNm" runat="server" Text=" "></asp:Label></td>
              <td width="150">Branch Name</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblBranchNm" runat="server" Text=" "></asp:Label></td>
            </tr>
            <tr>
              <td width="150">IFSC Code</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblIFSC" runat="server" Text=" "></asp:Label></td>
              <td width="150">Account No</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblAccountNo" runat="server" Text=" "></asp:Label></td>
            </tr>
            </table>
    </div>
    </form>
</body>
</html>
