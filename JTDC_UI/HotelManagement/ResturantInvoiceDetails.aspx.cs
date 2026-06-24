#region Page Info
//**********************************************************************************************
// File Name             : ResturantInvoiceDetails.aspx.cs
// Description           : This page is for view Invoice details
// Created by            :  Kunja Bihari Sahoo
// Created on            :  07/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_RESTAURANTBILL_VIEW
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

public partial class HotelManagement_ResturantInvoiceDetails : System.Web.UI.Page
{
    #region Member Variables
    RestaurantBillDetils objBill = new RestaurantBillDetils();
    List<RestaurantBillDetils> lstBill = new List<RestaurantBillDetils>();
    decimal lgTots = 0;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["BID"]))
            {
                GetDetails();
            }
        }
    }
    #region Member Function
    protected void GetDetails()
    {
        objBill = new RestaurantBillDetils();
        lstBill = new List<RestaurantBillDetils>();
        try
        {
            objBill.Action = "BD";
            objBill.BookingID = Convert.ToInt32(Request.QueryString["BID"]);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBill = proxy.GetRestaurantBillDetails(objBill);
            }

            if (lstBill.Count > 0)
            {
                hdnHotelID.Value = lstBill[0].PropertyID.ToString();
                lblBillNo.Text = lstBill[0].BillNo.ToString();
                lblDate.Text = lstBill[0].BillDate.ToString();
                lblORSNo.Text = lstBill[0].ReferenceNo.ToString();
                lblUnit.Text = lstBill[0].PropertyName.ToString();
                lblName.Text = lstBill[0].Name.ToString();
                lblAddress.Text = lstBill[0].Address.ToString();
                lblMobile.Text = lstBill[0].MobileNo.ToString();
                lblEmailID.Text = lstBill[0].EmailId.ToString();
                lblCheckInDate.Text = lstBill[0].CheckinDate.ToString();
                lblCheckOutDate.Text = lstBill[0].CheckOutDate.ToString();
                lblBillAmount.Text = lstBill[0].Amount.ToString();
                lblMiscllaneousAmount.Text = lstBill[0].MiscllaneousAmount.ToString();
                grdFoodDetails.DataSource = lstBill;
                grdFoodDetails.DataBind();
                GetTaxAmount();
                //List<OfflineHotelBooking> listAmountDetails = (List<OfflineHotelBooking>)Session["PaymentDetails"];
                //grdPaymentDetails.DataSource = listAmountDetails;
                //grdPaymentDetails.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBill = null;
            lstBill = null;
        }
    }

    protected void GetTaxAmount()
    {
        RestaurantBillDetils objBillTax = new RestaurantBillDetils();
        List<RestaurantBillDetils> lstBillTax = new List<RestaurantBillDetils>();
        try
        {
            objBillTax.Action = "TA";
            objBillTax.PropertyID = Convert.ToInt32(hdnHotelID.Value);
            objBillTax.TotalAmount = Convert.ToDecimal(lblBillAmount.Text) + Convert.ToDecimal(lblMiscllaneousAmount.Text);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBillTax = proxy.GetRestaurantBillDetails(objBillTax);
            }
            grdPaymentDetails.DataSource = lstBillTax;
            grdPaymentDetails.DataBind();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBillTax = null;
            lstBillTax = null;
        }
    }
    #endregion

    protected void grdFoodDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblAmount = (Label)e.Row.FindControl("lblAmount");

            lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);

        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
            lblTotAmount.Text = lgTots.ToString();
        }
    }
}