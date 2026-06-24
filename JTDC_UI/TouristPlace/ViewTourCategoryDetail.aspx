
<%--#region Page Info
////**********************************************************************************************
//// File Name             : ViewTourCategoryDetail.aspx
//// Description           : This page is for View TOUR CATEGORY
//// Created by            :  Subhashree Chinaray
//// Created on            :  20/06/2016
//// Modification History  :
////                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
////Function Name          : 
//// Procedures Used       :  USP_JTDC_TOUR_CATEGORY
//// **********************************************************************************************'*****************
//#endregion--%>
<%@ page language="C#" autoeventwireup="true" inherits="TouristPlace_ViewTourCategoryDetail, App_Web_viewtourcategorydetail.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Category Detail</title>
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
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div>
    <div class="table-responsive">
        <div class="form-horizontal">
         
        <div class="addTable">
    
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="20%">Category Name(In English)</td>
                    <td width="1%" valign="top">:</td>
                    <td width="30%" valign="top">
                        <asp:Label ID="lblCatE" runat="server" Text="Label"></asp:Label>
                       </td>
                    
                    <td width="20%" valign="top">Category Name (In Hindi)</td>
                    
                    <td width="20%" style="width: 0%" valign="top">:</td>
                    
                    <td width="40%" valign="top">
                        <asp:Label ID="lblCatH" runat="server" 
                            Text="Label"></asp:Label>
                      </td>
                    
                  </tr>
                   <tr>
                    <td width="20%" valign="top">Snippet (In English)</td>
                    <td valign="top">:</td>
                    <td colspan="4">
                        <asp:Label ID="lblSnipE" runat="server" Text="Label"></asp:Label>
                       </td>
                   
                  </tr>
                   <tr>
                    <td width="20%" valign="top">Snippet (In Hindi)</td>
                    <td valign="top">:</td>
                    <td colspan="4">
                        <asp:Label ID="lblSnipH" runat="server" Text="Label"></asp:Label>
                       </td>
                   
                  </tr>
                     <tr>
                    <td width="20%" valign="top">Sequence No. </td>
                    <td valign="top">:</td>
                    <td style="margin-left: 40px">
                        <asp:Label ID="lblSqNo" runat="server" Text="Label"></asp:Label>
                         </td>
                    
                    <td>&nbsp;</td>
                    
                    <td width="20%" style="width: 0%">&nbsp;</td>
                    
                    <td width="20%" style="width: 5%">
                        &nbsp;</td>
                    
                  </tr>
                      </table> 
                   
        </div>
        </div>
      </div>
    </div>
    
    </form>
</body>
</html>
