#region Page Info
//**********************************************************************************************
// File Name             : RptJTDCPropertyDtlsPopUp.aspx.cs
// Description           : To view Other Details against the Property 

// Created by            : Gaytri Prasad Das
// Created on            : 27-Apr-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       : USP_JTDC_PRO_MIS_REPORT
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class PropertyMgmt_RptJTDCPropertyDtlsPopUp : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region "Page Load Event"
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGridView();
    }
    #endregion
    #region "Fill GridView"
    private void FillGridView()
    {
        LeasePaymentConfig objLeasPymntPrpty = new LeasePaymentConfig();
        List<ClsLeasePropertyDtls> objLst = new List<ClsLeasePropertyDtls>();
        try
        {
            objLeasPymntPrpty.Action = "OD";
            objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(Request.QueryString["DetailsId"].ToString());
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                objLst = proxy.ViewLeasePropertyMisDtls(objLeasPymntPrpty);
            }
            if (objLst.Count != 0)
            {
                grdFacilityDtls.DataSource = objLst[0].PaymentScheduleDtls; 
                grdFacilityDtls.DataBind();
                grdRoomCofigDtls.DataSource = objLst[0].ConfigDtls;
                grdRoomCofigDtls.DataBind();

            }
            else
            {
                grdFacilityDtls.DataSource = null;
                grdFacilityDtls.DataBind();
                grdRoomCofigDtls.DataSource = null;
                grdRoomCofigDtls.DataBind();

            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objLeasPymntPrpty = null;
            objLst = null;
        }

    }
    #endregion
}