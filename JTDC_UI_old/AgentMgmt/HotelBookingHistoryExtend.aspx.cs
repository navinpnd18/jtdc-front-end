#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingHistoryExtend.aspx.cs
// Description           : This page used to Extend Hotel booking 
// Created by            :  Subhashree Chinaray
// Created on            :  06/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_HM_OFFLINE_HOTELBOOKING_VIEW,[usp_get_HotelDetails]
// ***************************************************************************************************************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using PropertyManagement;
using CommonService;
using System.Reflection;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Threading;
using System.ServiceModel;
using MailEngine;
using esms_client;
using System.Configuration;

public partial class AgentMgmt_HotelBookingHistoryExtend : System.Web.UI.Page
{
    #region Objects and Variables

    #region Memeber Variables
    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    string strRetval = string.Empty;
    string message = string.Empty;
    bool smsFlag = true;
    bool mailFlag = true;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    #endregion


    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!IsPostBack)
        {

           
            hdnBookingID.Value =Server.UrlDecode( Request.QueryString["BId"].ToString());
            FillBookingDetails();
           
        }
    }







    #region Member Function
    protected void FillBookingDetails()
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {

            objBooking.Action = "OE";
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetOfflineHotelBooking(objBooking);
            }
            ltrlHotelName.Text = lstBooking[0].PropertyName.ToString();
            ltrlAddress.Text = lstBooking[0].Address.ToString();
            ltrlPhoneNo.Text = lstBooking[0].MobileNo.ToString();
            ltrlEmail.Text = lstBooking[0].EmailID.ToString();
            lblCheckInDate.Text = lstBooking[0].CheckinDate.ToString();
            hdnCheckInDate.Value = lstBooking[0].CheckinDate.ToString();
            lblCheckOutDate.Text = lstBooking[0].CheckOutDate.ToString();
            hdnVisitorEmail.Value = lstBooking[0].ChildAge1;
            hdnVisitorMob.Value = lstBooking[0].ChildAge2;
            hdnOldBookingRef.Value = lstBooking[0].BookingRefNo;
            //lblAmount.Text = lstBooking[0].TotalAmount.ToString();
            //lblTaxAmount.Text = lstBooking[0].TaxAmount.ToString();
            //lblCancellAmount.Text = lstBooking[0].Amount.ToString();
            //lblTotalAmount.Text = (lstBooking[0].TotalAmount - (lstBooking[0].TaxAmount + lstBooking[0].Amount)).ToString();
            grdRoomDetails.DataSource = lstBooking;
            grdRoomDetails.DataBind();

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
    protected void CheckAvailability()
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {

            objBooking.Action = "AC";
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            objBooking.CheckinDate = txtEBookingOut.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetOfflineHotelBooking(objBooking);
            }
            hdnExtend.Value = "1";
            if (lstBooking[0].PageNo == 0)
            {
                lblAvailablity.Visible = true;
                lblAvailablity.Text = "Rooms available for this booking date...!";
                lblAvailablity.ForeColor = System.Drawing.Color.Green;
                btnExtend.Enabled = true;
            }
            else
            {
                lblAvailablity.Visible = true;
                lblAvailablity.Text = "Rooms not available for this booking date...!";
                lblAvailablity.ForeColor = System.Drawing.Color.Red;
                btnExtend.Enabled = false;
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
    protected void ExtendOnlineHotelBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objBooking = new OfflineHotelBooking();
        try
        {
            objBooking.Action = "EB";
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            objBooking.CheckinDate = txtEBookingOut.Text;
            objBooking.CreatedBy =Convert.ToInt32( Session["UserId"]);
            //objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                RetValue = proxy.AddOfflineHotelDetails(objBooking);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            if (rtnVal[0] == "503")
            {
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                hdnReferenceNo.Value = rtnVal[1].ToString();

              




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

                string From = TICEmail;
                string To = hdnVisitorEmail.Value;
                string mailbody = "We wish to inform you that your hotel booking against your booking no " + hdnOldBookingRef.Value + " has been extended. Your new booking no " + hdnReferenceNo.Value + " Check-in date " + lblCheckInDate.Text + " Check-out date " + lblCheckOutDate.Text + " You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full stay .";

                //PopulateBody(lblORSNo.Text, lblUnit.Text, hdnbookingDate.Value, lblCheckInDate.Text, lblCheckInTime.Text, lblCheckOutDate.Text, lblCheckOutTime.Text);

                ////CommonMail mail = new CommonMail();
                try
                {
                    ////mail.SendMail("Hotel Extended Booking Confirmation", From, To, mailbody);

                    CommonHelper.SendEMail(TICEmail, To, "Hotel Extended Booking Confirmation", null ,mailbody, "", "");

                }
                catch (Exception)
                {
                    mailFlag = false;
                }

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Your hotel booking is extended sucessfully .Your Booking Reference No. is '" + hdnReferenceNo.Value + " );window.location='HotelBookingHistory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

            }
        }

        catch (FaultException ex)
        {
            objBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objBooking = null; }
    }

    protected void ConfigureSMSForExtendedBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(hdnVisitorMob.Value, "Your hotel booking is extended successfully .");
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


    #endregion
    protected void lnkdetail_Click(object sender, EventArgs e)
    {
        CheckAvailability();
    }
    protected void btnExtend_Click(object sender, EventArgs e)
    {
        ExtendOnlineHotelBooking();
    }


}