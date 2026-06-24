<%--#region Page Info
//**********************************************************************************************
// File Name             :  IssueCertificate.aspx
// Description           :  This page is used to display Issue Order Certificate
// Created by            :  Subhashree Chinaray
// Created on            :  04/01/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_IssueCertificate" CodeFile="IssueCertificate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">

        MasterTitle = "Issue Certificate";

        function pageLoad() {

            var location_detl_hdr = 'Issue Certificate';
            var location_detl_body_cnt = 'IssueOrder.aspx';
            var frm_hit = 450;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $('#mainContent_hdnAgencyId').val();

                openPageModal(location_detl_hdr, location_detl_body_cnt + "?AgencyId=" + thisId, location_detl_ftr, frm_hit);
            });


        }
    </script>
    <style type="text/css">
        .print-container
        {
            border: 3px solid #000;
            padding: 19px;
            width: 70%;
            margin-left: 15%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="pull-right">
        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
            class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <br />
    <br />
    <div class="print-container">
        <div class="printbody">
            <div class="table-responsive" id="Div1">
                <div style="text-align: center; font-weight: bold">
                    <asp:Label ID="Label1" runat="server" Text="Government Of Jharkhand"></asp:Label>
                    <br />
                    <asp:LinkButton ID="LinkButton1" Font-Underline="true" ForeColor="Black" runat="server">Directorate Of Tourism</asp:LinkButton>
                </div>
                <div style="font-weight: bold">
                    Office Order No :
                    <asp:Label ID="lblSlno" runat="server"></asp:Label>
                    <br />
                    Dated :
                    <asp:Label ID="lbldate" runat="server"></asp:Label>
                </div>
                <br />
                <br />
                <h4>
                    <center>
                        <u>Office Order</u></center>
                </h4>
                <div>
                    <p>
                        For the departmental recognition of
                        <asp:Label ID="lblCustomerName" runat="server" Font-Bold="true"></asp:Label>
                        have deputed for inspection and submission of inspection report.
                    </p>
                </div>
                <br />
                <br />
                <asp:HiddenField ID="hdnAgencyId" Value="0" runat="server" />
                <%-- <div  style="font-weight:bold; text-align:center; text-decoration:underline">MONEY RECEIPT</div>--%>
                <table width="100%">
                    <tr>
                        <td>
                            <p class="pull-right">
                                Director Tourism</p>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
</asp:Content>
