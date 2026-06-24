using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using HotelManagement;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

public partial class Invoice : System.Web.UI.Page
{
    #region Member Variables
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string JTDCOfficialMob = ConfigurationManager.AppSettings["JTDCOfficials"];
    string State = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    decimal lgTots = 0;
    bool smsFlag = true;
    bool mailFlag = true;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (!string.IsNullOrEmpty(Request.QueryString["BookingRefNo"]) && !string.IsNullOrEmpty(Request.QueryString["PropertyId"]))
            {

                try
                {
                    GetDetails(Convert.ToString(Request.QueryString["BookingRefNo"]), Convert.ToString(Request.QueryString["PropertyId"]));
                }

                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));

                }
            }

        }
    }


    #region Member Function
    protected void ConfigureSMSForExtendedBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            //SMSGetwayTour.sendSingleSMS(lblMobileNo.Text, "Your hotel booking has been extended successfully . Your new booking No is " + lblORSNo.Text + "Check In Date Time" + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text);
            //SMSGetwayTour.sendSingleSMS(JTDCOfficialMob, "Your hotel booking has been extended successfully . Your new booking No is " + lblORSNo.Text + "Check In Date Time" + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text);
            //SMSGetwayTour.sendSingleSMS(hdnManagerMbl.Value, "Your hotel booking has been extended successfully . Your new booking No is " + lblORSNo.Text + "Check In Date Time" + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text);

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
    protected void ConfigureSMSForBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            //SMSGetwayTour.sendSingleSMS(lblMobileNo.Text, "Thank you for booking the room in "+lblUnit.Text+ " . Your Booking no  is "+lblORSNo.Text+" Check-in date and time "+lblCheckInDate.Text+ " - " +lblCheckInTime.Text+ "Check-out date and time "+lblCheckOutDate.Text+" - " +lblCheckOutTime.Text+" .");
            //SMSGetwayTour.sendSingleSMS(JTDCOfficialMob, "Room booked in " + lblUnit.Text + " Booking No is " + lblORSNo.Text + " Check In Date " + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text + " " + lblCheckOutTime.Text + "Room Type " + hdnRoomType.Value +" Total Amount is " + hdnAmountPaid.Value + " .");
            //SMSGetwayTour.sendSingleSMS(lblMobileNo.Text, "Room booked in " + lblUnit.Text + " Booking No is " + lblORSNo.Text + " Check In Date " + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text + " " + lblCheckOutTime.Text + "Room Type " + hdnRoomType.Value +  " Total Amount is " + hdnAmountPaid.Value + " .");
            //SMSGetwayTour.sendSingleSMS(hdnManagerMbl.Value, "Room booked in " + lblUnit.Text + " Booking No is " + lblORSNo.Text + " Check In Date " + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text + " " + lblCheckOutTime.Text + "Room Type " + hdnRoomType.Value + " Total Amount is " + hdnAmountPaid.Value + " .");

            //SMSGetwayTour.sendBulkSMS("9937215922,8908421218,9438651782", "Room booked in " + lblUnit.Text + " Booking No is " + lblORSNo.Text + " Check In Date " + lblCheckInDate.Text + " " + lblCheckInTime.Text + " Check Out Date " + lblCheckOutDate.Text + " " + lblCheckOutTime.Text + "Room Type " + hdnRoomType.Value + " No of Total Room Booked " + HdnNoofRoom.Value + " Total Amount is " + hdnAmountPaid.Value + " .");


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
    private string PopulateBody(string BookingRefno, string HotelName, string BookingDate, string CheckinDate, string CheckinTime, string CheckoutDate, string CheckOutTime)
    {
        string body = string.Empty;
        //using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/HotelBookingConfirmation.htm")))
        //{
        //    body = reader.ReadToEnd();
        //}

        //body = body.Replace("{Header}", "Extra Person Booking !");
        //body = body.Replace("{Message1}", "Thank you for booking the room in " + HotelName + ". Your Booking no is " + BookingRefno + " booking date is " + BookingDate + " Check-in date and time " + CheckinDate + " - " + lblCheckInTime.Text + " Check-out date and time " + CheckoutDate + " - " + lblCheckOutTime.Text + " You are requested to bring the Original ID proof at the time of Check-in at the hotel. We wish you a comfortable and enjoy full stay.");
        //body = body.Replace("{Message2}", "");
        //body = body.Replace("{Grid}", null);
        //body = body.Replace("{Url}", LogInUrl);
        return body;
    }
    public class  BookingDetails
    {
        public string stInvoiceNo { get; set; }
        public int inBookingId { get; set; }
        public string stCheckInDate { get; set; }
        public string stCheckOutDate { get; set; }
        public string stRoomType { get; set; }
        public int inNo_Person { get; set; }
        public int inNo_Child { get; set; }
        public int inNo_ExtraPerson { get; set; }
        public int inNoDay { get; set; }
        public decimal dc_PricePerDay { get; set; }
        public decimal dc_ExtraPricePerDay { get; set; }
        public decimal dcAmt { get; set; }
        public decimal dcTaxAmount { get; set; }
        public decimal dcTotalAmt { get; set; }
        public string stTaxType { get; set; }
    }
    protected void GetDetails(string fsBookingRefNo, string fiPropertyId)
    {

        using (SqlConnection loSqlConnection = new SqlConnection())
        {
            loSqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            using (SqlCommand loSqlCommand = new SqlCommand())
            {
                loSqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                loSqlCommand.Connection = loSqlConnection;
                loSqlCommand.CommandText = "usp_GetInvoice";
                loSqlCommand.Parameters.AddWithValue("@P_CHRACTION", "BD");
                loSqlCommand.Parameters.AddWithValue("@stBookingRefNo", fsBookingRefNo);
                loSqlCommand.Parameters.AddWithValue("@inPropertyId", fiPropertyId);
                try
                {
                    DataTable loDataTable = null;
                    using (SqlDataAdapter loSqlDataAdapter = new SqlDataAdapter())
                    {
                        loSqlDataAdapter.SelectCommand = loSqlCommand;
                        loSqlConnection.Open();
                        loDataTable = new DataTable();
                        loSqlDataAdapter.Fill(loDataTable);
                    }
                    if (loDataTable != null && loDataTable.Rows.Count > 0)
                    {
                        ViewState["RoomInformation"] = loDataTable;
                        List<BookingDetails> loBookingDetails = new List<BookingDetails>();
                        loBookingDetails = CommonHelper.ConvertDataTable<BookingDetails>(loDataTable);
                        if (loBookingDetails != null && loBookingDetails.Count > 0)
                        {
                            grdRoomDetails.DataSource = loBookingDetails;
                            grdRoomDetails.DataBind();
                            GetCustomerDetails(Convert.ToString(Request.QueryString["BookingRefNo"]), Convert.ToInt32(Request.QueryString["PropertyId"]));

                            GetPaymentDetails();
                            //lblName.Text = Convert.ToString(loBookingDetails[0].);
                            //lblHotelName.Text = Convert.ToString(dtRow["stPropertyName"]);
                            ////lblbo.Text = Convert.ToString(dtRow["stBookingRefNo"]);
                            //txtCheckinTime.Text = Convert.ToString(dtRow["tmCheckInTime"]);
                            //txtCheckOutTime.Text = Convert.ToString(dtRow["tmCheckOutTime"]);
                            //lblAdd.Text = Convert.ToString(dtRow["stCustomerAddress"]);
                            //lblMrNo.Text = Convert.ToString(dtRow["stMRNumber"]);
                            //lblEmailId.Text = Convert.ToString(dtRow["stEmailID"]);
                            //lblMobileNo.Text = Convert.ToString(dtRow["stMobileNo"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    //CommonHelper.ErrorLogs(ex);
                }
            }
        }
    }
    private void GetCustomerDetails(string fsBookingRefNo,int fiPropertyId)
    {
        using (SqlConnection loSqlConnection = new SqlConnection())
        {
            loSqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            using (SqlCommand loSqlCommand = new SqlCommand())
            {
                loSqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                loSqlCommand.Connection = loSqlConnection;
                loSqlCommand.CommandText = "usp_GetInvoice";
                loSqlCommand.Parameters.AddWithValue("@P_CHRACTION", "ID");
                loSqlCommand.Parameters.AddWithValue("@inUserId", Convert.ToInt32(Session["UserId"].ToString()));
                loSqlCommand.Parameters.AddWithValue("@stBookingRefNo", fsBookingRefNo);
                loSqlCommand.Parameters.AddWithValue("@inPropertyId", fiPropertyId);
                loSqlCommand.Parameters.AddWithValue("@tmCheckin",Convert.ToString(Request.QueryString["CheckinTime"]));
                loSqlCommand.Parameters.AddWithValue("@tmCheckOut", Convert.ToString(Request.QueryString["CheckoutTime"]));
                loSqlCommand.Parameters.AddWithValue("@stRoomNo", Convert.ToString(Request.QueryString["RoomNo"]));
                loSqlCommand.Parameters.AddWithValue("@stRegORSNo", Convert.ToString(Request.QueryString["RegORSNo"]));
                try
                {
                    DataTable loDataTable = null;
                    using (SqlDataAdapter loSqlDataAdapter = new SqlDataAdapter())
                    {
                        loSqlDataAdapter.SelectCommand = loSqlCommand;
                        loSqlConnection.Open();
                        loDataTable = new DataTable();
                        loSqlDataAdapter.Fill(loDataTable);
                    }
                    if (loDataTable != null && loDataTable.Rows.Count > 0)
                    {
                        DataRow dtRow = loDataTable.Rows[0];
                        lblORSNo.Text = Convert.ToString(dtRow["stBookingRefNo"]);
                        lblName.Text = Convert.ToString(dtRow["stCustomerName"]).ToUpper();
                        lblUnit.Text = Convert.ToString(dtRow["stPropertyName"]).ToUpper();
                        lblInvoiceDt.Text = Convert.ToString(dtRow["stInvoicedt"]);
                        lblInvoiceNo.Text = Convert.ToString(dtRow["stInvoiceNo"]);
                        lblBookingDate.Text = Convert.ToString(dtRow["stBookingDt"]);
                        lblCheckinTime.Text = Convert.ToString(dtRow["tmCheckInTime"]);
                        lblCheckOutTime.Text = Convert.ToString(dtRow["tmCheckOutTime"]);
                        lblAddress.Text = Convert.ToString(dtRow["stCustomerAddress"]);
                        lblMobileNo.Text = Convert.ToString(dtRow["stMobileNo"]);
                        lblEmail.Text = Convert.ToString(dtRow["stEmailID"]);
                        string[] laMrNo = Convert.ToString(dtRow["stMRNumber"]).Split(',');
                        string lsMrNo = null;
                        foreach (string loMrNo in laMrNo)
                        {
                            lsMrNo += loMrNo + "<br/>";
                        }
                        lblMRNo.Text = lsMrNo;
                        lblBookingType.Text = Convert.ToString(dtRow["stBookingType"]);
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }
    }
    protected void GetPaymentDetails()
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.TaxType = "Total Amount";
            decimal ldTotalAmt = ((DataTable)ViewState["RoomInformation"]).AsEnumerable().Sum(row => row.Field<decimal>("dcAmt"));
            objHotelBooking.TaxAmount = ldTotalAmt;
            lstHotelBooking.Add(objHotelBooking);
            objHotelBooking = new OfflineHotelBooking();

            objHotelBooking.TaxType = "Tax Amount";
            decimal ldcTaxAmount = ((DataTable)ViewState["RoomInformation"]).AsEnumerable().Sum(row => row.Field<decimal>("dcTaxAmount"));
            objHotelBooking.TaxAmount = ldcTaxAmount;
            lstHotelBooking.Add(objHotelBooking);

            decimal ldcTotalAmt = (ldTotalAmt + ldcTaxAmount);
            decimal ldcRoundOffAmt= Math.Round((ldTotalAmt + ldcTaxAmount), 2);
            ldcRoundOffAmt = ldcTotalAmt - ldcRoundOffAmt;
            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Rounded Up(-)";
            objHotelBooking.TaxAmount = ldcRoundOffAmt;
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Grand Total";
            objHotelBooking.TaxAmount = (ldcTotalAmt);
            lstHotelBooking.Add(objHotelBooking);

            grdPaymentDetails.DataSource = lstHotelBooking;
            grdPaymentDetails.DataBind();
        }
        catch (Exception ex)
        {
           // CommonHelper.ErrorLogs(ex);
        }
    }
    protected void GetTaxAmount()
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "OHP";
            objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);

            //objHotelBooking.Action = "BA";


            objHotelBooking.PropertyID = Convert.ToInt32(hdnHotelID.Value);
            objHotelBooking.Amount = Convert.ToDecimal(hdnTotalAmount.Value == "" ? "0.00" : hdnTotalAmount.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            //ViewState["PaymentDetails"] = lstHotelBooking;
            // Session["PaymentDetails"] = lstHotelBooking;
            grdPaymentDetails.DataSource = lstHotelBooking;
            grdPaymentDetails.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    protected void GetTaxAmount(decimal fdTotalAmt, decimal fdcGst)
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.TaxType = "Base Amount";
            objHotelBooking.TaxAmount = fdTotalAmt;
            lstHotelBooking.Add(objHotelBooking);
            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "GST";
            decimal ldcGST = fdcGst;
            if (fdcGst != 0)
            {
                ldcGST = fdcGst;
                objHotelBooking.TaxAmount = fdcGst;
            }
            else
            {
                ldcGST = 0;
                objHotelBooking.TaxAmount = 0;
            }
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Sub Total";
            objHotelBooking.TaxAmount = (fdTotalAmt + ldcGST);
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Rounded Up(-)";
            objHotelBooking.TaxAmount = 0;
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Total Payable";
            objHotelBooking.TaxAmount = (fdTotalAmt + ldcGST);
            lstHotelBooking.Add(objHotelBooking);

            grdPaymentDetails.DataSource = lstHotelBooking;
            grdPaymentDetails.DataBind();
            string totalpayble = lstHotelBooking.Where(l => l.SlNo == 1).Select(l => l.TaxAmount).FirstOrDefault().ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);

        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    protected void GetExtraPersonDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "EP";
            objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    #endregion
   
}