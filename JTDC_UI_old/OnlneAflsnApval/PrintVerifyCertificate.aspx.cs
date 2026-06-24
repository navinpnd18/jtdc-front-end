#region Page Info
//**********************************************************************************************
// File Name             : PrintVerifyCertificate.aspx.cs
// Description           : This page is used to Print Approve Certificate
// Created by            :  Subhashree Chinaray
// Created on            :  02/01/2017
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
public partial class OnlneAflsnApval_PrintVerifyCertificate : System.Web.UI.Page
{
     #region MemberVariable
    AgencyRegistration objAgent = new AgencyRegistration();
    List<AgencyRegistration> list = new List<AgencyRegistration>();
    string message, strresult = string.Empty;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
         if (!IsPostBack)
        {
            try
            {

                if (!string.IsNullOrEmpty(Request.QueryString["AgencyId"]))
                {

                    Getdata();
                }
              

            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in Page !');", true);
            }
            finally
            {

                objAgent = null;
            }
        }
    }
    #region Member Function
    protected void Getdata()
    {
        objAgent = new AgencyRegistration();
        objAgent.Action = "VVR";

        objAgent.intAgencyId = Convert.ToInt32(Request.QueryString["AgencyId"]);
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgencyRegistration(objAgent);
        }

        if (list.Count > 0)
        {

            lblOrgname.Text = list[0].vchAgencyName;
            lblOrgAddress.Text = list[0].vchAddress;
            Label1.Text = " M/s " + list[0].vchAgencyName;
            Label2.Text = list[0].vchAddress;
            lblOrg.Text = list[0].vchAgencyName;
            lblAddrs.Text = list[0].vchAddress;
            lblContractFrom.Text = list[0].dtmContractFrom;
            lblContractTo.Text = list[0].dtmContractTo;
            lblRegdNo.Text = list[0].vchAgencyRegNo;
        }


    }
    #endregion
}