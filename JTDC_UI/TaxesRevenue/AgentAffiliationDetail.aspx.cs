
#region Page Info
//**********************************************************************************************
// File Name             : AgentAffiliationDetails.aspx.cs
// Description           : This page display detail status of  Agent Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  03/11/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_AGENT_AFFILIATION_DETAILS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Configuration;
public partial class TaxesRevenue_AgentAffiliationDetail : System.Web.UI.Page
{
    AgentAffiliationE objAff = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["intpropertyid"]))
        {

            GetData();

        }

    }
    protected void GetData()
    {

        try
        {
            objAff.Action = "AAP";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetAgentAffiliation(objAff);
            }


            if (list.Count > 0)
            {

                foreach (var item in list)
                {


                    lblAppNo.Text = item.vchapplicationNo;
                    lblAgentNm.Text = item.vchAgentName;
                    lblAdress.Text = item.vchAddress;
                    lblContactPerson.Text = item.vchContactPerson;
                    lblMbl.Text = item.vchMobileNo;

                    lblApprAuth.Text = item.vchactiontakenby;
                    if (item.vchApprovests == 0)
                    {
                        lblApprSts.Text = "Approved";

                    }
                    else if (item.vchApprovests == 10)
                    {
                        lblApprSts.Text = "Rejected";
                    }
                    else
                    {
                        lblApprSts.Text = "Pending";
                    }

                    if (item.vchPaymentSts == 1)
                    {
                        lblPaysts.Text = "Paid";

                    }
                    else if (item.vchPaymentSts == 0)
                    {
                        lblPaysts.Text = "Pending";
                    }

                    lblBnkNm.Text = item.BankName;
                    lblBrnchNm.Text = item.vchBranchName;
                    lblIFSCCode.Text = item.vchIFSC;
                    lblAccntNo.Text = item.vchAccountNo;


                    lblApprDt.Text = item.dtmapproveddt;
                    lblContractFrm.Text = item.dtmcontractstarteddt;
                    lblContractTo.Text = item.dtmcontractendeddt;
                    if (item.intBlockSts == 1)
                    {
                        lblBlkSts.Text = "Block";
                    }
                    if (item.intBlockSts == 0)
                    {
                        lblBlkSts.Text = "Unblock";
                    }
                    lblEffdt.Text = item.vchEffectiveDt;

                    lblServiceTaxNo.Text = item.vchServiceTaxDocuNo;

                    if (item.vchServiceTaxFile != "0")
                    {
                        anchServiceTax.Visible = true;
                        anchServiceTax.InnerHtml = "Download Link";
                        anchServiceTax.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchServiceTaxFile;
                    }
                    else
                    {
                        anchServiceTax.Visible = false;
                    }

                    lblPanCardNo.Text = item.vchPanCardDocuNo;

                    if (item.vchPanCardFile != "0")
                    {
                        anchPanCard.Visible = true;
                        anchPanCard.InnerHtml = "Download Link";
                        anchPanCard.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchPanCardFile;

                    }
                    else
                    {
                        anchPanCard.Visible = false;
                    }


                    lblLabourLicNo.Text = item.vchLabourLicDocuNo;

                    if (item.vchLabourLicFile != "0")
                    {
                        anchLabour.Visible = true;
                        anchLabour.InnerHtml = "Download Link";
                        anchLabour.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchLabourLicFile;

                    }
                    else
                    {
                        anchLabour.Visible = false;
                    }

                    lblOtherNo.Text = item.vchOtherDocuNo;

                    if (item.vchOtherFile != "0")
                    {
                        anchOther.Visible = true;
                        anchOther.InnerHtml = "Download Link";
                        anchOther.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchOtherFile;
                    }
                    else
                    {
                        anchOther.Visible = false;
                    }

                    lblTdate.Text = item.vchTDt;
                    lblTmsg.Text = item.vchTMessage;
                    lblTref.Text = item.vchRemark;
                    lblBref.Text = item.vchBref;
                }

            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }

}