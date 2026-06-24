using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using proxyHotelBooking;
using System.Reflection;
using esms_client;
using MailEngine;
using System.Configuration;
using System.IO;
using System.Web.Mail;
using System.Net.Mail;


namespace JTDC_UI.WebPortal.OnlineBooking.HotelBooking
{
    public partial class HotelPrintReceipt : System.Web.UI.Page
    {


        #region Objects and Variables

        List<PaymentDetails> objPayment = null;
        HotelBooking_BLLClient proxy = null;
        HotelBook objBooking = null;

        string msg = null;
        string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
        string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
        string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
        string JTDCOfficialMob = ConfigurationManager.AppSettings["JTDCOfficials"];
        string PaymentGateway = ConfigurationManager.AppSettings["PaymentGateway"];
        string State = ConfigurationManager.AppSettings["StateNM"];
        string StateCode = ConfigurationManager.AppSettings["StateCode"];
        string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
        decimal lgTots = 0;
        bool smsFlag = true;
        bool mailFlag = true;
        private int pageSize = 10;
        private int pageIndex = 1;
        #endregion

        protected void Page_Init(object sender, EventArgs e)
        {

            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            //Response.Cache.SetNoStore();

            //Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
            //Response.Expires = -1500;
            //Response.CacheControl = "no-cache";
            //Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //Session.Abandon();

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {

                    objBooking = new HotelBook();
                    //objBooking.intPaymentId = Convert.ToInt16(((HiddenField)Page.PreviousPage.FindControl("HiddenField1")).Value);
                    //objBooking.BookingRefNo = ((HiddenField)Page.PreviousPage.FindControl("HiddenField2")).Value;
                    objBooking.intPaymentId = Convert.ToInt16(Request.QueryString["PaymentId"]);
                    objBooking.BookingRefNo = Request.QueryString["BrefNo"];
                    lblBookingNo.Text = objBooking.BookingRefNo;

                    using (proxy = new HotelBooking_BLLClient())
                    {
                        if (PaymentGateway == "N")
                        {
                            msg = proxy.UpdateBookHotel(objBooking);
                        }
                        objPayment = proxy.GetPaymentDetails(Convert.ToInt32(objBooking.intPaymentId));
                    }

                    if (objPayment[0].intPropertyTypeID == 1)
                    {
                        lblServicetaxNo.Visible = true;
                        if (Convert.ToDateTime(objPayment[0].consumerId) < Convert.ToDateTime("01-Jul-2017"))
                        {

                            lblServicetaxNo.Text = "Service Tax Number : AABCJ4014DSD002";
                        }
                        else
                        {

                            lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                        }

                    }
                    else
                    {
                        lblServicetaxNo.Visible = false;

                    }

                    hdnPropertyID.Value = objPayment[0].intPaymentId.ToString();
                    hdnBookingId.Value = objPayment[0].intBookingId.ToString();
                    lblCustomerAddress.Text = objPayment[0].Addresss;
                    lblCustomerNm.Text = objPayment[0].VisitorName;
                    lblIdentityType.Text = objPayment[0].additionalInfo1;
                    lblIdentityNo.Text = objPayment[0].IdentityNo;
                    lblEmailID.Text = objPayment[0].userEMailID;
                    lblMobNo.Text = objPayment[0].userMobileNumber;
                    lblStatus.Text = objPayment[0].strPaymentStatus;
                    lblTranNo.Text = objPayment[0].strTransactinNo;
                    lblBankRefNo.Text = objPayment[0].strReferenceNo;
                    lblHotelName.Text = objPayment[0].strAttribute2;
                    lblHotelMobileNo.Text = objPayment[0].Mobile;
                    lblBookingDt.Text = objPayment[0].TxnDate;
                    lblCheckIndt.Text = objPayment[0].strAttribute3.ToString();
                    lblCheckOutdt.Text = objPayment[0].strAttribute4.ToString();
                    lblCheckInTime.Text = (objPayment[0].strAttribute3.Split(' '))[1];
                    lblCheckoutTime.Text = (objPayment[0].strAttribute4.Split(' '))[1];
                    HdnNoofRoom.Value = objPayment[0].strAttribute5.ToString();
                    hdnRoomType.Value = objPayment[0].strAttribute1.ToString();
                    hdnHtlManagerMail.Value = objPayment[0].additionalInfo4.ToString();

                    lblRecvName.Text = objPayment[0].vchReceiverName;
                    lblRecvAddress.Text = objPayment[0].vchRecevierAddress;
                    lblRecvState.Text = objPayment[0].vchState;
                    lblRecvStateCode.Text =objPayment[0].vchstatecode.ToString();
                    lblGSTIN.Text = objPayment[0].vchGSTIN.ToString();
                    lblMRNO.Text = objPayment[0].vchMRNumber.ToString();
                    lblMRDt.Text = objPayment[0].consumerId.ToString();
                    //lblPlaceOfSuppl.Text = State;
                    lblstate.Text = State;
                    lblStateCode.Text = StateCode;
                    lblNoofDay.Text = objPayment[0].NoOfDay.ToString();
                    lblBookingMode.Text = objPayment[0].SettlementType.ToString();
                    lblPaymentMode.Text = objPayment[0].currency.ToString();
                    hdnBookingMode.Value = objPayment[0].GradeId.ToString();
                    if (objPayment[0].GradeId.ToString() == "3")
                    {
                        // Show hide header , footer for mobile and web
                         divFirst.Attributes.Remove("class");
                            header1.Visible = false;
                            footer1.Visible = false;
                            navigation1.Visible = false;
                    }
                    else
                    {

                        header1.Visible = true;
                        footer1.Visible = true;
                        navigation1.Visible = true;
                    }

                    grdRoomDetails.DataSource = objPayment;
                    grdRoomDetails.DataBind();
                    // Added in 12-07-2017 by subhashree chinaray

                    if (objPayment.Count > 0)
                    {
                        List<PaymentDetails> lstresult = objPayment.GroupBy(l => l.RoomID).Select(cl => new PaymentDetails
                        {
                            //NoofBooking = cl.First().NoofBooking,
                            //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                            TotalAmt = cl.First().TotalAmt
                        }).ToList();

                        lgTots = lstresult.AsEnumerable().Sum(row => row.TotalAmt);
                        Label lblTotAmount = (Label)grdRoomDetails.FooterRow.FindControl("lblTotAmount");
                        lblTotAmount.Text = lgTots.ToString("0.00");
                        hdnAmount.Value = lgTots.ToString("0.00");

                    }




                    GetTaxAmount();
                    hdnAmountPaid.Value = (Convert.ToDecimal(hdnAmount.Value) + objPayment[0].Amount).ToString();
                    if (Request.QueryString["AuthStatus"] == "0300")
                    {
                        divMsg.InnerHtml = " <p>Thank you for your booking.<br />Your booking is CONFIRMED and is subject to the booking terms and conditions.<br />Click on the following button for your printable voucher.</p>";
                    }
                    else if (Request.QueryString["AuthStatus"] == "0399")
                    {
                        divMsg.InnerHtml = " <p>Your Transaction is Canceled.</p>";
                    }
                    else if (Request.QueryString["AuthStatus"] == "NA")
                    {
                        divMsg.InnerHtml = " <p>Your Transaction is Canceled.</p>";
                    }
                    else if (Request.QueryString["AuthStatus"] == "0002")
                    {
                        divMsg.InnerHtml = " <p>Thank you for your booking.<br />Your Transaction is Pending.</p>";
                    }
                    else if (Request.QueryString["AuthStatus"] == "0001")
                    {
                        divMsg.InnerHtml = "<p>Your Transaction is Canceled.</p>";
                    }
                    if (msg == "59")
                        throw new Exception("Error Occured from DB.");


                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                    try
                    {
                        ConfigureSMSForBooking();
                    }
                    catch (Exception ex)
                    {
                        string mbody = ex.Message+ " Thank you for booking the room in <b>" + lblHotelName.Text + "</b>. Your Booking no is <b>" + lblBookingNo.Text + "</b> booking date is <b>" + lblBookingDt.Text + "</b> Check-in date <b>" + lblCheckIndt.Text + "</b> Check-out date <b>" + lblCheckOutdt.Text + "</b> You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full stay.";
                        CommonHelper.SendEMail(TICEmail, "siddhartha.iotas@gmail.com", "Hotel Booking Confirmation", null, mbody, null, "", "");
                        smsFlag = false;
                    }


                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                    ///////////---------------------Send Mail
                    //===========================================================================================================================================


                    string From = TICEmail;
                    string To = lblEmailID.Text;
                    string mailbody = "Thank you for booking the room in <b>" + lblHotelName.Text + "</b>. Your Booking no is <b>" + lblBookingNo.Text + "</b> booking date is <b>" + lblBookingDt.Text + "</b> Check-in date <b>" + lblCheckIndt.Text + "</b> Check-out date <b>" + lblCheckOutdt.Text + "</b> You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full stay.";
                    //PopulateBody(lblBookingNo.Text, lblHotelName.Text, lblBookingDt.Text, lblCheckIndt.Text, lblCheckOutdt.Text);

                    //CommonMail mail = new CommonMail();
                    try
                    {
                      CommonHelper.SendEMail(TICEmail, lblEmailID.Text, "Hotel Booking Confirmation",null, mailbody, hdnHtlManagerMail.Value,"","");
                        // SendEMail(TICEmail, hdnHtlManagerMail.Value, "Hotel Booking Confirmation", mailbody, "", "");
                        // mail.SendMail("Hotel Booking Confirmation", From, To, mailbody);
                    }
                    catch (Exception)
                    {
                        mailFlag = false;
                    }


                    //
                    //===========================================================================================================================================



                }
                catch (Exception ex)
                {
                    Response.Write(ex.Message);
                    Response.End();
                }

            }

        }

