#region Page Info
//**********************************************************************************************
// File Name             : BookingHistoryDetails.aspx
// Description           : This page is for view Hotel Booking details
// Created by            : Subhashree Chinaray
// Created on            :  08/09/2016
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
using System.Configuration;
public partial class HotelManagement_PrintBookingHistoryDetail : System.Web.UI.Page
{
    #region Member Variables
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string State = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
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
                GetTaxAmount();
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
            objHotelBooking.Action = "HD";
            objHotelBooking.BookingID = Convert.ToInt32(Request.QueryString["BID"]);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            if (lstHotelBooking.Count > 0)
            {

                if (lstHotelBooking[0].IdentityTypeID == 1)
                {
                    lblServicetaxNo.Visible = true;
                    if (Convert.ToDateTime(lstHotelBooking[0].ChildAge2) < Convert.ToDateTime("01-Jul-2017"))
                    {

                        lblServicetaxNo.Text = "Service Tax Number : AABCJ4014DSD002";
                    }
                    else
                    {

                        lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                    }

                }
                else
                {
                    lblServicetaxNo.Visible = false;

                }
                lblMRNO.Text = lstHotelBooking[0].vchMRNumber.ToString();
                lblMRDt.Text = lstHotelBooking[0].ChildAge2.ToString();
                lblstate.Text = State;
                lblStateCode.Text = StateCode;
                lblNoofDay.Text = lstHotelBooking[0].NoOfDay.ToString();
                lblBookingType.Text = lstHotelBooking[0].ChildAge1;
                lblModeOfPay.Text = lstHotelBooking[0].Age;
                lblCardNo.Text = lstHotelBooking[0].PaymentMode;
                lblRecvName.Text = lstHotelBooking[0].vchReceiverName;
                lblRecvAddress.Text = lstHotelBooking[0].vchRecevierAddress;
                lblRecvState.Text = lstHotelBooking[0].vchState;
                lblRecvStateCode.Text = lstHotelBooking[0].vchStateCode.ToString();
                lblGSTIN.Text = lstHotelBooking[0].vchGSTIN.ToString();
                lblMobileNo.Text = lstHotelBooking[0].MobileNo.ToString();
                lblEmail.Text = lstHotelBooking[0].EmailID.ToString();
                lblBookingDate.Text = lstHotelBooking[0].BillDate;


                lblORSNo.Text = lstHotelBooking[0].BookingRefNo.ToString();
                lblUnit.Text = lstHotelBooking[0].PropertyName.ToString();
                lblName.Text = lstHotelBooking[0].CustomerName.ToString();
                lblAddress.Text = lstHotelBooking[0].Address.ToString();
                lblCheckInDate.Text = lstHotelBooking[0].CheckinDate.ToString();
                lblCheckOutDate.Text = lstHotelBooking[0].CheckOutDate.ToString();
                lblCheckInTime.Text = lstHotelBooking[0].CheckinTime.ToString();
                lblCheckOutTime.Text = lstHotelBooking[0].CheckOutTime.ToString();
                lblChkInTime.Text = lstHotelBooking[0].CheckinTime.ToString();
                lblChkOutTime.Text = lstHotelBooking[0].CheckOutTime.ToString();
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


                GetExtraPerson();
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
    protected void GetTaxAmount()
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "OBH";
            objHotelBooking.BookingID = Convert.ToInt32(Request.QueryString["BID"]);
            //objHotelBooking.PropertyID = Convert.ToInt32(hdnPropertyID.Value);
            objHotelBooking.Amount = Convert.ToDecimal(hdnTotalAmount.Value == "" ? "0.00" : hdnTotalAmount.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }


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

    protected void GetExtraPerson()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "EP";
            objHotelBooking.BookingID = Convert.ToInt32(Request.QueryString["BID"]);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            grdExtraPerson.DataSource = lstHotelBooking;
            grdExtraPerson.DataBind();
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
        //    HiddenField hdnPartialCanclSts = (HiddenField)e.Row.FindControl("hdnPartialCanclSts");

        //        Label lblAmount = (Label)e.Row.FindControl("lblAmount");

        //        lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);


        //}
        //if (e.Row.RowType == DataControlRowType.Footer)
        //{
        //    Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
        //    lblTotAmount.Text = lgTots.ToString("0.00");
        //    hdnTotalAmount.Value = lgTots.ToString("0.00");
        //}

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[11].Text == "0" || e.Row.Cells[11].Text == "")
            {
                grdRoomDetails.Columns[10].Visible = false;
                grdRoomDetails.Columns[11].Visible = false;
                grdRoomDetails.Columns[12].Visible = false;

            }
            else
            {
                grdRoomDetails.Columns[10].Visible = true;
                grdRoomDetails.Columns[11].Visible = true;
                grdRoomDetails.Columns[12].Visible = true;
            }
        }

    }
}