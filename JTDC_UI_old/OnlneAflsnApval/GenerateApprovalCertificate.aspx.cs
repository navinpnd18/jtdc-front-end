#region Page Info
//**********************************************************************************************
// File Name             : PrintVerifyCertificate.aspx.cs
// Description           : This page is used to Print Approve Certificate
// Created by            :  Subhashree Chinaray
// Created on            :  17/08/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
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
public partial class OnlneAflsnApval_GenerateApprovalCertificate : System.Web.UI.Page
{
    #region Member Variable

    AgentAffiliationE objmng = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string strresult, message;
    string strRetval = string.Empty;
    bool smsFlag = true;
    bool mailFlag = true;
    string MDJTDCMobileNo = ConfigurationManager.AppSettings["MDJTDCMobileNo"];
    string MDEmail = ConfigurationManager.AppSettings["MDEmail"];

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["intaffilid"] != null)
            {

                GetData();

            }

        }

    }
    #region MemberFunction

    protected void GetData()
    {
        objmng = new AgentAffiliationE();
        objmng.Action = "GD";
        objmng.intaffilId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["intaffilid"]));

        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgentAffiliation(objmng);
        }
        foreach (var item in list)
        {

            lblContractFrom.Text = item.dtmcontractstarteddt;
            lblContractTo.Text = item.dtmcontractendeddt;
            lblApplNo.Text = item.vchapplicationNo;
            lblAgentName.Text = item.vchAgentName;
            lblAppldt.Text = item.CreatedOnn;
            lblCertNo.Text = item.vchGSTINNo;
            lblIssuedt.Text = item.vchContractFrom;
            lbldt.Text = item.vchContractFrom;
           
        }
    }

    #endregion

}