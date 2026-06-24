#region Page Info
//**********************************************************************************************
// File Name             : CancelSMSMail.aspx.cs
// Description           : This page is used to send mail and sms
// Created by            : Subhashree Chinaray
// Created on            : 24/11/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                                                                                                                                   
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
using System.Configuration;
using esms_client;
using MailEngine;
using HotelManagement;

public partial class WebPortal_Payment_CancelSMSMail : System.Web.UI.Page
{
    #region
    string MobileNo=string.Empty;
    string EmailId=string.Empty;
    string HotelmngerMailId = string.Empty;
    bool smsFlag = true;
    bool mailFlag = true;
    string SMSBit = ConfigurationManager.AppSettings["SMSBit"];
    string MailBit = ConfigurationManager.AppSettings["MailBit"];
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string Amt, RAmt, TranDate, TranNo, BRefNo, RefundId, ProcessStatus;
    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    #endregion

  
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["Amt"]))
        {
            Amt = Request.QueryString["Amt"];
        }
        if (!string.IsNullOrEmpty(Request.QueryString["RAmt"]))
        {
            RAmt = Request.QueryString["RAmt"];
        }
        if (!string.IsNullOrEmpty(Request.QueryString["TranDate"]))
        {
            TranDate = Request.QueryString["TranDate"];
        }
        if (!string.IsNullOrEmpty(Request.QueryString["TranNo"]))
        {
            TranNo = Request.QueryString["TranNo"];
        }
        if (!string.IsNullOrEmpty(Request.QueryString["BRefNo"]))
        {
            BRefNo = Request.QueryString["BRefNo"];
            FillBookingDetails();
        }
        if (!string.IsNullOrEmpty(Request.QueryString["RefundId"]))
        {
            RefundId = Request.QueryString["RefundId"];
        }
        if (!string.IsNullOrEmpty(Request.QueryString["ProcessStatus"]))
        {
            ProcessStatus = Request.QueryString["ProcessStatus"];
        }

    }


    protected void FillBookingDetails()
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {

            objBooking.Action = "GME";
            objBooking.BookingRefNo = BRefNo;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetCancelHotelBooking(objBooking);
            }
            if (lstBooking.Count > 0)
            {
                MobileNo = lstBooking[0].MobileNo.ToString();
                EmailId = lstBooking[0].EmailID.ToString();
                HotelmngerMailId = lstBooking[0].Address.ToString();
            }
            

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBooking = null;
            lstBooking = null;
        }
    }



    protected void ConfigureSMSForCancellation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            //SMSGetwayTour.sendSingleSMS(hdnMob.Value, "Your Tour Package against your booking no " + hdnBookingRefno.Value + " has been cancelled Successfully.");
            if (SMSBit == "Y")
            {
               
                SMSGetwayTour.sendSingleSMS(MobileNo, txtSMSCont.Text);
            }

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

    protected void btnsend_Click(object sender, EventArgs e)
    {
        /// Mail  and SMS for Cancel
       
        ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
        try
        {
            ConfigureSMSForCancellation();
        }
        catch (Exception)
        {
            smsFlag = false;
        }

        ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



        ///////////---------------------Send Mail
        //===========================================================================================================================================

        if (MailBit == "Y")
        {
            string From = TICEmail;
            string To = EmailId;//hdnUserMailId.Value;
            string mailbody = txtEmailCont.Text;//"We wish to inform you that your Tour Package against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

            //PopulateBody(hdnBookingRefno.Value);

            CommonMail mail = new CommonMail();

            try
            {
                CommonHelper.SendEMail(TICEmail, To, "Cancellation Confirmation", null, mailbody, HotelmngerMailId, "", "");

                //CommonHelper.SendBulkEMail(TICEmail, To, "Cancel Hotel Booking Confirmation", null, mailbody, "", "", "");

            }
            catch (Exception)
            {
                mailFlag = false;
            }
        }

        //===========================================================================================================================================


        //========================== Transfer To Confirm.Refund ===================================================================================
        Server.Transfer("~/WebPortal/Payment/ConfirmRefund.aspx?Amt=" + Amt + "&RAmt=" + RAmt + "&TranDate=" + TranDate + "&TranNo=" + TranNo + "&BRefNo=" + BRefNo + "&RefundId=" + RefundId + "&ProcessStatus=" + ProcessStatus, true);
        
    }
}