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

public partial class TransportManagement_BusPaymntSatsCancl : System.Web.UI.Page
{
    #region Memeber Variables
    ManageBus objManageBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillGridview();
        }
        txtFromDt.Attributes.Add("readonly", "true");
        txtToDt.Attributes.Add("readonly", "true");
    }
    #endregion

    #region Member Function
    protected void FillGridview()
    {
        objManageBus.Action = "ZZ";
        objManageBus.RouteFrom = txtFromDt.Text == "" ? "" : txtFromDt.Text;
        objManageBus.RouteTo = txtToDt.Text == "" ? "" : txtToDt.Text;
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.ViewBusBooking(objManageBus);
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