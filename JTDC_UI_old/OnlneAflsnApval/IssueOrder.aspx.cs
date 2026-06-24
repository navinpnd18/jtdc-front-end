#region Page Info
//**********************************************************************************************
// File Name             :  IssueOrder.aspx.cs
// Description           :  This page is used to display Issue Order Against Agency Requested Form 
// Created by            :  Subhashree Chinaray
// Created on            :  2/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Globalization;

public partial class OnlneAflsnApval_IssueOrder : System.Web.UI.Page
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
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (!IsPostBack)
        {
            try
            {

                if (!string.IsNullOrEmpty(Request.QueryString["AgencyId"]))
                {
                    //if (!string.IsNullOrEmpty(Request.QueryString["IssueOrder"]) && Request.QueryString["IssueOrder"] == "1")
                    //{
                    //    objAgent = new AgencyRegistration();
                    //    objAgent.Action = "IO";
                    //    if (Request.QueryString["AgencyId"] != null)
                    //    {
                    //        objAgent.intAgencyId = Convert.ToInt32(Request.QueryString["AgencyId"]);
                    //    }
                    //    using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                    //    {

                    //        strresult = proxy.ManageAgencyRegd(objAgent);


                    //    }
                    //}

                    Getdata();
                }
                lbldate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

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
    #endregion

    #region Member Function
    protected void Getdata()
    {
        objAgent = new AgencyRegistration();
        objAgent.Action = "VRF";

        objAgent.intAgencyId = Convert.ToInt32(Request.QueryString["AgencyId"]) ;
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgencyRegistration(objAgent);
        }
       
        if (list.Count > 0)
        {

            lblCustomerName.Text = list[0].vchAgencyName + " , " + list[0].vchAddress +" , "+list[0].vchAgencyRegNo+ " , " + list[0].vchApproveRemark; 
        }
        lblSlno.Text = list[0].vchOfficeOrderNo;

    }
    #endregion
}