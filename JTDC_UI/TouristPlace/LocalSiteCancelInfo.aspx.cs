#region Page Info
//**********************************************************************************************
// File Name             : CancelLocalSiteSeeing.aspx
// Description           : This page View cancellation of Local site seeing 
// Created by            :  Subhashree Chinaray
// Created on            :  01/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TOUR_CANCEL_LOCAL_SITE_SEEING]
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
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


public partial class TouristPlace_LocalSiteCancelInfo : System.Web.UI.Page
{

    #region Memeber Variables
    CancellationPolicy objPolicy = new CancellationPolicy();
    List<CancellationPolicy> lstPolicy = new List<CancellationPolicy>();
    TourPackage objtour = new TourPackage();
    List<TourPackage> listtour = new List<TourPackage>();
    LocalSite objlocal = new LocalSite();
    List<LocalSite> listlocal = new List<LocalSite>();
    string strRetval = string.Empty;
    string message = string.Empty;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string MailBit = ConfigurationManager.AppSettings["MailBit"];
    string SMSBit = ConfigurationManager.AppSettings["SMSBit"];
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
        objlocal.Action = "PREC";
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
            lblRefNo.Text = item.vchInvoiceNo.ToString();//-showing valid from
            lblAmount.Text = item.numTotalAmt.ToString();
            hdnStax.Value = item.numServixTaxAmt.ToString();
            //hdnLtax.Value = item.numLuxuryTax.ToString();
            lblBookingdt.Text = item.vchcreatedOn;
            lblTaxAmount.Text = item.numServixTaxAmt.ToString();  //sum of all tax amt
            lblCancellAmount.Text = item.dcmCancellationCharges.ToString();
            lblTotalAmount.Text = (Convert.ToDecimal(item.numTotalAmt) - (Convert.ToDecimal(lblTaxAmount.Text) + Convert.ToDecimal(item.dcmCancellationCharges))).ToString();
            hdnBookingRefno.Value = item.vchInvoiceNo;
            hdnUserMailId.Value = item.vchEmailId;
            hdnMob.Value = item.vchMobile;
            lblCustNm.Text = item.vchVisitorName;
            lblMob.Text = item.vchMobile;
            lblEmail.Text = item.vchEmailId;
            lblAddr.Text = item.vchAddress;
        }
    }
    protected void CancelHotelBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        btnCancel.Enabled = false;
        objlocal = new LocalSite();
        try
        {
            objlocal.Action = "C";
            objlocal.intBookingId = Convert.ToInt32(hdnBookingId.Value);
            objlocal.dcmCancellationCharges =Convert.ToDecimal(lblCancellAmount.Text);
            objlocal.numRefundAmt = Convert.ToDecimal(lblTotalAmount.Text);
            objlocal.vchFoodDesc = txtCanclRemrk.Text;
            //objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                RetValue = proxy.AddLocalSite(objlocal);
            }

            if (RetValue != string.Empty)
            {
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(RetValue));


                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                if (SMSBit == "Y")
                {
                    try
                    {
                        ConfigureSMSForCancellation();
                    }
                    catch (Exception)
                    {
                        smsFlag = false;
                    }
                }

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
          




                ///////////////////Sending MAil
                //=======================================================================================================================
                if (MailBit == "Y")
                {
                    string From = TICEmail;
                    string To = hdnUserMailId.Value;
                    string mailbody = "We wish to inform you that your Local Sightseeing against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

                    //PopulateBody(hdnBookingRefno.Value);

                    CommonMail mail = new CommonMail();
                    try
                    {
                        /// mail.SendMail("Cancel Local Site Seeing Booking Confirmation", From, To, mailbody);
                        CommonHelper.SendEMail(TICEmail, To, "Local Sightseeing Cancel Confirmation", null, mailbody, "", "", "");
                    }
                    catch (Exception)
                    {
                        mailFlag = false;
                    }
                }
                // ===========================================================================================================================

                //window.location='CancelLocalSiteSeeing.aspx?&linkm=G1&linkn=90&btn=153&tab=264';
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='PreCancelLocalSiteSeeing.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] +"';", true);
                //Server.Transfer("TourpackageCancelBookingMessage.aspx");
            }
        }

        catch (FaultException ex)
        {
            objtour = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objtour = null; strRetval = null; }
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

        body = body.Replace("{Header}", "Cancel Local Sightseeing Booking !");
        body = body.Replace("{Message1}", "We wish to inform you that your Local Sightseeing against your booking reference number " + tcktno + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.");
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