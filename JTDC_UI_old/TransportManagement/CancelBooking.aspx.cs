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
using MailEngine;
using System.Configuration;
using esms_client;


public partial class CancelBooking : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    TransporterRegd objTransporterRegd = new TransporterRegd();
    List<TransporterRegd> ObjList = new List<TransporterRegd>();
    string message = string.Empty;
    string message2 = string.Empty;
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
            //FillTransporter();
            div1.Visible = false;
            //GetEntityId();
            //ddlTransporter.SelectedValue = hdnEntity.Value;
            txtTickt.Text =Server.UrlDecode( Request.QueryString["Tkt"]);
            txtTickt.Enabled = false;
            int dept = Convert.ToInt32(Session["DeptId"]);
            //if (dept == 1)
            //{
            //    ddlTransporter.SelectedValue = Session["UserId"].ToString();
            //}
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                GetData();
            }
        }
    }
    #endregion
    #region Member Function
    //protected void FillTransporter()
    //{

    //    try
    //    {

    //        objTransporterRegd.Action = "FT";
    //        using (TransportManagementClient proxy = new TransportManagementClient())
    //        {
    //            ObjList = proxy.GetStateCity(objTransporterRegd);
    //        }
    //        ddlTransporter.DataSource = ObjList;
    //        ddlTransporter.DataValueField = "TransporterId";
    //        ddlTransporter.DataTextField = "TransporterName";
    //        ddlTransporter.DataBind();
    //        ddlTransporter.Items.Insert(0, new ListItem("--Select--", "0"));

    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception(ex.Message);
    //    }
    //}
    //public void GetEntityId()
    //{
    //    objTransporterRegd.Action = "UE";
    //    objTransporterRegd.User = Convert.ToInt32(Session["UserId"].ToString());
    //    //objTransporterRegd.User = 3;
    //    List<TransporterRegd> list = new List<TransporterRegd>();
    //    using (TransportManagementClient proxy = new TransportManagementClient())
    //    {
    //        list = proxy.GetAllTransporter(objTransporterRegd);

    //    }
    //    foreach (var item in list)
    //    {
    //        hdnEntity.Value = item.EntityId.ToString();

    //    }
    //}
    public void GetData()
    {

        objMangeVehicle.Action = "LLL";
        //objMangeVehicle.TicketNo = txtTickt.Text;
        objMangeVehicle.BookingId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in list)
        {
            div1.Visible = true;
            txtTickt.Text = item.TicketNo;
            hdnId.Value = item.BookingId.ToString();
            lblVisitorName.Text = item.VisitorName;
            lblAddress.Text = item.VisitorAddress;
            lblMob.Text = item.VisitorMobile;
            lblFrom.Text = item.LocationFrom;
            lblTo.Text = item.LocationTo;
            lblPickUpDate.Text = item.PickUpDate;
            lblTime.Text = item.PickUpTime;
            lblTicketNo.Text = item.TicketNo;
            hdnType.Value = item.VehicleTariffType.ToString();
            lblTotBillAmt.Text = item.TotAmount.ToString();
            lblDeductedAmt.Text = item.TaxPer.ToString();  //Deducted Amt
            lblPaidAmt.Text = item.Discounts.ToString(); //Paid Amount
            lblRefundAmt.Text = (item.TotAmount - (item.TaxPer + item.Discounts)).ToString();
            lblTrns.Text = item.TransporterName;
            lblContact.Text = item.ContactPerson;
            lblMbl.Text = item.MobileNo;
            lblAdds.Text = item.Address;
            lblBillDate.Text = item.BillDate;
            lblVcategory.Text = item.SubCategoryName; 
            hdnVisitorEmail.Value=item.VisitorEmail;
        }
    }
    private void Add()
    {
        try
        {
            objMangeVehicle.Action = "X";
            objMangeVehicle.BookingId = Convert.ToInt32(hdnId.Value);
            objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                strRetval = proxy.AddBookingDetails(objMangeVehicle);
            }
            string[] rtnVal1 = new string[5];
            rtnVal1 = strRetval.Split('/');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal1[0]));
            string id = hdnId.Value;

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
            string To = hdnVisitorEmail.Value;
            string mailbody = "We wish to inform you that your vehicle booking against your booking no " + lblTicketNo.Text + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";
               
            //PopulateBody(lblTicketNo.Text);

            CommonMail mail = new CommonMail();

            try
            {


                //mail.SendMail("Cancel Vehicle Booking Confirmation", From, To, mailbody);

                CommonHelper.SendEMail(From, To, "Cancel Vehicle Booking Confirmation", null, mailbody, "", "", "");

            }

            catch (Exception)
            {
                mailFlag = false;
            }


            //window.location='Cancelation.aspx?&linkm=G13&linkn=74&btn=141&tab=251';
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='Cancelation.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] +"';", true);
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');OpenPopupNew1('" + HttpUtility.UrlEncode(id) + "');", true);//;
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message2 + "');", true);//;
        }


        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
        //try
        //{
        //    string id = hdnId.Value;
        //    Response.Redirect("BankCancelBooking.aspx?Tid=" + id + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString());

        //}


        //catch { objMangeVehicle = null; strRetval = null; }
        //finally { objMangeVehicle = null; }
    }


    protected void ConfigureSMSForCancellation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(lblMob.Text, "Your Vehicle booking against your ticket no " + lblTicketNo.Text + " has been cancelled Successfully.");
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
    private string PopulateBody(string Tcktno)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/CancelVehicleBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Cancel Vehicle Booking !");
        body = body.Replace("{Message1}", "We wish to inform you that your vehicle booking against your booking no " + Tcktno + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;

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
}
