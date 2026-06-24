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
using System.IO;
using System.IO.Compression;
using esms_client;
using System.Configuration;
using MailEngine;


    public partial class BusInvoiceGenerate : System.Web.UI.Page
    {
        ManageBus objManageBus = new ManageBus();
        List<ManageBus> ObjList = new List<ManageBus>();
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
                if (!string.IsNullOrEmpty(Request.QueryString["var"]))
                {

                    try
                    {
                        GetData();
                        BindGrid();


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



                        ///---------------------------------------Send Email----------------------------------------------------
                        string From = TICEmail;
                        string To = hdnEmail.Value;
                        string mailbody = "Thank you for using our bus booking system. Your ticket number is " + lblTktNo.Text + " .Your bus name and seat no(s) are " + lblBusNm.Text + ", " + lblNoOfPerson.Text + " and date of journey is " + lblDateJourny.Text + " . You are requested to keep ticket detail and show it at the time of journey. We wish you a comfortable and joyful journey.";
                            
                        //PopulateBody(lblTktNo.Text, lblDateJourny.Text);

                        CommonMail mail = new CommonMail();
                        try
                        {
                            //mail.SendMail("Bus Booking Confirmation", From, To, mailbody);

                            CommonHelper.SendEMail(From, To, "Bus Booking Confirmation", null, mailbody, "", "", "");
                        }
                        catch (Exception)
                        {
                            mailFlag = false;
                        }

                        ///---------------------------------------Send Email----------------------------------------------------
                        ///
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
                    }
                }
            }
        }
        #endregion
        #region Member Function
        private string PopulateBody(string tcktno, string Jdate)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/BusBookingConfirmation.htm")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{Header}", "Bus Booking Confirmation !");
            body = body.Replace("{Message1}", "Thank you for using our bus booking system. Your ticket number is " + tcktno + " .Your bus name and seat no(s) are " + lblBusNm.Text + ", " + lblNoOfPerson.Text + " and date of journey is " + Jdate + " . You are requested to keep ticket detail and show it at the time of journey. We wish you a comfortable and joyful journey.");
            body = body.Replace("{Message2}", "");
            body = body.Replace("{Grid}", null);
            body = body.Replace("{Url}", LogInUrl);

            return body;
        }
        protected void ConfigureSMSForBooking()
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

            SMSGateway objGateway = new SMSGateway();

            try
            {

                // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
                //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
                SMSGetwayTour.sendSingleSMS(hdnMob.Value, "Congratulation! Your Bus booking ticket number is " + lblTktNo.Text + " .Your bus name and seat no(s) are " + lblBusNm.Text + ", " + lblNoOfPerson.Text + " and date of journey is " + lblDateJourny.Text + " .");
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


        public void GetData()
        {
            objManageBus.Action = "X";
            objManageBus.BookingId =Convert.ToInt32(Request.QueryString["var"]);
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.ViewBusBooking(objManageBus);
            }
            foreach (var item in list)
            {
                //hdnBookingId.Value = item.BookingId.ToString();
                lblFrom.Text = item.RouteFrom;
                lblTo.Text = item.RouteTo;
                txtDeparture.Text = item.StartDeparture;
                txtArrival.Text = item.EndingArival;
                lblBusNm.Text = item.BusName;
                lblFare.Text = item.BusFare.ToString();
                lblDateJourny.Text = item.BookingDate;
                lblInvoice.Text = item.Source;
                lblNoOfPerson.Text = item.SeatNos;
                lblTktNo.Text = item.TicketNo;
                hdnEmail.Value = item.CustomerMailId;
                hdnMob.Value = item.CustomerMob;
            }
        }
        public void BindGrid()
        {
            objManageBus.Action = "Y";
            objManageBus.BookingId = Convert.ToInt32(Request.QueryString["var"]);
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.ViewBusBooking(objManageBus);
            }
            grvTarif.DataSource = list;
            grvTarif.DataBind();
        }
        #endregion
    }
