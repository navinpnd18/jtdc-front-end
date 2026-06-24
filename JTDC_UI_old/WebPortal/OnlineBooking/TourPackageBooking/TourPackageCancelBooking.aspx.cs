#region Page Info
//**********************************************************************************************
// File Name             : TourPackageCancelBooking.aspx
// Description           : This page is for Cancel Tourpackagebooking
// Created by            : Subhashree Chinaray
// Created on            :  30/04/2016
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
using PropertyManagement;
using HotelManagement;
using TourManagementSVC;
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

public partial class WebPortal_OnlineBooking_TourPackageBooking_TourPackageCancelBooking : System.Web.UI.Page
{

    #region Memeber Variables
    CancellationPolicy objPolicy = new CancellationPolicy();
    List<CancellationPolicy> lstPolicy = new List<CancellationPolicy>();
    TourPackage objtour = new TourPackage();
    List<TourPackage> listtour = new List<TourPackage>();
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

    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillPolicyDetails();

            if (!string.IsNullOrEmpty(Request.Form["UserId"]))
            {
                hdnUser.Value = Request.Form["UserId"];
                hdnBookingId.Value = Request.Form["BookingId"];
                GetData();
            }

        }
    }
    #endregion

    #region Member Function
    protected void FillPolicyDetails()
    {
        objPolicy = new CancellationPolicy();
        lstPolicy = new List<CancellationPolicy>();
        try
        {

            objPolicy.Action = "V";
            objPolicy.BookingCategoryID = 4;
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

    public void GetData()
    {

        objtour.Action = "BH";
        objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);
        objtour.intUserId = Convert.ToInt32(hdnUser.Value);

        //objMangeVehicle.UserTypeId = Convert.ToInt32(Request.Form["UserId"]);
        List<TourPackage> list = new List<TourPackage>();
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            list = proxy.GetTourPackageCancel(objtour);
        }

        foreach (var item in list)
        {
            hdnBookingId.Value = item.intBookingId.ToString();
            //lblVisitorNm.Text = item.VisitorName;
            //lblMobile.Text = item.VisitorMobile;
            //lblEmail.Text = item.BookingRemarks;
            //lblAddress.Text = item.VisitorAddress;

            //lblDuration.Text = item.EstimatedTime;
            //lblDistance.Text = item.Distance;
            lblPakgNm.Text = item.PackageName;
            lblBookingdt.Text = item.bookingDt;
            lblPickup.Text = item.Location;
            lblvalidity.Text = item.ValidFrom;
            lblAmount.Text = item.numTotalAmt.ToString();
            hdnStax.Value = item.numServixTaxAmt.ToString();
            hdnLtax.Value = item.numLuxuryTax.ToString();

            lblTaxAmount.Text = (Convert.ToDecimal(hdnStax.Value) + Convert.ToDecimal(hdnLtax.Value)).ToString(); //sum of all tax amt
            lblCancellAmount.Text = item.dcmCancellationCharges.ToString();
            lblTotalAmount.Text = (Convert.ToDecimal(item.numTotalAmt) - (Convert.ToDecimal(lblTaxAmount.Text) + Convert.ToDecimal(item.dcmCancellationCharges))).ToString();
            lblBilldate.Text = item.FromDate;
            lblPickup.Text = item.Location;
            hdnUserMailId.Value = item.vchEmailId;
            hdnBookingRefno.Value = item.vchTransactinNo;
            hdnMob.Value = item.vchMobile;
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
            objBooking.BookingID = Convert.ToInt32(hdnBookingId.Value);
            objBooking.BookingType = 1;
            objBooking.TotalAmount = Convert.ToDecimal(lblAmount.Text);
            objBooking.TaxAmount = Convert.ToDecimal(lblTaxAmount.Text);
            objBooking.Discount = Convert.ToDecimal(lblCancellAmount.Text);
            objBooking.Amount = Convert.ToDecimal(lblTotalAmount.Text);
            objBooking.CreatedBy = Convert.ToInt32(hdnUser.Value); ;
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
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);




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
                string mailbody = "We wish to inform you that your Tour Package against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";
                    //PopulateBody(hdnBookingRefno.Value);

                CommonMail mail = new CommonMail();

                try
                {
                   // mail.SendMail("Cancel Tour Package Booking Confirmation", From, To, mailbody);

                    CommonHelper.SendEMail(From, To, "Cancel Tour Package Booking Confirmation", null, mailbody, "", "", "");
                }
                catch (Exception)
                {
                    mailFlag = false;
                }

                //===========================================================================================================================================

                Server.Transfer("TourpackageCancelBookingMessage.aspx");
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
            SMSGetwayTour.sendSingleSMS(hdnMob.Value, "Your Tour Package against your booking no " + hdnBookingRefno.Value + " has been cancelled Successfully.");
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
    private string PopulateBody(string tcktno)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/CancelTourPackageBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Cancel Tour Package Booking !");
        body = body.Replace("{Message1}", "We wish to inform you that your Tour Package against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;

    }



    #endregion
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        CancelHotelBooking();
    }

}