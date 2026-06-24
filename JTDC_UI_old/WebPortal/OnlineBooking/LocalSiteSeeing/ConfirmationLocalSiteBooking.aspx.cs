
#region Page Info
//**********************************************************************************************
// File Name             : ConfirmationLocalSiteBooking.aspx.cs
// Description           : This page View Local site seeing receipt
// Created by            :  Subhashree Chinaray
// Created on            :  30/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_LocalSitePackage,USP_JTDC_Tour_DynamicPayment
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.ServiceModel;
using MailEngine;
using System.IO;
using System.Configuration;
using esms_client;

public partial class WebPortal_OnlineBooking_Local_Site_Seeing_ConfirmationTourPackageBooking : System.Web.UI.Page
{
    LocalSite objlocal = new LocalSite();
    List<LocalSite> list = new List<LocalSite>();
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string StateNM = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    string MailBit = ConfigurationManager.AppSettings["MailBit"];
    string SMSBit = ConfigurationManager.AppSettings["SMSBit"];
    bool smsFlag = true;
    bool mailFlag = true;
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["LocalbookingID"]!= null)
        //{
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["BookingID"] != null)
            {
                //hdnBokingId.Value = Session["LocalbookingID"].ToString();
                hdnBokingId.Value = Request.QueryString["BookingID"].ToString();
                lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                GetData();
                FillVehicleDetail();
                FillPaymentDetails();
                FillPassengerDetail();

                if (SMSBit == "Y")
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
                }

                ///////////---------------------Send Mail
                //===========================================================================================================================================
                if (MailBit == "Y")
                {
                    string From = TICEmail;
                    string To = hdnEmail.Value;
                    string mailbody = "Thank you for booking the Local Sight Seeing " + lblPkgNm.Text + " , your booking reference number is " + lblInvNo.Text + " . You are requested to keep your booking number and bring it at the time of traveling. We wish you enjoy full journey.";
                    //PopulateBody(lblInvNo.Text,lblPkgNm.Text);

                    CommonMail mail = new CommonMail();
                    try
                    {
                        //mail.SendMail("Local Sight Seeing Booking Confirmation", From, To, mailbody);

                        CommonHelper.SendEMail(From, To, "Local Sight Seeing Booking Confirmation", null, mailbody, "", "", "");
                    }
                    catch (Exception)
                    {
                        mailFlag = false;
                    }
                }
                //===========================================================================================================================================
            }
            //}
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
            SMSGetwayTour.sendSingleSMS(hdnMobile.Value, "Congratulation! Your Local Sight " + lblPkgNm.Text + " has been booked  successfully with booking number " + lblAck.Text + " .");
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
    private string PopulateBody(string tcktno,string PackageName)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/LocalSiteBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Local Sight Seeing Booking !");
        body = body.Replace("{Message1}", "Thank you for booking the Local Sight Seeing " + PackageName + " , your booking reference number is " + tcktno + " . You are requested to keep your booking number and bring it at the time of traveling. We wish you enjoy full journey.");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;
    }


    public void GetData()
    {

        try
        {
            objlocal = new LocalSite();
            list = new List<LocalSite>();
            objlocal.Action = "INVP";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetPackage(objlocal);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    lblVisitorNm.Text = item.vchVisitorName;
                    hdnMobile.Value = item.vchMobile;
                    hdnEmail.Value = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    //lblnoofAdlt.Text = item.intNoofAdlt.ToString();
                    //lblnoOfchild.Text = item.intNoofChlid.ToString();

                    lblInvNo.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblBkgdt.Text = item.ToDate;
                    //lblBkgdt.Text = item.dtBookingDt;
                    //lblNoofPackage.Text = item.intNoofPackgSelect.ToString();
                    //lblpkgIter.Text = item.Iteration;
                    //lbldeptime.Text = item.Dptime;
                    //lblaritime.Text = item.Artime;
                    //lblsnpt.Text = item.vchSnippet;
                    hdnbasicAmt.Value = item.numbaseAmt.ToString();
                    hdnCreatedOn.Value = item.vchcreatedOn;
                    lblAck.Text = item.vchInvoiceNo;
                    lblTransactionMessage.Text = item.vchFailedStatus;
                    lblTransactionRefNo.Text = item.vchbookingRef;
                    lblBankRefNo.Text = item.vchChqueDDNo;
                    lblMRNO.Text = item.vchMRNumber;
                    lblMRDt.Text = item.dtMRDt;
                    lblstate.Text = StateNM;
                    lblStateCode.Text = StateCode;
                    //******************************** Receiver  GSTIN Information ***********************************
                    lblRecvName.Text = item.vchReceiverName;
                    lblRecvAddress.Text = item.vchRecevierAddress;
                    lblGSTIN.Text = item.vchGSTIN;
                    lblRecvState.Text = item.BookingAvail;
                    lblRecvStateCode.Text = item.vchstatecode;
                    lblPickUp.Text = item.vchInclusion;
                    lblBookeddt.Text = item.dtBookingDt;
                    lblBilldt.Text = item.vchcreatedOn;
                }
            }
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }
    protected void FillPaymentDetails()
    {
        objlocal = new LocalSite();
        List<TaxDetail> listt = new List<TaxDetail>();
        try
        {

            objlocal.Action = "PLSS";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);
          
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listt = proxy.GetLSSPrice(objlocal);
            }

            grdPaymentDetails.DataSource = listt;
            grdPaymentDetails.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            listt = null;
        }
    }

    protected void FillPassengerDetail()
    {
        objlocal = new LocalSite();
        list = new List<LocalSite>();
        try
        {

            objlocal.Action = "PSG";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetPackage(objlocal);
            }

            grvTarif.DataSource = list;
            grvTarif.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            list = null;
        }
    }

    protected void FillVehicleDetail()
    {
        objlocal = new LocalSite();
       
        List<PackageDetail> listPkgDtl = new List<PackageDetail>();
        try
        {

            objlocal.Action = "VPD";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listPkgDtl = proxy.GetLSSVehiclePrice(objlocal);
            }

            grdVehicleDetails.DataSource = listPkgDtl;
            grdVehicleDetails.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            listPkgDtl = null;
        }
    }


    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblTaxType = (Label)e.Row.FindControl("lblTaxType");
            if (lblTaxType.Text == "Total Payable")
            {
                ViewState["TotalPayble"] = lblTaxType.Text;

            }
        }
    }
}