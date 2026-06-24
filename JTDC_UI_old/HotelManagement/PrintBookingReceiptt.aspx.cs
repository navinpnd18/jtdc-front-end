#region Page Info
//**********************************************************************************************
// File Name             : PrintBookingReceiptt.cs
// Description           : This page is for Print Hotel Booking details
// Created by            : Subhashree Chinaray
// Created on            :  15/07/2017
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

public partial class HotelManagement_PrintBookingReceiptt : System.Web.UI.Page
{
    #region Member Variables
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string JTDCOfficialMob = ConfigurationManager.AppSettings["JTDCOfficials"];
    string State = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    decimal lgTots = 0;
    bool smsFlag = true;
    bool mailFlag = true;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (!string.IsNullOrEmpty(Request.QueryString["Amount"]))
            {
                hdnAmountPaid.Value = Request.QueryString["Amount"];
            }

            if (!string.IsNullOrEmpty(Request.QueryString["RefNo"]))
            {

                try
                {
                    GetDetails();

                }

                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));

                }
                //===========================================================================================================================================

            }



        }
    }

    #region Member Function

    protected void GetDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "BBD";
            objHotelBooking.BookingRefNo = Request.QueryString["RefNo"].ToString();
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


                hdnHotelID.Value = lstHotelBooking[0].PropertyID.ToString();
                hdnBookingID.Value = lstHotelBooking[0].BookingID.ToString();
                lblMobileNo.Text = lstHotelBooking[0].MobileNo.ToString();
                lblEmail.Text = lstHotelBooking[0].EmailID.ToString();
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
                hdnbookingDate.Value = lstHotelBooking[0].BillDate;
                lblBookingDate.Text = lstHotelBooking[0].BillDate;
                hdnRoomType.Value = lstHotelBooking[0].XMLHotelBookingDetails;
                HdnNoofRoom.Value = lstHotelBooking[0].RoomNo;
                hdnManagerMbl.Value = lstHotelBooking[0].ChildAge1;
                if (!string.IsNullOrEmpty(Request.QueryString["Amount"]))
                {
                    hdnAmountPaid.Value = ((lstHotelBooking[0].TaxAmount) + Convert.ToDecimal(hdnAmountPaid.Value)).ToString();
                }
                else
                {
                    hdnAmountPaid.Value = (lstHotelBooking[0].TaxAmount).ToString();
                }

                hdnHtlManagerMail.Value = lstHotelBooking[0].Nationality;
                lblRecvName.Text = lstHotelBooking[0].vchReceiverName;
                lblRecvAddress.Text = lstHotelBooking[0].vchRecevierAddress;
                lblRecvState.Text = lstHotelBooking[0].vchState;
                lblRecvStateCode.Text = lstHotelBooking[0].vchStateCode.ToString();
                lblGSTIN.Text = lstHotelBooking[0].vchGSTIN.ToString();
                lblMRNO.Text = lstHotelBooking[0].vchMRNumber.ToString();
                lblMRDt.Text = lstHotelBooking[0].ChildAge2.ToString();
                //lblPlaceOfSuppl.Text = State;
                lblstate.Text = State;
                lblStateCode.Text = StateCode;
                lblNoofDay.Text = lstHotelBooking[0].NoOfDay.ToString();
                lblBookingType.Text = lstHotelBooking[0].ChildAge1;
                lblModeOfPay.Text = lstHotelBooking[0].Age;
                lblCardNo.Text = lstHotelBooking[0].PaymentMode;
                grdRoomDetails.DataSource = lstHotelBooking;
                grdRoomDetails.DataBind();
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

                if ((!string.IsNullOrEmpty(Request.QueryString["Extend"])) && (!string.IsNullOrEmpty(Request.QueryString["OldRef"])) && (!string.IsNullOrEmpty(Request.QueryString["RefNo"])))
                {
                    GetTaxAmount();
                }
                else
                {
                    //GetPaymentDetails();
                    GetTaxAmount();
                }
                GetExtraPersonDetails();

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
    protected void GetPaymentDetails()
    {
        lstHotelBooking = new List<OfflineHotelBooking>();
        lstHotelBooking = (List<OfflineHotelBooking>)Session["PaymentDetails"];
        grdPaymentDetails.DataSource = lstHotelBooking;
        grdPaymentDetails.DataBind();
    }
    protected void GetTaxAmount()
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "OHP";
            objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);

            //objHotelBooking.Action = "BA";


            objHotelBooking.PropertyID = Convert.ToInt32(hdnHotelID.Value);
            objHotelBooking.Amount = Convert.ToDecimal(hdnTotalAmount.Value == "" ? "0.00" : hdnTotalAmount.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            //ViewState["PaymentDetails"] = lstHotelBooking;
            // Session["PaymentDetails"] = lstHotelBooking;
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
    protected void GetExtraPersonDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "EP";
            objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            grdExtraPersonDetails.DataSource = lstHotelBooking;
            grdExtraPersonDetails.DataBind();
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
        //    Label lblAmount = (Label)e.Row.FindControl("lblAmount");

        //    lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);

        //}
        //if (e.Row.RowType == DataControlRowType.Footer)
        //{
        //    Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
        //    lblTotAmount.Text = lgTots.ToString("0.00");
        //    hdnTotalAmount.Value = lgTots.ToString("0.00");
        //}
    }
   
}