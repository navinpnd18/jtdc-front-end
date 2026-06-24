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


public partial class HotelManagement_HotelBookingDetails : System.Web.UI.Page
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
            objHotelBooking.Action = "BD";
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
                hdnPropertyID.Value = lstHotelBooking[0].PropertyID.ToString();
                hdnBookingId.Value = lstHotelBooking[0].BookingID.ToString();
                grdRoomDetails.DataSource = lstHotelBooking;
                grdRoomDetails.DataBind();
                //  Count Total price
                if (lstHotelBooking.Count > 0)
                {
                    List<OfflineHotelBooking> lstresult = lstHotelBooking.GroupBy(l => l.RoomID).Select(cl => new OfflineHotelBooking
                    {
                        //NoofBooking = cl.First().NoofBooking,
                        //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                        TotalAmount = cl.First().Amount
                    }).ToList();

                    lgTots = lstresult.AsEnumerable().Sum(row => row.TotalAmount);
                    Label lblTotAmount = (Label)grdRoomDetails.FooterRow.FindControl("lblTotAmount");
                    lblTotAmount.Text = lgTots.ToString("0.00");
                    hdnTotalAmount.Value = lgTots.ToString("0.00");

                }
                GetTaxAmount();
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
    protected void GetTaxAmount()
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "OBH";
            objHotelBooking.BookingID =Convert.ToInt32( hdnBookingId.Value);
            //objHotelBooking.PropertyID = Convert.ToInt32(hdnPropertyID.Value);
            objHotelBooking.Amount = Convert.ToDecimal(hdnTotalAmount.Value == "" ? "0.00" : hdnTotalAmount.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            //ViewState["PaymentDetails"] = lstHotelBooking;
            Session["PaymentDetails"] = lstHotelBooking;
            grdPaymentDetails.DataSource = lstHotelBooking;
            grdPaymentDetails.DataBind();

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
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    HiddenField hdnPartialCancel = (HiddenField)e.Row.FindControl("hdnPartialCancel");

        //    Label lblAmount = (Label)e.Row.FindControl("lblAmount");

        //    lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);

        //}
        //if (e.Row.RowType == DataControlRowType.Footer)
        //{
        //    Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
        //    lblTotAmount.Text = lgTots.ToString("0.00");
        //    hdnTotalAmount.Value = lgTots.ToString("0.00");
        //}
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[10].Text == "0" || e.Row.Cells[10].Text == "")
            {
                grdRoomDetails.Columns[9].Visible = false;
                grdRoomDetails.Columns[10].Visible = false;
                grdRoomDetails.Columns[11].Visible = false;

            }
            else
            {
                grdRoomDetails.Columns[9].Visible = true;
                grdRoomDetails.Columns[10].Visible = true;
                grdRoomDetails.Columns[11].Visible = true;
            }
        }

    }
}