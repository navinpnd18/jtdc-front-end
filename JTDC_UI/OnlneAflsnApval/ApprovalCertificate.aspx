<%--#region Page Info
//**********************************************************************************************
// File Name             : VerifyCertificate.aspx
// Description           : This page is used to display Approve Certificate
// Created by            :  Subhashree Chinaray
// Created on            :  02/01/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_VerifyCertificate" CodeFile="ApprovalCertificate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
 MasterTitle = "Approval Certificate";
 </script>
<style>
        .print-container
        {
            border: 3px solid #000;
            padding: 19px;
            width:66%;
            margin-left:15%;
        }
       
      
        @media print
        {
            .print-container
            {
                border: 3px solid #000;
                padding: 20px;
            }
            
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">

 <div class="pull-right">
        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
            class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <br />
    <br />
<div class="print-container">
<div>
 <asp:Label ID="Label3" runat="server" Font-Bold="true" Text="From"></asp:Label>
<br />
Director Tourism, Ranchi
</div>
<br />
<div><asp:Label ID="Label4" runat="server" Font-Bold="true" Text="To"></asp:Label>
<br />
M/s <asp:Label ID="lblOrgname" runat="server" Text=""></asp:Label>
<br />
<asp:Label ID="lblOrgAddress" runat="server" Text=""></asp:Label>
</div>
<br />
Subject: For Departmental Recognizaiton of M/S <asp:Label ID="lblOrg" runat="server" Text=""></asp:Label> , <asp:Label ID="lblAddrs" runat="server" Text=""></asp:Label>
<br />
<br />
Sir,
<br />
<br />
With above mentioned subject, inspection report and recommendation of departmental officer <asp:Label ID="Label1" Font-Bold="true" runat="server" Text=""></asp:Label> , <asp:Label ID="Label2" Font-Bold="true" runat="server" Text=""></asp:Label> , <asp:Label
    ID="lblRegdNo" Font-Bold="true" runat="server" Text=""></asp:Label> has recognized for the period of <asp:Label ID="lblContractFrom" Font-Bold="true" runat="server" Text=""></asp:Label> to <asp:Label ID="lblContractTo" Font-Bold="true" runat="server" Text=" "></asp:Label>.

<br />
In comply of above mentioned order the following point will be followed strongly-
<br />
<br />
<ol>
<li>
Monthly Tourist Report should be submitting in first week of every month for previous month to  to Directorate of Tourism Government of Jharkhand.
</li>
<li>In case of change of office address, information should be provided immediately to Department of Tourism Government of Jharkhand.</li>
<li>A copy of the annual renewal of the contract have to forwarded to the directorate of tourism government of Jharkhand.</li>
<li>Annual Profit and Loss Report should be submitted to directorate of tourism government of Jharkhand .</li>

</ol>
Addition to the above condition department officials will do on-spot inspection and Department reserves the right to cancel the registration.

<br />
<br />

<table width="100%">
                    <tr>
                        <td>
                            <p class="pull-right">
                                You’re faithfully </p>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <p class="pull-right">
                                Authorized Signature
                                Directorate of Tourism,
                                Ranchi </p>
                        </td>
                    </tr>
                </table>
</div>
    <asp:HiddenField ID="hdnAgencyId" Value="0" runat="server" />
<script type="text/javascript">


        function pageLoad() {

          
            var location_detl_hdr = 'Verification certificate';
            var location_detl_body_cnt = 'PrintVerifyCertificate.aspx';
            var frm_hit = 850;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $('#mainContent_hdnAgencyId').val();

                openPageModal(location_detl_hdr, location_detl_body_cnt + "?AgencyId=" + thisId, location_detl_ftr, frm_hit);
            });


        }
      </script>
</asp:Content>

