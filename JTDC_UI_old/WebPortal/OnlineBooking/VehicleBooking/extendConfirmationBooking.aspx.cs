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


public partial class Booking_extendConfirmationBooking : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    string message = string.Empty;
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
            if (!string.IsNullOrEmpty(Request.QueryString["Booking"]))
            {
                GetData();
                GetTaxPrice();
            }
            if (!string.IsNullOrEmpty(Request.QueryString["OldTicketNo"]))
            {
                hdnOldTcktNo.Value = Request.QueryString["OldTicketNo"];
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
            string mailbody = "Dear Customer, "+Environment.NewLine+" We wish to inform you that your booking has been extended against your booking no "+hdnOldTcktNo.Value+" . Your new booking no  is "+lblTkt.Text+"  from "+lblFrom.Text+" to "+lblTo.Text+" on date and time "+lblPickUpDate.Text+" - "+lblPickUpTime.Text+" .Please keep the detail for further reference. Thank you.";

            //PopulateBody(lblORSNo.Text, lblUnit.Text, hdnbookingDate.Value, lblCheckInDate.Text, lblCheckInTime.Text, lblCheckOutDate.Text, lblCheckOutTime.Text);

            CommonMail mail = new CommonMail();
            try
            {
                mail.SendMail("Vehicle Extended Booking Confirmation", From, To, mailbody);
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
            SMSGetwayTour.sendSingleSMS(lblMobile.Text, "Your vehicle booking is extended successfully. ");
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
        objMangeVehicle.Action = "GG";
        objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["Booking"]);
        objMangeVehicle.UserTypeId = Convert.ToInt32(Request.QueryString["User"]);
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in list)
        {
            if (item.DiscountIn == 1)
            {
                lblDiscountIn.Text = "%";
            }
            else if (item.DiscountIn == 2)
            {
                lblDiscountIn.Text = "Rs";
            }
            lblDixPer.Text = item.DiscountValue.ToString();
            hdnBookingId.Value = item.BookingId.ToString();
            lblVisitorNm.Text = item.VisitorName;
            lblMobile.Text = item.VisitorMobile;
            lblEmail.Text = item.BookingRemarks;
            lblAddress.Text = item.VisitorAddress;
            lblFrom.Text = item.LocationFrom;
            lblTo.Text = item.LocationTo;
            lblPickUpDate.Text = item.PickUpDate;
            lblPickUpTime.Text = item.PickUpTime;
            //lblDuration.Text = item.EstimatedTime;
            //lblDistance.Text = item.Distance;
            hdnUser.Value = item.TBookingId.ToString();
            lbltotBill.Text = item.TotAmount.ToString("0.00");
            lblDiscount.Text = item.Discounts.ToString("0.00");
            hdnAmt.Value = item.AfterDiscountAmt.ToString("0.00");
            //lblServiceTax.Text = item.ServiceTax.ToString();
            //lblAmt.Text = item.AfterServiceTaxAmt.ToString();
            //lblTaxPer.Text = item.TaxPer.ToString();
            hdnDiscountPer.Value = item.DiscountValue.ToString("0.00");
            lblDistance.Text = item.Distance;
            lblDuration.Text = item.EstimatedTime;
            //lblNm.Text = item.TransporterName;
            //lblMbl.Text = item.MobileNo;
            //lblContact.Text = item.ContactPerson;
            //lblAdds.Text = item.Address;
            lblTkt.Text = item.TicketNo;
            lblAck.Text = item.TicketNo;
            //lblInvoice.Text = item.ReceiptNo;
            lblDate.Text = item.CategoryDesc;

        }
    }
    private void GetTaxPrice()
    {
        objMangeVehicle = new ManageVehicle();
        ObjCat = new List<ManageVehicle>();
        try
        {
            objMangeVehicle.Action = "ZZZ";
            objMangeVehicle.AfterDiscountAmt = Convert.ToDecimal(hdnAmt.Value);
            //objMangeVehicle.TotPaidAmt = Convert.ToDecimal(hdnPaid.Value);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }

            //ViewState["PaymentDetails"] = lstHotelBooking;
            ViewState["PaymentDetails"] = ObjCat;
            grdPaymentDetails.DataSource = ObjCat;
            grdPaymentDetails.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objMangeVehicle = null;
            ObjCat = null;
        }
    }
    #endregion
    //protected void btnNext_Click(object sender, EventArgs e)
    //{
    //    string strRetval = string.Empty;
    //    string RetValue = string.Empty;

    //    try
    //    {
          
    //            //objMangeVehicle.Action = "UB";
    //            //objMangeVehicle.BookingId = Convert.ToInt32(hdnBookingId.Value);
    //            //objMangeVehicle.CreatedBy = Convert.ToInt32(hdnUser.Value);
    //            //using (TransportManagementClient proxy = new TransportManagementClient())
    //            //{
    //            //    strRetval = proxy.AddBookingDetails(objMangeVehicle);
    //            //}
    //            //string[] rtnVal = new string[2];
    //            //rtnVal = strRetval.Split(',');
    //            //message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
    //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + 1 + "');window.location='ConfirmationBooking.aspx?Boking=" + hdnBookingId.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
           
    //    }

    //    catch (FaultException ex)
    //    {
    //        objMangeVehicle = null; strRetval = null;
    //        ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
    //    }
    //    catch { objMangeVehicle = null; strRetval = null; }
    //    finally { objMangeVehicle = null; }
    //}
   
}