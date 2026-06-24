<%--#region Page Info
//**********************************************************************************************
// File Name             : viewVehicleRateConfigDetail.aspx
// Description           : This page display Vehicle Local Rate detail
// Created by            :  Subhashree Chinaray
// Created on            :  30/09/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleTariff
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="TransportManagement_viewVehicleRateConfigDetail" CodeFile="viewVehicleRateConfigDetail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Local Rate Details</title>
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
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
    <!-- ace styles -->
    <%-- <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />--%>
</head>
<body>
    <form id="form1" runat="server">
    <div class="addTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Category Name</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblcatNm" runat="server" Text=" "></asp:Label></div>
                <label class="col-sm-3 control-label no-padding-right">
                    Vehicle Type
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblVType" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Amount Detail</label>

                     <div class="col-sm-9">
                     <span class="colon">:</span>
                    <asp:GridView ID="grvCat" runat="server" class="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="false" DataKeyNames="TLocalTarifId">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Upto Hr" DataField="UptoHRS"></asp:BoundField>
                            <asp:BoundField HeaderText="Upto Km" DataField="UptoKMS"></asp:BoundField>
                            <asp:BoundField HeaderText="Amount" DataField="Amount"></asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </div>
               
            </div>
               
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Extra Per Km Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblExtraKM" runat="server" Text=" "></asp:Label></div>
                <label class="col-sm-3 control-label no-padding-right">
                    Extra Per HR Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblExtraHR" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Description
                </label>
                <div class="col-sm-9">
                    <span class="colon">:</span>
                    <asp:Label ID="lblDescp" runat="server" Text=" "></asp:Label></div>
            </div>
            <%-- <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> Contact Us</label>
            <div class="col-sm-8"> <span class="colon">:</span> 
            <span> Department of Tourism Govt. of Jharkhand F.F.P Bhawan, 2nd Floor, Dhurwa, Ranchi-4.
                Phone: +91 651 2400981,Fax: +91 651 2400982 E-mail :<a href="https://mail.csmpl.com/owa/redir.aspx?C=0265cb4dd708411cbf35e556ef802c34&amp;URL=mailto%3ainfo%40jharkhandtourism.in"
                                    style="color: purple; text-decoration: underline;" target="_blank">info@jharkhandtourism.in</a></span>
            </div>
          </div>--%>
        </div>
    </div>
    </form>
</body>
</html>
