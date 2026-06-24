#region Page Info
//**********************************************************************************************
// File Name             : VcleRtCnfigOutStsnDetail.aspx.cs
// Description           : This page display Vehicle Tariff detail
// Created by            :  Subhashree Chinaray
// Created on            :  30/09/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleTariff
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.IO;

public partial class TransportManagement_VcleRtCnfigOutStsnDetail : System.Web.UI.Page
{
    #region Member Variable

    ManageVehicle objManageVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();

    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
        {
            GetData();
           
        }
    }


    #region Member Function

    public void GetData()
    {
        objManageVehicle.Action = "VO";
        objManageVehicle.LocalTarifId = Convert.ToInt32(Request.QueryString["CId"].ToString());
        
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetVehicleTariff(objManageVehicle);
        }

        foreach (var item in list)
        {
           
            lblcatNm.Text = item.CategoryName.ToString();
            lblVType.Text = item.VehicleTypeNm.ToString();
            lblRateKM.Text = item.RateAmt;
            lblNightHaltCharges.Text = item.NeightHalt;
            lblDescp.Text = item.DESC;
        }
    }
    #endregion
}