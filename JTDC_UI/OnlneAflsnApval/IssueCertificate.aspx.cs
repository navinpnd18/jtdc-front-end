#region Page Info
//****************************************************************************************************************
// File Name             :  IssueCertificate.aspx.cs
// Description           :  This page is used to display Issue Order Certificate
// Created by            :  Subhashree Chinaray
// Created on            :  04/01/2017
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
public partial class OnlneAflsnApval_IssueCertificate : System.Web.UI.Page
{
    #region MemberVariable
    AgencyRegistration objAgent = new AgencyRegistration();
    List<AgencyRegistration> list = new List<AgencyRegistration>();
    string message, strresult = string.Empty;
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            try
            {

                if (!string.IsNullOrEmpty(Request.QueryString["AgencyId"]))
                {
                   
                    Getdata();
                    hdnAgencyId.Value = Request.QueryString["AgencyId"];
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

            lblCustomerName.Text = list[0].vchAgencyName + " , " + list[0].vchAddress + " , " + list[0].vchAgencyRegNo + " , " + list[0].vchApproveRemark;
        }
        lblSlno.Text = list[0].vchOfficeOrderNo;

    }
    #endregion
}

