<%@ Page Language="C#" AutoEventWireup="true" CodeFile="JTDCPropertyDetails.aspx.cs" Inherits="PropertyMgmt_JTDCPropertyDetails" %>

<!DOCTYPE html>

<html lang="en">
<head id="Head1" runat="server">
    <title>Property Details</title>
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
      <div class="addTable">
        <div class="form-horizontal">
          <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> State</label>
            <div class="col-sm-8"> <span class="colon">:</span> <asp:Label ID="lblState" runat="server" Text=" "></asp:Label></div>
          </div>
          <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> District </label>
            <div class="col-sm-8"> <span class="colon">:</span> <asp:Label ID="lblDistrict" runat="server" Text=" "></asp:Label></div>
          </div>
          <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> Location </label>
            <div class="col-sm-8"> <span class="colon">:</span> <asp:Label ID="lblLocation" runat="server" Text=" "></asp:Label></div>
          </div>   
           <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> Latitude</label>
            <div class="col-sm-8"> <span class="colon">:</span> <asp:Label ID="lblLatitude" runat="server" Text=" "></asp:Label></div>
          </div>
          <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> Longitude </label>
            <div class="col-sm-8"> <span class="colon">:</span> <asp:Label ID="lblLongitude" runat="server" Text=" "></asp:Label></div>
          </div>
          <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> Pin </label>
            <div class="col-sm-8"> <span class="colon">:</span> <asp:Label ID="lblPin" runat="server" Text=" "></asp:Label></div>
          </div>   
          <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> Property Details </label>
            <div class="col-sm-8"> <span class="colon">:</span>  <asp:Literal ID="ltrDetails" runat="server"></asp:Literal></div>
          </div>                
        </div>
      </div>
    </form>
</body>
</html>
