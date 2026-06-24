#region Page Info
//**********************************************************************************************
// File Name             : ConfirmationTourPackageBooking.aspx
// Description           : Tourpackage Invoice page
// Created by            :  Subhashree Chinaray
// Created on            :  21/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_TourPackage,USP_JTDC_TOUR_PACKAGEDETAILS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using UserRegistrationSVC;
using System.Configuration;
using MailEngine;
using System.IO;
using esms_client;

public partial class ConfirmationTourPackageBooking : System.Web.UI.Page
{
    UserRegistration objuser = new UserRegistration();
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    List<Accomodation> listAcc = null;
    List<PackageDetail> listPkd = null;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string StateNM = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bool smsFlag = true;
            bool mailFlag = true;
            //if (PreviousPage != null)
            //{
            //    hdnBookingId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBoking")).Value;
            //    hdnLevelDtlId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnintLevelDetailId")).Value;
            //    hdnUserId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnRegistrationId")).Value;
            //    hdnTourPkgId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnTourPkgId")).Value;
            //    hdnPickUp.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPickUp")).Value;
            //}
            //if (hdnBookingId.Value != null && hdnBookingId.Value != string.Empty)
            //{
            hdnBookingId.Value = Request.QueryString["BookingID"].ToString();
            lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                GetData();
                FillPaymentDetails();

            //}
            //if (hdnLevelDtlId.Value != null && hdnLevelDtlId.Value != string.Empty)
            //{

            //    if (hdnUserId.Value != null && hdnUserId.Value != string.Empty)
            //    {
            //        objuser.RegistrationId = Convert.ToInt32(hdnUserId.Value);
            //        objuser.LevelDetailId = Convert.ToInt32(hdnLevelDtlId.Value);
            //    }
            //}

            //if (hdnTourPkgId.Value != null && hdnTourPkgId.Value != string.Empty)
            //{
                FillGridviewAccomo();
                FillGridviewPackageDetail();
                //FillGridviewItenry();
                //FillGridviewPrice();
                //FillGridviewSite();
            //}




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
            string To = hdnEmail.Value;
            string mailbody = "Congratulation! Thank you for using our online booking facility. Your tour package " + lblPkgNm.Text + " has been booked successfully with booking reference number " + lblAck.Text + " . You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full journey.";
                //PopulateBody(lblAck.Text);

            CommonMail mail = new CommonMail();
            try
            {
            //mail.SendMail("Tour Package Booking Confirmation", From, To, mailbody);

                CommonHelper.SendEMail(From, To, "Tour Package Booking Confirmation", null, mailbody, "", "", "");

            }
            catch (Exception)
            {
                mailFlag = false;
            }
            //===========================================================================================================================================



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
            SMSGetwayTour.sendSingleSMS(hdnMobile.Value, "Congratulation! Your Tour Package "+lblPkgNm.Text+" has been booked  successfully with booking number "+lblAck.Text+" .");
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
    private string PopulateBody(string tcktno)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/TourPackageBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Tour Package Booking !");
        body = body.Replace("{Message1}", "Congratulation! Thank you for using our online booking facility. Your tour package " + lblPkgNm.Text+ " has been booked successfully with booking reference number " + tcktno + " . You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full journey.");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;
    }
    protected void FillGridviewAccomo()
    {
        listAcc = new List<Accomodation>();
        objtour=new TourPackage();
        objtour.Action = "VBH";
        objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listAcc = proxy.GetAccomodation(objtour);
        }
        grvAccomm.DataSource = listAcc;
        grvAccomm.DataBind();
    }

    protected void FillGridviewPackageDetail()
    {
        listPkd = new List<PackageDetail>();
        objtour = new TourPackage();
        objtour.Action = "RBD";
        objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listPkd = proxy.GetPackageDetail(objtour);
        }
        grdVehicleDetails.DataSource = listPkd;
        grdVehicleDetails.DataBind();
    }

    protected void FillPaymentDetails()
    {
        objtour = new TourPackage();
        //list = new List<TourPackage>();
        List<TaxDetail> list = new List<TaxDetail>();
        try
        {

            //objtour.Action = "PD";
            //objtour.numbaseAmt = Convert.ToDecimal(lblBillAmnt.Value);
            //objtour.bookingDt = lblBilldt.Text;
            //using (TourManagementBALClient proxy = new TourManagementBALClient())
            //{
            //    list = proxy.GetPaymentDynamic(objtour);
            //}
            //ViewState["PaymentDetails"] = list;
            ////txtCustomerName.Text = lstHotelBooking[0].CustomerName;
            ////txtCustomerName.Enabled = false;
            //grdPaymentDetails.DataSource = list;
            //grdPaymentDetails.DataBind();

            objtour.Action = "PD";
            objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackageAmountDetail(objtour);
            }
            ViewState["PaymentDetails"] = list;
            //txtCustomerName.Text = lstHotelBooking[0].CustomerName;
            //txtCustomerName.Enabled = false;
            grdPaymentDetails.DataSource = list;
            grdPaymentDetails.DataBind();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objtour = null;
            list = null;
        }
    }
    public void GetData()
    {
        try
        {
            objtour.Action = "INVP";
            objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);
            List<TourPackage> list = new List<TourPackage>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackage(objtour);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    lblInvNo.Text = item.vchInvoiceNo;
                    lblAck.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblBillAmnt.Value = item.numbaseAmt.ToString();
                    
                    lblBilldt.Text = item.vchUpdatedOn.ToString();
                    lblBkgdt.Text = item.vchUpdatedOn;
                    lblVisitorNm.Text = item.vchVisitorName;
                    hdnMobile.Value = item.vchMobile;
                    hdnEmail.Value = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    //lblAdult.Text = item.intNoofPpl.ToString();
                    //lblChild.Text = item.intNoofChild.ToString();
                    lblPickUp.Text = item.Location;
                    lblTransactionMessage.Text = item.vchFailedStatus;
                    lblTransactionRefNo.Text = item.vchbookingRef;
                    lblBankRefNo.Text = item.vchChqueDDNo;
                    //lblFromTo.Text = item.FromDate + "    -To-    " + item.ToDate;
                    lblMRNO.Text = item.Particulars;
                    lblMRDt.Text = item.Arrival;
                    lblstate.Text = StateNM;
                    lblStateCode.Text = StateCode;
                    lblTourDuration.Text =item.dtIssudate+"("+ item.Departure+")";
                    lblRecvName.Text = item.vchReceiverName;
                    lblRecvAddress.Text = item.vchRecevierAddress;
                    lblGSTIN.Text = item.vchGSTIN;
                    lblRecvState.Text = item.vchState;
                    lblRecvStateCode.Text = item.vchStateCode;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }
}
