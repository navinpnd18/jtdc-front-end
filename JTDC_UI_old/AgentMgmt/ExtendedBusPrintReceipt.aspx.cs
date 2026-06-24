
#region Page Info
//**********************************************************************************************
// File Name             : ExtendedBusPrintReceipt.aspx.cs
// Description           : This page used to view Extended Bus booking receipt
// Created by            :  Subhashree Chinaray
// Created on            :  02/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TM_BookingBus]
// ***************************************************************************************************************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Configuration;
using esms_client;
using MailEngine;
public partial class AgentMgmt_ExtendedBusPrintReceipt : System.Web.UI.Page
{
    ManageBus objMangeBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
    string message = string.Empty;
    string strRetval = string.Empty;
    bool smsFlag = true;
    bool mailFlag = true;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];

    #region Page load event
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["Booking"]))
            {
                GetData();
                BindGrid();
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
            string To = lblEmail.Text;
            string mailbody = "Dear Customer, " + Environment.NewLine + "Your booking against ticket number is " + hdnOldTicketNo.Value + " has been extended .Your new booking no is " + lblTkt.Text + " .Your bus name and seat no(s) are " + lblBusNm.Text + ", " + lblNoOfPerson.Text + " and date of journey is " + lblDateJourny.Text + " . You are requested to keep ticket detail and show it at the time of journey. We wish you a comfortable and joyful journey.";

            //PopulateBody(lblORSNo.Text, lblUnit.Text, hdnbookingDate.Value, lblCheckInDate.Text, lblCheckInTime.Text, lblCheckOutDate.Text, lblCheckOutTime.Text);

            ////CommonMail mail = new CommonMail();
            try
            {
                ///mail.SendMail("Bus Extended Booking Confirmation", From, To, mailbody);

                CommonHelper.SendEMail(From, To, "Bus Extended Booking Confirmation", null,mailbody, "", "");
            }
            catch (Exception)
            {
                mailFlag = false;
            }
        }

    }

    #endregion

    protected void ConfigureSMSForExtendedBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(lblMobile.Text, "Your bus booking is extended successfully .");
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
        objMangeBus.Action = "BB";
        objMangeBus.BookingId = Convert.ToInt32(Request.QueryString["Booking"]);
        objMangeBus.UserType = 2;
        List<ManageBus> list = new List<ManageBus>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.ViewBusBooking(objMangeBus);
        }
        foreach (var item in list)
        {
            //hdnBookingId.Value = item.BookingId.ToString();
            lblVisitorNm.Text = item.CustomerName;
            lblMobile.Text = item.CustomerMob;
            lblEmail.Text = item.CustomerMailId;
            lblAddress.Text = item.CustomerAddress;
            lblFrom.Text = item.RouteFrom;
            lblTo.Text = item.RouteTo;
            txtDeparture.Text = item.StartDeparture;
            txtArrival.Text = item.EndingArival;
            lblBusNm.Text = item.BusName;
            lblFare.Text = item.AfterServiceTaxAmt.ToString();
            lblDateJourny.Text = item.BookingDate;
            lblInvoice.Text = item.Source;
            lblNoOfPerson.Text = item.SeatNos;
            lblTkt.Text = item.TicketNo;
            lblAck.Text = item.TicketNo;

        }
    }
    public void BindGrid()
    {
        objMangeBus.Action = "TT";
        objMangeBus.BookingId = Convert.ToInt32(Request.QueryString["Booking"]);
        List<ManageBus> list = new List<ManageBus>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.ViewBusBooking(objMangeBus);
        }
        grvTarif.DataSource = list;
        grvTarif.DataBind();
    }   
}