using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using System.IO;
using System.Configuration;
using esms_client;


public partial class ExtraPersonPayment : System.Web.UI.Page
{
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string strRetval = string.Empty;
    string message = string.Empty;
  
    decimal lgTots = 0;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        txtBillDate.Attributes.Add("readonly", "readonly");
        txtIssueDate.Attributes.Add("readonly", "readonly");
        txtBookingRefNo.Attributes.Add("readonly", "readonly");

        if (!Page.IsPostBack)
        {
            //ddlBookNo.Focus();
            this.Form.DefaultButton = btnSubmit.UniqueID;
            //FillBookingNo();
            if (!string.IsNullOrEmpty(Request.QueryString["ExtraPersonId"]))
            {
                if (!string.IsNullOrEmpty(Request.QueryString["BookingRefNo"]))
                {
                    txtBookingRefNo.Text = Request.QueryString["BookingRefNo"];
                }
                if (!string.IsNullOrEmpty(Request.QueryString["Amount"]))
                {
                    GetTaxAmount(Convert.ToDecimal(Request.QueryString["Amount"]), Convert.ToDecimal(Request.QueryString["Gst"]));
                }
                //ddlBookNo.SelectedValue = Request.QueryString["ExtraPersonId"].ToString();
                //ddlBookNo_SelectedIndexChanged(ddlBookNo, e);
            }
            //rbnModeOfPayment_SelectedIndexChanged(sender, e);
        }
    }
    #endregion

    #region Member Function
    protected void FillBookingNo()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "BD";
            objHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            //ddlBookNo.DataSource = lstHotelBooking;
            //ddlBookNo.DataValueField = "BookingID";
            //ddlBookNo.DataTextField = "BookingRefNo";
            //ddlBookNo.DataBind();
            //ddlBookNo.Items.Insert(0, new ListItem("--Select--", "0"));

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
    protected void GetTaxAmount(decimal fiTotalAmt,decimal fdcGst)
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.TaxType = "Base Amount";
            objHotelBooking.TaxAmount = fiTotalAmt;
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
            objHotelBooking.TaxAmount =(fiTotalAmt + ldcGST);
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Rounded Up(-)";
            objHotelBooking.TaxAmount = 0;
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Total Payable";
            objHotelBooking.TaxAmount = (fiTotalAmt + ldcGST);
            lstHotelBooking.Add(objHotelBooking);

            grdPaymentDetails.DataSource = lstHotelBooking;
            grdPaymentDetails.DataBind();
            //string totalpayble = lstHotelBooking.Where(l => l.SlNo == 1).Select(l => l.TaxAmount).FirstOrDefault().ToString();
            txtAmountToBePaid.Text = (fiTotalAmt + ldcGST).ToString();
            txtAmountToBePaid.Enabled = false;
            //hdnRemainingPayable.Value = lstHotelBooking.Where(l => l.SlNo == 1).Select(l => l.TaxAmount - l.TotalAmount).FirstOrDefault().ToString();

            //if (totalpayble != hdnRemainingPayable.Value)
            //{
            //    lblRemainingPayable.Visible = true;
            //    lblRemainingPayable.Text = "Remaining Payable Amount : &nbsp;&nbsp;  " + hdnRemainingPayable.Value;
            //}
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
    protected void FillPaymentDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "TD";
            //objHotelBooking.BookingID = Convert.ToInt32(ddlBookNo.SelectedValue);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            ViewState["PaymentDetails"] = lstHotelBooking;
            if (lstHotelBooking.Count > 0)
            {
               // txtCustomerName.Text = lstHotelBooking[0].CustomerName;
               // txtCustomerName.Enabled = false;
                hdnVisitorMob.Value = lstHotelBooking[0].MobileNo;
                hdnVisitorEmailId.Value = lstHotelBooking[0].EmailID;

            }

            else
            {
               // txtCustomerName.Text = "";
                grdPaymentDetails.DataSource = null;
                grdPaymentDetails.DataBind();
                lblRemainingPayable.Text = "";
            }

            objHotelBooking.Action = "MP";
            //objHotelBooking.BookingID = Convert.ToInt32(ddlBookNo.SelectedValue);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            if (lstHotelBooking.Count > 0)
            {
                grdPaymentDetails.DataSource = lstHotelBooking;
                grdPaymentDetails.DataBind();


                string totalpayble = lstHotelBooking.Where(l => l.SlNo == 1).Select(l => l.TaxAmount).FirstOrDefault().ToString();
                txtAmountToBePaid.Text = totalpayble;
                txtAmountToBePaid.Enabled = false;
                hdnRemainingPayable.Value = lstHotelBooking.Where(l => l.SlNo == 1).Select(l => l.TaxAmount - l.TotalAmount).FirstOrDefault().ToString();

                if (totalpayble != hdnRemainingPayable.Value)
                {
                    lblRemainingPayable.Visible = true;
                    lblRemainingPayable.Text = "Remaining Payable Amount : &nbsp;&nbsp;  " + hdnRemainingPayable.Value;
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
    protected void AddPaymentDetails()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        OfflineHotelBooking objUpdateHotelBooking = new OfflineHotelBooking();
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {
                objUpdateHotelBooking.Action = "P";
                objUpdateHotelBooking.BookingID =0;
                objUpdateHotelBooking.Amount = Convert.ToDecimal(txtAmountToBePaid.Text);
                objUpdateHotelBooking.ModeOfPayment = Convert.ToInt32(rbnModeOfPayment.SelectedValue);
                objUpdateHotelBooking.BillDate = txtBillDate.Text;
                objUpdateHotelBooking.intStateID = Convert.ToInt32(Request.QueryString["ExtraPersonId"]);
                if (Convert.ToInt32(rbnModeOfPayment.SelectedValue) == 2 || Convert.ToInt32(rbnModeOfPayment.SelectedValue) == 3)
                {
                    objUpdateHotelBooking.IssueDate = txtIssueDate.Text;
                    objUpdateHotelBooking.ChequeDDNo = txtChqDDNo.Text;
                }
                else if (Convert.ToInt32(rbnModeOfPayment.SelectedValue) == 4)
                {

                    objUpdateHotelBooking.ChequeDDNo = txtRefNo.Text;
                }
                else
                {
                    objUpdateHotelBooking.IssueDate = "";
                    objUpdateHotelBooking.ChequeDDNo = "";
                }
                objUpdateHotelBooking.Remarks = txtRemarks.Text;
                objUpdateHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.AddOfflineHotelDetails(objUpdateHotelBooking);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');




                if (rtnVal[0] == "1")
                {
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='PrintPaymentAcknowledgement.aspx?BookingId=" + ddlBookNo.SelectedValue + "&PaymentId=" + rtnVal[2] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    if (!string.IsNullOrEmpty(Request.QueryString["ExtraPersonId"]))
                    {
                       ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ExtraPersonBookingDetails.aspx?ExtraPersonId=" + Request.QueryString["ExtraPersonId"] +"&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    }
                    else
                    {

                        ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                        try
                        {
                            ConfigureSMSForBooking();
                        }
                        catch (Exception ex)
                        {
                           // CommonHelper.ErrorLogs(ex);
                            // smsFlag = false;
                        }

                        ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------

                        ///////////---------------------Send Mail
                        //===========================================================================================================================================

                        string From = TICEmail;
                        string To = hdnVisitorEmailId.Value;
                        string mailbody = "Payment done successfully.Payment Amount is " + txtAmountToBePaid.Text + " against hotel booking No " +Request.QueryString["BookingRefNo"]+ " .";

                        //PopulateBody(ddlBookNo.SelectedItem.Text,txtAmountToBePaid.Text);

                        ////CommonMail mail = new CommonMail();
                        try
                        {
                            ////mail.SendMail("Hotel Payment Confirmation", From, To, mailbody);

                            CommonHelper.SendEMail(From, To, "Hotel Payment Confirmation", null, mailbody, "", "");
                        }
                        catch (Exception ex)
                        {
                           // CommonHelper.ErrorLogs(ex);
                        }

                        //===========================================================================================================================================

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='PrintPaymentAcknowledgement.aspx?BookingId=" + Request.QueryString["BookingRefNo"].ToString() + "&PaymentId=" + rtnVal[2] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    }
                }
            }
            else
            {
                strRetval = ValidateAll();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }
        }

        catch (FaultException ex)
        {
            objUpdateHotelBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objUpdateHotelBooking = null; }
    }
    private string PopulateBody(string BookingRefno, string AmountPaid)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/HotelBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Hotel Booking Payment !");
        body = body.Replace("{Message1}", "Payment done successfully.Payment Amount is " + AmountPaid + " against hotel booking No " + BookingRefno + " .");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;
    }
    protected void ConfigureSMSForBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(hdnVisitorMob.Value, "Payment done successfully.Payment Amount is " + txtAmountToBePaid.Text + " against extra person booking No " + Request.QueryString["BookngRefNo"].ToString() + " .");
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

    protected string ValidateAll()
    {
        try
        {

            //strRetval = CommonHelper.Validatedropdown(ddlBookNo, "O.R.S. No. ");
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}
           // strRetval = CommonHelper.ValidateTextbox_NonMandatory_Alphabets(txtCustomerName, "Customer Name ", 150);
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtAmountToBePaid, "amount to be paied ", 20);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            if (txtBillDate.Text == string.Empty)
            {

                txtBillDate.Focus();
                return strRetval = "Bill Date can not be left blank !";

            }

            strRetval = CommonHelper.ValidateTextbox_First_Char(txtBillDate, "Bill Date ");
            if (strRetval != "PASS")
            {
                txtBillDate.Focus();
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_First_Char(txtIssueDate, "Issue Date ");
            if (strRetval != "PASS")
            {
                txtIssueDate.Focus();
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_First_Char(txtChqDDNo, "Cheque/DD No. ");
            if (strRetval != "PASS")
            {
                txtChqDDNo.Focus();
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRemarks, "Remarks ", 500);
            if (strRetval != "PASS")
            {
                return strRetval;
            }

            return "1";
        }
        catch {
            return "Sorry ! You can not Payment Details !";
        }
    }
    #endregion

    protected void ddlBookNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillPaymentDetails();
    }

    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        List<OfflineHotelBooking> lstPayment = (List<OfflineHotelBooking>)ViewState["PaymentDetails"];
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //GridView HeaderGrid = (GridView)sender;
            //GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //GridViewRow HeaderGridRowSubtotal = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            //TableCell HeaderCell = new TableCell();
            //HeaderCell.Text = "Base Amount (<i class=\"ace-icon fa fa-inr icon-only bigger-110\"></i>)";
            ////HeaderCell.CssClass = "ace-icon fa fa-inr icon-only bigger-110";
            ////HeaderCell.
            //HeaderGridRow.Cells.Add(HeaderCell);

            //HeaderCell = new TableCell();
            //HeaderCell.Text = lstPayment[0].TotalAmount.ToString();
            //HeaderGridRow.Cells.Add(HeaderCell);


            //grdPaymentDetails.Controls[0].Controls.AddAt(0, HeaderGridRow);
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //lgTots += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TaxAmount"));
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            //Label lblTotalPayable = (Label)e.Row.FindControl("lblTotalPayable");
            //lblTotalPayable.Text = (lgTots + lstPayment[0].TotalAmount).ToString();
            //hdnRemainingPayable.Value = ((lgTots + lstPayment[0].TotalAmount) - lstPayment[0].Amount).ToString();
            //if (lblTotalPayable.Text != hdnRemainingPayable.Value)
            //{
            //    lblRemainingPayable.Visible = true;
            //    lblRemainingPayable.Text = "Remaining Payable Amount :"+ hdnRemainingPayable.Value;
            //}
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddPaymentDetails();
    }

    protected void rbnModeOfPayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbnModeOfPayment.SelectedValue != "1")
        {
            divIssueDate.Visible = true;
            divDDCheque.Visible = true;
        }
        else
        {
            divIssueDate.Visible = false;
            divDDCheque.Visible = false;
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?')) window.location='MakePayment.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
    }
}
