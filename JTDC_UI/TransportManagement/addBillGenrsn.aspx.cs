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



public partial class addBillGenrsn : System.Web.UI.Page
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
            this.Form.DefaultFocus = txtPickUpTime.ClientID;
            this.Form.DefaultButton = btnGenerate.UniqueID;
            div1.Visible = false;
            divToPay.Visible = false;
            divPaymentDetails.Visible = false;
            divNight.Visible = false;
            trIssueDt.Visible = false;
            trChqDDNo.Visible = false;
            Div2.Visible = false;
            FillTransporter();
            GetEntityId();
            ddlTransporter.SelectedValue = hdnEntity.Value;
            int dept = Convert.ToInt32(Session["DeptId"]);
            if (dept == 1)
            {
                ddlTransporter.SelectedValue = Session["UserId"].ToString();
            }
            txtPickUpTime.Attributes.Add("readonly", "");
            txtIssueDate.Attributes.Add("readonly", "");
            txtKM.Attributes.Add("readonly", "");
            ddlTransporter.Enabled = false;
        }
    }
    #endregion
    #region Member Function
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
    public void GetData()
    {


        objMangeVehicle.Action = "VG";
        objMangeVehicle.TicketNo = txtTickt.Text;
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in list)
        {

            if (item.AllotStatus == 1)
            {
                div1.Visible = false;
                Div2.Visible = false;
                div3.Visible = true;
                lblMsg.Text = "Booking is cancelled against ticket no " + item.TicketNo + " .";
            }
            else if (item.TransporterName == null)
            {
                div1.Visible = false;
                Div2.Visible = false;
                div3.Visible = true;
                lblMsg.Text = "Visitor yet to visit/Transporter need to be Assign";
            }
            else
            {
                div1.Visible = true;
                Div2.Visible = true;
                div3.Visible = false;
            }
            hdnId.Value = item.BookingId.ToString();
            hdnCatId.Value = item.CategoryId.ToString();
            lblVisitorName.Text = item.VisitorName;
            lblAddress.Text = item.VisitorAddress;
            lblMob.Text = item.VisitorMobile;
            lblFrom.Text = item.LocationFrom;
            lblTo.Text = item.LocationTo;
            lblPickUpDate.Text = item.PickUpDate;
            lblTime.Text = item.PickUpTime;
            lblTransporterNm.Text = item.TransporterName;
            lblContact.Text = item.ContactPerson;
            lbladds.Text = item.Address;
            lblContactNo.Text = item.MobileNo;
            lblTicketNo.Text = item.TicketNo;
            lbltotBill.Text = item.TotAmount.ToString("0.00");
            //This value is only used when reset 
            hdnBillAmt.Value = lbltotBill.Text;
            //lblPaidAmt.Text = item.PayAmt;
            hdnPaid.Value = item.PayAmt;
            lblDiscountValue.Text = item.DiscountValue.ToString("0.00");
            hdnType.Value = item.VehicleTariffType.ToString();
            hdnActualAmt.Value = item.ActualPrice.ToString("0.00");
            hdnExtraHrtaken.Value = item.ExtraHR.ToString("0.00");
            hdnExtraHrAmt.Value = item.HRPrice.ToString("0.00");
            hdnExtraKMtaken.Value = item.ExtraKM.ToString("0.00");
            hdnExtraKMAmt.Value = item.KMPrice.ToString("0.00");
            hdnTotalAmt.Value = item.TotAmount.ToString("0.00");
            lblPreDistance.Text = item.Distance;
            lblPreDuration.Text = item.EstimatedTime;

        }

        chkNight.Checked = false;
        divNight.Visible = false;
        txtOthers.Text = string.Empty;
        txtFrom.Text = string.Empty;
        txtTo.Text = string.Empty;
        txtInitialKM.Text = string.Empty;
        txtFinalKM.Text = string.Empty;
        txtKM.Text = string.Empty;
        txtDuration.Text = string.Empty;
        txtDurationMin.Text = string.Empty;
        grdPaymentDetails.DataBind();
        // divPaymentDetails.Attributes.Add("display", "none");
        divToPay.Visible = false;
        ChkToPay.Checked = false;
        rdbModPymnt.ClearSelection();
        rdbModPymnt.SelectedValue = "1";
        rdbModPymnt_SelectedIndexChanged(rdbModPymnt, null);
        txtIssueDate.Text = string.Empty;
        txtChqDDNo.Text = string.Empty;
    }
    private void ClearAll()
    {
        txtPickUpTime.Text = string.Empty;
        txtFrom.Text = string.Empty;
        txtTo.Text = string.Empty;
        txtKM.Text = string.Empty;
        txtDuration.Text = string.Empty;
        txtDurationMin.Text = string.Empty;
        txtInitialKM.Text = string.Empty;
        txtFinalKM.Text = string.Empty;
        //lbltotBill.Text = string.Empty;
        //lblDiscount.Text = string.Empty;
        //lblAftrDisAmt.Text = string.Empty;
        //lblServiceTax.Text = string.Empty;
        //lblPaybleAmt.Text = string.Empty;
        //lblPaidAmt.Text = string.Empty;
        //lblBalanceDue.Text = string.Empty;

        chkNight.Checked = false;
        divNight.Visible = false;
        txtOthers.Text = string.Empty;

        divToPay.Visible = false;
        ChkToPay.Checked = false;
        rdbModPymnt.ClearSelection();
        rdbModPymnt.SelectedValue = "1";
        rdbModPymnt_SelectedIndexChanged(rdbModPymnt, null);
        txtIssueDate.Text = string.Empty;
        txtChqDDNo.Text = string.Empty;
        lbltotBill.Text = hdnBillAmt.Value;
        divPaymentDetails.Visible = false;
        grdPaymentDetails.DataBind();
    }
    protected string ValidateAll()
    {
        try
        {
            strRetval = CommonHelper.ValidateTextbox_First_Char(txtPickUpTime, "Actual Pickup Time ");
            if (strRetval != "PASS")
            {
                txtPickUpTime.Focus();
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_NonMandatory_Decimal(txtOthers, "Others ", 10);
            if (strRetval != "PASS")
            {

                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtFrom, "Actual Pickup From ", 50);
            if (strRetval != "PASS")
            {

                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtTo, "Actual Pickup To ", 50);
            if (strRetval != "PASS")
            {

                return strRetval;
            }
            if (!(txtInitialKM.Text == "0.00" || txtInitialKM.Text == "0"))
            {
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtInitialKM, "Initial Meter Reading  ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtFinalKM, "Final Meter Reading ", 10);
            if (strRetval != "PASS")
            {

                return strRetval;
            }

            strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtDuration, "Actual Duration  ", 6);
            if (strRetval != "PASS")
            {

                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtDurationMin, "Actual Duration  ", 6);
            if (strRetval != "PASS")
            {

                return strRetval;
            }


            if (ChkToPay.Checked)
            {

                if (rdbModPymnt.SelectedValue != "1")
                {
                    if (txtIssueDate.Text == string.Empty)
                    {
                        return txtIssueDate.ClientID + ";Issue Date can not be left blank !";
                    }

                    else
                    {
                        strRetval = CommonHelper.ValidateTextbox_First_Char(txtIssueDate, "Issue Date ");
                        if (strRetval != "PASS")
                        {
                            txtIssueDate.Focus();
                            return strRetval;
                        }

                    }
                    if (txtChqDDNo.Text == string.Empty)
                    {
                        return txtChqDDNo.ClientID + ";Cheque/Draft No. can not be left blank !";
                    }
                    else
                    {
                        strRetval = CommonHelper.ValidateTextbox_First_Char(txtChqDDNo, "Cheque/DD No. ");
                        if (strRetval != "PASS")
                        {
                            txtChqDDNo.Focus();
                            return strRetval;
                        }
                    }



                }

            }
            //if (txtDiscount.Text == string.Empty)
            //{
            //    return txtDiscount.ClientID + ";Please enter Actual Discounts !";
            //}
            //if (txtBalanceDue.Text == string.Empty)
            //{
            //    return txtBalanceDue.ClientID + ";Please enter Actual Balance Due !";
            //}
            return "1";
        }
        catch { return txtPickUpTime.ClientID + ";Sorry ! You can not add Payment details !"; }
    }

    protected string ValidateCalCulate()
    {
        try
        {
            strRetval = CommonHelper.ValidateTextbox_First_Char(txtPickUpTime, "Actual Pickup Time ");
            if (strRetval != "PASS")
            {
                txtPickUpTime.Focus();
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_NonMandatory_Decimal(txtOthers, "Others ", 10);
            if (strRetval != "PASS")
            {

                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtFrom, "Actual Pickup From ", 50);
            if (strRetval != "PASS")
            {

                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtTo, "Actual Pickup To ", 50);
            if (strRetval != "PASS")
            {

                return strRetval;
            }

            if (!(txtInitialKM.Text == "0.00" || txtInitialKM.Text == "0"))
            {
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtInitialKM, "Initial Meter Reading  ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtFinalKM, "Final Meter Reading ", 10);
            if (strRetval != "PASS")
            {

                return strRetval;
            }

            strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtDuration, "Actual Duration  ", 6);
            if (strRetval != "PASS")
            {

                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtDurationMin, "Actual Duration  ", 6);
            if (strRetval != "PASS")
            {

                return strRetval;
            }


            return "1";
        }
        catch { return txtPickUpTime.ClientID + ";Sorry ! You can not generate bill !"; }
    }
    private void Add()
    {
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {
                objMangeVehicle.Action = "AG";
                objMangeVehicle.BookingId = Convert.ToInt32(hdnId.Value);
                objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objMangeVehicle.ActualPickUpTime = txtPickUpTime.Text;
                objMangeVehicle.ActualPickUpFrom = txtFrom.Text;
                objMangeVehicle.ActualPickUpTo = txtTo.Text;
                objMangeVehicle.InitialMeter = Convert.ToDecimal(txtInitialKM.Text);
                objMangeVehicle.FinalMeter = Convert.ToDecimal(txtFinalKM.Text);
                objMangeVehicle.ActualKM = Convert.ToDecimal(txtKM.Text);
                objMangeVehicle.ActualDuration = Convert.ToDecimal(txtDuration.Text + "." + txtDurationMin.Text);
                objMangeVehicle.TotAmount = Convert.ToDecimal(lbltotBill.Text);
                objMangeVehicle.Discounts = Convert.ToDecimal(lblDiscountValue.Text);
                objMangeVehicle.DiscountAmt = Convert.ToDecimal(lblDiscount.Text);
                objMangeVehicle.AfterDiscountAmt = Convert.ToDecimal(hdnAmt.Value);
                //objMangeVehicle.ServiceTax = Convert.ToDecimal(lblServiceTax.Text);
                //objMangeVehicle.AfterServiceTaxAmt = Convert.ToDecimal(lblPaybleAmt.Text);
                objMangeVehicle.TotPaidAmt = Convert.ToDecimal(hdnPaid.Value);
                //objMangeVehicle.BalanceDue = Convert.ToDecimal(lblBalanceDue.Text);
                objMangeVehicle.XMLTariff = (List<ManageVehicle>)ViewState["PaymentDetails"];
                objMangeVehicle.ModeOfPayment = Convert.ToInt32(rdbModPymnt.SelectedValue);
                objMangeVehicle.IssueDate = txtIssueDate.Text;
                objMangeVehicle.CheckDDNo = txtChqDDNo.Text;
                if (chkNight.Checked)
                {
                    objMangeVehicle.CheckNeightHalt = 1;
                    objMangeVehicle.NeightOther = Convert.ToDecimal(txtOthers.Text);
                }
                else
                {
                    objMangeVehicle.CheckNeightHalt = 0;
                    objMangeVehicle.NeightOther = Convert.ToDecimal(0.00);
                }

                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    strRetval = proxy.AddBookingDetails(objMangeVehicle);
                }
                string[] rtnVal = new string[5];
                rtnVal = strRetval.Split('/');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                string id = hdnId.Value;
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');OpenPopupNew1('" + HttpUtility.UrlEncode(id) + "');", true);//;
                ClearAll();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='invoiceGenerate.aspx?SId=" + id + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(btnCal, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }
        }

        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }
    private void GetPrice()
    {

        try
        {
            if ((strRetval = ValidateCalCulate()) == "1")
            {


                objMangeVehicle.Action = "CC";
                objMangeVehicle.ActualKM = Convert.ToDecimal(txtKM.Text);
                objMangeVehicle.ActualDuration = Convert.ToDecimal(txtDuration.Text + '.' + txtDurationMin.Text);
                objMangeVehicle.VehicleTariffType = Convert.ToInt32(hdnType.Value);
                objMangeVehicle.CategoryId = Convert.ToInt32(hdnCatId.Value);
                if (chkNight.Checked)
                {
                    objMangeVehicle.UserTypeId = 1;
                    objMangeVehicle.TotPaidAmt = Convert.ToDecimal(txtOthers.Text);
                }
                else
                {
                    objMangeVehicle.UserTypeId = 0;
                }

                List<ManageVehicle> list = new List<ManageVehicle>();
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    list = proxy.GetBookingDtls(objMangeVehicle);
                }
                foreach (var item in list)
                {
                    lbltotBill.Text = item.TotAmount.ToString("0.00");

                    lblDiscountValue.Text = item.DiscountValue.ToString("0.00");
                    lblDiscount.Text = item.Discounts.ToString("0.00");
                    //lblAftrDisAmt.Text = item.AfterDiscountAmt.ToString();
                    hdnAmt.Value = item.AfterDiscountAmt.ToString("0.00");
                    //lblServiceTax.Text = item.ServiceTax.ToString();
                    //lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
                    //lblBalanceDue.Text = ((Convert.ToDecimal(lblPaybleAmt.Text)) - (Convert.ToDecimal(lblPaidAmt.Text))).ToString();
                    hdnActualAmt.Value = item.AfterDiscountAmt.ToString("0.00");
                    hdnExtraHrtaken.Value = item.ExtraHR.ToString("0.00");
                    hdnExtraHrAmt.Value = item.HRPrice.ToString("0.00");
                    hdnExtraKMtaken.Value = item.ExtraKM.ToString("0.00");
                    hdnExtraKMAmt.Value = item.KMPrice.ToString("0.00");
                    hdnTotalAmt.Value = item.TotAmount.ToString("0.00");
                    //lblTaxPer.Text = item.TaxPer.ToString();

                    //hdnValue.Value = lblBalanceDue.Text;
                }
            }

            else
            {
                ScriptManager.RegisterStartupScript(btnCal, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }
        }

        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }
    private void GetTaxPrice()
    {
        objMangeVehicle = new ManageVehicle();
        ObjCat = new List<ManageVehicle>();
        try
        {
            objMangeVehicle.Action = "CCC";
            objMangeVehicle.AfterDiscountAmt = Convert.ToDecimal(hdnAmt.Value);
            objMangeVehicle.TotPaidAmt = Convert.ToDecimal(hdnPaid.Value);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }

            //ViewState["PaymentDetails"] = lstHotelBooking;
            ViewState["PaymentDetails"] = ObjCat;
            grdPaymentDetails.DataSource = ObjCat;
            grdPaymentDetails.DataBind();
            GridViewRow row = grdPaymentDetails.Rows[grdPaymentDetails.Rows.Count - 1];
            Label lblTaxAmount = (Label)row.FindControl("lblTaxAmount");
            hdnValue.Value = lblTaxAmount.Text;
            double val = Convert.ToDouble(hdnValue.Value);
            if (val <= 0)
            {
                divToPay.Visible = false;
                divPaymentDetails.Visible = false;
            }
            else
            {
                divToPay.Visible = true;
                divPaymentDetails.Visible = true;
            }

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
    protected void Submit_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric(txtTickt, "Ticket No") == "PASS")
        {
            GetData();
        }
        else
        {
            txtTickt.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtTickt, "Ticket No") + "');", true);
        }
    }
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
    protected void chkNight_CheckedChanged(object sender, EventArgs e)
    {
        if (chkNight.Checked)
        {
            divNight.Visible = true;
        }
        else
        {
            divNight.Visible = false;
        }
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
    protected void btnGenerate_Click(object sender, EventArgs e)
    {
        Add();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearAll();
    }

    protected void btnCal_Click(object sender, EventArgs e)
    {
        GetPrice();
        GetTaxPrice();
    }

    //protected void txtDiscount_TextChanged(object sender, EventArgs e)
    //{
    //    objMangeVehicle.Action = "CC";
    //    objMangeVehicle.ActualKM = Convert.ToDecimal(txtKM.Text);
    //    objMangeVehicle.ActualDuration = Convert.ToDecimal(txtDuration.Text);
    //    objMangeVehicle.VehicleTariffType = Convert.ToInt32(hdnType.Value);
    //    //objMangeVehicle.Discounts = Convert.ToDecimal(txtDiscount.Text);
    //    List<ManageVehicle> list = new List<ManageVehicle>();
    //    using (TransportManagementClient proxy = new TransportManagementClient())
    //    {
    //        list = proxy.GetBookingDtls(objMangeVehicle);
    //    }
    //    foreach (var item in list)
    //    {
    //        lbltotBill.Text = item.TotAmount.ToString();
    //        lblDiscount.Text = item.Discounts.ToString();
    //        lblAftrDisAmt.Text = item.AfterDiscountAmt.ToString();
    //        lblServiceTax.Text = item.ServiceTax.ToString();
    //        lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
    //        lblBalanceDue.Text = ((Convert.ToDecimal(lblPaybleAmt.Text)) - (Convert.ToDecimal(lblPaidAmt.Text))).ToString();
    //        lblActualAmt.Text = item.ActualPrice.ToString();
    //        lblExtraHrtaken.Text = item.ExtraHR.ToString();
    //        lblExtraHrAmt.Text = item.HRPrice.ToString();
    //        lblExtraKMtaken.Text = item.ExtraKM.ToString();
    //        lblExtraKMAmt.Text = item.KMPrice.ToString();
    //        lblTotalAmt.Text = item.TotAmount.ToString();

    //    }
    //}
    protected void txtFinalKM_TextChanged(object sender, EventArgs e)
    {
        decimal initialR = Convert.ToDecimal(txtInitialKM.Text);
        initialR = Math.Round(initialR, 3);

        decimal finalR = Convert.ToDecimal(txtFinalKM.Text);
        finalR = Math.Round(finalR, 3);

        decimal actualKM = Math.Round(Convert.ToDecimal(finalR - initialR), 3);

        txtKM.Text = actualKM.ToString();


    }
    protected void txtInitialKM_TextChanged(object sender, EventArgs e)
    {
        if (txtFinalKM.Text != string.Empty)
        {
            decimal initialR = Convert.ToDecimal(txtInitialKM.Text);
            initialR = Math.Round(initialR, 3);

            decimal finalR = Convert.ToDecimal(txtFinalKM.Text);
            finalR = Math.Round(finalR, 3);

            decimal actualKM = Math.Round(Convert.ToDecimal(finalR - initialR), 3);

            txtKM.Text = actualKM.ToString();
        }
    }
}
