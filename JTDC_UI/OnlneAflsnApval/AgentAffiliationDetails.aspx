<%@ page language="C#" autoeventwireup="true" inherits="AgentAffiliationDetails" CodeFile="AgentAffiliationDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>Sales Agent Details</title>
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
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <br />
    <br />
    <div class="table-responsive">
        <div class="form-horizontal print-header">
            <div class="well well-sm custom_color">
                <h4 class="modal-title" id="H2">
                    Sales Agent Details
                </h4>
                <div class="addTable table-responsive">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Application No
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblPkgNm" runat="server" Text=""></asp:Label>
                                <asp:Label ID="lblAppNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder">
                                Sales Agent Name
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblAgentNm" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Address
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblAdress" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                Address Proof
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:LinkButton ID="lnkAddressProof" runat="server" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" OnClick="lnkAddressProof_Click" ToolTip="Download Document">Download Document</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Contact Person Name
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%" valign="top">
                                <asp:Label ID="lblDescp" runat="server" Text=""></asp:Label>
                                <%--Ranchi the capital of Jharkhand, is rightly called the 
                        City of Waterfalls. Blessed with the best of nature, Ranchi captivates your soul 
                        with authority. It is so rich in mineral resources that it is also called as the 
                        ‘Manchester of the East--%>
                                <asp:Label ID="lblContactPerson" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                Mobile No
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblMbl" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                    <td style="font-weight: bold">Location</td>
                    <td>:</td>
                    <td rowspan="1">   Located in the Pat region of Chota Nagpur Plateau</td>
                  </tr>--%>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Land Line No
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%" valign="top">
                                <asp:Label ID="lblLandNo" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                Email Id
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblEmail" Width="200px" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Country
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%" valign="top">
                                <asp:Label ID="lblCountry" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                City
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblCity" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                PIN
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%" valign="top">
                                <asp:Label ID="lblPIN" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                &nbsp;
                            </td>
                            <td width="20%" style="width: 0%">
                                &nbsp;
                            </td>
                            <td width="20%" style="width: 5%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Registration Under Department of Tourism
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblRegUnderDeptTourism" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder" valign="top">
                                State Name
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblRegUnderDeptTourism_State" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr id="trRegDeptTour" runat="server">
                            <td style="font-weight: bold">
                                Registration Under Department of Tourism No
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblRegUnderDeptTourismNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Registration Under Department of Tourism File
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:LinkButton ID="lnkRegDeptTour" OnClick="lnkRegDeptTour_Click" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" runat="server" ToolTip="Download Document">Download Document</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Registration Under Shop &amp; Establishment Act No
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblRegUnderShopEstNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder" valign="top">
                                Registration Under Shop &amp; Establishment Act File
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:LinkButton ID="lnkRegShopEstFile" OnClick="lnkRegShopEstFile_Click" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" runat="server" ToolTip="Download Document">Download Document</asp:LinkButton>
                            </td>
                        </tr>
                        <tr style="display: none">
                            <td style="font-weight: bold">
                                ServiceTax No.
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblServiceTaxNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Service Tax File
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <%--  
                               <a id="anchServiceTax" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a>--%>
                                <asp:LinkButton ID="DownloadLnk_ServiceTax" OnClick="DownloadLnk_ServiceTax_Click"
                                    class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Document</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                PanCard No.
                            </td>
                            <td>
                                :
                            </td>
                            <td style="margin-left: 120px">
                                <asp:Label ID="lblPanCardNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                PanCard File
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <%--<a id="anchPanCard" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a>--%>
                                <asp:LinkButton ID="DownloadLnk_PanCard" OnClick="DownloadLnk_PanCard_Click" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" runat="server" ToolTip="Download Document">Download Document</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Labour Licence No.
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblLabourLicNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                LabourLicense File
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <%-- <a id="anchLabour" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a>--%>
                                <asp:LinkButton ID="DownloadLnk_Labour" OnClick="DownloadLnk_Labour_Click" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" runat="server" ToolTip="Download Document">Download Document</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold" valign="top">
                                Other Document No.
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblOtherNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder" valign="top">
                                Other File
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <%--     <a id="anchOther" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a>--%>
                                <asp:LinkButton ID="DownloadLnk_Other" OnClick="DownloadLnk_Other_Click" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" runat="server" ToolTip="Download Document">Download Document</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold" valign="top">
                                GSTIN State
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblGstinSt" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder" valign="top">
                                State Code
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblStateCode" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold" valign="top">
                                Aadhar No.
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblAadhar" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder" valign="top">
                                &nbsp;
                            </td>
                            <td valign="top">
                                &nbsp;
                            </td>
                            <td valign="top">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold" valign="top">
                                GSTIN No.
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblGSTINNo" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder" valign="top">
                                GSTIN File
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:LinkButton ID="DownloadLnk_GSTIN" runat="server" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" OnClick="DownloadLnk_GSTIN_Click" ToolTip="Download Document">Download Document</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Approved Date
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblApprDt" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Approved Authority
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblApprAuth" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Approval Status
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblApprSts" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Payment Status
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblPaysts" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Contract From
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblFrom" runat="server" Text=""></asp:Label>
                                <asp:Label ID="lblContractFrm" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Contract To
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblContractTo" runat="server" Text=""></asp:Label>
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
                                Block/Unblock Status
                            </td>
                            <td>
                                :
                            </td>
                            <td style="margin-left: 40px">
                                <asp:Label ID="lblBlkSts" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Effective From
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblEffdt" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Cancel Status
                            </td>
                            <td>
                                :
                            </td>
                            <td style="margin-left: 40px">
                                <asp:Label ID="lblCanlSts" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Cancelled On
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblcanldt" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold" valign="top">
                                Cancel Remark
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td style="margin-left: 40px" valign="top">
                                <asp:Label ID="lblCanclRemark" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder" valign="top">
                                Cancelled By
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblcancelBy" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold" valign="top">
                                Refund Status</td>
                            <td valign="top">
                                :</td>
                            <td style="margin-left: 40px" valign="top">
                                <asp:Label ID="lblrefund" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder" valign="top">
                                &nbsp;</td>
                            <td valign="top">
                                &nbsp;</td>
                            <td valign="top">
                                &nbsp;</td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="addTable well well-sm custom_color table-responsive">
                <table border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="15%" style="font-weight: bolder">
                            Details of Vehicle Fleet
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblDetailsFleet" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
            <div class="well well-sm custom_color">
                <h4 class="modal-title" id="H4">
                    Bank Details
                </h4>
                <div class="addTable table-responsive">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Bank Name
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                                <asp:Label ID="lblBnkNm" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder">
                                Branch Name
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblBrnchNm" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                IFSC Code
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="Label4" runat="server" Text=""></asp:Label>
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
                                <asp:Label ID="lblIFSCCode" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                Account No
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblAccntNo" runat="server" Text=""></asp:Label>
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
            <div class="well well-sm custom_color">
                <h4 class="modal-title" id="H1">
                    Payment Details
                </h4>
                <div class="addTable table-responsive">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Amount
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder">
                                Payment Status
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblPaymentsts" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Bank Ref. No.
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblbnkRefNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                Transaction Ref. No.
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lbltrancRefNo" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Transaction Date
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblTransdate" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                &nbsp;
                            </td>
                            <td width="20%" style="width: 0%">
                                &nbsp;
                            </td>
                            <td width="20%" style="width: 5%">
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </div>


             <div class="well well-sm custom_color">
                <h4 class="modal-title" id="H3">
                    Refund Details
                </h4>
                <div class="addTable table-responsive">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Refund Mode
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblRefundMode" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder">
                                Cheque/DD No.
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblChequeDDNo" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                               Cheque/DD Issue date
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%" valign="top">
                                <asp:Label ID="lblIssuedate" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                 Refund Amount
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                 <asp:Label ID="lblRefAmount" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                              Remark
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                 <asp:Label ID="lblRemark" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                &nbsp;
                            </td>
                            <td width="20%" style="width: 0%">
                                &nbsp;
                            </td>
                            <td width="20%" style="width: 5%">
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </div>


        </div>
    </div>
    </form>
</body>
</html>
