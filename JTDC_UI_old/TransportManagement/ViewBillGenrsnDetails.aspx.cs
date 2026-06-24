#region Page Info
//**********************************************************************************************
// File Name             : ViewBillGenrsnDetails.aspx.cs
// Description           : This page View Bill generation details
// Created by            :  Subhashree Chinaray  
// Created on            :  25/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// *********************************************************************************************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;

public partial class TransportManagement_ViewBillGenrsnDetails : System.Web.UI.Page
{

    #region MemberVariable

    ManageVehicle objMangeVehicle = null;
    List<ManageVehicle> ObjCat = null;

    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["TicketNo"]))
        {
            GetData();
        }
    }

    public void GetData()
    {
        objMangeVehicle = new ManageVehicle();
        objMangeVehicle.Action = "I";
        objMangeVehicle.TicketNo = Request.QueryString["TicketNo"];
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = new List<ManageVehicle>();
            ObjCat = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in ObjCat)
        {
            lblTicketNo.Text = item.TicketNo;
            lblInvoiceNo.Text = item.ReceiptNo;
            lblVisitorNm.Text = item.VisitorName;
            lblAddress.Text = item.VisitorAddress;
            lblMob.Text = item.VisitorMobile;
            lblFrom.Text = item.LocationFrom;
            lblTo.Text = item.LocationTo;
            lblPickUpDate.Text = item.PickUpDate;
            lblTime.Text = item.PickUpTime;
            lblTransporterNm.Text = item.TransporterName;
            lblContact.Text = item.ContactPerson;
            lbladds.Text = item.Address;
            lblContactNo.Text = item.MobileNo;
            lblVehiCat.Text = item.CategoryName;
            lbltotBill.Text = item.TotAmount.ToString();
            lblDiscounts.Text = item.DiscountAmt.ToString();
            lblServiceTax.Text = item.ServiceTax.ToString();
            lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
        }
    }
}