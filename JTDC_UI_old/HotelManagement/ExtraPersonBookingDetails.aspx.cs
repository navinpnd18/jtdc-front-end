using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.IO;
using esms_client;
using System.Configuration;

public partial class ExtraPersonBookingDetails : System.Web.UI.Page
{
    #region Member Variables
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string JTDCOfficialMob = ConfigurationManager.AppSettings["JTDCOfficials"];
    string State=ConfigurationManager.AppSettings["StateNM"];
    string StateCode=ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    decimal lgTots = 0;
    bool smsFlag = true;
    bool mailFlag = true;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (!string.IsNullOrEmpty(Request.QueryString["ExtraPersonId"]) && string.IsNullOrEmpty(Request.QueryString["BookingRefNo"]))
            {
                try
                {
                    GetDetails();
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));

                }
            }
        }
    }

    #region Member Function
    protected void GetDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "EPD";
            objHotelBooking.BookingRefNo = Convert.ToString(Request.QueryString["BookingRefNo"]);
            objHotelBooking.BookingID = Convert.ToInt32(Request.QueryString["ExtraPersonId"]);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            if (lstHotelBooking.Count > 0)
            {
                lblMobileNo.Text = lstHotelBooking[0].MobileNo.ToString();
                lblEmail.Text = lstHotelBooking[0].EmailID.ToString();
                lblORSNo.Text = lstHotelBooking[0].BookingRefNo.ToString();
                lblUnit.Text = lstHotelBooking[0].PropertyName.ToString();
                lblName.Text = lstHotelBooking[0].CustomerName.ToString();
                lblAddress.Text = lstHotelBooking[0].Address.ToString();
                lblBookingDate.Text = lstHotelBooking[0].BillDate;
                lblMRDt.Text = lstHotelBooking[0].BillDate; 
                lblMRNO.Text=lstHotelBooking[0].vchMRNumber.ToString();
                lblBookingType.Text="Counter Booking";
                lblModeOfPay.Text=lstHotelBooking[0].Age;
                lblCardNo.Text = lstHotelBooking[0].PaymentMode;
                grdExtraPersonDetails.DataSource = lstHotelBooking;
                grdExtraPersonDetails.DataBind();
                if (lstHotelBooking.Count > 0)
                {
                    //List<OfflineHotelBooking> lstresult = lstHotelBooking.GroupBy(l => l.RoomID).Select(cl => new OfflineHotelBooking
                    //{
                    //    Amount = cl.First().Amount
                    //}).ToList();

                    //lgTots = lstresult.AsEnumerable().Sum(row => row.Amount);
                    //decimal ldcGst = lstresult.AsEnumerable().Sum(row => row.TaxAmount);
                    GetTaxAmount(lstHotelBooking[0].Amount, lstHotelBooking[0].TaxAmount);
                }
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
    protected void GetPaymentDetails()
    {
        lstHotelBooking = new List<OfflineHotelBooking>();
        lstHotelBooking = (List<OfflineHotelBooking>)Session["PaymentDetails"];
        grdPaymentDetails.DataSource = lstHotelBooking;
        grdPaymentDetails.DataBind();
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
            if (fdcGst!=0)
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

            grdExtraPersonDetails.DataSource = lstHotelBooking;
            grdExtraPersonDetails.DataBind();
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