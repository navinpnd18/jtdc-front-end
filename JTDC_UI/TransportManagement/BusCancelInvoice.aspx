<%@ page language="C#" autoeventwireup="true" inherits="BusCancelInvoice" CodeFile="BusCancelInvoice.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Cancel Receipt</title>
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
    <script type="text/javascript" language="javascript">
        PrintMe = "yes";
        </script>
</head>
<body>
    <form id="form1" runat="server">
  <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <h4 class="margint-35">Booking Details</h4>
  <div class="addTable marginb-25">
    <div class="form-horizontal">
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="txtEmailId"> Location From</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-1 col-sm-2 col-sm-offset-1" for="ddlAgentName"> Location To</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblTo" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="txtEmailId"> Bus Name</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblBusNm" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="txtEmailId"> Date Of Journey</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblDateJourny" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="txtEmailId"> Departure Time</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="txtDeparture" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Arrival Time</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="txtArrival" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="ddlAgentName"> Seat Nos</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblNoOfPerson" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Ticket No</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblTktNo" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="ddlAgentName"> Tot.Fare (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblFare" runat="server" Text=" "></asp:Label>
        </div>
         <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> VAT (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblVat" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
       <label class="col-lg-1 col-sm-2" for="ddlAgentName"> Deducted Amount</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblDedcted" runat="server" Text=" "></asp:Label>
        </div>
      <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Refund Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblRefund" runat="server" Text=" "></asp:Label>
        </div>
      </div>
    </div>
  </div>
  
  
    </form>
</body>
</html>
