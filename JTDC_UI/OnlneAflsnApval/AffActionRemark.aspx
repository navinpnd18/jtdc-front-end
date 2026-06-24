<%--#region Page Info
//**********************************************************************************************
// File Name             : AffActionRemark.aspx
// Description           : This page display details remark of Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  08/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_HOTEL_AFFILIATION_DETAILS
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="OnlneAflsnApval_AffActionRemark" CodeFile="AffActionRemark.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Hotel Details</title>
    <script type="text/javascript">
        MasterTitle = "Action Remark";

        printMe = true;
    </script>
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
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="table-responsive">
        <div class="form-horizontal">
           
           
                <h4 class="modal-title" id="H5">
                   Remark
                </h4>
             
                    <asp:GridView ID="grdRemark" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        DataKeyNames="intAfflSts" HeaderStyle-CssClass="GVHeader" 
                        onrowdatabound="grdRemark_RowDataBound" >
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                                <ItemStyle  Width="5%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Action Tacken By" ItemStyle-Width="20%" DataField="vchactiontakenby" ControlStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField HeaderText="Date" ItemStyle-Width="25%" DataField="dtmapproveddt" ControlStyle-Width="25%"></asp:BoundField>
                            <asp:BoundField HeaderText="Remark" ItemStyle-Width="40%"  DataField="vchRemark"  ControlStyle-Width="60%"></asp:BoundField>
                          
                        </Columns>
                        <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Remark Given.
                            </div>
                        </EmptyDataTemplate>
                        <HeaderStyle Font-Bold="True" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
               
        </div>
    </div>
    </form>
</body>
</html>
