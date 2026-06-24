#region Page Info
//**********************************************************************************************
// File Name             : viewVehicleRateConfigDetail.aspx.cs
// Description           : This page display Vehicle Local Rate detail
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

public partial class TransportManagement_viewVehicleRateConfigDetail : System.Web.UI.Page
{

    #region Member Function

    ManageVehicle objManageVehicle = new ManageVehicle();
    List<ManageVehicle> ObjList = new List<ManageVehicle>();
    List<LocalTariff> ListLocal = new List<LocalTariff>();
    #endregion

    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                GetData();
                FillGridview();

            }
        }

    }

    #endregion



    #region Member Function

    public void GetData()
    {
        objManageVehicle.Action = "RA";
        objManageVehicle.LocalTarifId = Convert.ToInt32(Request.QueryString["CId"].ToString());
       
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetVehicleTariff(objManageVehicle);
        }

        foreach (var item in list)
        {
          
            lblcatNm.Text = item.CategoryName;
            lblVType.Text = item.VehicleTypeNm;
            lblExtraKM.Text = item.ExtraKMAmt;
            lblExtraHR.Text = item.ExtraHRAmt;
            lblDescp.Text = item.DESC;
        }
    }

    protected void FillGridview()
    {
        objManageVehicle.Action = "RA";
        objManageVehicle.LocalTarifId = Convert.ToInt32(Request.QueryString["CId"]);
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ListLocal = proxy.GetVehicleTariffDetail(objManageVehicle);
        }
        grvCat.DataSource = ListLocal;
        grvCat.DataBind();
        
    }

    #endregion
}