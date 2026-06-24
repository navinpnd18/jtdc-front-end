#region Page Info
//**********************************************************************************************
// File Name             : MakePayment.aspx.cs
// Description           : This page Make Payment
// Created by            :  Swasti Shashwati Jena
// Created on            :  11/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using esms_client;
using System.Globalization;


public partial class MakePayment : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    TransporterRegd objTransporterRegd = new TransporterRegd();
    List<TransporterRegd> ObjList = new List<TransporterRegd>();
    string message = string.Empty;
    string message2 = string.Empty;
    string strRetval = string.Empty;
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            this.Form.DefaultFocus = ddlTransporter.ClientID;
            this.Form.DefaultButton = btnPay.UniqueID;
            div1.Visible = false;
            divPaymentDetails.Visible = false;
            trIssueDt.Visible = false;
            trChqDDNo.Visible = false;
            FillTransporter();
            GetEntityId();
            ddlTransporter.SelectedValue = hdnEntity.Value;
            int dept = Convert.ToInt32(Session["DeptId"]);
            if (dept == 1)
            {
                ddlTransporter.SelectedValue = Session["UserId"].ToString();
            }
            txtBilldate.Attributes.Add("readonly", "");
            if (!string.IsNullOrEmpty(Request.QueryString["BookId"]) && !string.IsNullOrEmpty(Request.QueryString["TKT"]) && !string.IsNullOrEmpty(Request.QueryString["Cat"]))
            {
                div1.Visible = true;
                txtTickt.Text = Request.QueryString["TKT"];
                GetData();
            }
            else if (!string.IsNullOrEmpty(Request.QueryString["TKT"]))
            {
                div1.Visible = true;
                txtTickt.Text = Request.QueryString["TKT"];
                GetData1();
            }
            ddlTransporter.Enabled = false;
            txtBilldate.Text = DateTime.Today.ToString("dd-MMM-yyyy");
        }
      
        txtIssueDate.Attributes.Add("readonly", "");
    }
    #endregion

    #region Member Function
    public void GetEntityId()
    {
        objTransporterRegd.Action = "UE";
        objTransporterRegd.User = Convert.ToInt32(Session["UserId"].ToString());
        //objTransporterRegd.User = 3;
        List<TransporterRegd> list = new List<TransporterRegd>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetAllTransporter(objTransporterRegd);

        }
        foreach (var item in list)
        {
            hdnEntity.Value = item.EntityId.ToString();

        }
    }
    protected void FillTransporter()
    {

        try
        {

            objTransporterRegd.Action = "FT";
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetStateCity(objTransporterRegd);
            }
            ddlTransporter.DataSource = ObjList;
            ddlTransporter.DataValueField = "TransporterId";
            ddlTransporter.DataTextField = "TransporterName";
            ddlTransporter.DataBind();
            ddlTransporter.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    private void ClearAll()
    {
        txtPayAmt.Text = string.Empty;
        txtBilldate.Text = string.Empty;
        txtRemarks.Text = string.Empty;
        ChkToPay.Checked = false;
        divPaymentDetails.Visible = false;
        ddlTransporter.SelectedValue = "0";
        txtIssueDate.Text = string.Empty;
        txtChqDDNo.Text = string.Empty;
    }
    protected string ValidateAll()
    {
        try
        {
            if (CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPayAmt, "Payment Amount ",15) != "PASS")
            {
                return txtPayAmt.ClientID + ";" + CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPayAmt, "Payment Amount ",15);
            }
            //if (txtPayAmt.Text == string.Empty)
            //{
            //    return txtPayAmt.ClientID + ";Please enter Payment Amount !";
            //}
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtPayAmt, "Payment Amount ") != "PASS")
                {
                    return txtPayAmt.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtPayAmt, "Payment Amount ");
                }

            }
            if (txtBilldate.Text == string.Empty)
            {
                return txtBilldate.ClientID + ";Please enter Bill Date !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtBilldate, "Bill Date ") != "PASS")
                {
                    return txtBilldate.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtBilldate, "Bill Date ");
                }

            }
            if (txtRemarks.Text == string.Empty)
            {
                return txtRemarks.ClientID + ";Please enter Remarks !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtRemarks, "Remarks ") != "PASS")
                {
                    return txtRemarks.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRemarks, "Remarks ");
                }

            }
            return "1";
        }
        catch { return txtPayAmt.ClientID + ";Sorry ! You can not add Payment details !"; }
    }
    public void GetData()
    {
        objMangeVehicle.Action = "VP";
        objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["BookId"]);
        objMangeVehicle.TicketNo = Request.QueryString["TKT"];
        objMangeVehicle.CategoryId = Convert.ToInt32(Request.QueryString["Cat"]);
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in list)
        {
            hdnId.Value = item.BookingId.ToString();
            lblTlt.Text = item.TicketNo;
            lblVisitorName.Text = item.VisitorName;
            lblAddress.Text = item.VisitorAddress;
            lblMob.Text = item.VisitorMobile;
            lblFrom.Text = item.LocationFrom;
            lblTo.Text = item.LocationTo;
            lblPickUpDate.Text = item.PickUpDate;
            //used for Compare validator 
            hdnPickUpDate.Value = item.PickUpDate;
            lblTotAmt.Text = item.TotAmount.ToString();
            lblTime.Text = item.PickUpTime;
            lblTrns.Text = item.TransporterName;
            lblContact.Text = item.ContactPerson;
            lblMbl.Text = item.MobileNo;
            lblAdds.Text = item.Address;
            hdnAmt.Value = item.TotAmount.ToString();
            lblRemaining.Text = item.AfterDiscountAmt.ToString();
            lblBookingRemark.Text = item.BookingRemarks;

        }
    }
    public void GetData1()
    {

        objMangeVehicle.Action = "VT";
        //objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["BookId"]);
        objMangeVehicle.TicketNo = txtTickt.Text;
        //objMangeVehicle.CategoryId = Convert.ToInt32(Request.QueryString["Cat"]);
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in list)
        {
            if (item.NoOfPerson == 2)
            {
                div1.Visible = false;
                div2.Visible = true;
                lblMsg.Text = "This Booking is Online";
            }
            else
            {
                div1.Visible = true;
                div2.Visible = false;
            }

            //hdnId.Value = item.BookingId.ToString();
            //lblTlt.Text = item.TicketNo;
            //lblVisitorName.Text = item.VisitorName;
            //lblAddress.Text = item.Address;
            //lblMob.Text = item.MobileNo;
            //lblFrom.Text = item.LocationFrom;
            //lblTo.Text = item.LocationTo;
            //lblPickUpDate.Text = item.PickUpDate;
            //lblTotAmt.Text = item.TotAmount.ToString();
            //lblTime.Text = item.PickUpTime;
            //lblTrns.Text = item.TransporterName;
            //lblContact.Text = item.ContactPerson;
            //lblMbl.Text = item.MobileNo;
            //lblAdds.Text = item.Address;
            //hdnAmt.Value = item.TotAmount.ToString();

            hdnId.Value = item.BookingId.ToString();
            lblTlt.Text = item.TicketNo;
            lblVisitorName.Text = item.VisitorName;
            lblAddress.Text = item.VisitorAddress;
            lblMob.Text = item.VisitorMobile;
            lblFrom.Text = item.LocationFrom;
            lblTo.Text = item.LocationTo;
            lblPickUpDate.Text = item.PickUpDate;
            hdnPickUpDate.Value = item.PickUpDate; 
            lblTotAmt.Text = item.TotAmount.ToString();
            lblTime.Text = item.PickUpTime;
            lblTrns.Text = item.TransporterName;
            lblContact.Text = item.ContactPerson;
            lblMbl.Text = item.MobileNo;
            lblAdds.Text = item.Address;
            hdnAmt.Value = item.TotAmount.ToString();
            lblRemaining.Text = item.AfterDiscountAmt.ToString();
            lblBookingRemark.Text = item.BookingRemarks;
        }
    }
    private void Add()
    {
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {


                decimal remaining = Convert.ToDecimal(lblRemaining.Text);

                if (txtPayAmt.Text != string.Empty)
                {
                      if (remaining == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Payment has already done !');", true);
                        return;
                    }
                    else if (Convert.ToDecimal(txtPayAmt.Text) > remaining)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Payment amount can not be greater than Remaining amount !');", true);
                        txtPayAmt.Focus();
                        return;

                    }
                    else if (remaining == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Payment has already done !');", true);
                        return;
                    }
                }


                objMangeVehicle.Action = "AP";
                objMangeVehicle.BookingId = Convert.ToInt32(hdnId.Value);
                objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objMangeVehicle.Amount = lblTotAmt.Text;
                objMangeVehicle.PayAmt = txtPayAmt.Text;
                objMangeVehicle.BillDate = txtBilldate.Text;
                objMangeVehicle.PayRemarks = txtRemarks.Text;
                objMangeVehicle.ModeOfPayment =Convert.ToInt32(rdbModPymnt.SelectedValue);
                objMangeVehicle.IssueDate = txtIssueDate.Text;
                objMangeVehicle.CheckDDNo = txtChqDDNo.Text;
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    strRetval = proxy.AddBookingDetails(objMangeVehicle);
                }
                string[] rtnVal = new string[5];
                rtnVal = strRetval.Split('/');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                message2 = "!Your Receipt No is" + " " + rtnVal[1];
                string id = rtnVal[2];

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------

                ConfigureSMSForBooking();

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------




                //if (hdnId.Value == "0")
                //{
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + message2 + "');window.location='MakePayment.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + message2 + "');OpenPopupNew('" + HttpUtility.UrlEncode(id) + "');", true);
              
                ClearAll();
                //}
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='bookTransport.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                //}
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
            }

        }

        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }

    protected void ConfigureSMSForBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(lblMob.Text, "Payment made successfully. Vehicle booking Total amount is "+lblTotAmt.Text+" Rs You have Paid  "+txtPayAmt.Text+" Rs .Remaining amount is "+Convert.ToString( Convert.ToDecimal( lblRemaining.Text)-Convert.ToDecimal(txtPayAmt.Text))+" Rs against your vehicle booking number "+lblTlt.Text+" .");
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

    #endregion
    #region Button Click
    protected void ChkToPay_CheckedChanged(object sender, EventArgs e)
    {
        if (ChkToPay.Checked)
        {
            divPaymentDetails.Visible = true;
        }
        else
        {
            divPaymentDetails.Visible = false;
            rdbModPymnt.ClearSelection();
            rdbModPymnt.SelectedValue = "1";
            rdbModPymnt_SelectedIndexChanged(rdbModPymnt, null);
        }
        //lblAmt.Text = dcmPaidAmount.ToString("0.00");

    }
    protected void rdbModPymnt_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbModPymnt.SelectedValue != "1")
        {
            trIssueDt.Visible = true;
            trChqDDNo.Visible = true;
        }
        else
        {
            trIssueDt.Visible = false;
            trChqDDNo.Visible = false;
        }
        txtIssueDate.Text = "";
        txtChqDDNo.Text = "";
    }
    protected void Submit_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric(txtTickt, "Ticket No") == "PASS")
        {
            GetData1();
        }
        else
        {
            txtTickt.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtTickt, "Ticket No") + "');", true);
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearAll();
    }
    protected void btnPay_Click(object sender, EventArgs e)
    {
        Add();
    }
    #endregion




   
}
