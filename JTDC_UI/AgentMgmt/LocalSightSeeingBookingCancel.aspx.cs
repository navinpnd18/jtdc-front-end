#region Page Info
//**********************************************************************************************
// File Name             : LocalSightSeeingBookingCancel.aspx.cs
// Description           : This page is for Cancel LocalSiteSeeing
// Created by            : Subhashree Chinaray
// Created on            :  15/11/2016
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
using System.Configuration;
using System.IO;
using MailEngine;
using esms_client;
public partial class AgentMgmt_LocalSightSeeingBookingCancel : System.Web.UI.Page
{
    #region Memeber Variables
    CancellationPolicy objPolicy = new CancellationPolicy();
    List<CancellationPolicy> lstPolicy = new List<CancellationPolicy>();
    LocalSite objlocal = new LocalSite();
    List<LocalSite> listlocal = new List<LocalSite>();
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

            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {

                hdnBookingId.Value =Server.UrlDecode( Request.QueryString["CId"]);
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
            objPolicy.BookingCategoryID = 5;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstPolicy = proxy.ViewCancellationPolicy(objPolicy);
            }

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
        objlocal = new LocalSite();
        objlocal.Action = "BHA";
        objlocal.intBookingId = Convert.ToInt32(hdnBookingId.Value);
        // objtour.intUserId = Convert.ToInt32(hdnUser.Value);


        listlocal = new List<LocalSite>();
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listlocal = proxy.GetLocalSiteCancel(objlocal);
        }

        foreach (var item in listlocal)
        {
            hdnBookingId.Value = item.intBookingId.ToString();

            lblPakgNm.Text = item.PackageName;

            lblBookeddt.Text = item.dtBookingDt;
            lblNoofpkg.Text = item.intNoofPackgSelect.ToString();//-showing valid from
            lblAmount.Text = item.numTotalAmt.ToString();
            hdnStax.Value = item.numServixTaxAmt.ToString();
            hdnLtax.Value = item.numLuxuryTax.ToString();
            lblBookingdt.Text = item.vchcreatedOn;
            lblTaxAmount.Text = (Convert.ToDecimal(hdnStax.Value) + Convert.ToDecimal(hdnLtax.Value)).ToString(); //sum of all tax amt
            lblCancellAmount.Text = item.dcmCancellationCharges.ToString();
            lblTotalAmount.Text = (Convert.ToDecimal(item.numTotalAmt) - (Convert.ToDecimal(lblTaxAmount.Text) + Convert.ToDecimal(item.dcmCancellationCharges))).ToString();
            hdnBookingRefno.Value = item.vchInvoiceNo;
            hdnUserMailId.Value = item.vchEmailId;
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
            objBooking.BookingType = 5;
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
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(' You have cancelled your TourPackage booking sucessfully. Action will be taken with in 7 working days.');window.location='LocalSightSeeingBookingHistory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] +  "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" + Request.QueryString["CatId"] + "';", true);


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

                ///////////////////Sending MAil
                //=======================================================================================================================
                string From = TICEmail;
                string To = hdnUserMailId.Value;
                string mailbody = "We wish to inform you that your Local Sight Seeing against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

                //PopulateBody(hdnBookingRefno.Value);

                ////CommonMail mail = new CommonMail();
                try
                {
                    ////mail.SendMail("Cancel Local Sight Seeing Booking Confirmation", From, To, mailbody);
                    CommonHelper.SendEMail(From, To, "Cancel Local Sight Seeing Booking Confirmation", null,mailbody, "", "");
                }
                catch (Exception)
                {
                    mailFlag = false;
                }
                // ===========================================================================================================================
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='LocalSightSeeingBookingHistory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" + Request.QueryString["CatId"] + "';", true);
                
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
            SMSGetwayTour.sendSingleSMS(hdnMob.Value, "Your Local Sight against your booking no " + hdnBookingRefno.Value + " has been cancelled Successfully.");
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
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/CancelLocalSiteBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Cancel Local Site Seeing Booking !");
        body = body.Replace("{Message1}", "We wish to inform you that your Local Site Seeing against your booking reference number " + tcktno + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.");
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