
#region Page Info
//**********************************************************************************************
// File Name             : ExtendedPrintTicket.aspx.cs
// Description           : This page Make Payment
// Created by            : Subhashree Chinaray
// Created on            :  31/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.Configuration;
using esms_client;
using MailEngine;

public partial class TransportManagement_ExtendedPrintTicket : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = null;
    List<ManageVehicle> ObjCat = null;
    bool smsFlag = true;
    bool mailFlag = true;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
            {
                GetData();
            }
            if (!string.IsNullOrEmpty(Request.QueryString["OldTicketNo"]))
            {
                hdnOldTicketNo.Value = Request.QueryString["OldTicketNo"];
            }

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
            string mailbody = "Dear Customer, " + Environment.NewLine + " We wish to inform you that your booking has been extended against your booking no " + hdnOldTicketNo.Value + " . Your new booking no  is " + lblTicketNo.Text + "  from " + lblFrom.Text + " to " + lblTo.Text + " on date and time " + lblPickUpDate.Text + " - " + lblTime.Text + " .Please keep the detail for further reference. Thank you.";

            //PopulateBody(lblORSNo.Text, lblUnit.Text, hdnbookingDate.Value, lblCheckInDate.Text, lblCheckInTime.Text, lblCheckOutDate.Text, lblCheckOutTime.Text);

            CommonMail mail = new CommonMail();
            try
            {
                //mail.SendMail("Vehicle Extended Booking Confirmation", From, To, mailbody);

                CommonHelper.SendEMail(From, To, "Vehicle Extended Booking Confirmation", null, mailbody, "", "", "");


            }
            catch (Exception)
            {
                mailFlag = false;
            }
           

        }
    }
    #endregion
   

    
    #region Member Function

    protected void ConfigureSMSForExtendedBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(lblMob.Text, "Your vehicle booking is extended successfully. ");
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


    public void GetData()
    {
        ObjCat = new List<ManageVehicle>();
        objMangeVehicle = new ManageVehicle();
        objMangeVehicle.Action = "LLL";
        objMangeVehicle.TicketNo = Request.QueryString["SId"].ToString();
        objMangeVehicle.PageNo = 0;
        objMangeVehicle.PageSize = 0;
        ObjCat = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in ObjCat)
        {
            lblVisitorNm.Text = item.VisitorName;
            lblAddress.Text = item.VisitorAddress;
            lblMob.Text = item.VisitorMobile;
            lblFrom.Text = item.LocationFrom;
            lblTo.Text = item.LocationTo;
            lblPickUpDate.Text = item.PickUpDate;
            lblTime.Text = item.PickUpTime;
            lblTransporterNm.Text = item.TransporterName;
            lblContact.Text = item.ContactPerson;
            lbladds.Text = item.Address;
            lblContactNo.Text = item.MobileNo;
            lblTicketNo.Text = item.TicketNo;
            //lblInvoiceNo.Text = item.TicketNo;
            lbltotBill.Text = item.TotAmount.ToString();
            lblDiscounts.Text = item.AfterDiscountAmt.ToString();
            lblServiceTax.Text = item.ServiceTax.ToString();
            lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
            hdnVisitorEmail.Value = item.VisitorEmail;

        }
    }
    #endregion
}