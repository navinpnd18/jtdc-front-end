#region Page Info
//**********************************************************************************************
// File Name             : BookingHotelDetails.aspx.cs
// Description           : This page is for view Hotel Booking details
// Created by            :  Kunja Bihari Sahoo
// Created on            :  26/08/2016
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
using esms_client;
using MailEngine;
using System.Configuration;

public partial class HotelManagement_BookingHotelDetails : System.Web.UI.Page
{
    #region Member Variables
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    //string TICEmail = "bipin2787@gmail.com";
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string JTDCOfficialMob = ConfigurationManager.AppSettings["JTDCOfficials"];
    string State=ConfigurationManager.AppSettings["StateNM"];
    string StateCode=ConfigurationManager.AppSettings["StateCode"];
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






            //--------------------------------------Hotel Extended Booking-----------------------------------------------------------------

            if ((!string.IsNullOrEmpty(Request.QueryString["Extend"])) && (!string.IsNullOrEmpty(Request.QueryString["OldRef"])) && (!string.IsNullOrEmpty(Request.QueryString["RefNo"])))
            {
                btnPayment.Visible = false;
                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                try
                {
                   ConfigureSMSForExtendedBooking();
                }
                catch (Exception)
                {
                    smsFlag = false;
                }

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                ///////////---------------------Send Mail
                //===========================================================================================================================================
                //string TICEmail = "bipin2787@gmail.com";
                string From = TICEmail;
                string To = lblEmail.Text;
                string mailbody = "Dear Customer," + Environment.NewLine + " We wish to inform you that your hotel booking against your booking no " + Request.QueryString["OldRef"].ToString() + " has been extended. Your new booking no " + Request.QueryString["RefNo"] + " Check-in date and time " + lblCheckInDate.Text + " - " + lblCheckInTime.Text + " Check-out date and time " + lblCheckOutDate.Text + " - " + lblCheckOutTime.Text + " You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full stay .";

                PopulateBody(lblORSNo.Text, lblUnit.Text, hdnbookingDate.Value, lblCheckInDate.Text, lblCheckInTime.Text, lblCheckOutDate.Text, lblCheckOutTime.Text);

                CommonMail mail = new CommonMail();
                try
                {
                    mail.SendMail("Hotel Extended Booking Confirmation", From, To, mailbody);

                        CommonHelper.SendEMail(From, To, "Hotel Extended Booking Confirmation",null,mailbody, "", "");
                }
                catch (Exception)
                {
                    mailFlag = false;
                }
            }

                //--------------------------------------Hotel Booking-----------------------------------------------------------------

