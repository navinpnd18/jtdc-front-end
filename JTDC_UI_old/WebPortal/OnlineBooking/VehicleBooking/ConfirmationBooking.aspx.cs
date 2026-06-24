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
using MailEngine;
using System.IO;
using System.Configuration;
using esms_client;

public partial class Booking_ConfirmationBooking : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    string message = string.Empty;
    string strRetval = string.Empty;
    string msg=string.Empty;
  
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bool smsFlag = true;
            bool mailFlag = true;
            //if (!string.IsNullOrEmpty(Request.QueryString["BookingID"]))
            //{
            //    GetData();
            //    GetTaxPrice();
            //}
            //if (PreviousPage != null)
            //{
            //    if (PreviousPageViewState != null)
            //    {
            //        ViewState["Booking"] = PreviousPageViewState["Booking"];
            //        ViewState["NewList"] = PreviousPageViewState["NewList"];
            //        ViewState["PaymentDetails"] = PreviousPageViewState["PaymentDetails"];
                    GetData();
                    GetTaxPrice();
            //    }
            //}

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




            //string From = TICEmail;
            //string To = "SubhashreeChinaray@gmail.com";
            //lblEmail.Text;
            //string mailbody = "Thank you for using our online vehicle booking system. Your booking number is " + lblTkt.Text + "  from " + lblFrom.Text + " to " + lblTo.Text + " on date " + lblPickUpDate.Text + " and time " + lblPickUpTime.Text + " .";
            
            //CommonMail mail = new CommonMail();

            //mail.SendMail("Vehicle Booking Confirmation", From, To, mailbody);

            //===========================================================================================================================================


                    string mailbody = " Thank you for using our online vehicle booking system. Your booking number is  <b>" + lblTkt.Text + "</b>  From  <b>" + lblFrom.Text + "</b>  To  <b>" + lblTo.Text + "</b> on date <b>" + lblPickUpDate.Text + "</b> and time <b>" + lblPickUpTime.Text + "</b> .";
                    try
                    {
                        CommonHelper.SendEMail(TICEmail, lblEmail.Text, "Vehicle Booking Confirmation",null, mailbody, "", "","");
                       // SendMail();
                        //SendMail("Vehicle Booking Confirmation", TICEmail, lblEmail.Text);
                    }
                    catch (Exception)
                    {
                        mailFlag = false;
                    }

        }

    }
    #endregion
    #region Member Function

    protected void SendMail()
    {


        Hashtable verbs = new Hashtable();

        verbs.Add("TicketNo", lblTkt.Text);

        verbs.Add("FromLocation", lblFrom.Text);

        verbs.Add("ToLocation", lblTo.Text);

        verbs.Add("BookingDate", lblPickUpDate.Text);

        verbs.Add("Time", lblPickUpTime.Text);


        CommonMail mail = new CommonMail();



        MailTemplate template = new MailTemplate();

        template.Verbs = verbs;

        template.TemplatePath = Server.MapPath("~/MessageAlert/Template/VehicleBookingConfirmation.htm");
        //@"~/MessageAlert/Template/VehicleBookingConfirmation.htm";



        try
        {



            //if (mail.SendMail(Subject, From, To, template) > 0)
            //{

            //     msg="Success";

            //}

            //else
            //{

            //     msg = "Fail";

            //}

            
                //mail.SendMail("Cancel Vehicle Booking Confirmation", From, To, mailbody);

           


        }

        catch (Exception ex)
        {
            throw ex;
           // ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));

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
            SMSGetwayTour.sendSingleSMS(lblMobile.Text, "Congratulation! Your Vehicle has been booked  successfully with booking number " + lblTkt.Text + " .");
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
    private string PopulateBody(string TicketNo, string From, string To, string PickupDate, string PickupTime)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/VehicleBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Vehicle Booking !");
        body = body.Replace("{Message1}", "Thank you for using our online vehicle booking system. Your booking number is " + TicketNo + "  from " + From + " to " + To + " on date " + PickupDate + " and time " + PickupTime + " .");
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
    public StateBag ReturnViewState()
    {
        return ViewState;
    }
    public void GetData()
    {
        
        objMangeVehicle.Action = "SP";
        //objMangeVehicle.BookingId = Convert.ToInt32(((HiddenField)Page.PreviousPage.FindControl("hdnBookingId")).Value);
        objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["TBookingID"]);
        objMangeVehicle.UserTypeId = Convert.ToInt32(Request.QueryString["UserType"]);
       // objMangeVehicle.UserTypeId = Convert.ToInt32(((HiddenField)Page.PreviousPage.FindControl("hdnUserType")).Value);
        //objMangeVehicle.UserTypeId = Convert.ToInt32(Request.QueryString["UserType"]);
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
            else if (item.DiscountIn == 0)
            {
                lblDiscountIn.Text = "%";
            }
            lblDixPer.Text = item.DiscountValue.ToString("0.00");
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
            //lblAftrDisAmt.Text = item.AfterDiscountAmt.ToString();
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
            //grdPaymentDetails.DataSource = ViewState["PaymentDetails"];
            //grdPaymentDetails.DataBind();
            lblTransactionMessage.Text = item.RulesRegulation;
            lblTransactionRefNo.Text = item.TransactionNo;
            lblBankRefNo.Text = item.CheckDDNo;
           // Added by subhashree chinaray on 20-07-2017
            if (item.intBookingMode == 3)
            {
                header1.Visible = false;
                footer1.Visible = false;
                navigation1.Visible = false;
                divFirst.Attributes.Remove("class");

            }
            else
            {
                header1.Visible = true;
                footer1.Visible = true;
                navigation1.Visible = true;
               
            }

        }
    }
    private void GetTaxPrice()
    {
        objMangeVehicle = new ManageVehicle();
        ObjCat = new List<ManageVehicle>();
        try
        {
            objMangeVehicle.Action = "PD";
            objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["MBookingID"]);
            //objMangeVehicle.BookingId = Convert.ToInt32(((HiddenField)Page.PreviousPage.FindControl("hdnNewBookingId")).Value);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }

            //ViewState["PaymentDetails"] = lstHotelBooking;
            //ViewState["PaymentDetails"] = ObjCat;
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