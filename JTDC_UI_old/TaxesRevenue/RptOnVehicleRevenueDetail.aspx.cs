#region Page Info
//**********************************************************************************************
// File Name             : RptOnVehicleRevenueDetail.aspx.cs
// Description           : This page View Vehicle Booking Details 
// Created by            :  Subhashree Chinaray
// Created on            :  06/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  [USP_JTDC_Rpt_RevenueCollectionView] 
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
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
public partial class TaxesRevenue_RptOnVehicleRevenueDetail : System.Web.UI.Page
{
    #region Member Variable
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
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
            if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
            {
                GetData();
            }

        }
    }
    #endregion

    #region Member Function

    public void GetData()
    {
        objMangeVehicle.Action = "LLL";
        objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["SId"].ToString());
        objMangeVehicle.PageNo = 0;
        objMangeVehicle.PageSize = 0;
        ObjCat = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in ObjCat)
        {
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
            lblTicketNo.Text = item.TicketNo;
            //lblInvoiceNo.Text = item.TicketNo;
            lbltotBill.Text = item.TotAmount.ToString();
            lblDiscounts.Text = item.AfterDiscountAmt.ToString();
            lblServiceTax.Text = item.ServiceTax.ToString();
            lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
            lblBillDate.Text = item.BillDate;
            lblInvoiceNo.Text = item.ReceiptNo;
            if (lbltotBill.Text == "0")
            {
                lblPaymntSts.Visible = true;
                lblPaymntSts.Text = " ( Payment not yet done ) ";
                lblPaymntSts.ForeColor = System.Drawing.Color.Red;
            }
            else
            {

                lblPaymntSts.Visible = false;
            }
            lblVCategory.Text = item.SubCategoryName;
            lblcancelDate.Text = item.AccountNo;
        }
    }

    #endregion
}