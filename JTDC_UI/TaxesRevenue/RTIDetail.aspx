<%@ page language="C#" autoeventwireup="true" inherits="TaxesRevenue_RTIDetail" CodeFile="RTIDetail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE >

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>RTI Details</title>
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
           
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Token Id</td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%" 
                                >
                                <asp:Label ID="lblPkgNm" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblTokenId" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder" 
                               >
                                Application Date</td>
                            <td width="1%" 
                               >
                                :</td>
                            <td width="20%" 
                              >
                                <asp:Label ID="lblAppdt" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Applicant Name</td>
                            <td valign="top">
                               :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblDescp" runat="server" Text=" "></asp:Label>
                                <%--Ranchi the capital of Jharkhand, is rightly called the 
                        City of Waterfalls. Blessed with the best of nature, Ranchi captivates your soul 
                        with authority. It is so rich in mineral resources that it is also called as the 
                        ‘Manchester of the East--%>
                                <asp:Label ID="lblApplicantName" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Email Id</td>
                            <td width="20%" style="width: 0%">
                                :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblmailId" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                    <td style="font-weight: bold">Location</td>
                    <td>:</td>
                    <td rowspan="1">   Located in the Pat region of Chota Nagpur Plateau</td>
                  </tr>--%>
                        <tr>
                            <td style="font-weight: bold">
                                Phone</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblPhone" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Mobile</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblMobile" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Address</td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Pincode</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblPincode" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Country</td>
                            <td>
                                :
                            </td>
                            <td>
                                
                                <asp:Label ID="lblCountry" runat="server" Text=""></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                State</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblState" runat="server" Text=""></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Gender</td>
                            <td valign="top">
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblGender" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Citizen</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblCitizen" runat="server" Text=""></asp:Label>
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
                            <td valign="top" style="font-weight: bold">
                                Identity Type</td>
                            <td valign="top">
                                :</td>
                            <td>
                                <asp:Label ID="lblIdType" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                ID Proof</td>
                            <td>
                                :</td>
                            <td>
                                <a id="anchViewID" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                BPL 
                                card holder 
                            </td>
                            <td valign="top">
                               :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblInclu" runat="server" Text=" "></asp:Label>
                                <%--Tour Guide, Monument Fee, Transport are included in tour package. Also All 
                        transfers &amp; sightseeing by AC BUS(Vehicles are on point to point bases not at 
                        Disposal)--%>
                                <asp:Label ID="lblBPL" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder">
                                BPL Card No/File.</td>
                            <td width="20%" style="width: 0%">
                               :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblBPLcard" runat="server" Font-Bold="true" Text=""></asp:Label>
                          
                                    <a id="anchView" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a>
                              
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Issue Year</td>
                            <td valign="top">
                               :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblExclu" runat="server" Text=" "></asp:Label>
                                <%-- Package excludes any type of transportation &amp; stay, which is not mentioned in 
                         itinerary, Shopping.--%>
                                <asp:Label ID="lblIssuyr" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Issue Authority</td>
                            <td width="20%" style="width: 0%">
                               :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblIssueAuth" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Subject</td>
                            <td valign="top">
                               :
                            </td>
                            <td width="20%" style="width: -40%">
                                <%--<table class="table table-striped table-bordered table-hover">
                        <thead>
                            <tr>
                                <th>
                                    Day</th>
                                <th>
                                    Origin</th>
                                <th>
                                    Departure time</th>
                                <th>
                                    Destination</th>
                                <th>
                                    Arrival time</th>
                                <th>
                                    Particulars</th>
                            </tr>
                            </thead>
                           
                            <tr>
                                <td>
                                    1</td>
                                <td>
                                    Ranchi</td>
                                <td>
                                    6.00 AM</td>
                                <td>
                                    Ranchi</td>
                                <td>
                                    8.30AM</td>
                                <td>
                                  Start From TIC, Ranchi</td>
                            </tr>
                        </table>--%>
                                <asp:Label ID="lblSub" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Information</td>
                            <td width="20%" style="width: 0%">
                               :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblInfo" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Attached Document</td>
                            <td valign="top">
                               :</td>
                            <td width="20%" style="width: -40%">
                                <a id="anchViewDocu" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a>
                            </td>
                            <td width="20%" style="width: -10%" valign="top" style="font-weight: bold">
                                &nbsp;</td>
                            <td width="20%" style="width: 0%">
                                &nbsp;</td>
                            <td width="20%" style="width: 5%">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold" colspan="6">
                                Transaction Information</td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold" colspan="6">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Transaction Date</td>
                            <td>
                                :
                            </td>
                            <td>
                                
                                <asp:Label ID="lblTdate" runat="server"></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Transaction Message</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblTmessage" runat="server"></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Transaction Ref No.</td>
                            <td valign="top">
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblTref" runat="server"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Bank Transaction Ref No.</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblBref" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold" colspan="6">
                                Action Taken Information</td>
                        </tr>
                    
                        <tr>
                            <td valign="top" style="font-weight: bold" colspan="6">
                                &nbsp;</td>
                        </tr>
                    
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Status</td>
                            <td valign="top">
                               :</td>
                            <td width="20%" style="width: -40%">
                             
                                <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%" valign="top" style="font-weight: bold">
                                Document</td>
                            <td width="20%" style="width: 0%" valign="top">
                                :</td>
                            <td width="20%" style="width: 5%" valign="top">
                                 <a id="anchRemarkDocu" runat="server" class="btn btn-xs bigger btn-info" 
                                        target="_blank" title="View Document"></a></td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Remark Given</td>
                            <td valign="top">
                                :</td>
                            <td colspan="4">
                                <asp:Label ID="lblRemarkGiven" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        </table>
                </div>
           
        </div>
    </div>
    </form>
</body>
</html>
