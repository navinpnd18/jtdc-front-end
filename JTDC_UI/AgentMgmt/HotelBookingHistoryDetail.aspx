<%--#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingHistoryDetail.aspx
// Description           : This page View Hotel booking detail
// Created by            :  Subhashree Chinaray
// Created on            :  05/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_GET_BOOKING_HISTORY]
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="AgentMgmt_HotelBookingHistoryDetail" CodeFile="HotelBookingHistoryDetail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>HotelBooking Details</title>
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
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
</head>
<body>
    <form id="form1" runat="server">
    <div class="print-option" runat="server" id="DivPrint">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <div class="table-responsive">
        <div id="viewTable">
            <h3 class="heading-text">
                Booking Details</h3>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Booking ref No.</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblBookingRef" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="Mobile">
                            Hotel Name</label>
                        <div class="col-sm-5">
                            <span class="colon">:</span>
                            <asp:Label ID="lblHotlNm" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            CheckIn date</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblcheckIn" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            CheckOut date</label>
                        <div class="col-sm-5">
                            <span class="colon">:</span>
                            <asp:Label ID="lblCheckOut" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Customer Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblCustNm" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="Mobile">
                            Address</label>
                        <div class="col-sm-5">
                            <span class="colon">:</span>
                            <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Status</label>
                        <div class="col-sm-10">
                            <span class="colon">:</span>
                            <asp:Label ID="lblststuas" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <%--
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Total Amnt <i class="ace-icon fa fa-inr icon-only bigger-110"></i> </label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTotalAmnt" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="Mobile">
                            Paid Amt<i class="ace-icon fa fa-inr icon-only bigger-110"></i></label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblPaidAmt" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="clearfix"></div>
                    </div>--%>
                    <h3 class="heading-text">
                        Payment Details</h3>
                    <div class="table-responsive">
                        <asp:GridView ID="grdPayment" ShowHeader="false" runat="server" class="table table-striped table-bordered table-hover"
                            AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("name")   %>'></asp:Label>
                                        <asp:Label ID="Label1" runat="server" Text="">&nbsp;&nbsp;(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TotalAmount" />
                            </Columns>
                        </asp:GridView>
                    </div>
                    <h3 class="heading-text">
                        Room Details</h3>
                    <div class="table-responsive">
                        <asp:GridView ID="grvRoomDetail" runat="server" class="table table-striped table-bordered table-hover"
                            AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="5%">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="RoomType" HeaderText="Room Type" />
                                <asp:BoundField DataField="AdultsNo" HeaderText="No Of Adult" />
                                <asp:BoundField DataField="ChildNo" HeaderText="No Of Child" />
                                <asp:BoundField DataField="intExtraPerson" HeaderText="Extra Person" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
        <asp:HiddenField ID="lblBillAmnt" runat="server" Value="0.00" />
    </div>
    </form>
</body>
</html>