        protected void GetTaxAmount()
        {
            PaymentDetails objTaxDetails = new PaymentDetails();
            List<PaymentDetails> lstTaxDetails = new List<PaymentDetails>();
            try
            {
                objTaxDetails.Action = "BA";
                objTaxDetails.intBookingId = Convert.ToInt32(hdnBookingId.Value);
                objTaxDetails.intPaymentId = Convert.ToInt32(hdnPropertyID.Value);
                objTaxDetails.TotalAmt = Convert.ToDecimal(hdnAmount.Value);
                using (HotelBooking_BLLClient proxy = new HotelBooking_BLLClient())
                {
                    lstTaxDetails = proxy.GetTaxAmountDetails(objTaxDetails);
                }

                grdPaymentDetails.DataSource = lstTaxDetails;
                grdPaymentDetails.DataBind();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objTaxDetails = null;
                lstTaxDetails = null;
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
                SMSGetwayTour.sendSingleSMS(JTDCOfficialMob, "Room booked in " + lblHotelName.Text + " Booking No is " + lblBookingNo.Text + " Check In Date " + lblCheckIndt.Text + " Check Out Date " + lblCheckOutdt.Text + "Room Type " + hdnRoomType.Value + " No of Room Booked " + HdnNoofRoom.Value + " Amount Paid " + hdnAmountPaid.Value + " .");
                SMSGetwayTour.sendSingleSMS( lblMobNo.Text, "Room booked in " + lblHotelName.Text + " Booking No is " + lblBookingNo.Text + " Check In Date " + lblCheckIndt.Text + " Check Out Date " + lblCheckOutdt.Text + "Room Type " + hdnRoomType.Value + " No of Room Booked " + HdnNoofRoom.Value + " Amount Paid " + hdnAmountPaid.Value + " .");
                SMSGetwayTour.sendSingleSMS(lblHotelMobileNo.Text, "Room booked in " + lblHotelName.Text + " Booking No is " + lblBookingNo.Text + " Check In Date " + lblCheckIndt.Text + " Check Out Date " + lblCheckOutdt.Text + "Room Type " + hdnRoomType.Value + " No of Room Booked " + HdnNoofRoom.Value + " Amount Paid " + hdnAmountPaid.Value + " .");

            }
            catch (Exception ex)
            {

                string mbody = ex.Message;
                CommonHelper.SendEMail(TICEmail, "siddhartha.iotas@gmail.com", "Hotel Booking Confirmation", null, mbody, null, "", "");
                throw ex;
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
            }
            finally
            {
                objGateway = null;
            }

        }
        private string PopulateBody(string BookingRefno, string HotelName, string BookingDate, string CheckinDate, string CheckoutDate)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/HotelBookingConfirmation.htm")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{Header}", "Hotel Booking !");
            body = body.Replace("{Message1}", "Thank you for booking the room in " + HotelName + ". Your Booking no is " + BookingRefno + " booking date is " + BookingDate + " Check-in date " + CheckinDate + " Check-out date " + CheckoutDate + " You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full stay.");
            body = body.Replace("{Message2}", "");
            body = body.Replace("{Grid}", null);
            body = body.Replace("{Url}", LogInUrl);
            return body;
        }

        private StateBag PreviousPageViewState
        {
            get
            {
                StateBag returnValue = null;
                if (PreviousPage != null)
                {
                    Object objPreviousPage = (Object)PreviousPage;
                    MethodInfo objMethod = objPreviousPage.GetType().GetMethod("ReturnViewState");
                    return (StateBag)objMethod.Invoke(objPreviousPage, null);
                }
                return returnValue;
            }
        }

        protected void grdRoomDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            //    Label lblAmount = (Label)e.Row.FindControl("lblAmount");

            //    lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);

            //}
            //if (e.Row.RowType == DataControlRowType.Footer)
            //{
            //    Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
            //    lblTotAmount.Text = lgTots.ToString("0.00");
            //    hdnAmount.Value = lgTots.ToString("0.00");
            //}
        }

    }
}