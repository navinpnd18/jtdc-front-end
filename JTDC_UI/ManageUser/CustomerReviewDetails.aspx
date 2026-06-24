<%@ page language="C#" autoeventwireup="true" inherits="CustomerReviewDetails" CodeFile="CustomerReviewDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html>
<html lang="en">
    <head id="Head1" runat="server">
    <title>Review Details</title>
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
      <div>
        <div class="addTable" id="printdiv">
              <div class="well well-sm custom_color">
              <div class="form-horizontal">
                <div class="table-responsive">
                  <table border="0" cellspacing="0" cellpadding="0" >
                    <tr>
                      <td width="150px"><strong>Visitor Name</strong></td>
                      <td width="7px">:</td>
                      <td><asp:Label ID="lblVisitorNm" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                      <td><strong>Hotel Name</strong></td>
                      <td>:</td>
                      <td><asp:Label ID="lblHotelNm" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                      <td><strong>Title of Review</strong></td>
                      <td>:</td>
                      <td><asp:Label ID="lblReviewTitle" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                      <td><strong>Review</strong></td>
                      <td>:</td>
                      <td><asp:Label ID="LblReviewDtl" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                      <td><strong>Reviewed Status</strong></td>
                      <td>:</td>
                      <td><asp:Label ID="lblReviewSts" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                      <td><strong>Reviewed Date</strong></td>
                      <td>:</td>
                      <td><asp:Label ID="lblReviewDt" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                      <td><strong>Reviewed Remark</strong> </td>
                      <td>:</td>
                      <td><asp:Label ID="LblReviewedRemark" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                  </table>
              </div>
            </div>
          </div>
          <asp:GridView ID="grdReviewImg" runat="server" AutoGenerateColumns="False" CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive" DataKeyNames="ReviewId" HeaderStyle-CssClass="GVHeader" onrowdatabound="grdReviewImg_RowDataBound" Width="300px">
            <Columns>
            <asp:BoundField HeaderText="Sl #">
              <ControlStyle Width="55px" />
              <HeaderStyle Width="55px" />
              <ItemStyle Width="55px"  />
            </asp:BoundField>
            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
              <HeaderTemplate> Details </HeaderTemplate>
              <ItemTemplate>
                <asp:Image ID="imgReview" ImageUrl='<%# Eval("ImgNm") %>' Height="100px" Width="100px"  runat="server" />
              </ItemTemplate>
              <ControlStyle CssClass="noPrint"></ControlStyle>
              <FooterStyle CssClass="noPrint"></FooterStyle>
              
              
            </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
              <div class="norecords-found"> No Records Found. </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
          </asp:GridView>
        </div>
      </div>
    </form>
</body>
</html>
