
#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingHistoryCancellation.aspx.cs
// Description           : This page is used to cancel hotel booking
// Created by            :  Subhashree Chinaray
// Created on            :  05/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_HM_OFFLINE_HOTELBOOKING_VIEW]
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using HotelManagement;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Configuration;
using MailEngine;
using esms_client;
public partial class AgentMgmt_HotelBookingHistoryCancellation : System.Web.UI.Page
{
    #region Memeber Variables
    CancellationPolicy objPolicy = new CancellationPolicy();
    List<CancellationPolicy> lstPolicy = new List<CancellationPolicy>();

    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    string strRetval = string.Empty;
    string message = string.Empty;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    bool smsFlag = true;
    bool mailFlag = true;
    #endregion



    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {

                hdnBookingID.Value = Request.QueryString["CId"];
                hdnUserID.Value = Session["UserId"].ToString();
            }
                //hdnUserID.Value = Request["UID"];
                FillPolicyDetails();
                FillBookingDetails();


           
        }
    }





    #region Member Function
    protected void FillPolicyDetails()
    {
        objPolicy = new CancellationPolicy();
        lstPolicy = new List<CancellationPolicy>();
        try
        {

            objPolicy.Action = "V";
            objPolicy.BookingCategoryID = 1;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstPolicy = proxy.ViewCancellationPolicy(objPolicy);
            }
            ViewState["CurrentList"] = lstPolicy;
            grvCancell.DataSource = lstPolicy;
            grvCancell.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objPolicy = null;
            lstPolicy = null;
        }
    }

    protected void FillBookingDetails()
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {

            objBooking.Action = "CB";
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
            lblCheckOutDate.Text = lstBooking[0].CheckOutDate.ToString();
            lblAmount.Text = lstBooking[0].TotalAmount.ToString();
            lblTaxAmount.Text = lstBooking[0].TaxAmount.ToString();
            lblCancellAmount.Text = lstBooking[0].Amount.ToString();
            lblTotalAmount.Text = (lstBooking[0].TotalAmount - (lstBooking[0].TaxAmount + lstBooking[0].Amount)).ToString();
            hdnBookingRefno.Value = lstBooking[0].BookingRefNo;
            hdnUserMailId.Value = lstBooking[0].Nationality;
            hdnVisitorMob.Value = lstBooking[0].IdentityNo;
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
    protected void CancelHotelBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objBooking = new OfflineHotelBooking();
        try
        {
            objBooking.Action = "C";
            objBooking.BookingType = 2;
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            objBooking.TotalAmount = Convert.ToDecimal(lblAmount.Text);
            objBooking.TaxAmount = Convert.ToDecimal(lblTaxAmount.Text);
            objBooking.Discount = Convert.ToDecimal(lblCancellAmount.Text);
            objBooking.Amount = Convert.ToDecimal(lblTotalAmount.Text);
            objBooking.CreatedBy = Convert.ToInt32(hdnUserID.Value);
            //objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                RetValue = proxy.CancelHotelBooking(objBooking);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            if (rtnVal[0] == "500")
            {
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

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


                string From = TICEmail;
                string To = hdnUserMailId.Value;
                string mailbody = "We wish to inform you that your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

                //PopulateBody(hdnBookingRefno.Value);

               //// CommonMail mail = new CommonMail();

                try
                {
                   //// mail.SendMail("Cancel Hotel Booking Confirmation", From, To, mailbody);

                    CommonHelper.SendEMail(From, To, "Cancel Hotel Booking Confirmation", null,mailbody, "", "");

                }

                catch (Exception)
                {
                    mailFlag = false;
                }


                //===========================================================================================================================================


                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('You have cancelled your Bus booking sucessfully. Action will be taken with in 7 working days.');window.location='HotelBookingHistory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "'", true);

                //window.location='HotelBookingHistory.aspx?linkm=G2&linkn=94&btn=163&tab=284'
                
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

    protected void ConfigureSMSForCancellation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(hdnVisitorMob.Value, "Your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully.");
        }
        catch (Exception ex)
        {
            throw ex;
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }

    #endregion
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        CancelHotelBooking();
    }
}