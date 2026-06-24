#region Page Info
//**********************************************************************************************
// File Name             : ReportAgentAffiliationDetails.aspx
// Description           : This page display report on Agent Affiliation detail
// Created by            :  Subhashree Chinaray
// Created on            :  04/05/2016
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


public partial class OnlneAflsnApval_ReportAgentAffiliationDetails : System.Web.UI.Page
{
    #region
    AgentAffiliationE objAff = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["intpropertyid"]))
        {

            GetData();

        }
    }

    #endregion

    #region MemberFunction

    protected void GetData()
    {

        try
        {
            objAff.Action = "AAD";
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

                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }

    #endregion
}