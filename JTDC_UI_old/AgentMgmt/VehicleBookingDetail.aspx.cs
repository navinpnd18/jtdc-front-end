#region Page Info
//**********************************************************************************************
// File Name             : VehicleBookingDetail.aspx.cs
// Description           : This page View Tour Package booking detail
// Created by            :  Subhashree Chinaray
// Created on            :  03/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TM_VehicleBooking]
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using Transport;

public partial class AgentMgmt_VehicleBookingDetail : System.Web.UI.Page
{
    #region Member Variable
    ManageVehicle objVehicle = new ManageVehicle();

    List<ManageVehicle> ListVehicle = new List<ManageVehicle>();
    #endregion

    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }

    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["SId"] != null)
        {

            GetData();

        }

        if (!string.IsNullOrEmpty(Request.QueryString["Csts"]))
        {
            if (Request.QueryString["Csts"] == "1")
            {
                DivPrint.Visible = false;
            }

            else
            {
                DivPrint.Visible = true;
            }

        }
    }

    #endregion



    #region Member Function
    protected void GetData()
    {
        objVehicle = new ManageVehicle();
      
        objVehicle.Action = "BH";
        //--------------------------user type----------------------------------------

        objVehicle.UserTypeId = 2;
        objVehicle.BookingId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ListVehicle = proxy.ExploreVehicle(objVehicle);
        }
        foreach (var item in ListVehicle)
        {
            lblticket.Text = item.TicketNo;
            lbltransaction.Text = item.TransactionNo;
            lblpickupdt.Text=item.PickUpDate;
            lblpickuptime.Text = item.PickUpTime;
            lblCustNm.Text = item.VisitorName;
            lblAddress.Text = item.Address;
            lblPickUpFrm.Text = item.LocationFrom;
            lblPickupTo.Text = item.LocationTo;
            lblMbl.Text = item.MobileNo;
            lblTransptr.Text = item.TransporterName;
            lblVihclType.Text = item.SubCategoryName;
            lblBase.Text = item.TotAmount.ToString();
            lblDiscount.Text = item.Discounts.ToString();
            lbltotalAmt.Text = item.AfterServiceTaxAmt.ToString();
            lblTaxAmt.Text = item.ServiceTax.ToString();




        }

    }

    #endregion

}