<%@ page language="C#" autoeventwireup="true" inherits="TouristPlace_ReportOnLocalSitepackagedetailsPopup, App_Web_reportonlocalsitepackagedetailspopup.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Local Sightseeing Detail</title>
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
 <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'/>
</head>
<body>
    <form id="form1" runat="server">
    

    

    <table class="table table-bordered">
            <tr>
              <td width="150">Package Name</td>
              <td width="10" align="center" >:</td>
              <td > <asp:Label ID="lblPackage" runat="server"></asp:Label> </td>
              <td width="150" >Package Iteration</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:Label ID="lblPackageIter" runat="server"></asp:Label>
            </td>
            </tr>
            <tr>
              <td>Snippet</td>
              <td align="center">:</td>
              <td colspan="4"><asp:Label ID="lblSnipt" runat="server" Text="Label"></asp:Label>
                  </td>
            </tr>
             <tr>
              <td width="150">Departure Time</td>
              <td width="20" align="center">:</td>
              <td>  <asp:Label ID="lblDptime" runat="server"></asp:Label></td>
              <td width="150">Arrival Time</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblArtime" runat="server"></asp:Label></td>
             
             
            </tr>
             <tr>
              <td width="150">Valid From</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblValidfrom" runat="server"></asp:Label></td>
              <td width="150">Valid To</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="lblValidto" runat="server"></asp:Label></td>
            
            </tr>
             <tr>
              <td width="150" valign="top">Price Details</td>
              <td width="20" align="center" valign="top">:</td>
              <td colspan="4">
              <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover" AutoGenerateColumns="false" DataKeyNames="PriceId">
                  <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate> <%#Container.DataItemIndex+1 %> </ItemTemplate>
                  </asp:TemplateField>
                <asp:BoundField DataField="CatS" HeaderText="Vehicle Name" />
                <asp:BoundField DataField="dcmPrice" HeaderText="Price" />
                </Columns>
                </asp:GridView></td>
            
            </tr>
            <tr>
              <td width="150">Description</td>
              <td width="20" align="center">:</td>
              <td colspan="4"><asp:Label ID="lblDescp" runat="server"></asp:Label></td>
            </tr>
            </table>
   
    </form>
</body>
</html>
