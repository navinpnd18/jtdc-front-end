
<%--#region Page Info
//**********************************************************************************************
// File Name             : LocalSiteSeeingBookingDetail.aspx
// Description           : This page View Local site seeing receipt
// Created by            :  Subhashree Chinaray
// Created on            :  02/11/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_LocalSitePackage,USP_JTDC_Tour_DynamicPayment
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="TaxesRevenue_LocalSiteSeeingBookingDetail" CodeFile="LocalSiteSeeingBookingDetail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Local SiteSeeing Booking Detail</title>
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
  <h5 class="heading-text">
        Visitor Details</h5>
    <div class="form-horizontal">
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Name</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblName" runat="server" Text=""></asp:Label>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="Mobile">
                Mobile</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblMbl" runat="server" Text=""></asp:Label>
            </div>
            <div class="clearfix">
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Email-Id</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblEmailId" runat="server" Text=""></asp:Label>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                Address</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2" for="txtEmailId">
                No of Adult</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblnoofAdlt" runat="server" Text=""></asp:Label>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                No of Child</label>
            <div class="col-sm-3">
             <span class="colon">:</span>
                <asp:Label ID="lblnoOfchild" runat="server" Text=""></asp:Label>
            </div>
            <div class="clearfix">
            </div>
        </div>
    </div>
   
        <h5 class="heading-text">
            Booking Details
        </h5>
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2 ">
                    Ticket No</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblInvNo" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2 " >
                    Package Name</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblpackgNm" runat="server"></asp:Label>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2">
                    Booking Date</label>
                <div class="col-sm-3">
                <span class="colon">:</span>
                    <asp:Label ID="lblbookingdt" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2" >
                    No of Package for visit</label>
                <div class="col-sm-4">
                <span class="colon">:</span>
                    <asp:Label ID="lblNoofPackage" runat="server" Text=""></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2" for="txtEmailId">
                    Departure Time</label>
                <div class="col-sm-3">
                <span class="colon">:</span>
                    <asp:Label ID="lbldeptime" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2" >
                    Arrival Time</label>
                <div class="col-sm-4">
                <span class="colon">:</span>
                    <asp:Label ID="lblaritime" runat="server" Text=""></asp:Label>
                </div>
            </div>
           
            <div class="form-group">
                <label class="col-sm-2" >
                    Package Iteration</label>
                <div class="col-sm-10">
                <span class="colon">:</span>
                    <asp:Label ID="lblpkgIter" runat="server" Text=""></asp:Label>
                </div>
               
            </div>
             <div class="form-group">
                <label class="col-sm-2" >
                    Snippet</label>
                <div class="col-sm-10">
                    <span class="colon">:</span>
                    <asp:Label ID="lblsnpt" runat="server" Text=""></asp:Label>
                </div>
            </div>
             <div class="form-group">
                <label class="col-sm-2" for="txtEmailId">
                   Transaction date</label>
                <div class="col-sm-3">
                <span class="colon">:</span>
                    <asp:Label ID="lblTdate" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2" >
                   Transaction Message</label>
                <div class="col-sm-4">
                <span class="colon">:</span>
                    <asp:Label ID="lblTmessage" runat="server" Text=""></asp:Label>
                </div>
            </div>
           
            <div class="form-group">
                <label class="col-sm-2" for="txtEmailId">
                    Transaction Reference No</label>
                <div class="col-sm-3">
                <span class="colon">:</span>
                    <asp:Label ID="lblTref" runat="server" Text=""></asp:Label>
                </div>
                <label class="col-sm-2" >
                    Bank Reference No</label>
                <div class="col-sm-4">
                <span class="colon">:</span>
                    <asp:Label ID="lblBnkRef" runat="server" Text=""></asp:Label>
                </div>
            </div>
           
            <h5 class="heading-text">
                Passenger Details</h5>
            <div class="row">
                <div class="col-sm-12 col-xs-12 no-padding">
                    <div class="table-responsive">
                        <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                            HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="intBookingId">
                            <Columns>
                                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="45px">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Title" DataField="Title" />
                                <asp:BoundField HeaderText="Name" DataField="Name" />
                                <asp:BoundField HeaderText="Age" HeaderStyle-Width="75px" DataField="Age" />
                               
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
         
                <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPaymentDetails_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                Payment Detail
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("vchInvoiceNo") %>'></asp:Label>
                                <%-- (--%>
                                <%-- <asp:Label ID="lblTaxPercentage" runat="server" Text='<%# Eval("TaxPercentage") %>'></asp:Label>%)--%>
                                <%--(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)--%>
                            </ItemTemplate>
                            <%--<FooterTemplate>
                                <asp:Label ID="lblTotal" runat="server" Text="Total Payable"></asp:Label>
                                (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                            </FooterTemplate>--%>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("numbaseAmt") %>'></asp:Label>
                            </ItemTemplate>
                            <%--<FooterTemplate>
                                <asp:Label ID="lblTotalPayable" runat="server"></asp:Label>
                            </FooterTemplate>--%>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                            No Records Found.
                        </div>
                    </EmptyDataTemplate>
                    <HeaderStyle Font-Bold="True" />
                    <PagerStyle CssClass="paging" />
                </asp:GridView>
            
        </div>
    
    <asp:HiddenField ID="hdnbasicAmt" runat="server" Value="0.00" />
    <asp:HiddenField ID="hdnCreatedOn" runat="server" />
    <asp:HiddenField ID="hdnBokingId" runat="server" Value="0" />
    </form>
</body>
</html>