            else if (!string.IsNullOrEmpty(Request.QueryString["RefNo"]) && (string.IsNullOrEmpty(Request.QueryString["Extend"])))
            {
                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                try
                {
                   ConfigureSMSForBooking();
                }
                catch (Exception)
                {
                    smsFlag = false;
                }

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                ///////////---------------------Send Mail
                //===========================================================================================================================================

                string From = TICEmail;
                string To = lblEmail.Text;
                string mailbody = "Thank you for booking the room in " + lblUnit.Text + ". Your Booking no is " + lblORSNo.Text + " booking date is " + hdnbookingDate.Value + " Check-in date and time " + lblCheckInDate.Text + " - " + lblCheckInTime.Text + " Check-out date and time " + lblCheckOutDate.Text + " - " + lblCheckOutTime.Text + " You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full stay.";

                //PopulateBody(lblORSNo.Text, lblUnit.Text, hdnbookingDate.Value, lblCheckInDate.Text, lblCheckInTime.Text, lblCheckOutDate.Text, lblCheckOutTime.Text);

                ///CommonMail mail = new CommonMail();
                try
                {
                    ////mail.SendMail("Hotel Booking Confirmation", From, To, mailbody);
                    //CommonHelper.SendEMail(From, To, "Hotel Booking Confirmation", mailbody, hdnHtlManagerMail.Value, "");

                    CommonHelper.SendEMail(From, To, "Hotel Booking Confirmation", null,mailbody, "", "");
                }
                catch (Exception)
                {
                    mailFlag = false;
                }
            }



        }
    }


    #region Member Function
    protected void ConfigureSMSForExtendedBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(lblMobileNo.Text, "Your hotel booking has been extended successfully . Your new booking No is " + lblORSNo.Text + "Check In Date Time" + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text);
            SMSGetwayTour.sendSingleSMS(JTDCOfficialMob, "Your hotel booking has been extended successfully . Your new booking No is " + lblORSNo.Text + "Check In Date Time" + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text);
            SMSGetwayTour.sendSingleSMS(hdnManagerMbl.Value, "Your hotel booking has been extended successfully . Your new booking No is " + lblORSNo.Text + "Check In Date Time" + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text);

        }
        catch (Exception ex)
        {
            throw ex;
            // ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }
    protected void ConfigureSMSForBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            //SMSGetwayTour.sendSingleSMS(lblMobileNo.Text, "Thank you for booking the room in "+lblUnit.Text+ " . Your Booking no  is "+lblORSNo.Text+" Check-in date and time "+lblCheckInDate.Text+ " - " +lblCheckInTime.Text+ "Check-out date and time "+lblCheckOutDate.Text+" - " +lblCheckOutTime.Text+" .");
            SMSGetwayTour.sendSingleSMS(JTDCOfficialMob, "Room booked in " + lblUnit.Text + " Booking No is " + lblORSNo.Text + " Check In Date " + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text + " " + lblCheckOutTime.Text + "Room Type " + hdnRoomType.Value + " No of Total Room Booked " + HdnNoofRoom.Value + " Total Amount is " + hdnAmountPaid.Value + " .");
            SMSGetwayTour.sendSingleSMS(lblMobileNo.Text, "Room booked in " + lblUnit.Text + " Booking No is " + lblORSNo.Text + " Check In Date " + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text + " " + lblCheckOutTime.Text + "Room Type " + hdnRoomType.Value + " No of Total Room Booked " + HdnNoofRoom.Value + " Total Amount is " + hdnAmountPaid.Value + " .");
            SMSGetwayTour.sendSingleSMS(hdnManagerMbl.Value, "Room booked in " + lblUnit.Text + " Booking No is " + lblORSNo.Text + " Check In Date " + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text + " " + lblCheckOutTime.Text + "Room Type " + hdnRoomType.Value + " No of Total Room Booked " + HdnNoofRoom.Value + " Total Amount is " + hdnAmountPaid.Value + " .");

            //SMSGetwayTour.sendBulkSMS("9937215922,8908421218,9438651782", "Room booked in " + lblUnit.Text + " Booking No is " + lblORSNo.Text + " Check In Date " + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text + " " + lblCheckOutTime.Text + "Room Type " + hdnRoomType.Value + " No of Total Room Booked " + HdnNoofRoom.Value + " Total Amount is " + hdnAmountPaid.Value + " .");


        }
        catch (Exception ex)
        {
            throw ex;
            // ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }
    private string PopulateBody(string BookingRefno, string HotelName, string BookingDate, string CheckinDate, string CheckinTime, string CheckoutDate, string CheckOutTime)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/HotelBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Hotel Booking !");
        body = body.Replace("{Message1}", "Thank you for booking the room in " + HotelName + ". Your Booking no is " + BookingRefno + " booking date is " + BookingDate + " Check-in date and time " + CheckinDate + " - " + lblCheckInTime.Text + " Check-out date and time " + CheckoutDate + " - " + lblCheckOutTime.Text + " You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full stay.");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;
    }
    protected void GetDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "BBD";
            objHotelBooking.BookingRefNo = Request.QueryString["RefNo"].ToString();
            objHotelBooking.BookingID = Convert.ToInt32(Request.QueryString["BookingId"]);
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
                lblCheckOutDate.Text = lstHotelBooking[0].CheckOutDate.ToString();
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
                lblRecvName.Text=lstHotelBooking[0].vchReceiverName;
                lblRecvAddress.Text=lstHotelBooking[0].vchRecevierAddress;
                lblRecvState.Text=lstHotelBooking[0].vchState;
                lblRecvStateCode.Text=lstHotelBooking[0].vchStateCode.ToString();
                lblGSTIN.Text=lstHotelBooking[0].vchGSTIN.ToString();
                lblMRNO.Text=lstHotelBooking[0].vchMRNumber.ToString();
                lblMRDt.Text=lstHotelBooking[0].ChildAge2.ToString();
               // lblPlaceOfSuppl.Text=State;
                lblstate.Text=State;
                lblStateCode.Text=StateCode;
                lblNoofDay.Text=lstHotelBooking[0].NoOfDay.ToString();
                lblBookingType.Text=lstHotelBooking[0].ChildAge1;
                lblModeOfPay.Text = lstHotelBooking[0].Age;
                //lblModeOfPay.Text = lstHotelBooking[0].ChildAge1;
                ////lblModeOfPay.Text = lstHotelBooking[0].ModeOfPayment.ToString();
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
    protected void btnPayment_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='MakePayment.aspx?RefNo=" + hdnBookingID.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
    }
}