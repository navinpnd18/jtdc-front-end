#region Page Info
//**********************************************************************************************
// File Name             : addPaymentMode.aspx.cs
// Description           : To Manage Payment Schedule configuration of the Lease
// Created by            : Gaytri Prasad Das
// Created on            : 02-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       : USP_JTDC_PRO_LEASE_MANAGE_PAYMENTCONFIG
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using PropertyManagement;
using System.ServiceModel;
using Newtonsoft.Json;
//Inherits="


public partial class addPaymentMode : System.Web.UI.Page
{
    #region "Declaration"
    string strMsg = string.Empty;
    //LeaseProperty objLeasPrpty = new LeaseProperty();
    FillList objFillLst = new FillList();
    //List<LeaseProperty> objLst = new List<LeaseProperty>();
    List<GenerateXMLDetails> objGnrtXMLDtls = new List<GenerateXMLDetails>();
    GenerateXMLDetails objGnrtXML = new GenerateXMLDetails();
    LeasePaymentConfig objLeasPymntPrpty = new LeasePaymentConfig();
    string message = string.Empty;
    //Payment Schedule related variable declaration
    private int[] monthDay = new int[12] { 31, -1, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    private int year;
    private int month;
    private int day;
    int increment;
    //Decimal dcmFrstPaymntAmount;
    Decimal dcmAnnulLicnseFeeAmount;
    Decimal dcmTaxAmount;
    DateTime dtmFrstPaymntDt;
    //Decimal dcmLastPaymntAmount;
    DateTime dtmLastPaymntDt;
    //Decimal dcmFinalPaymntAmount;
    DateTime dtmFinalPaymntDt;
    DateTime dtmActualLastPaymntDt;
    //Decimal dcmAnulLcnsFeeWithIncremntAmount;
    int intFrqncySlot;
    int intTotNoOfYrWisePymnt;
    #endregion
    #region "Page Load Event"
    protected void Page_Load(object sender, EventArgs e)
    {
        //txtSrvcTax.Attributes.Add("readonly", "readonly");
        txtAgrmntFromDate.Attributes.Add("readonly", "readonly");
        txtAgrmntToDate.Attributes.Add("readonly", "readonly");
        txtPerfExpDate.Attributes.Add("readonly", "readonly");
        txtAgrmntToDate.Enabled = false;
        if (!Page.IsPostBack)
        {

            this.Form.DefaultButton = btnGenerate.UniqueID;
            FillDropDown();
            divInfo.Visible = false;
            if (Request.QueryString["PymntConfigId"] != null)
            {
                btnDiscard.Text = "Cancel";
                GetPaymentScheduleDetails(Convert.ToInt32(Server.UrlDecode(Request.QueryString["PymntConfigId"].ToString())));
            }
            else
            {
                txtLatePymntIntrst.Attributes.Add("readonly", "readonly");
                btnCntrl.Visible = false;
                //divPymntSdulDtls.Visible = false;
            }

        }
    }
    #endregion
    #region "Generate Payment Schedule Button Click Event"
    protected void btnGenerate_Click(object sender, EventArgs e)
    {
        if (SvrSdValidation() == "1")
        {
            txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntFromDate.Text.Trim())).AddMonths(Convert.ToInt32(ddlAlotForMonth.SelectedValue))).ToString();
            txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntToDate.Text.Trim())).AddYears(Convert.ToInt32(ddlAlotForYr.SelectedValue))).ToString("dd-MMM-yyyy");
            txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntToDate.Text.Trim())).AddDays(-1)).ToString("dd-MMM-yyyy");
            EnableDisableControl();
        }
        else
        {
            strMsg = SvrSdValidation();
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
        }
    }
    #endregion
    #region "Fill DropDown List"
    protected void FillDropDown()
    {
        try
        {
            objFillLst.FrstConditionId = 2;
            CommonHelper.PopulateList("P", ddlHotel, objFillLst);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Fill Lessee DropDown List"
    protected void ddlHotel_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objFillLst.FrstConditionId = Convert.ToInt32(ddlHotel.SelectedValue);
            CommonHelper.PopulateList("LC", ddlLessee, objFillLst);
            txtAgrmntFromDate.Text = "";
            txtAgrmntToDate.Text = "";
            //txtSrvcTax.Text = "";
            ddlAlotForYr.ClearSelection();
            ddlAlotForYr.SelectedValue = "0";
            ddlAlotForMonth.ClearSelection();
            ddlAlotForMonth.SelectedValue = "0";
            if (ddlHotel.SelectedValue == "0")
            {
                divInfo.Visible = false;
            }
            else
            {
                ConfigInfo(Convert.ToInt32(ddlHotel.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

    }
    #endregion
    #region "Allotment Year DropDown List"
    protected void ddlAlotForYr_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtAgrmntFromDate.Text.Trim() != "")
            {
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntFromDate.Text.Trim())).AddMonths(Convert.ToInt32(ddlAlotForMonth.SelectedValue))).ToString();
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntToDate.Text.Trim())).AddYears(Convert.ToInt32(ddlAlotForYr.SelectedValue))).ToString("dd-MMM-yyyy");
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntToDate.Text.Trim())).AddDays(-1)).ToString("dd-MMM-yyyy");

            }
            else
            {
                ddlAlotForYr.SelectedValue = "0";
                txtAgrmntFromDate.Focus();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('Please select Agreement From Date');", true);
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Allotment Month DropDown List"
    protected void ddlAlotForMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtAgrmntFromDate.Text.Trim() != "")
            {
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntFromDate.Text.Trim())).AddMonths(Convert.ToInt32(ddlAlotForMonth.SelectedValue))).ToString();
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntToDate.Text.Trim())).AddYears(Convert.ToInt32(ddlAlotForYr.SelectedValue))).ToString("dd-MMM-yyyy");
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntToDate.Text.Trim())).AddDays(-1)).ToString("dd-MMM-yyyy");
            }
            else
            {
                ddlAlotForMonth.SelectedValue = "0";
                txtAgrmntFromDate.Focus();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('Please select Agreement From Date');", true);
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Calculate Date Difference"
    public void DateDifference(DateTime fromDate, DateTime toDate)
    {
        increment = 0;
        if (fromDate.Day > toDate.Day)
        {
            increment = this.monthDay[fromDate.Month - 1];
        }
        if (increment == -1)
        {
            if (DateTime.IsLeapYear(fromDate.Year))
            {
                increment = 29;
            }
            else
            {
                increment = 28;
            }
        }
        if (increment != 0)
        {
            this.day = (toDate.Day + increment) - fromDate.Day;
            increment = 1;
        }
        else
        {
            this.day = toDate.Day - fromDate.Day;
        }
        if ((fromDate.Month + increment) > toDate.Month)
        {
            this.month = (toDate.Month + 12) - (fromDate.Month + increment);
            increment = 1;
        }
        else
        {
            this.month = (toDate.Month) - (fromDate.Month + increment);
            increment = 0;
        }
        this.year = toDate.Year - (fromDate.Year + increment);
    }
    #endregion
    #region Generate Payment Schedule"
    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        try
        {
            AddSchedule();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    private void AddSchedule()
    {

        string strRetval = String.Empty;
        objGnrtXMLDtls = new List<GenerateXMLDetails>();

        //Entity.AppLandDtls loApplLandDtls = new Entity.AppLandDtls();
        try
        {
            if (ViewState["CurrentList"] != null)
            {
                objGnrtXMLDtls = new List<GenerateXMLDetails>();
                objGnrtXMLDtls = JsonConvert.DeserializeObject<List<GenerateXMLDetails>>(Convert.ToString(ViewState["CurrentList"]));
                objGnrtXML.DetailsId = 0;
                objGnrtXML.PaymentDate = Convert.ToDateTime(txtDueDate.Text);
                objGnrtXML.Amount = Convert.ToDecimal(Math.Ceiling(Convert.ToDecimal(txtPaymentAmt.Text)).ToString("0.00"));
                objGnrtXML.TaxID = Convert.ToInt16(hfTaxId.Value);
                objGnrtXML.TaxType = txtTaxType.Text;
                objGnrtXML.TaxPercentage = Convert.ToDecimal(hfTaxPer.Value);
                objGnrtXML.TaxAmount = Convert.ToDecimal(Math.Ceiling(Convert.ToDecimal(txtTaxAmt.Text)).ToString("0.00"));
                objGnrtXML.ToalAmount = Convert.ToDecimal(Math.Ceiling(Convert.ToDecimal(txtTotalAmt.Text)).ToString("0.00"));
                if (btnAddMore.Text == "Add More" || btnAddMore.Text == "Add")
                {
                    if (objGnrtXMLDtls.Any(c => c.PaymentOn == txtDueDate.Text.Trim()))
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "", ";alert('Already exit this record in the list');", true);
                        return;
                    }
                    else
                    {
                        objGnrtXMLDtls.Add(objGnrtXML);
                    }
                }
                else
                {
                    if (ViewState["UpdateRowIndex"] != null)
                    {
                        objGnrtXMLDtls = JsonConvert.DeserializeObject<List<GenerateXMLDetails>>(Convert.ToString(ViewState["CurrentList"]));
                    }
                    if (ViewState["CurrentList"] != null)
                    {
                        var loRes = objGnrtXMLDtls.Where(x => x.PaymentOn != txtDueDate.Text).ToList();
                        if (loRes.Any(c => c.PaymentDate == Convert.ToDateTime(txtDueDate.Text.Trim())))
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "", ";alert('Already exist in the list');", true);
                            return;
                        }
                        else
                        {
                            objGnrtXMLDtls.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                            objGnrtXMLDtls.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objGnrtXML);
                            btnAddMore.Text = "Add More";
                        }
                    }
                }
                ViewState["CurrentList"] = JsonConvert.SerializeObject(objGnrtXMLDtls);
                grdPymntScheduleDtls.DataSource = objGnrtXMLDtls;
                grdPymntScheduleDtls.DataBind();
                if (grdPymntScheduleDtls.Rows.Count > 0 && btnAddMore.Text != "Update")
                {
                    btnAddMore.Text = "Add More";
                    grdPymntScheduleDtls.Focus();
                }
            }
            else
            {
                objGnrtXML = new GenerateXMLDetails();
                objGnrtXML.DetailsId = 0;
                objGnrtXML.PaymentDate = Convert.ToDateTime(txtDueDate.Text);
                objGnrtXML.Amount = Convert.ToDecimal(Math.Ceiling(Convert.ToDecimal(txtPaymentAmt.Text)).ToString("0.00"));
                objGnrtXML.TaxID = Convert.ToInt16(hfTaxId.Value);
                objGnrtXML.TaxType = txtTaxType.Text;
                objGnrtXML.TaxPercentage = Convert.ToDecimal(hfTaxPer.Value);
                objGnrtXML.TaxAmount = Convert.ToDecimal(Math.Ceiling(Convert.ToDecimal(txtTaxAmt.Text)).ToString("0.00"));
                objGnrtXML.ToalAmount = Convert.ToDecimal(Math.Ceiling(Convert.ToDecimal(txtTotalAmt.Text)).ToString("0.00"));
                objGnrtXMLDtls.Add(objGnrtXML);
                ViewState["CurrentList"] = JsonConvert.SerializeObject(objGnrtXMLDtls);
                grdPymntScheduleDtls.DataSource = objGnrtXMLDtls;
                grdPymntScheduleDtls.DataBind();
            }
            if (grdPymntScheduleDtls.Rows.Count > 0)
            {
                btnCntrl.Visible = true;
            }
            else
            {
                btnCntrl.Visible = false;

            }
            ResetSchedlueControls();
        }
        catch (Exception ex)
        {
        }
    }
    void ResetSchedlueControls()
    {
        txtDueDate.Text = "";
        txtPaymentAmt.Text = "";
        txtTaxAmt.Text = "";
        txtTaxType.Text = "";
        txtTotalAmt.Text = "";
    }
    //protected void GeneratePaymentSchedule()
    //    {
    //        objGnrtXMLDtls = new List<GenerateXMLDetails>();

    //        try
    //        {
    //            switch (Convert.ToInt32(rdbFrqOfPymnt.SelectedValue))
    //            {
    //                //if Frequency of Payments is for monthly
    //                case 1:
    //                    intFrqncySlot = 1;
    //                    intTotNoOfYrWisePymnt = 12;
    //                    break;
    //                //if Frequency of Payments is for Quarterly
    //                case 2:
    //                    //intFrqncySlot = 4;
    //                    //intTotNoOfYrWisePymnt = 3;
    //                    intFrqncySlot = 3;
    //                    intTotNoOfYrWisePymnt = 4;
    //                    break;
    //                //if Frequency of Payments is for HalfYearly
    //                case 3:
    //                    intFrqncySlot = 6;
    //                    intTotNoOfYrWisePymnt = 2;
    //                    break;
    //                //if Frequency of Payments is for Yearly
    //                case 4:
    //                    intFrqncySlot = 12;
    //                    intTotNoOfYrWisePymnt = 1;
    //                    break;
    //            }

    //            dtmFrstPaymntDt = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
    //            dtmLastPaymntDt = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
    //            dtmFinalPaymntDt = Convert.ToDateTime(txtAgrmntToDate.Text.Trim()).AddDays(1);
    //           // dcmAnnulLicnseFeeAmount = Convert.ToDecimal(txtAmount.Text.Trim());
    //            for (dtmLastPaymntDt = ((dtmFrstPaymntDt.AddMonths(intFrqncySlot))); dtmLastPaymntDt <= dtmFinalPaymntDt; dtmLastPaymntDt=dtmLastPaymntDt.AddMonths(intFrqncySlot))
    //            {
    //                if (dtmLastPaymntDt == dtmFinalPaymntDt)
    //                {

    //                    Decimal dcmAnulLcnsFeeWithIncremntAmount;
    //                    DateDifference(dtmFrstPaymntDt, dtmLastPaymntDt);
    //                    dcmAnnulLicnseFeeAmount = Convert.ToDecimal(txtAmount.Text.Trim());

    //                    //////////////////////////////////////////////////////////////////////////////////////////////////////

    //                    //int intCalculateYr;
    //                    if (year >= 1 && month > 0)
    //                    {

    //                    }
    //                    else if (year > 1 && month == 0)
    //                    {
    //                        year = year -1;
    //                    }
    //                    else
    //                    {
    //                        year = 0;
    //                    }


    //                    ////////////////////////////////////////////////////////////////////////////////////////////////////////
    //                    for (int inttialYrDiff = 1; inttialYrDiff <= year; inttialYrDiff++)
    //                    {
    //                        dcmAnulLcnsFeeWithIncremntAmount = (((dcmAnnulLicnseFeeAmount) * (Convert.ToDecimal(txtAnualIncremnt.Text.Trim()))) / Convert.ToDecimal(100.00));
    //                        dcmAnnulLicnseFeeAmount = dcmAnnulLicnseFeeAmount + dcmAnulLcnsFeeWithIncremntAmount;
    //                    }
    //                    dcmPaymntAmount = Math.Ceiling(dcmAnnulLicnseFeeAmount / Convert.ToDecimal(intTotNoOfYrWisePymnt));
    //                    List<GenerateXMLDetails> lstTaxAmount = GetTaxAmount(dcmPaymntAmount,(dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
    //                    if (lstTaxAmount.Count > 0)
    //                    {
    //                        TaxID = lstTaxAmount[0].TaxID;
    //                        TaxType = lstTaxAmount[0].TaxType;
    //                        TaxPercentage = Convert.ToDecimal(lstTaxAmount[0].TaxPercentage);
    //                        dcmTaxAmount = Math.Ceiling(lstTaxAmount[0].TaxAmount);
    //                    }
    //                    //dcmTaxAmount = Math.Ceiling(((dcmPaymntAmount) * (Convert.ToDecimal(txtSrvcTax.Text.Trim()))) / Convert.ToDecimal(100.00));
    //                    dcmTotalPymntAmonut = Math.Ceiling(Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00")));
    //                }
    //                else
    //                {
    //                    DateDifference(dtmFrstPaymntDt, dtmLastPaymntDt);
    //                    dcmAnnulLicnseFeeAmount = Convert.ToDecimal(txtAmount.Text.Trim());
    //                    //if (year == 0)
    //                    //{
    //                    //    //dcmPaymntAmount = dcmAnnulLicnseFeeAmount / intTotNoOfYrWisePymnt;
    //                    //    //dcmTaxAmount = ((dcmPaymntAmount) * (Convert.ToDecimal(txtSrvcTax.Text.Trim()))) / 100;
    //                    //    //dcmTotalPymntAmonut = dcmPaymntAmount + dcmTaxAmount;
    //                    //}
    //                    //else
    //                    //{
    //                    //////////////////////////////////////////////////////////////////////////////////////////////////////

    //                    //int intCalculateYr;
    //                    if (year >= 1 && month > 0)
    //                    {

    //                    }
    //                    else if (year > 1 && month == 0)
    //                    {
    //                        year = year - 1;
    //                    }
    //                    else
    //                    {
    //                        year = 0;
    //                    }


    //                    ////////////////////////////////////////////////////////////////////////////////////////////////////////
    //                        Decimal dcmAnulLcnsFeeWithIncremntAmount;
    //                        for (int inttialYrDiff = 1; inttialYrDiff <= year; inttialYrDiff++)
    //                        {
    //                            dcmAnulLcnsFeeWithIncremntAmount = (((dcmAnnulLicnseFeeAmount) * (Convert.ToDecimal(txtAnualIncremnt.Text.Trim()))) / Convert.ToDecimal(100.00));
    //                            dcmAnnulLicnseFeeAmount = dcmAnnulLicnseFeeAmount + dcmAnulLcnsFeeWithIncremntAmount;
    //                        }
    //                    //}
    //                    dcmPaymntAmount =Math.Ceiling( dcmAnnulLicnseFeeAmount / Convert.ToDecimal(intTotNoOfYrWisePymnt));
    //                    List<GenerateXMLDetails> lstTaxAmount = GetTaxAmount(dcmPaymntAmount, (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
    //                    if (lstTaxAmount.Count > 0)
    //                    {
    //                        TaxID = lstTaxAmount[0].TaxID;
    //                        TaxType = lstTaxAmount[0].TaxType;
    //                        TaxPercentage = Convert.ToDecimal(lstTaxAmount[0].TaxPercentage);
    //                        dcmTaxAmount = Math.Ceiling(lstTaxAmount[0].TaxAmount);
    //                    }
    //                    //dcmTaxAmount = Math.Ceiling(((dcmPaymntAmount) * (Convert.ToDecimal(txtSrvcTax.Text.Trim()))) / Convert.ToDecimal(100.00));
    //                    dcmTotalPymntAmonut = Math.Ceiling(Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00")));
    //                }

    //                objGnrtXML = new GenerateXMLDetails();
    //                objGnrtXML.PaymentOn = (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy");
    //                objGnrtXML.Amount = Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00"));
    //                objGnrtXML.TaxID = TaxID;
    //                objGnrtXML.TaxType = TaxType;
    //                objGnrtXML.TaxPercentage = TaxPercentage;
    //                objGnrtXML.TaxAmount = Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00"));
    //                objGnrtXML.ToalAmount = Convert.ToDecimal(dcmTotalPymntAmonut.ToString("0.00"));//Convert.ToDecimal(Math.Ceiling(dcmTotalPymntAmonut).ToString("0.00"));
    //                objGnrtXMLDtls.Add(objGnrtXML);
    //                dtmActualLastPaymntDt = dtmLastPaymntDt;
    //            }

    //            DateDifference(dtmFinalPaymntDt, dtmLastPaymntDt);
    //            if (month < intFrqncySlot && month !=0)
    //            {
    //                DateDifference(dtmActualLastPaymntDt, dtmFinalPaymntDt);
    //                int intMonthDiff = month;
    //                dcmPaymntAmount = 0;
    //                dcmAnnulLicnseFeeAmount = Convert.ToDecimal(txtAmount.Text.Trim());
    //                for (int inttialMonDiff = 1; inttialMonDiff <= intMonthDiff; inttialMonDiff++)
    //                {
    //                    dcmAnnulLicnseFeeAmount = Convert.ToDecimal(txtAmount.Text.Trim());
    //                    dtmActualLastPaymntDt = dtmActualLastPaymntDt.AddMonths(1);
    //                    DateDifference(dtmFrstPaymntDt, dtmActualLastPaymntDt);
    //                    Decimal dcmAnulLcnsFeeWithIncremntAmount;
    //                    //////////////////////////////////////////////////////////////////////////////////////////////////////

    //                    //int intCalculateYr;
    //                    if (year >= 1 && month > 0)
    //                    {

    //                    }
    //                    else if (year > 1 && month == 0)
    //                    {
    //                        year = year - 1;
    //                    }
    //                    else
    //                    {
    //                        year = 0;
    //                    }


    //                    ////////////////////////////////////////////////////////////////////////////////////////////////////////
    //                    for (int inttialYrDiff = 1; inttialYrDiff <= year ; inttialYrDiff++)
    //                    {
    //                        dcmAnulLcnsFeeWithIncremntAmount = (((dcmAnnulLicnseFeeAmount) * (Convert.ToDecimal(txtAnualIncremnt.Text.Trim()))) / Convert.ToDecimal(100));
    //                        dcmAnnulLicnseFeeAmount = dcmAnnulLicnseFeeAmount + dcmAnulLcnsFeeWithIncremntAmount;
    //                    }

    //                    dcmPaymntAmount = dcmPaymntAmount + (dcmAnnulLicnseFeeAmount / Convert.ToDecimal(12));
    //                }
    //                List<GenerateXMLDetails> lstTaxAmount = GetTaxAmount(dcmPaymntAmount, (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
    //                if (lstTaxAmount.Count > 0)
    //                {
    //                    TaxID = lstTaxAmount[0].TaxID;
    //                    TaxType = lstTaxAmount[0].TaxType;
    //                    TaxPercentage = Convert.ToDecimal(lstTaxAmount[0].TaxPercentage);
    //                    dcmTaxAmount = Math.Ceiling(lstTaxAmount[0].TaxAmount);
    //                }
    //                //dcmTaxAmount = ((dcmPaymntAmount) * (Convert.ToDecimal(txtSrvcTax.Text.Trim()))) / Convert.ToDecimal(100);
    //                dcmTotalPymntAmonut = Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00"));//Convert.ToDecimal(dcmPaymntAmount.ToString("0.00")) + Convert.ToDecimal(dcmTaxAmount.ToString("0.00"));
    //                objGnrtXML = new GenerateXMLDetails();
    //                objGnrtXML.PaymentOn = (dtmFinalPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy");
    //                objGnrtXML.Amount = Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00"));
    //                objGnrtXML.TaxID = TaxID;
    //                objGnrtXML.TaxType = TaxType;
    //                objGnrtXML.TaxPercentage = TaxPercentage;
    //                objGnrtXML.TaxAmount = Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00"));
    //                objGnrtXML.ToalAmount = dcmTotalPymntAmonut;// Convert.ToDecimal(Math.Ceiling(dcmTotalPymntAmonut).ToString("0.00"));
    //                objGnrtXMLDtls.Add(objGnrtXML);

    //            }
    //            FillGridView(objGnrtXMLDtls);

    //        }
    //        catch (Exception ex)
    //        {
    //            throw new Exception(ex.Message);
    //        }
    //    }
    #endregion
    #region "Fill Payemnt Schedule GridView"
    private void FillGridView(List<GenerateXMLDetails> objDetails)
    {
        try
        {
            grdPymntScheduleDtls.DataSource = objDetails;
            grdPymntScheduleDtls.DataBind();
            //if (grdPymntScheduleDtls.Rows.Count > 0)
            //{
            //    btnCntrl.Visible = true;
            //    divGnrtCntrl.Visible = false;
            //    divPymntSdulDtls.Visible = true;
            //}
            //else
            //{
            //    btnCntrl.Visible = false;
            //    divGnrtCntrl.Visible = true;

            //}
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Check Changed Event of modify Payment schedule"
    protected void ChkModifySts_CheckedChanged(object sender, EventArgs e)
    {
        EnableDisableControl();
    }
    #endregion
    #region "Draft Button Click Event"
    protected void btnDraft_Click(object sender, EventArgs e)
    {
        if (SvrSdValidation() == "1")
        {
            objLeasPymntPrpty = new LeasePaymentConfig();
            try
            {
                ConfigPaymentSchedule();
                objLeasPymntPrpty.DraftStatus = 1;// For saved in Draft
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    strMsg = proxy.MngLeasePaymentConfig(objLeasPymntPrpty);
                }
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                // if (strMsg == "557")
                if ((strMsg == "557") || (strMsg == "553"))
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                }
                else if (strMsg == "1")
                {

                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='addPaymentMode.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
                else if (strMsg == "2")
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='viewPaymentMode.aspx?PymntConfigId=" + Server.UrlDecode(Request.QueryString["PymntConfigId"].ToString()) + "&ddlHVal=" + Server.UrlDecode(Request.QueryString["ddlHVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
                else
                {
                    if (Request.QueryString["PymntConfigId"] != null)
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='viewPaymentMode.aspx?PymntConfigId=" + Server.UrlDecode(Request.QueryString["PymntConfigId"].ToString()) + "&ddlHVal=" + Server.UrlDecode(Request.QueryString["ddlHVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='addPaymentMode.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                }

            }
            catch (FaultException ex)
            {
                //objProperty = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }

            finally
            {
                objLeasPymntPrpty = null;
            }
        }
        else
        {
            strMsg = SvrSdValidation();
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
        }
    }
    #endregion
    #region "Submit Button Click Event"
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (SvrSdValidation() == "1")
        {
            objLeasPymntPrpty = new LeasePaymentConfig();
            try
            {
                ConfigPaymentSchedule();
                objLeasPymntPrpty.DraftStatus = 2;// For not save in Draft
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    strMsg = proxy.MngLeasePaymentConfig(objLeasPymntPrpty);
                }
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                if ((strMsg == "557") || (strMsg == "553"))
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                }
                else if (strMsg == "1")
                {

                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='addPaymentMode.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
                else if (strMsg == "2")
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='viewPaymentMode.aspx?PymntConfigId=" + Server.UrlDecode(Request.QueryString["PymntConfigId"].ToString()) + "&ddlHVal=" + Server.UrlDecode(Request.QueryString["ddlHVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
                else
                {
                    if (Request.QueryString["PymntConfigId"] != null)
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='viewPaymentMode.aspx?PymntConfigId=" + Server.UrlDecode(Request.QueryString["PymntConfigId"].ToString()) + "&ddlHVal=" + Server.UrlDecode(Request.QueryString["ddlHVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='addPaymentMode.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                }

            }
            catch (FaultException ex)
            {
                //objProperty = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }

            finally
            {
                objLeasPymntPrpty = null;
            }
        }
        else
        {
            strMsg = SvrSdValidation();
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
        }
    }
    #endregion
    #region "Discard Button Click Event"
    protected void btnDiscard_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["PymntConfigId"] != null)
        {
            Response.Redirect("viewPaymentMode.aspx?LcnsId=" + Server.UrlDecode(Request.QueryString["PymntConfigId"].ToString()) + "&ddlHVal=" + Server.UrlDecode(Request.QueryString["ddlHVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
        else
        {
            Response.Redirect("addPaymentMode.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
    }
    #endregion
    #region "Function for Enable/Disable Controls"
    protected void EnableDisableControl()
    {
        if (ChkModifySts.Checked)
        {


            ddlHotel.Enabled = true;
            ddlLessee.Enabled = true;
            txtAgrmntFromDate.Enabled = true;
            //txtAgrmntToDate.Enabled = true;
            txtAmount.Enabled = true;
            ddlAlotForYr.Enabled = true;
            ddlAlotForMonth.Enabled = true;
            rdbFrqOfPymnt.Enabled = true;
            ddlLatePymntIntrst.Enabled = true;
            txtLatePymntIntrst.Enabled = true;
            //txtSrvcTax.Enabled = true;
            txtAnualIncremnt.Enabled = true;
            rdbAutoAlrt.Enabled = true;
            ddlAlrtBfrDays.Enabled = true;
            btnCntrl.Visible = false;
            divGnrtCntrl.Visible = true;
            grdPymntScheduleDtls.DataSource = null;
            grdPymntScheduleDtls.DataBind();
            //divPymntSdulDtls.Visible = false;
            ChkModifySts.Checked = false;

        }
        else
        {
            ddlHotel.Enabled = false;
            ddlLessee.Enabled = false;
            txtAgrmntFromDate.Enabled = false;
            //txtAgrmntToDate.Enabled = false;
            txtAmount.Enabled = false;
            ddlAlotForYr.Enabled = false;
            ddlAlotForMonth.Enabled = false;
            rdbFrqOfPymnt.Enabled = false;
            ddlLatePymntIntrst.Enabled = false;
            txtLatePymntIntrst.Enabled = false;
            //txtSrvcTax.Enabled = false;
            txtAnualIncremnt.Enabled = false;
            rdbAutoAlrt.Enabled = false;
            ddlAlrtBfrDays.Enabled = false;
            divGnrtCntrl.Visible = false;
            //divPymntSdulDtls.Visible = true;
            btnCntrl.Visible = true;


        }
    }
    #endregion
    #region "Config Payment Schedule"
    protected void ConfigPaymentSchedule()
    {
        try
        {
            if (Request.QueryString["PymntConfigId"] != null)
            {
                objLeasPymntPrpty.Action = "U";
                objLeasPymntPrpty.PaymentConfigId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["PymntConfigId"].ToString()));
            }
            else
            {
                objLeasPymntPrpty.Action = "A";
                objLeasPymntPrpty.PaymentConfigId = 0;
            }
            objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
            objLeasPymntPrpty.LicenseId = Convert.ToInt32(ddlLessee.SelectedValue);
            objLeasPymntPrpty.AgreementFromDate = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
            objLeasPymntPrpty.AgreementToDate = Convert.ToDateTime(txtAgrmntToDate.Text.Trim());
            objLeasPymntPrpty.AnnualLicenseFee = Convert.ToDecimal(txtAmount.Text.Trim());
            objLeasPymntPrpty.AllotmentForYear = Convert.ToInt32(ddlAlotForYr.SelectedValue);
            objLeasPymntPrpty.AllotmentForMonth = Convert.ToInt32(ddlAlotForMonth.SelectedValue);
            objLeasPymntPrpty.FrequencyOfPayment = Convert.ToInt32(rdbFrqOfPymnt.SelectedValue);
            objLeasPymntPrpty.LatePaymentInterestType = Convert.ToInt32(ddlLatePymntIntrst.SelectedValue);
            if (objLeasPymntPrpty.LatePaymentInterestType == 0)
            {
                objLeasPymntPrpty.LatePaymentInterestPrcnt = 0;
            }
            else
            {
                objLeasPymntPrpty.LatePaymentInterestPrcnt = Convert.ToDecimal(txtLatePymntIntrst.Text.Trim());
            }
            objLeasPymntPrpty.vchPerfSecuirtyRemarks = txtPerRemarks.Text.Trim();
            objLeasPymntPrpty.dtmPerfSecuirtyDate = Convert.ToDateTime(txtPerfExpDate.Text);
            //objLeasPymntPrpty.ServiceTax = Convert.ToDecimal(txtSrvcTax.Text.Trim());
            objLeasPymntPrpty.AnnualIncrement = Convert.ToDecimal(txtAnualIncremnt.Text.Trim());
            objLeasPymntPrpty.AutoAlertType = Convert.ToInt32(rdbAutoAlrt.SelectedValue);
            if (objLeasPymntPrpty.AutoAlertType != 1)
            {
                objLeasPymntPrpty.AlertBeforeDays = 0;
            }
            else
            {
                objLeasPymntPrpty.AlertBeforeDays = Convert.ToInt32(ddlAlrtBfrDays.SelectedValue);
            }
            objLeasPymntPrpty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objLeasPymntPrpty.LicenseIds = CommonHelper.SerializeToXMLString(ConvertToList());
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Late Payment interest Dropdown Selected Index Changed Event"
    protected void ddlLatePymntIntrst_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlLatePymntIntrst.SelectedValue == "0")
        {
            txtLatePymntIntrst.Text = "";
            txtLatePymntIntrst.Attributes.Add("readonly", "readonly");
        }
        else
        {
            txtLatePymntIntrst.Attributes.Remove("readonly");
        }
    }
    #endregion
    #region "Convert To List function"
    private List<GenerateXMLDetails> ConvertToList()
    {
        foreach (GridViewRow rw in grdPymntScheduleDtls.Rows)
        {
            objGnrtXML = new GenerateXMLDetails();
            //objGnrtXML.DetailsId = Convert.ToInt32(grdLeaseLcnseDtls.DataKeys[rw.RowIndex].Values[0].ToString());
            HiddenField hdnTaxID = (HiddenField)rw.FindControl("hdnTaxID");
            HiddenField hdnTaxPercentage = (HiddenField)rw.FindControl("hdnTaxPercentage");
            objGnrtXML.PaymentDate = Convert.ToDateTime(rw.Cells[1].Text.Trim());
            objGnrtXML.Amount = Convert.ToDecimal(rw.Cells[2].Text.Trim());
            objGnrtXML.TaxID = Convert.ToInt32(hdnTaxID.Value);
            objGnrtXML.TaxPercentage = Convert.ToDecimal(hdnTaxPercentage.Value);
            objGnrtXML.TaxType = rw.Cells[3].Text.Trim();
            objGnrtXML.TaxAmount = Convert.ToDecimal(rw.Cells[4].Text.Trim());
            objGnrtXML.ToalAmount = Convert.ToDecimal(rw.Cells[5].Text.Trim());
            objGnrtXMLDtls.Add(objGnrtXML);
        }
        return objGnrtXMLDtls;
    }
    #endregion
    #region "GetPayment Schedule Details"
    protected void GetPaymentScheduleDetails(int intConfigId)
    {
        List<ClsLeasePropertyDtls> objLst = new List<ClsLeasePropertyDtls>();
        try
        {
            objLeasPymntPrpty.Action = "P";
            objLeasPymntPrpty.PaymentConfigId = intConfigId;
            objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                objLst = proxy.ViewPaymentConfigDtls(objLeasPymntPrpty);
            }
            if (objLst.Count != 0)
            {
                ddlHotel.ClearSelection();
                if (ddlHotel.Items.FindByValue(objLst[0].ConfigDtls[0].LeasePropertyId.ToString()) == null)
                {
                    ddlHotel.SelectedValue = "0";
                }
                else
                {
                    ddlHotel.Items.FindByValue(objLst[0].ConfigDtls[0].LeasePropertyId.ToString()).Selected = true;
                }
                ddlHotel_SelectedIndexChanged(ddlHotel, null);
                if (ddlLessee.Items.FindByValue(objLst[0].ConfigDtls[0].LicenseId.ToString()) == null)
                {
                    ddlLessee.SelectedValue = "0";
                }
                else
                {
                    ddlLessee.Items.FindByValue(objLst[0].ConfigDtls[0].LicenseId.ToString()).Selected = true;
                }
                txtAgrmntFromDate.Text = objLst[0].ConfigDtls[0].AgreementFrom;
                txtAgrmntToDate.Text = objLst[0].ConfigDtls[0].AgreementTo;
                txtAmount.Text = objLst[0].ConfigDtls[0].AnnualLicenseFee.ToString("0.00");
                ddlAlotForYr.ClearSelection();
                if (ddlAlotForYr.Items.FindByValue(objLst[0].ConfigDtls[0].AllotmentForYear.ToString()) == null)
                {
                    ddlAlotForYr.SelectedValue = "0";
                }
                else
                {
                    ddlAlotForYr.Items.FindByValue(objLst[0].ConfigDtls[0].AllotmentForYear.ToString()).Selected = true;
                }
                ddlAlotForMonth.ClearSelection();
                if (ddlAlotForMonth.Items.FindByValue(objLst[0].ConfigDtls[0].AllotmentForMonth.ToString()) == null)
                {
                    ddlAlotForMonth.SelectedValue = "0";
                }
                else
                {
                    ddlAlotForMonth.Items.FindByValue(objLst[0].ConfigDtls[0].AllotmentForMonth.ToString()).Selected = true;
                }
                rdbFrqOfPymnt.ClearSelection();
                if (rdbFrqOfPymnt.Items.FindByValue(objLst[0].ConfigDtls[0].FrequencyOfPayment.ToString()) == null)
                {
                    rdbFrqOfPymnt.SelectedValue = "1";
                }
                else
                {
                    rdbFrqOfPymnt.Items.FindByValue(objLst[0].ConfigDtls[0].FrequencyOfPayment.ToString()).Selected = true;
                }
                ddlLatePymntIntrst.ClearSelection();
                if (ddlLatePymntIntrst.Items.FindByValue(objLst[0].ConfigDtls[0].LatePaymentInterestType.ToString()) == null)
                {
                    ddlLatePymntIntrst.SelectedValue = "0";
                    txtLatePymntIntrst.Text = "";
                    txtLatePymntIntrst.Attributes.Add("readonly", "readonly");

                }
                else
                {
                    ddlLatePymntIntrst.Items.FindByValue(objLst[0].ConfigDtls[0].LatePaymentInterestType.ToString()).Selected = true;
                    if (ddlLatePymntIntrst.SelectedValue == "0")
                    {
                        txtLatePymntIntrst.Text = "";
                        txtLatePymntIntrst.Attributes.Add("readonly", "readonly");
                    }
                    else
                    {
                        txtLatePymntIntrst.Attributes.Remove("readonly");
                        txtLatePymntIntrst.Text = objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString();
                    }

                }

                //txtSrvcTax.Text = objLst[0].ConfigDtls[0].ServiceTax.ToString();
                txtAnualIncremnt.Text = objLst[0].ConfigDtls[0].AnnualIncrement.ToString();
                rdbAutoAlrt.ClearSelection();
                if (rdbAutoAlrt.Items.FindByValue(objLst[0].ConfigDtls[0].AutoAlertType.ToString()) == null)
                {
                    rdbAutoAlrt.SelectedValue = "1";
                }
                else
                {
                    rdbAutoAlrt.Items.FindByValue(objLst[0].ConfigDtls[0].AutoAlertType.ToString()).Selected = true;
                }

                rdbAutoAlrt_SelectedIndexChanged(rdbAutoAlrt, null);
                ddlAlrtBfrDays.ClearSelection();
                if (Convert.ToInt32(rdbAutoAlrt.SelectedValue) != 1)
                {
                    ddlAlrtBfrDays.SelectedValue = "0";
                }
                else
                {
                    if (ddlAlrtBfrDays.Items.FindByValue(objLst[0].ConfigDtls[0].AlertBeforeDays.ToString()) == null)
                    {
                        ddlAlrtBfrDays.SelectedValue = "0";
                    }
                    else
                    {
                        ddlAlrtBfrDays.Items.FindByValue(objLst[0].ConfigDtls[0].AlertBeforeDays.ToString()).Selected = true;
                    }
                }
                FillGridView(objLst[0].PaymentScheduleDtls);
                ChkModifySts.Checked = false;
                EnableDisableControl();
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            //objLeasPrpty = null;
            objLst = null;
        }

    }
    #endregion
    #region "Auto Alert radio button selected Index Changed event"
    protected void rdbAutoAlrt_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbAutoAlrt.SelectedValue == "1")
        {
            divAlert.Visible = true;
        }
        else
        {
            divAlert.Visible = false;
        }
    }
    #endregion
    #region "Fill Service Tax Value"
    protected void txtAgrmntFromDate_TextChanged(object sender, EventArgs e)
    {
        //List<ClsLeasePropertyDtls> objLst = new List<ClsLeasePropertyDtls>();
        try
        {

            if (ddlHotel.SelectedValue == "0")
            {
                txtAgrmntFromDate.Text = "";
                //txtSrvcTax.Text = "";
                ddlHotel.Focus();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('Please select Property');", true);
            }
            else if (txtAgrmntFromDate.Text == "")
            {
                //txtSrvcTax.Text = "";
                txtAgrmntFromDate.Focus();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('Please select Agreement From');", true);
            }
            else
            {
                //objLeasPymntPrpty.Action = "VS";
                //objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
                //objLeasPymntPrpty.AgreementFromDate = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
                //using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                //{
                //    objLst = proxy.ViewPaymentConfigDtls(objLeasPymntPrpty);
                //}
                //if (objLst.Count != 0)
                //{
                //    txtSrvcTax.Text = objLst[0].ConfigDtls[0].ServiceTax.ToString();
                //}
                //else
                //{
                //    txtSrvcTax.Text = "";
                //}
                // GetTaxVal();

            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            //objLst = null;
        }
    }
    #endregion
    #region "Configuration Related Information"
    protected void ConfigInfo(int intProprtyId)
    {
        LeaseProperty objLeasPrpty = new LeaseProperty();
        List<LeaseProperty> objLeasLst = new List<LeaseProperty>();
        try
        {
            objLeasPrpty.Action = "CI";
            if (Request.QueryString["PymntConfigId"] != null)
            {
                objLeasPrpty.LicenseId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["PymntConfigId"]));
            }
            objLeasPrpty.LeasePropertyId = intProprtyId;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                objLeasLst = proxy.ViewLesseeDtls(objLeasPrpty);
            }
            if (objLeasLst.Count != 0)
            {
                divInfo.Visible = true;
                divInfoDtls.InnerHtml = "";
                string strInfoDetails = "";//" <div class='dashboardTable'>";


                strInfoDetails = strInfoDetails + "<table width='100%' border='0' cellspacing='0' cellpadding='3' class='table-striped'>";
                strInfoDetails = strInfoDetails + "<tbody>";
                strInfoDetails = strInfoDetails + "<tr><th width='80'>Recent Agreement Details</th></tr>";

                for (int i = 0; i < objLeasLst.Count; i++)
                {
                    strInfoDetails = strInfoDetails + "<tr><td height='32px'>" + objLeasLst[i].LeasePropertyName + "</td></tr>";
                }
                strInfoDetails = strInfoDetails + "</tbody>";
                divInfoDtls.InnerHtml = strInfoDetails + "</table>";
            }
            else
            {
                divInfoDtls.InnerHtml = "";
                divInfo.Visible = false;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objLeasLst = null;
            objLeasPrpty = null;
        }
    }
    #endregion
    #region "Get Service Tax Value"
    protected void GetTaxVal()
    {
        List<ClsLeasePropertyDtls> objLst = new List<ClsLeasePropertyDtls>();
        try
        {

            if (ddlHotel.SelectedValue != "0" && txtAgrmntFromDate.Text.Trim() != "")
            {
                objLeasPymntPrpty.Action = "VS";
                objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
                objLeasPymntPrpty.AgreementFromDate = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewPaymentConfigDtls(objLeasPymntPrpty);
                }
                if (objLst.Count != 0)
                {
                    //txtSrvcTax.Text = objLst[0].ConfigDtls[0].ServiceTax.ToString();
                }
                else
                {
                    //txtSrvcTax.Text = "";
                }

            }
            else
            {
                //txtSrvcTax.Text = "";
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objLst = null;
        }
    }

    protected List<GenerateXMLDetails> GetTaxAmount(decimal Amount, string date)
    {
        LeasePaymentConfig objTax = new LeasePaymentConfig();
        List<GenerateXMLDetails> lstTax = new List<GenerateXMLDetails>();
        try
        {
            objTax.Action = "TA";
            objTax.LicenseId = 2;
            objTax.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
            objTax.AnnualLicenseFee = Amount;
            objTax.AgreementFrom = date;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstTax = proxy.GetTaxValue(objTax);
            }
            return lstTax;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            lstTax = null;
        }
    }
    #endregion
    #region "Function for Serverside validation"
    public string SvrSdValidation()
    {
        try
        {
            strMsg = CommonHelper.Validatedropdown(ddlHotel, "Property");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.Validatedropdown(ddlLessee, "Licence Holder");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.CheckDate(txtAgrmntFromDate, "Agreement From");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            if ((ddlAlotForYr.SelectedValue == "0") && (ddlAlotForMonth.SelectedValue == "0"))
            {
                strMsg = "Please Select either Allotment For Year or Month or both";
                ddlAlotForYr.Focus();
                return strMsg;
            }
            strMsg = CommonHelper.CheckDate(txtAgrmntToDate, "Agreement To");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidateDateRange(txtAgrmntFromDate, txtAgrmntToDate, "Agreement From", "Agreement To");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            //strMsg = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtAmount, "Annual License Fee", 10);
            //if (strMsg != "PASS")
            //{
            //    return strMsg;
            //}
            strMsg = CommonHelper.ValidateRadioButtonList(rdbFrqOfPymnt, "Frequency of Payments", 4);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.Validatedropdown(ddlLatePymntIntrst, "Late Payment interest (in %)");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            if (txtLatePymntIntrst.Text.Trim() == "")
            {
                strMsg = "Please enter Late Payment interest (in %)'";
                return strMsg;
            }
            //if (txtSrvcTax.Text.Trim() == "")
            //{
            //    strMsg = "Please Configure Service Tax'";
            //    return strMsg;
            //}
            if (txtAnualIncremnt.Text.Trim() == "")
            {
                strMsg = "Please enter Annual Incrementation (in %)'";
                return strMsg;
            }
            if (rdbAutoAlrt.SelectedValue == "1")
            {
                strMsg = CommonHelper.Validatedropdown(ddlAlrtBfrDays, "Before how many days ?");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
            }
            return "1";
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion

    protected void txtDueAmt_TextChanged(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(txtPaymentAmt.Text))
        {
            List<GenerateXMLDetails> lstTaxAmount = GetTaxAmount(Convert.ToDecimal(txtPaymentAmt.Text), DateTime.Now.ToString("dd-MMM-yyyy"));
            if (lstTaxAmount.Count > 0)
            {
                txtTaxAmt.Text = lstTaxAmount[0].TaxAmount.ToString();
                txtTaxType.Text = lstTaxAmount[0].TaxType;
                txtTotalAmt.Text = (Convert.ToDecimal(lstTaxAmount[0].TaxAmount) + Convert.ToDecimal(txtPaymentAmt.Text)).ToString();
                hfTaxId.Value = lstTaxAmount[0].TaxID.ToString();
                hfTaxPer.Value = Convert.ToString(lstTaxAmount[0].TaxPercentage);
                dcmTaxAmount = Math.Ceiling(lstTaxAmount[0].TaxAmount);
            }
        }
    }
    protected void grdGeneralMember_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        if (ViewState["CurrentList"] != null)
        {
            var loResult = new List<GenerateXMLDetails>();
            try
            {
                loResult = new List<GenerateXMLDetails>();
                loResult = JsonConvert.DeserializeObject<List<GenerateXMLDetails>>(Convert.ToString(ViewState["CurrentList"]));
                loResult.RemoveAt(e.RowIndex);
                if (loResult.Count == 0)
                    ViewState["CurrentList"] = null;
                else
                    ViewState["CurrentList"] = JsonConvert.SerializeObject(loResult);
                grdPymntScheduleDtls.DataSource = loResult;
                grdPymntScheduleDtls.DataBind();

                if (grdPymntScheduleDtls.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddMore.Text = "Add More";
                    grdPymntScheduleDtls.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddMore.Text = "Add";
                    grdPymntScheduleDtls.Focus();
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
