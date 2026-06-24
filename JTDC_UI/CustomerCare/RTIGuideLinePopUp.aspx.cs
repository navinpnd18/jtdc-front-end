#region Page Info
//**********************************************************************************************
// File Name             : RTIGuideLinePopUp.aspx
// Description           : This page view RTI GuideLine Detail
// Created by            :  Subhashree Chinaray
// Created on            :  07/07/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_CC_ManageRTI
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;

public partial class CustomerCare_RTIGuideLinePopUp : System.Web.UI.Page
{
    RTIE objRTI = new RTIE();
    List<RTIE> list = new List<RTIE>();
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["RTIId"]))
            {
                GetData();

            }

        }
    }
    private void GetData()
    {
        objRTI.Action = "EUG";
        objRTI.RTIId = Convert.ToInt32(Request.QueryString["RTIId"].ToString());
        List<RTIE> list = new List<RTIE>();
        using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
        {
            list = proxy.GetRTIList(objRTI);
        }

        foreach (var item in list)
        {
            lblFrmDate.Text = item.Fromdt;
            lblTo.Text = item.Todt;
            lblGuideline.Text = item.UploadedGuideLine;


        }
    }
}