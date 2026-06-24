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
using System.Configuration;
using esms_client;
using MailEngine;


public partial class BusExtendedBooking : System.Web.UI.Page
    {
    ManageBus objManageBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
        string message = string.Empty;
        string message2 = string.Empty;
        string strRetval = string.Empty;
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
                this.Form.DefaultFocus = txtIssueDate.ClientID;
                this.Form.DefaultButton = btnCancel.UniqueID;
                txtIssueDate.Attributes.Add("readonly", "");
                divMsg.Visible = false;
                btnCancel.Enabled = false;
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
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                objManageBus.BookingId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["CId"]));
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
                lblBusNm.Text = item.BusName;
                lblDateJourny.Text = item.BookingDate;
                txtDeparture.Text = item.StartDeparture;
                txtArrival.Text = item.EndingArival;
                lblNoOfPerson.Text = item.SeatNos;
                lblFare.Text = item.AfterServiceTaxAmt.ToString();
                hdnSS.Value = item.StreamStatus.ToString();
                hdnBusId.Value = item.BusDtailsId.ToString();
                hdnVisitorMailId.Value = item.CustomerMailId;
                hdnVisitorMob.Value = item.CustomerMob;
            }
        }
        private void Add()
        {
            try
            {
                objManageBus.Action = "EE";
                objManageBus.BookingId = Convert.ToInt32(hdnId.Value);
                objManageBus.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objManageBus.BookingDate = txtIssueDate.Text;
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
                string To = hdnVisitorMailId.Value;
                string mailbody = "Dear Customer, " + Environment.NewLine + "Your booking against ticket number is " + txtTickt.Text + " has been extended .Your new booking no is " + rtnVal1[2] + " .Your bus name and seat no(s) are " + lblBusNm.Text + ", " + lblNoOfPerson.Text + " and date of journey is " + lblDateJourny.Text + " . You are requested to keep ticket detail and show it at the time of journey. We wish you a comfortable and joyful journey.";

                //PopulateBody(lblORSNo.Text, lblUnit.Text, hdnbookingDate.Value, lblCheckInDate.Text, lblCheckInTime.Text, lblCheckOutDate.Text, lblCheckOutTime.Text);

                CommonMail mail = new CommonMail();
                try
                {
                    //mail.SendMail("Bus Extended Booking Confirmation", From, To, mailbody);

                    CommonHelper.SendEMail(From, To, "Bus Extended Booking Confirmation", null, mailbody, "", "", "");
                }
                catch (Exception)
                {
                    mailFlag = false;
                }




                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');OpenPopupNew1('" + HttpUtility.UrlEncode(id) + "');", true);//;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='CancelBusBokng.aspx?TKT=" + rtnVal1[1] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }


            catch { objManageBus = null; strRetval = null; }
            finally { objManageBus = null; }
          
        }

        protected void ConfigureSMSForExtendedBooking()
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

            SMSGateway objGateway = new SMSGateway();

            try
            {

                // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
                //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
                SMSGetwayTour.sendSingleSMS(hdnVisitorMob.Value, "Your bus booking is extended successfully .");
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


        #endregion
        protected void Submit_Click(object sender, EventArgs e)
        {
            GetData(); 
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Add();
        }
        protected void btnCheck_Click(object sender, EventArgs e)
        {
            objManageBus.Action = "CA";
            objManageBus.BookingDate = txtIssueDate.Text;
            objManageBus.RouteFrom = lblFrom.Text;
            objManageBus.RouteTo = lblTo.Text;
            objManageBus.BusDtailsId = Convert.ToInt32(hdnBusId.Value);
            objManageBus.StreamStatus = Convert.ToInt32(hdnSS.Value);
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.ViewBusBooking(objManageBus);
            }
            foreach (var item in list)
            {

                hdnSeatAvl.Value = item.BlockSeats + "," + item.Descp;
                hdnSS.Value = item.SeatAvaible.ToString();
                if (hdnSeatAvl.Value.Contains(lblNoOfPerson.Text))
                {
                    divMsg.Visible = true;
                    lblMsg.Text = "Seat Not Available";
                    btnCancel.Enabled = false;
                }
                else
                {
                    divMsg.Visible = true;
                    lblMsg.Text = "Seat Available";
                    btnCancel.Enabled = true;
                    
                }
            }
        }
    }
