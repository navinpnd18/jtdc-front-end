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
using MailEngine;
using System.Configuration;
using esms_client;
using System.IO;


public partial class BusCancelBooking : System.Web.UI.Page
    {
      ManageBus objManageBus = new ManageBus();
        List<ManageBus> ObjCat = new List<ManageBus>();
        string message = string.Empty;
        string message2 = string.Empty;
        string strRetval = string.Empty;
        string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
        string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
        string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
        bool smsFlag = true;
        bool mailFlag = true;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtTickt.Text =Server.UrlDecode( Request.QueryString["Tkt"]);
                txtTickt.Enabled = false;              
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                }
            }
        }
        #endregion
        #region Member Function
        
        public void GetData()
        {

            objManageBus.Action = "LLL";
            if (!string.IsNullOrEmpty( Request.QueryString["CId"]))
            {
                objManageBus.BookingId = Convert.ToInt32( Server.UrlDecode(Request.QueryString["CId"]));
            }
            else
            {
                objManageBus.BookingId = 0;
            }
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.ViewBusBooking(objManageBus);
            }

            foreach (var item in list)
            {
                txtTickt.Text = item.TicketNo;
                hdnId.Value = item.BookingId.ToString();
                lblFrom.Text = item.RouteFrom;
                lblTo.Text = item.RouteTo;
                lblTicketNo.Text = item.TicketNo;
                lblBusNm.Text = item.BusName;
                lblDateJourny.Text = item.BookingDate;
                txtDeparture.Text = item.StartDeparture;
                txtArrival.Text = item.EndingArival;
                lblNoOfPerson.Text = item.SeatNos;
                lblTotBillAmt.Text = item.BusFare.ToString();
                lblDeductedAmt.Text = item.ServiceTax.ToString();  //Deducted Amt
                lblServiceTax.Text = item.TaxValue.ToString(); //Tax Amount
                lblRefundAmt.Text = (item.BusFare - (item.ServiceTax + item.TaxValue)).ToString();
                hdnVisitorEmail.Value = item.CustomerMailId;
                hdnVisitorMob.Value = item.CustomerMob;
            }
        }
        private void Add()
        {
            try
            {
                objManageBus.Action = "XX";
                objManageBus.BookingId = Convert.ToInt32(hdnId.Value);
                objManageBus.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    strRetval = proxy.AddBusBooking(objManageBus);
                }
                string[] rtnVal1 = new string[5];
                rtnVal1 = strRetval.Split('/');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal1[0]));
                string id = hdnId.Value;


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


                ///////
                //////Sending Mail 
                //////
                //////

                string From = TICEmail;
                string To = hdnVisitorEmail.Value;
                string mailbody = "Dear Customer,We wish to inform you that your booking against your ticket no " + lblTicketNo.Text + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";
                    //PopulateBody(lblTicketNo.Text);

                CommonMail mail = new CommonMail();

                try{

                //mail.SendMail("Cancel Bus Booking Confirmation", From, To, mailbody);

                CommonHelper.SendEMail(From, To, "Cancel Bus Booking Confirmation", null, mailbody, "", "", "");
                }
                catch(Exception)
                {
                    mailFlag=false;
                }


                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');OpenPopupNew1('" + HttpUtility.UrlEncode(id) + "');", true);//;
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message2 + "');", true);//;
            }


            catch { objManageBus = null; strRetval = null; }
            finally { objManageBus = null; }
           
        }

        protected void ConfigureSMSForCancellation()
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

            SMSGateway objGateway = new SMSGateway();

            try
            {

                // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
                //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
                SMSGetwayTour.sendSingleSMS(hdnVisitorMob.Value, "Your Bus booking against your ticket no " + lblTicketNo.Text + " has been cancelled Successfully.");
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
            using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/CancelBusBookingConfirmation.htm")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{Header}", "Cancel Bus Booking !");
            body = body.Replace("{Message1}", "Dear Customer,We wish to inform you that your booking against your ticket no " + tcktno + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.");
            body = body.Replace("{Message2}", "");
            body = body.Replace("{Grid}", null);
            body = body.Replace("{Url}", LogInUrl);
            return body;
        }

        #endregion
       
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Add();
        }
    }
