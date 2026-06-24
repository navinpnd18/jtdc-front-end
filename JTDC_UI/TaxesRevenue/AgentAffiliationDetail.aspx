<%--#region Page Info
//**********************************************************************************************
// File Name             : AgentAffiliationDetails.aspx
// Description           : This page display detail status of  Agent Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  03/11/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_AGENT_AFFILIATION_DETAILS
// **********************************************************************************************'*****************
#endregion--%>
<%@ page language="C#" autoeventwireup="true" inherits="TaxesRevenue_AgentAffiliationDetail" CodeFile="AgentAffiliationDetail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Agent Details</title>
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
        rel='stylesheet'/>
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
            <div class="well well-sm custom_color">
            <h4 class="modal-title" id="H2">
                Agent Details
    </h4>
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Application No</td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%" 
                                >
                                <asp:Label ID="lblPkgNm" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblAppNo" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder" 
                               >
                                &nbsp;</td>
                            <td width="1%" 
                               >
                                &nbsp;</td>
                            <td width="20%" 
                              >
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Agent Name</td>
                            <td valign="top">
                                :</td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblAgentNm" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Address</td>
                            <td width="20%" style="width: 0%">
                                :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblAdress" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Contact Person Name</td>
                            <td valign="top">
                               :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblDescp" runat="server" Text=" "></asp:Label>
                                <%--Ranchi the capital of Jharkhand, is rightly called the 
                        City of Waterfalls. Blessed with the best of nature, Ranchi captivates your soul 
                        with authority. It is so rich in mineral resources that it is also called as the 
                        ‘Manchester of the East--%>
                                <asp:Label ID="lblContactPerson" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Mobile No</td>
                            <td width="20%" style="width: 0%">
                                :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblMbl" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                    <td style="font-weight: bold">Location</td>
                    <td>:</td>
                    <td rowspan="1">   Located in the Pat region of Chota Nagpur Plateau</td>
                  </tr>--%>
                        <tr>
                            <td style="font-weight: bold">
                                ServiceTax No.</td>
                            <td>
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblServiceTaxNo" runat="server"></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Service Tax File</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                               <a id="anchServiceTax" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a></td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                PanCard No.</td>
                            <td>
                                :</td>
                            <td style="margin-left: 120px">
                                
                                <asp:Label ID="lblPanCardNo" runat="server"></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                PanCard File</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <a id="anchPanCard" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a></td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Labour Licence No.</td>
                            <td>
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblLabourLicNo" runat="server"></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                LabourLicense File</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <a id="anchLabour" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a></td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Other Document No.</td>
                            <td>
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblOtherNo" runat="server"></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Other File</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <a id="anchOther" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a></td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Approved Date</td>
                            <td>
                                :
                            </td>
                            <td>
                                
                                <asp:Label ID="lblApprDt" runat="server"></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Approved Authority</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblApprAuth" runat="server"></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Approval Status</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblApprSts" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Payment Status</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblPaysts" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Contract From</td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblContractFrm" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Contract To</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblContractTo" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                    <td valign="top" class="style1" style="font-weight: bold">Room Type</td>
                    <td valign="top" class="style1">:</td>
                    <td class="style1">
                        Double AC </td>
                  </tr>--%><%-- <tr>
                    <td valign="top" class="style1" style="font-weight: bold">Vehicle Type with Price</td>
                    <td valign="top" class="style1">:</td>
                    <td class="style1">
                        Small Segment-1000/-,Medium Segment-2000/-,MUVs-2500/-,SUVs-15000/-</td>
                  </tr>--%>
                        <tr>
                            <td style="font-weight: bold">
                                Block/Unblock Status</td>
                            <td>
                                :</td>
                            <td style="margin-left: 40px">
                                <asp:Label ID="lblBlkSts" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Effective From</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblEffdt" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Transaction Date</td>
                            <td>
                                :</td>
                            <td style="margin-left: 40px">
                                <asp:Label ID="lblTdate" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Transaction Message</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblTmsg" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Transaction Ref No</td>
                            <td>
                                :</td>
                            <td style="margin-left: 40px">
                                <asp:Label ID="lblTref" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Bank Transaction Ref No</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblBref" runat="server"></asp:Label>
                            </td>
                        </tr>
                        </table>
                </div>
            </div>




            <div class="well well-sm custom_color">
            <h4 class="modal-title" id="H4">
       Bank Details
    </h4>
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Bank Name</td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%" 
                                >
                                <asp:Label ID="Label1" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblBnkNm" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder" 
                               >
                                Branch Name</td>
                            <td width="1%" 
                               >
                                :</td>
                            <td width="20%" 
                              >
                                <asp:Label ID="lblBrnchNm" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                IFSC Code</td>
                            <td valign="top">
                               :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="Label4" runat="server" Text=" "></asp:Label>
                                <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%>
                                <asp:Label ID="lblIFSCCode" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Account No</td>
                            <td width="20%" style="width: 0%">
                                :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblAccntNo" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%><%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%><%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%>
                        </table>
                </div>
            </div>
            
        </div>
    </div>
    </form>
</body>
</html>
