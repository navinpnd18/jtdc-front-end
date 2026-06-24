#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingDetails.aspx.cs
// Description           : This page is for view Hotel Booking details
// Created by            :  Kunja Bihari Sahoo
// Created on            :  17/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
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


public partial class HotelManagement_CancelHotelBookingDetails : System.Web.UI.Page
{
    #region Member Variables
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    decimal lgTots = 0;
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
            if (!string.IsNullOrEmpty(Request.QueryString["BID"]))
            {
                GetDetails();
            }
        }
    }
    #endregion

    #region Member Function
    protected void GetDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "CD";
            objHotelBooking.PropertyID = Convert.ToInt32(Request.QueryString["BID"]);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetHotelReport(objHotelBooking);
            }

            if (lstHotelBooking.Count > 0)
            {
                lblORSNo.Text = lstHotelBooking[0].BookingRefNo;
                lblUnit.Text = lstHotelBooking[0].PropertyName;
                lblName.Text = lstHotelBooking[0].CustomerName;
                lblAddress.Text = lstHotelBooking[0].Address;
                lblCheckInDate.Text = lstHotelBooking[0].CheckinDate;
                lblCheckOutDate.Text = lstHotelBooking[0].CheckOutDate;
                lblCheckInTime.Text = lstHotelBooking[0].CheckinTime;
                lblCheckOutTime.Text = lstHotelBooking[0].CheckOutTime;
                
                grdRoomDetails.DataSource = lstHotelBooking;
                grdRoomDetails.DataBind();
                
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
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    #endregion
    protected void grdRoomDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //HiddenField hdnPartialCancel = (HiddenField)e.Row.FindControl("hdnPartialCancel");
            //if (hdnPartialCancel.Value == "0")
            //{
                Label lblAmount = (Label)e.Row.FindControl("lblAmount");

                lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);
            //}
            

        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
            lblTotAmount.Text = lgTots.ToString("0.00");
        }
    }
}