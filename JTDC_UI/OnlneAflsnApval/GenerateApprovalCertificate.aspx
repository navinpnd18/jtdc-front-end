<%--#region Page Info
//****************************************************************************************************************
// File Name             :  GenerateApprovalCertificate.aspx
// Description           :  This page is used to display generate certificate
// Created by            :  Subhashree Chinaray
// Created on            :  17/08/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_GenerateApprovalCertificate" CodeFile="GenerateApprovalCertificate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style>

@media print {
	.print-container {border: 3px solid #000;padding: 20px;}
	  }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
    <div class="topprint">
    <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
            class="fa fa-print"></i></a>
  </div>
  <div class="clearfix"></div>
  <div class="parent">
    <div class="row">
      <div class="col-sm-3"> <img src="../img/jtdclogo-new1.png" class="logo" title="Jharkhand Tourism Development Corporation"> </div>
      <div class="col-sm-6">
        <div class="middlecontent">
          <h3>Jharkhand Tourism Development Corporation Ltd</h3>
          <h5>A Govt. of Jharkhand Undertaking</h5>
          <h5>(Tourist Complex, 5, Mahatma Gandhi Marg Ranchi-834001)</h5>
        </div>
      </div>
      <div class="col-sm-3"> <img src="../img/Dept_of_tourism_L.png" class="logo" title="Jharkhand Tourism Development Corporation" width="100%"> </div>
    </div>
    <div class="contentdiv">
      <h1>CERTIFICATE </h1>
      <div class="leftsection">
		  <p><strong>Acknowledgment No: <span><asp:Label ID="lblApplNo" Font-Bold="true" runat="server" Text=""></asp:Label></span></strong></p>
		  <p><strong>Certificate No: <span><asp:Label ID="lblCertNo" Font-Bold="true" runat="server" Text=""></asp:Label></span></strong></p>
      </div>
      <div class="rightsection">
		  <p><strong>Date : <span><asp:Label ID="lblAppldt" Font-Bold="true" runat="server" Text=""></asp:Label></span></strong></p>
		  <p><strong>Date of Issue : <span> <asp:Label ID="lblIssuedt" Font-Bold="true" runat="server" Text=""></asp:Label></span></strong></p>
      </div>
      <div class="clearfix"></div>
		<h4><strong>This is to certify that, <br />M/s. <span><asp:Label ID="lblAgentName" Font-Bold="True" runat="server"></asp:Label></span> is Authorized Sales Agent of </strong>Jharkhand Tourism Development Corporation Ltd. (JTDCL) <strong>for booking of JTDCL Properties, Rooms, Tour Packages and Transports for a period from Date <asp:Label ID="lblContractFrom" Font-Bold="true" runat="server" Text=""></asp:Label> to Date <asp:Label ID="lblContractTo" Font-Bold="true" runat="server" Text=""></asp:Label> </strong></h4>
      <div class="leftsection">
          <p><strong>Place: </strong>Ranchi, Jharkhand</p>
		  <p><strong>Date : </strong> <span><asp:Label ID="lbldt" Font-Bold="true" runat="server" Text=""></asp:Label></span></p>
      </div>
      <div class="rightsection">
        <p>&nbsp;</p>
        <p><strong>Authorised Signatory JTDC LTD.</strong></p>
      </div>
      <div class="clearfix"></div>
    </div>
  </div>

   <script type="text/javascript" language="javascript">

       function pageLoad() {

           var location_detl_hdr = 'Print Generated Certificate';
           var location_detl_body_cnt = 'GenerateCertificate.aspx';
           var frm_hit = 350;
           var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
           $('.viewDetail').click(function () {
               var thisId = $(this).attr('data-bookingid');
               openPageModal(location_detl_hdr, location_detl_body_cnt + "?AffId=" + '<%=Request.QueryString["intaffilid"] %>', location_detl_ftr, frm_hit);
           });

       }
    
    </script>
</asp:Content>
