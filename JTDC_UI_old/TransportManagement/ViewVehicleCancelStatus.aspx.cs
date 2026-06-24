#region Page Info
//**********************************************************************************************
// File Name             : ViewCancelBookingStatus.aspx
// Description           : This page is for view Approved cancel hotel booking
// Created by            :  Kunja Bihari Sahoo
// Created on            :  22/04/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_CANCEL_HOTELBOOKING,USP_JTDC_HM_CANCEL_HOTELBOOKING_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using Transport;

public partial class TransportManagement_ViewVehicleCancelBookingStatus : System.Web.UI.Page
{
    #region Memeber Variables
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    #endregion

    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            txtFromDt.Attributes.Add("readonly", "");
            txtToDt.Attributes.Add("readonly", "");
            FillGridview();
        }
    }
    #endregion

    #region Member Function
    protected void FillGridview()
    {
        objMangeVehicle.Action = "MM";
        objMangeVehicle.LocationFrom = txtFromDt.Text == "" ? "" : txtFromDt.Text;
        objMangeVehicle.LocationTo = txtToDt.Text == "" ? "" : txtToDt.Text;
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.ExploreVehicle(objMangeVehicle);
        }
        grdBus.DataSource = ObjCat;
        grdBus.DataBind();
       
    }
    #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview();
    }
}