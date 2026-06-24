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

public partial class OnlineBooking_Busprintreceipt : System.Web.UI.Page
{
    ManageBus objMangeBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
    string message = string.Empty;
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
            //GetData();
            //BindGrid();
            if (PreviousPage != null)
            {
                if (PreviousPageViewState != null)
                {
                    ViewState["Booking"] = PreviousPageViewState["Booking"];
                    ViewState["NewList"] = PreviousPageViewState["NewList"];
                    ViewState["CurrentList"] = PreviousPageViewState["CurrentList"];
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
                    string To = lblEmail.Text;
                    string mailbody = "Thank you for using our online bus booking system. Your ticket number is " + lblAck.Text + " .Your bus name and seat no(s) are " + lblBusNm.Text + ", " + hdnSeatNo.Value + " and date of journey is " + lblDateJourny.Text + " . You are requested to keep ticket detail and show it at the time of journey. We wish you a comfortable and joyful journey.";
                        
                    //PopulateBody(lblAck.Text, lblDateJourny.Text);

                    CommonMail mail = new CommonMail();
                    try
                    {
                       // mail.SendMail("Bus Booking Confirmation", From, To, mailbody);

                        CommonHelper.SendEMail(From, To, "Bus Booking Confirmation", null, mailbody, "", "");
                    }
                    catch (Exception)
                    {
                        mailFlag = false;
                    }

                    ///---------------------------------------Send Email----------------------------------------------------
                }
            }
        }

    }

    #endregion

    protected void ConfigureSMSForBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(lblMobile.Text, "Congratulation! Your Bus booking ticket number is "+lblTkt.Text+" .Your bus name and seat no(s) are "+lblBusNm.Text+", "+hdnSeatNo.Value+" and date of journey is "+lblDateJourny.Text+" .");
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
        objMangeBus.Action = "BB";
        objMangeBus.BookingId = Convert.ToInt32(((HiddenField)Page.PreviousPage.FindControl("hdnNewBooking")).Value);
        objMangeBus.UserType = Convert.ToInt32(((HiddenField)Page.PreviousPage.FindControl("hdnUserType")).Value);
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
            hdnSeatNo.Value = item.SeatNos;
            
        }
    }
    public void BindGrid()
    {
        objMangeBus.Action = "TT";
        objMangeBus.BookingId = Convert.ToInt32(((HiddenField)Page.PreviousPage.FindControl("hdnNewBooking")).Value);
        List<ManageBus> list = new List<ManageBus>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.ViewBusBooking(objMangeBus);
        }
        grvTarif.DataSource = list;
        grvTarif.DataBind();
    }
    private string PopulateBody(string tcktno, string Jdate)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/BusBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Bus Booking Confirmation !");
        body = body.Replace("{Message1}", "Thank you for using our online bus booking system. Your ticket number is " + tcktno + " .Your bus name and seat no(s) are "+lblBusNm.Text+", "+hdnSeatNo.Value+" and date of journey is " + Jdate + " . You are requested to keep ticket detail and show it at the time of journey. We wish you a comfortable and joyful journey.");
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
}