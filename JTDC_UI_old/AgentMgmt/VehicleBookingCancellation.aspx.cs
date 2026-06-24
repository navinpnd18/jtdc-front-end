
#region Page Info
//**********************************************************************************************
// File Name             : VehicleBookingCancellation.aspx
// Description           : This page is for manage properties
// Created by            :  Subhashree Chinaray
// Created on            :  03/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_CANCELLATION_POLICY_ADD,USP_JTDC_PROPERTY_CANCELLATION_POLICY_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using PropertyManagement;
using HotelManagement;
using CommonService;
using System.ServiceModel;
using esms_client;
using MailEngine;
using System.Configuration;

public partial class AgentMgmt_VehicleBookingCancellation : System.Web.UI.Page
{
    #region Memeber Variables
    CancellationPolicy objPolicy = new CancellationPolicy();
    List<CancellationPolicy> lstPolicy = new List<CancellationPolicy>();
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    string strRetval = string.Empty;
    string message = string.Empty;
    bool smsFlag = true;
    bool mailFlag = true;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    #endregion



    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillPolicyDetails();
            if (Request.QueryString["CId"] != null)
            {
                GetData();

            }
            hdnUser.Value = Session["UserId"].ToString();
        }
    }

    #region Member Function
    protected void FillPolicyDetails()
    {
        objPolicy = new CancellationPolicy();
        lstPolicy = new List<CancellationPolicy>();
        try
        {

            objPolicy.Action = "V";
            objPolicy.BookingCategoryID = 2;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstPolicy = proxy.ViewCancellationPolicy(objPolicy);
            }
            ViewState["CurrentList"] = lstPolicy;
            grvCancell.DataSource = lstPolicy;
            grvCancell.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objPolicy = null;
            lstPolicy = null;
        }
    }

    public void GetData()
    {
        objMangeVehicle.Action = "BH";
        objMangeVehicle.UserTypeId = 2;
        objMangeVehicle.BookingId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
        //objMangeVehicle.UserTypeId = Convert.ToInt32(Request.Form["UserId"]);
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.ExploreVehicle(objMangeVehicle);
        }

        foreach (var item in list)
        {
            hdnBookingId.Value = item.BookingId.ToString();
            //lblVisitorNm.Text = item.VisitorName;
            //lblMobile.Text = item.VisitorMobile;
            //lblEmail.Text = item.BookingRemarks;
            //lblAddress.Text = item.VisitorAddress;
            lblFrom.Text = item.LocationFrom;
            Label1.Text = item.BookingId.ToString();
            lblTo.Text = item.LocationTo;
            lblPickupDate.Text = item.PickUpDate;
            lblPickUpTime.Text = item.PickUpTime;
            //lblDuration.Text = item.EstimatedTime;
            //lblDistance.Text = item.Distance;
            lblAmount.Text = item.TotAmount.ToString();
            lblTaxAmount.Text = item.ServiceTax.ToString();
            lblCancellAmount.Text = item.TaxPer.ToString();
            lblTotalAmount.Text = (item.TotAmount - (item.ServiceTax + item.TaxPer)).ToString();
            hdnTicketNo.Value = item.TicketNo;
            hdnEmailId.Value = item.DESC;
            hdnMob.Value = item.VisitorMobile;
        }
    }
    protected void CancelHotelBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objBooking = new OfflineHotelBooking();
        try
        {
            objBooking.Action = "C";
            objBooking.BookingID = Convert.ToInt32(hdnBookingId.Value);
            objBooking.BookingType = 3;
            objBooking.TotalAmount = Convert.ToDecimal(lblAmount.Text);
            objBooking.TaxAmount = Convert.ToDecimal(lblTaxAmount.Text);
            objBooking.Discount = Convert.ToDecimal(lblCancellAmount.Text);
            objBooking.Amount = Convert.ToDecimal(lblTotalAmount.Text);
            objBooking.CreatedBy = Convert.ToInt32(hdnUser.Value); ;
            //objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                RetValue = proxy.CancelHotelBooking(objBooking);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            if (rtnVal[0] == "500")
            {
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));


                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                try
                {
                    ConfigureSMSForCancellation();
                }
                catch (Exception)
                {
                    mailFlag = false;
                }

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                ///////
                //////Sending Mail 
                //////
                //////

                string From = DGMEmail;
                string To = hdnEmailId.Value;
                string mailbody = "We wish to inform you that your vehicle booking against your booking no " + hdnTicketNo.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

                //PopulateBody(lblTicketNo.Text);

                ////CommonMail mail = new CommonMail();

                try
                {


                    ////mail.SendMail("Cancel Vehicle Booking Confirmation", From, To, mailbody);

                    CommonHelper.SendEMail(From, To, "Cancel Vehicle Booking Confirmation", null,mailbody, "", "");

                }

                catch (Exception)
                {
                    mailFlag = false;
                }


                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('You have cancelled your Vehicle booking sucessfully. Action will be taken with in 7 working days.');window.location='VehicleBookingHistory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                //window.location='VehicleBookingHistory.aspx?linkm=G2&linkn=94&btn=163&tab=286
                
            }
        }

        catch (FaultException ex)
        {
            objBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objBooking = null; }
    }


    protected void ConfigureSMSForCancellation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(hdnMob.Value, "Your Vehicle booking against your ticket no " + hdnTicketNo.Value + " has been cancelled Successfully.");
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
    #endregion
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        CancelHotelBooking();
    }
}