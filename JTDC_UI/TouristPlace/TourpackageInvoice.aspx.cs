#region Page Info
//**********************************************************************************************
// File Name             : TourpackageInvoice.aspx.cs
// Description           : This page View Tour Package invoice
// Created by            :  Subhashree Chinaray
// Created on            :  13/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_TourPackage,USP_JTDC_Tour_DynamicPayment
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


public partial class TouristPlace_TourpackageInvoice : System.Web.UI.Page
{
    UserRegistration objuser = new UserRegistration();
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    List<Accomodation> listAcc = null;
    List<PackageDetail> listPkd = null;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    bool smsFlag = true;
    bool mailFlag = true;
    string StateNM = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    protected void Page_Load(object sender, EventArgs e)
    {
            if (Request.QueryString["Boking"] != null)
            {
                GetData();
                FillPaymentDetails();
                FillGridviewAccomo();
                FillGridviewPackageDetail();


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
                try
                {
                    SendMail(hdnEmailId.Value, lblInvNo.Text, lblPkgNm.Text);
                }
                catch (Exception)
                {
                    mailFlag = false;
                }
            }
         

    }
    protected void FillGridviewPackageDetail()
    {
        listPkd = new List<PackageDetail>();
        objtour = new TourPackage();
        objtour.Action = "RBD";
        objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listPkd = proxy.GetPackageDetail(objtour);
        }
        grdVehicleDetails.DataSource = listPkd;
        grdVehicleDetails.DataBind();
    }
    protected void ConfigureSMSForBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(hdnMbl.Value, "Congratulation! Your Tour Package " + lblPkgNm.Text + " has been booked  successfully with booking number " + lblInvNo.Text + " .");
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
    public void SendMail(string ToEmailId, string tcktno,string PackageNm)
    {
        ///////////---------------------Send Mail
        //===========================================================================================================================================

        try
        {
            string From = TICEmail;
            string To = ToEmailId;
            string mailbody = "Congratulation! Thank you for using our booking facility. Your tour package " + PackageNm + " has been booked successfully with booking reference number " + tcktno + " . You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full journey.";
                
                //PopulateBody(tcktno, PackageNm);

            //CommonMail mail = new CommonMail();

            //mail.SendMail("Tour Package Booking Confirmation", From, To, mailbody);

            CommonHelper.SendEMail(From, To, "Tour Package Booking Confirmation", null, mailbody, "", "");
        }

        catch (Exception)
        {
             mailFlag=false;
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        //===========================================================================================================================================

    }

    private string PopulateBody(string tcktno, string PackageNm)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/TourPackageBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Tour Package Booking !");
        body = body.Replace("{Message1}", "Congratulation! Thank you for using our booking facility. Your tour package " + PackageNm + " has been booked successfully with booking reference number " + tcktno + " . You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full journey.");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;
    }



    protected void FillGridviewAccomo()
    {
        listAcc = new List<Accomodation>();
        objtour = new TourPackage();
        objtour.Action = "VBH";
        objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listAcc = proxy.GetAccomodation(objtour);
        }
        grvAccomm.DataSource = listAcc;
        grvAccomm.DataBind();

    }
  

    public void GetData()
    {

        try
        {

            objtour.Action = "INV";
            objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
            List<TourPackage> list = new List<TourPackage>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackage(objtour);
            }
            if (list.Count > 0)
            {
                lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                foreach (var item in list)
                {
                    lblInvNo.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblBillAmnt.Value = item.numbaseAmt.ToString();
                    //lblFromTo.Text = item.FromDate + "    -To-    " + item.ToDate;
                   // lblBilldt.Text = item.vchUpdatedOn;
                    lblbkgdt.Text = item.vchUpdatedOn;
                    lblName.Text = item.vchVisitorName;
                    hdnMbl.Value = item.vchMobile;
                    hdnEmailId.Value = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    lblPick.Text = item.Location;
                    //lblAdult.Text = item.intNoofPpl.ToString();
                    //lblchild.Text = item.intNoofChild.ToString();
                    lblMRNO.Text = item.Origin;
                    lblMRDt.Text = item.Arrival;
                    lblstate.Text = StateNM;
                    lblStateCode.Text = StateCode;
                    lblTourDuration.Text = item.bookingDt + "(" + item.vchFileName + ")";
                    lblRecvName.Text = item.vchReceiverName;
                    lblRecvAddress.Text = item.vchRecevierAddress;
                    lblGSTIN.Text = item.vchGSTIN;
                    lblRecvState.Text = item.vchState;
                    lblRecvStateCode.Text = item.vchStateCode;
                    lblBkgType.Text = item.BookingAvail;
                    lblModePay.Text = item.ShowinWebsite;
                    lblCardNo.Text = item.vchSnipetE;
                    lblBookingSts.Text = item.HotelNameS;
                   
                }

                //Send Email
                //SendMail(list[0].vchEmailId,list[0].vchInvoiceNo,list[0].PackageName);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }
    protected void FillPaymentDetails()
    {
        objtour = new TourPackage();
        //list = new List<TourPackage>();
        List<TaxDetail> list = new List<TaxDetail>();
        try
        {

            objtour.Action = "PD";
            objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);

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


}