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
using MailEngine;
using System.Configuration;



    public partial class invoiceGenerate : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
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
                if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
                {

                    try
                    {
                        GetData();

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
                        string To = hdnVisitorEmailId.Value;
                        string mailbody = "Invoice is generated successfully against Vehicle booking number " + lblTicketNo.Text + " .";
                            
                        //PopulateBody(lblTicketNo.Text);

                        CommonMail mail = new CommonMail();

                        try
                        {
                            //mail.SendMail("Vehicle Invoice Generate Confirmation", From, To, mailbody);

                            CommonHelper.SendEMail(From, To, "Vehicle Invoice Generate Confirmation", null, mailbody, "", "", "");
                        }
                        catch (Exception)
                        {
                            mailFlag = false; 
                        }


                        //===========================================================================================================================================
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


        protected void ConfigureSMSForBooking()
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

            SMSGateway objGateway = new SMSGateway();

            try
            {

                // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
                //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
                SMSGetwayTour.sendSingleSMS(lblMob.Text, "Invoice is generated successfully against Vehicle booking number "+lblTicketNo.Text+" .");
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
            }
            finally
            {
                objGateway = null;
            }

        }
        private string PopulateBody(string BookingRefno)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/VehicleBookingConfirmation.htm")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{Header}", "Vehicle Invoice Generate !");
            body = body.Replace("{Message1}", "Invoice is generated successfully against Vehicle booking number " + BookingRefno + " .");
            body = body.Replace("{Message2}", "");
            body = body.Replace("{Grid}", null);
            body = body.Replace("{Url}", LogInUrl);
            return body;
        }
        public void GetData()
        {
            objMangeVehicle.Action = "I";
            objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["SId"].ToString());
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }

            foreach (var item in ObjCat)
            {
                lblTicketNo.Text = item.TicketNo;
                lblInvoiceNo.Text = item.ReceiptNo;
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
                lbltotBill.Text = item.TotAmount.ToString();
                lblDiscounts.Text = item.DiscountAmt.ToString();
                lblServiceTax.Text = item.ServiceTax.ToString();
                lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
                hdnVisitorEmailId.Value = item.VisitorEmail;
            }
        }
        #endregion
    }
