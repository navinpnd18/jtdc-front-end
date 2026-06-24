<%--#region Page Info
//**********************************************************************************************
// File Name             : ViewDetailRequestedFormForAgencyRegd.aspx
// Description           : This page is used to display Agency Registration detail 
// Created by            :  Subhashree Chinaray
// Created on            :  29/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="OnlneAflsnApval_ViewDetailRequestedFormForAgencyRegd" CodeFile="ViewDetailRequestedFormForAgencyRegd.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Registration Detail</title>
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
    <div class="addTable form-horizontal">
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Agency Regd No.
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblAgencyRgdNo" runat="server" Text=""></asp:Label>
            </div>
            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                Agency Name</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblAngcyNm" runat="server" Text=""></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Address
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
            </div>
            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                Phone No.</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblPhn" runat="server" Text=""></asp:Label>
            </div>
        </div>
        <h4 class="margint-35">
            Office Location (K.M.)</h4>
        <div class="table-responsive">
            <table class="table table-striped table-bordered table-hover">
                <thead>
                    <tr>
                        <th width="10%">
                             From Bus Stand
                        </th>
                        <th width="10%">
                             From Railway St.
                        </th>
                        <th width="10%">
                             From Airport
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td class="style1">
                            <asp:Label ID="lblDistBus" runat="server" Text=""></asp:Label>
                        </td>
                        <td style="margin-left: 80px" class="style1">
                            <asp:Label ID="lblDistRail" runat="server" Text=""></asp:Label>
                        </td>
                        <td class="style1">
                            <asp:Label ID="lblDistAir" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Est. Date
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblEstDt" runat="server" Text=""></asp:Label>
            </div>
            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                Availability of Guide
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblIsGuide" runat="server" Text=""></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Director Name
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblDirctorNm" runat="server" Text=""></asp:Label>
            </div>
            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                Qualification
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblQualification" runat="server" Text=""></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-6 control-label no-padding-right">
                Registered under Shop and Establishment Act
            </label>
            <div class="col-sm-5">
                <span class="colon">:</span>
                <asp:Label ID="lblRegAct" runat="server" Text=""></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Registration No.
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblRegNo" runat="server" Text=""></asp:Label>
            </div>
            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                Regd File
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span> <a id="anchView" runat="server" class="btn btn-xs bigger btn-info"
                    target="_blank" title="View Document"></a>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Bank Name
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblBnkNm" runat="server" Text="" ></asp:Label>
            </div>
            <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                IFSC Code
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:Label ID="lblIfsc" runat="server" Text="" ></asp:Label>
            </div>
                    </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Account No
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblAccntNo" runat="server" Text= ></asp:Label>
                </div>
                <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                    Account Holder’s Name
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblAccHolderNm" runat="server" Text="" ></asp:Label>
                </div>
            </div>

        <div class="form-group">
            <label class="col-sm-6 control-label no-padding-right">
                No of Visitation held in State/Interstate
            </label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:Label ID="lblNoVisitatin" runat="server" Text="" ></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-6 control-label no-padding-right">
                Tourism Static Report sent to Department of Tourism
            </label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:Label ID="lblTourStctRpt" runat="server" Text="" ></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-6 control-label no-padding-right">
                Seating arrangement for tourist in Agency
            </label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:Label ID="lblStngArrng" runat="server" Text="" ></asp:Label>
            </div>
            
           
        </div>
         <div class="form-group">
            <label class="col-sm-6 control-label no-padding-right">
                No of seating arrangement
            </label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:Label ID="lblNoofStngArrg" runat="server" Text="" ></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-6 control-label no-padding-right">
                Details of own Vehicles/Bus
            </label>
            <div class="col-sm-6">
                <span class="colon">:</span>
                <asp:Label ID="lblDtlVehcl" runat="server" Text="" ></asp:Label>
            </div>
        </div>
       <%-- <div class="form-group">
            <label class="col-sm-6 control-label no-padding-right">
                Vehicle hired(Correspondence Justification)</label>
            <div class="col-sm-6">
                <span class="colon">:</span>
                
            </div>
        </div>--%>
         <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Vehicle hired
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblVehicleHired" runat="server" Text= ></asp:Label>
                </div>
                <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                    Correspondence Justification
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                   <asp:Label ID="lblJustifctn" runat="server" Text="" ></asp:Label>
                </div>
            </div>
        <div class="form-group">
            <label class="col-sm-8 control-label no-padding-right">
                Is there Visitor Book, Complaint Register, and Suggestion Register available in
                Agency</label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:Label ID="lblIsRegistr" runat="server" Text="" ></asp:Label>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-6 control-label no-padding-right">
                Other Information</label>
            <div class="col-sm-6">
                <span class="colon">:</span>
                <asp:Label ID="lblOtherInfo" runat="server" Text="" ></asp:Label>
            </div>
        </div>
       <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Status
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblSts" runat="server" Text= ></asp:Label>
                </div>
                <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                    Contract Period
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblContractFromTo" runat="server" Text="" ></asp:Label>

                </div>
            </div>
             <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Remark
                </label>
                <div class="col-sm-10">
                    <span class="colon">:</span>
                    <asp:Label ID="lblRmrk" runat="server" Text= ></asp:Label>
                </div>
             
            </div>
        <h4 >
            Verification 
            Info</h4>
            <div class="addTable">
        <div class="form-group ">
            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                Attached File
            </label>
            <div class="col-sm-8">
               <span class="colon">:</span> <%--<a id="VerifyFile" runat="server" class="btn btn-xs bigger btn-info"
                    target="_blank" title="View Document"></a>--%>

                    <asp:LinkButton ID="DownloadLnk" OnClick="DownloadLnk_Click" class="btn  btn-xs bigger btn-info"
                    Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
            </div>
          
        </div>
         <div class="form-group ">
          
            <label class="col-sm-2 control-label no-padding-right">
                Verified Remark
            </label>
            <div class="col-sm-10">
                <span class="colon">:</span>
                <asp:Label ID="lblVerifyRemark" runat="server" Text=""></asp:Label>
            </div>
        </div>
        </div>
    </div>
    </form>
</body>
</html>
