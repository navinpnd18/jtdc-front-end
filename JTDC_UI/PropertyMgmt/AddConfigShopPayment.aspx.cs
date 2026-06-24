#region Page Info
//**********************************************************************************************
// File Name             : AddConfigShopPayment.aspx.cs
// Description           : To Manage Payment Schedule configuration of the Shop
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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Web.UI.HtmlControls;


  public partial class AddConfigShopPayment : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        FillList objFillLst = new FillList();
        List<GenerateShopXMLDetails> objGnrtShopXMLDtls = new List<GenerateShopXMLDetails>();
        GenerateShopXMLDetails objGnrtShopXML = new GenerateShopXMLDetails();
        ShopPaymentConfig objLeasPymntPrpty = new ShopPaymentConfig();
        string message = string.Empty;
        //Payment Schedule related variable declaration
        private int[] monthDay = new int[12] { 31, -1, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        private int year;
        private int month;
        private int day;
        int increment;
        //Decimal dcmFrstPaymntAmount;
        Decimal dcmAnnulLicnseFeeAmount;
        Decimal dcmPaymntAmount;
        Decimal dcmTotalPymntAmonut;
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
        string TaxType;
        int TaxID;
        decimal TaxPercentage;
        Decimal dcmRentAmount;
        Decimal dcmMaintainanceAmount;
        string MaintainanceTaxType;
        int MaintainanceTaxID;
        decimal MaintainanceTaxPercentage;
        Decimal dcmMaintainanceTaxAmount;
        Decimal dcmCorporationAmount;
        #endregion
        #region "Page Load Event"
        protected void Page_Load(object sender, EventArgs e)
        {
            //txtSrvcTax.Attributes.Add("readonly", "readonly");
            txtAgrmntFromDate.Attributes.Add("readonly", "readonly");
            txtAgrmntToDate.Attributes.Add("readonly", "readonly");
            txtTotalArea.Attributes.Add("readonly", "readonly");
            txtAgrmntToDate.Enabled = false;
            //rdbFrqOfPymnt.Enabled = false;
            
            if (!Page.IsPostBack)
            {
                this.Form.DefaultButton = this.btnGenerate.UniqueID.ToString();
                this.Form.DefaultFocus = ddlShopingComplx.ClientID;
                FillDropDown();
                divInfo.Visible = false;
                if (Request.QueryString["PymntConfigId"] != null)
                {
                    btnDiscard.Text = "Cancel";
                    GetPaymentScheduleDetails(Convert.ToInt32(Server.UrlDecode( Request.QueryString["PymntConfigId"].ToString())));
                }
                else
                {
                    txtLatePymntIntrst.Attributes.Add("readonly", "readonly");
                    btnCntrl.Visible = false;
                    divPymntSdulDtls.Visible = false;
                    divInfo.Visible = false;
                }

            }
        }
        #endregion
        #region "Generate Button Click Event"
        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            if (SvrSdValidation() == "1")
            {
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntFromDate.Text.Trim())).AddMonths(Convert.ToInt32(ddlAlotForMonth.SelectedValue))).ToString();
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntToDate.Text.Trim())).AddYears(Convert.ToInt32(ddlAlotForYr.SelectedValue))).ToString("dd-MMM-yyyy");
                txtAgrmntToDate.Text = ((Convert.ToDateTime(txtAgrmntToDate.Text.Trim())).AddDays(-1)).ToString("dd-MMM-yyyy");
                GeneratePaymentSchedule();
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
                objFillLst.FrstConditionId = 3;
                CommonHelper.PopulateList("P", ddlShopingComplx, objFillLst);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region "Fill Shop DropDown List"
        protected void ddlShopingComplx_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                CommonHelper.PopulateList("LS", ddlShop, objFillLst);
                ddlShop_SelectedIndexChanged(ddlShop, null);
                txtAgrmntFromDate.Text = "";
                txtAgrmntToDate.Text = "";
                //txtSrvcTax.Text = "";
                ddlAlotForYr.ClearSelection();
                ddlAlotForYr.SelectedValue = "0";
                ddlAlotForMonth.ClearSelection();
                ddlAlotForMonth.SelectedValue = "0";
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region "Fill Shop Owner"
        protected void ddlShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<ClsShopPropertyDtls> objLst = new List<ClsShopPropertyDtls>();
            try
            {

                objFillLst.FrstConditionId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                objFillLst.ScndConditionId = Convert.ToInt32(ddlShop.SelectedValue);
                CommonHelper.PopulateList("OC", ddlShopOwner, objFillLst);

                objLeasPymntPrpty.Action = "FA";
                if (Request.QueryString["PymntConfigId"] != null)
                {
                    objLeasPymntPrpty.PaymentConfigId = Convert.ToInt32(Request.QueryString["PymntConfigId"]);
                }
                else
                {
                    objLeasPymntPrpty.PaymentConfigId = 0;
                }
                objLeasPymntPrpty.ShopId = Convert.ToInt32(ddlShop.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopPaymentConfigDtls(objLeasPymntPrpty);
                }
                if (objLst.Count != 0)
                {
                    txtTotalArea.Text = objLst[0].ConfigDtls[0].ShopArea.ToString();
                }
                else
                {
                    txtTotalArea.Text = "";
                }
                if (ddlShop.SelectedValue == "0")
                {
                    divInfo.Visible = false;
                }
                else
                {
                    ConfigInfo(Convert.ToInt32(ddlShopingComplx.SelectedValue),Convert.ToInt32(ddlShop.SelectedValue));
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
        protected void GeneratePaymentSchedule()
        {
            objGnrtShopXMLDtls = new List<GenerateShopXMLDetails>();

            try
            {
                dcmRentAmount = Convert.ToDecimal((Math.Ceiling((Convert.ToDecimal(txtTotalArea.Text.Trim())) * (Convert.ToDecimal(txtRntPerSqrFt.Text.Trim())))).ToString("0.00"));
                dcmCorporationAmount = Convert.ToDecimal((Math.Ceiling((Convert.ToDecimal(txtTotalArea.Text.Trim())) * (Convert.ToDecimal(txtCorporationTax.Text.Trim())))).ToString("0.00"));
                dcmMaintainanceAmount = Convert.ToDecimal((Math.Ceiling((Convert.ToDecimal(txtTotalArea.Text.Trim())) * (Convert.ToDecimal(txtMaintenance.Text.Trim())))).ToString("0.00"));
                switch (Convert.ToInt32(rdbFrqOfPymnt.SelectedValue))
                {
                    //if Frequency of Payments is for monthly
                    case 1:
                        intFrqncySlot = 1;
                        intTotNoOfYrWisePymnt = 1;//12;
                        break;
                    //if Frequency of Payments is for Quarterly
                    case 2:
                        //intFrqncySlot = 4;
                        //intTotNoOfYrWisePymnt = 3;
                        intFrqncySlot = 3;
                        intTotNoOfYrWisePymnt = 1;//4;
                        break;
                    //if Frequency of Payments is for HalfYearly
                    case 3:
                        intFrqncySlot = 6;
                        intTotNoOfYrWisePymnt = 1;//2;
                        break;
                    //if Frequency of Payments is for Yearly
                    case 4:
                        intFrqncySlot = 12;
                        intTotNoOfYrWisePymnt = 1;
                        break;
                }

                dtmFrstPaymntDt = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
                dtmLastPaymntDt = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
                dtmFinalPaymntDt = Convert.ToDateTime(txtAgrmntToDate.Text.Trim()).AddDays(1);
                // dcmAnnulLicnseFeeAmount = Convert.ToDecimal(txtAmount.Text.Trim());
                for (dtmLastPaymntDt = (dtmFrstPaymntDt.AddMonths(intFrqncySlot)); dtmLastPaymntDt <= dtmFinalPaymntDt; dtmLastPaymntDt = dtmLastPaymntDt.AddMonths(intFrqncySlot))
                {
                    if (dtmLastPaymntDt == dtmFinalPaymntDt)
                    {

                        Decimal dcmAnulLcnsFeeWithIncremntAmount;
                        DateDifference(dtmFrstPaymntDt, dtmLastPaymntDt);
                        dcmAnnulLicnseFeeAmount = dcmRentAmount;//Convert.ToDecimal(txtAmount.Text.Trim());

                        //////////////////////////////////////////////////////////////////////////////////////////////////////

                        //int intCalculateYr;
                        if (year >= 1 && month > 0)
                        {

                        }
                        else if (year > 1 && month == 0)
                        {
                            year = year - 1;
                        }
                        else
                        {
                            year = 0;
                        }


                        ////////////////////////////////////////////////////////////////////////////////////////////////////////
                        for (int inttialYrDiff = 1; inttialYrDiff <= year; inttialYrDiff++)
                        {
                            dcmAnulLcnsFeeWithIncremntAmount = (((dcmAnnulLicnseFeeAmount) * (Convert.ToDecimal(txtAnualIncremnt.Text.Trim()))) / Convert.ToDecimal(100.00));
                            dcmAnnulLicnseFeeAmount = dcmAnnulLicnseFeeAmount + dcmAnulLcnsFeeWithIncremntAmount;
                        }
                        dcmPaymntAmount = Math.Ceiling(dcmAnnulLicnseFeeAmount / Convert.ToDecimal(intTotNoOfYrWisePymnt));
                        dcmMaintainanceAmount = Math.Ceiling(dcmMaintainanceAmount / Convert.ToDecimal(intTotNoOfYrWisePymnt));
                        dcmCorporationAmount = Math.Ceiling(dcmCorporationAmount / Convert.ToDecimal(intTotNoOfYrWisePymnt));
                        List<GenerateShopXMLDetails> lstMaintainanceTaxAmount = GetTaxAmount(dcmMaintainanceAmount, (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
                        if (lstMaintainanceTaxAmount.Count > 0)
                        {
                            MaintainanceTaxID = lstMaintainanceTaxAmount[0].TaxID;
                            MaintainanceTaxType = lstMaintainanceTaxAmount[0].TaxType;
                            MaintainanceTaxPercentage = Convert.ToDecimal(lstMaintainanceTaxAmount[0].TaxPercentage);
                            dcmMaintainanceTaxAmount = Math.Ceiling(lstMaintainanceTaxAmount[0].TaxAmount);
                        }
                        List<GenerateShopXMLDetails> lstTaxAmount = GetTaxAmount(dcmPaymntAmount, (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
                        if (lstTaxAmount.Count > 0)
                        {
                            TaxID = lstTaxAmount[0].TaxID;
                            TaxType = lstTaxAmount[0].TaxType;
                            TaxPercentage = Convert.ToDecimal(lstTaxAmount[0].TaxPercentage);
                            dcmTaxAmount = Math.Ceiling(lstTaxAmount[0].TaxAmount);
                        }
                        dcmTotalPymntAmonut = Math.Ceiling(Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmMaintainanceAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmMaintainanceTaxAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmCorporationAmount).ToString("0.00")));
                    }
                    else
                    {
                        DateDifference(dtmFrstPaymntDt, dtmLastPaymntDt);
                        dcmAnnulLicnseFeeAmount = dcmRentAmount;//Convert.ToDecimal(txtAmount.Text.Trim());
                        //////////////////////////////////////////////////////////////////////////////////////////////////////

                        //int intCalculateYr;
                        if (year >= 1 && month > 0)
                        {

                        }
                        else if (year > 1 && month == 0)
                        {
                            year = year - 1;
                        }
                        else
                        {
                            year = 0;
                        }


                        ////////////////////////////////////////////////////////////////////////////////////////////////////////
                        Decimal dcmAnulLcnsFeeWithIncremntAmount;
                        for (int inttialYrDiff = 1; inttialYrDiff <= year; inttialYrDiff++)
                        {
                            dcmAnulLcnsFeeWithIncremntAmount = (((dcmAnnulLicnseFeeAmount) * (Convert.ToDecimal(txtAnualIncremnt.Text.Trim()))) / Convert.ToDecimal(100.00));
                            dcmAnnulLicnseFeeAmount = dcmAnnulLicnseFeeAmount + dcmAnulLcnsFeeWithIncremntAmount;
                        }
                        dcmPaymntAmount = Math.Ceiling(dcmAnnulLicnseFeeAmount / Convert.ToDecimal(intTotNoOfYrWisePymnt));
                        dcmMaintainanceAmount = Math.Ceiling(dcmMaintainanceAmount / Convert.ToDecimal(intTotNoOfYrWisePymnt));
                        dcmCorporationAmount = Math.Ceiling(dcmCorporationAmount / Convert.ToDecimal(intTotNoOfYrWisePymnt));
                        List<GenerateShopXMLDetails> lstMaintainanceTaxAmount = GetTaxAmount(dcmMaintainanceAmount, (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
                        if (lstMaintainanceTaxAmount.Count > 0)
                        {
                            MaintainanceTaxID = lstMaintainanceTaxAmount[0].TaxID;
                            MaintainanceTaxType = lstMaintainanceTaxAmount[0].TaxType;
                            MaintainanceTaxPercentage = Convert.ToDecimal(lstMaintainanceTaxAmount[0].TaxPercentage);
                            dcmMaintainanceTaxAmount = Math.Ceiling(lstMaintainanceTaxAmount[0].TaxAmount);
                        }
                        List<GenerateShopXMLDetails> lstTaxAmount = GetTaxAmount(dcmPaymntAmount, (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
                        if (lstTaxAmount.Count > 0)
                        {
                            TaxID = lstTaxAmount[0].TaxID;
                            TaxType = lstTaxAmount[0].TaxType;
                            TaxPercentage = Convert.ToDecimal(lstTaxAmount[0].TaxPercentage);
                            dcmTaxAmount = Math.Ceiling(lstTaxAmount[0].TaxAmount);
                        }
                        dcmTotalPymntAmonut = Math.Ceiling(Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmMaintainanceAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmMaintainanceTaxAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmCorporationAmount).ToString("0.00")));
                    }

                    objGnrtShopXML = new GenerateShopXMLDetails();
                    objGnrtShopXML.PaymentOn = (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy");//dtmLastPaymntDt.ToString("dd-MMM-yyyy");
                    objGnrtShopXML.Amount = Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00"));
                    objGnrtShopXML.TaxID = TaxID;
                    objGnrtShopXML.TaxType = TaxType;
                    objGnrtShopXML.TaxPercentage = TaxPercentage;
                    objGnrtShopXML.TaxAmount = Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00"));
                    objGnrtShopXML.MaintainanceAmount = Convert.ToDecimal(Math.Ceiling(dcmMaintainanceAmount).ToString("0.00"));
                    objGnrtShopXML.MaintainanceTaxID = MaintainanceTaxID;
                    objGnrtShopXML.MaintainanceTaxType = MaintainanceTaxType;
                    objGnrtShopXML.MaintainanceTaxPercentage = MaintainanceTaxPercentage;
                    objGnrtShopXML.MaintainanceTaxAmount = Convert.ToDecimal(Math.Ceiling(dcmMaintainanceTaxAmount).ToString("0.00"));
                    objGnrtShopXML.CorporationTaxAmount = Convert.ToDecimal(dcmCorporationAmount.ToString("0.00"));
                    objGnrtShopXML.ToalAmount = dcmTotalPymntAmonut;
                    objGnrtShopXMLDtls.Add(objGnrtShopXML);
                    dtmActualLastPaymntDt = dtmLastPaymntDt;
                }

                DateDifference(dtmFinalPaymntDt, dtmLastPaymntDt);
                if (month < intFrqncySlot && month != 0)
                {
                    DateDifference(dtmActualLastPaymntDt, dtmFinalPaymntDt);
                    int intMonthDiff = month;
                    dcmPaymntAmount = 0;
                    dcmAnnulLicnseFeeAmount = dcmRentAmount;//Convert.ToDecimal(txtAmount.Text.Trim());
                    for (int inttialMonDiff = 1; inttialMonDiff <= intMonthDiff; inttialMonDiff++)
                    {
                        dcmAnnulLicnseFeeAmount = dcmRentAmount;//Convert.ToDecimal(txtAmount.Text.Trim());
                        dtmActualLastPaymntDt = dtmActualLastPaymntDt.AddMonths(1);
                        DateDifference(dtmFrstPaymntDt, dtmActualLastPaymntDt);
                        Decimal dcmAnulLcnsFeeWithIncremntAmount;
                        //////////////////////////////////////////////////////////////////////////////////////////////////////

                        //int intCalculateYr;
                        if (year >= 1 && month > 0)
                        {

                        }
                        else if (year > 1 && month == 0)
                        {
                            year = year - 1;
                        }
                        else
                        {
                            year = 0;
                        }


                        ////////////////////////////////////////////////////////////////////////////////////////////////////////
                        for (int inttialYrDiff = 1; inttialYrDiff <= year; inttialYrDiff++)
                        {
                            dcmAnulLcnsFeeWithIncremntAmount = (((dcmAnnulLicnseFeeAmount) * (Convert.ToDecimal(txtAnualIncremnt.Text.Trim()))) / Convert.ToDecimal(100));
                            dcmAnnulLicnseFeeAmount = dcmAnnulLicnseFeeAmount + dcmAnulLcnsFeeWithIncremntAmount;
                        }

                        dcmPaymntAmount = Math.Ceiling(dcmPaymntAmount + (dcmAnnulLicnseFeeAmount / Convert.ToDecimal(12)));
                        dcmMaintainanceAmount = Math.Ceiling(dcmMaintainanceAmount / Convert.ToDecimal(12));
                        dcmCorporationAmount = Math.Ceiling(dcmCorporationAmount / Convert.ToDecimal(12));
                       
                    }
                    List<GenerateShopXMLDetails> lstMaintainanceTaxAmount = GetTaxAmount(dcmMaintainanceAmount, (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
                    if (lstMaintainanceTaxAmount.Count > 0)
                    {
                        MaintainanceTaxID = lstMaintainanceTaxAmount[0].TaxID;
                        MaintainanceTaxType = lstMaintainanceTaxAmount[0].TaxType;
                        MaintainanceTaxPercentage = Convert.ToDecimal(lstMaintainanceTaxAmount[0].TaxPercentage);
                        dcmMaintainanceTaxAmount = Math.Ceiling(lstMaintainanceTaxAmount[0].TaxAmount);
                    }
                    List<GenerateShopXMLDetails> lstTaxAmount = GetTaxAmount(dcmPaymntAmount, (dtmLastPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy"));
                    if (lstTaxAmount.Count > 0)
                    {
                        TaxID = lstTaxAmount[0].TaxID;
                        TaxType = lstTaxAmount[0].TaxType;
                        TaxPercentage = Convert.ToDecimal(lstTaxAmount[0].TaxPercentage);
                        dcmTaxAmount = Math.Ceiling(lstTaxAmount[0].TaxAmount);
                    }
                    dcmTotalPymntAmonut = Math.Ceiling(Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmMaintainanceAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmMaintainanceTaxAmount).ToString("0.00")) + Convert.ToDecimal(Math.Ceiling(dcmCorporationAmount).ToString("0.00")));//Convert.ToDecimal(dcmPaymntAmount.ToString("0.00")) + Convert.ToDecimal(dcmTaxAmount.ToString("0.00"));
                    objGnrtShopXML = new GenerateShopXMLDetails();
                    objGnrtShopXML.PaymentOn = (dtmFinalPaymntDt.AddDays(-1)).ToString("dd-MMM-yyyy");//dtmFinalPaymntDt.ToString("dd-MMM-yyyy");
                    objGnrtShopXML.Amount = Convert.ToDecimal(Math.Ceiling(dcmPaymntAmount).ToString("0.00"));
                    objGnrtShopXML.TaxID = TaxID;
                    objGnrtShopXML.TaxType = TaxType;
                    objGnrtShopXML.TaxPercentage = TaxPercentage;
                    objGnrtShopXML.TaxAmount = Convert.ToDecimal(Math.Ceiling(dcmTaxAmount).ToString("0.00"));
                    objGnrtShopXML.MaintainanceAmount = Convert.ToDecimal(Math.Ceiling(dcmMaintainanceAmount).ToString("0.00"));
                    objGnrtShopXML.MaintainanceTaxID = MaintainanceTaxID;
                    objGnrtShopXML.MaintainanceTaxType = MaintainanceTaxType;
                    objGnrtShopXML.MaintainanceTaxPercentage = MaintainanceTaxPercentage;
                    objGnrtShopXML.MaintainanceTaxAmount = Convert.ToDecimal(Math.Ceiling(dcmMaintainanceTaxAmount).ToString("0.00"));
                    objGnrtShopXML.CorporationTaxAmount = Convert.ToDecimal(dcmCorporationAmount.ToString("0.00"));
                    objGnrtShopXML.ToalAmount = dcmTotalPymntAmonut;
                    objGnrtShopXMLDtls.Add(objGnrtShopXML);

                }
                FillGridView(objGnrtShopXMLDtls);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region "Fill Payemnt Schedule GridView"
        private void FillGridView(List<GenerateShopXMLDetails> objDetails)
        {
            try
            {
                grdPymntScheduleDtls.DataSource = objDetails;
                grdPymntScheduleDtls.DataBind();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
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
        #region "Draft Button Click Event"
        protected void btnDraft_Click(object sender, EventArgs e)
        {
            if (SvrSdValidation() == "1")
            {
                objLeasPymntPrpty = new ShopPaymentConfig();
                try
                {
                    ConfigPaymentSchedule();
                    objLeasPymntPrpty.DraftStatus = 1;// For saved in Draft
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngShopPaymentConfig(objLeasPymntPrpty);
                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    //if ((strMsg == "4") || (strMsg == "553") || (strMsg == "554") || (strMsg == "555"))
                    if ((strMsg == "557") || (strMsg == "553"))
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                    }
                    else if (strMsg == "1")
                    {

                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddConfigShopPayment.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else if (strMsg == "2")
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewConfigShopPayment.aspx?PymntConfigId=" +Server.UrlDecode( Request.QueryString["PymntConfigId"].ToString()) + "&ddlScmplxVal=" +Server.UrlDecode( Request.QueryString["ddlScmplxVal"].ToString() )+ "&ddlShpVal=" +Server.UrlDecode( Request.QueryString["ddlShpVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else
                    {
                        if (Request.QueryString["PymntConfigId"] != null)
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewConfigShopPayment.aspx?PymntConfigId=" +Server.UrlDecode( Request.QueryString["PymntConfigId"].ToString()) + "&ddlScmplxVal=" + Server.UrlDecode(Request.QueryString["ddlScmplxVal"].ToString()) + "&ddlShpVal=" +Server.UrlDecode( Request.QueryString["ddlShpVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddConfigShopPayment.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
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
                objLeasPymntPrpty = new ShopPaymentConfig();
                try
                {
                    ConfigPaymentSchedule();
                    objLeasPymntPrpty.DraftStatus = 2;// For not save in Draft
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngShopPaymentConfig(objLeasPymntPrpty);
                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    //if ((strMsg == "4") || (strMsg == "553") || (strMsg == "554") || (strMsg == "555"))
                    if ((strMsg == "557") || (strMsg == "553"))
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                    }
                    else if (strMsg == "1")
                    {

                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddConfigShopPayment.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else if (strMsg == "2")
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewConfigShopPayment.aspx?PymntConfigId=" +Server.UrlDecode( Request.QueryString["PymntConfigId"].ToString()) + "&ddlScmplxVal=" + Server.UrlDecode(Request.QueryString["ddlScmplxVal"].ToString()) + "&ddlShpVal=" + Server.UrlDecode(Request.QueryString["ddlShpVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else
                    {
                        if (Request.QueryString["PymntConfigId"] != null)
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewConfigShopPayment.aspx?PymntConfigId=" +Server.UrlDecode( Request.QueryString["PymntConfigId"].ToString()) + "&ddlScmplxVal=" + Server.UrlDecode(Request.QueryString["ddlScmplxVal"].ToString()) + "&ddlShpVal=" + Server.UrlDecode(Request.QueryString["ddlShpVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddConfigShopPayment.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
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
                Response.Redirect("ViewConfigShopPayment.aspx?PymntConfigId=" + Server.UrlDecode(Request.QueryString["PymntConfigId"].ToString()) + "&ddlScmplxVal=" + Server.UrlDecode(Request.QueryString["ddlScmplxVal"].ToString()) + "&ddlShpVal=" + Server.UrlDecode(Request.QueryString["ddlShpVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
            }
            else
            {
                Response.Redirect("AddConfigShopPayment.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
            }
        }
        #endregion
        #region "Check Changed Event of modify Payment schedule"
        protected void ChkModifySts_CheckedChanged(object sender, EventArgs e)
        {
            EnableDisableControl();
        }
        #endregion
        #region "Function for Enable/Disable Controls"
        protected void EnableDisableControl()
        {
            if (ChkModifySts.Checked)
            {


                ddlShopingComplx.Enabled = true;
                ddlShop.Enabled = true;
                ddlShopOwner.Enabled = true;
                txtAgrmntFromDate.Enabled = true;
                //txtAgrmntToDate.Enabled = true;
                txtTotalArea.Enabled = true;
                txtRntPerSqrFt.Enabled = true;
                //txtAmount.Enabled = true;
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
                divPymntSdulDtls.Visible = false;
                ChkModifySts.Checked = false;

            }
            else
            {
                ddlShopingComplx.Enabled = false;
                ddlShop.Enabled = false;
                ddlShopOwner.Enabled = false;
                txtAgrmntFromDate.Enabled = false;
                //txtAgrmntToDate.Enabled = false;
                txtTotalArea.Enabled = false;
                txtRntPerSqrFt.Enabled = false;
                //txtAmount.Enabled = false;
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
                divPymntSdulDtls.Visible = true;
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
                    objLeasPymntPrpty.PaymentConfigId = Convert.ToInt32(Request.QueryString["PymntConfigId"].ToString());
                }
                else
                {
                    objLeasPymntPrpty.Action = "A";
                    objLeasPymntPrpty.PaymentConfigId = 0;
                }
                objLeasPymntPrpty.ShoppingComplexId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                objLeasPymntPrpty.ShopId = Convert.ToInt32(ddlShop.SelectedValue);
                objLeasPymntPrpty.ShopOwnerShipId = Convert.ToInt32(ddlShopOwner.SelectedValue);
                objLeasPymntPrpty.ShopArea = Convert.ToDecimal(txtTotalArea.Text.Trim());
                objLeasPymntPrpty.RentPerSqrFeet = Convert.ToDecimal(txtRntPerSqrFt.Text.Trim());
                objLeasPymntPrpty.ShopRent = Convert.ToDecimal((Math.Ceiling((Convert.ToDecimal(txtTotalArea.Text.Trim())) * (Convert.ToDecimal(txtRntPerSqrFt.Text.Trim())))).ToString("0.00"));
                objLeasPymntPrpty.AgreementFrom = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
                objLeasPymntPrpty.AgreementTo = Convert.ToDateTime(txtAgrmntToDate.Text.Trim());
                objLeasPymntPrpty.AllotmentForYear = Convert.ToInt32(ddlAlotForYr.SelectedValue);
                objLeasPymntPrpty.AllotmentForMonth = Convert.ToInt32(ddlAlotForMonth.SelectedValue);
                objLeasPymntPrpty.FrequencyOfPayment = Convert.ToInt32(rdbFrqOfPymnt.SelectedValue);
                objLeasPymntPrpty.LatePaymentInterestType = Convert.ToInt32(ddlLatePymntIntrst.SelectedValue);
                objLeasPymntPrpty.MaintainanceCharges = Convert.ToDecimal(txtMaintenance.Text);
                objLeasPymntPrpty.CorporationTaxCharges = Convert.ToDecimal(txtCorporationTax.Text);
                if (objLeasPymntPrpty.LatePaymentInterestType == 0)
                {
                    objLeasPymntPrpty.LatePaymentInterestPrcnt = 0;
                }
                else
                {
                    objLeasPymntPrpty.LatePaymentInterestPrcnt = Convert.ToDecimal(txtLatePymntIntrst.Text.Trim());
                }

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
                objLeasPymntPrpty.ShopIds = CommonHelper.SerializeToXMLString(ConvertToList());
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region "Convert To List function"
        private List<GenerateShopXMLDetails> ConvertToList()
        {
            foreach (GridViewRow rw in grdPymntScheduleDtls.Rows)
            {
                HiddenField hdnTaxID = (HiddenField)rw.FindControl("hdnTaxID");
                HiddenField hdnTaxPercentage = (HiddenField)rw.FindControl("hdnTaxPercentage");
                HiddenField hdnMaintainanceTaxID = (HiddenField)rw.FindControl("hdnMaintainanceTaxID");
                HiddenField hdnMaintainanceTaxType = (HiddenField)rw.FindControl("hdnMaintainanceTaxType");
                HiddenField hdnMaintainanceTaxPercentage = (HiddenField)rw.FindControl("hdnMaintainanceTaxPercentage");
                objGnrtShopXML = new GenerateShopXMLDetails();
                //objGnrtXML.DetailsId = Convert.ToInt32(grdLeaseLcnseDtls.DataKeys[rw.RowIndex].Values[0].ToString());
                objGnrtShopXML.PaymentDate = Convert.ToDateTime(rw.Cells[1].Text.Trim());
                objGnrtShopXML.Amount = Convert.ToDecimal(rw.Cells[2].Text.Trim());
                objGnrtShopXML.TaxID = Convert.ToInt32(hdnTaxID.Value);
                objGnrtShopXML.TaxPercentage = Convert.ToDecimal(hdnTaxPercentage.Value);
                objGnrtShopXML.TaxType = rw.Cells[3].Text.Trim();
                objGnrtShopXML.TaxAmount = Convert.ToDecimal(rw.Cells[4].Text.Trim());
                objGnrtShopXML.MaintainanceAmount = Convert.ToDecimal(rw.Cells[5].Text.Trim());
                objGnrtShopXML.MaintainanceTaxID = Convert.ToInt32(hdnMaintainanceTaxID.Value);
                objGnrtShopXML.MaintainanceTaxPercentage = Convert.ToDecimal(hdnMaintainanceTaxPercentage.Value);
                objGnrtShopXML.MaintainanceTaxType = hdnMaintainanceTaxType.Value;
                objGnrtShopXML.MaintainanceTaxAmount = Convert.ToDecimal(rw.Cells[6].Text.Trim());
                objGnrtShopXML.CorporationTaxAmount = Convert.ToDecimal(rw.Cells[7].Text.Trim());
                objGnrtShopXML.ToalAmount = Convert.ToDecimal(rw.Cells[8].Text.Trim());
                objGnrtShopXMLDtls.Add(objGnrtShopXML);

            }
            return objGnrtShopXMLDtls;
        }
        #endregion
        #region "GetPayment Schedule Details"
        protected void GetPaymentScheduleDetails(int intConfigId)
        {
            List<ClsShopPropertyDtls> objLst = new List<ClsShopPropertyDtls>();
            try
            {
                objLeasPymntPrpty.Action = "P";
                objLeasPymntPrpty.PaymentConfigId = intConfigId;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopPaymentConfigDtls(objLeasPymntPrpty);
                }
                if (objLst.Count != 0)
                {
                    ddlShopingComplx.ClearSelection();
                    if (ddlShopingComplx.Items.FindByValue(objLst[0].ConfigDtls[0].ShoppingComplexId.ToString()) == null)
                    {
                        ddlShopingComplx.SelectedValue = "0";
                    }
                    else
                    {
                        ddlShopingComplx.Items.FindByValue(objLst[0].ConfigDtls[0].ShoppingComplexId.ToString()).Selected = true;
                    }
                    ddlShopingComplx_SelectedIndexChanged(ddlShopingComplx, null);
                    ddlShop.ClearSelection();
                    if (ddlShop.Items.FindByValue(objLst[0].ConfigDtls[0].ShopId.ToString()) == null)
                    {
                        ddlShop.SelectedValue = "0";
                    }
                    else
                    {
                        ddlShop.Items.FindByValue(objLst[0].ConfigDtls[0].ShopId.ToString()).Selected = true;
                    }
                    ddlShop_SelectedIndexChanged(ddlShop,null);
                    ddlShopOwner.ClearSelection();
                    if (ddlShopOwner.Items.FindByValue(objLst[0].ConfigDtls[0].ShopOwnerShipId.ToString()) == null)
                    {
                        ddlShopOwner.SelectedValue = "0";
                    }
                    else
                    {
                        ddlShopOwner.Items.FindByValue(objLst[0].ConfigDtls[0].ShopOwnerShipId.ToString()).Selected = true;
                    }
                    txtRntPerSqrFt.Text = objLst[0].ConfigDtls[0].RentPerSqrFeet.ToString();
                    txtAgrmntFromDate.Text = objLst[0].ConfigDtls[0].AgreementFromDate;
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
                    txtAgrmntToDate.Text = objLst[0].ConfigDtls[0].AgreementToDate;
                    txtMaintenance.Text = objLst[0].ConfigDtls[0].MaintainanceCharges.ToString();
                    txtCorporationTax.Text = objLst[0].ConfigDtls[0].CorporationTaxCharges.ToString();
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
        #region "Fill Service Tax Value"
        protected void txtAgrmntFromDate_TextChanged(object sender, EventArgs e)
        {
            List<ClsShopPropertyDtls> objLst = new List<ClsShopPropertyDtls>();
            try
            {

                if (ddlShopingComplx.SelectedValue == "0")
                {
                    txtAgrmntFromDate.Text = "";
                    //txtSrvcTax.Text = "";
                    ddlShopingComplx.Focus();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('Please select Shopping Complex');", true);
                }
                else if (txtAgrmntFromDate.Text == "")
                {
                    //txtSrvcTax.Text = "";
                    txtAgrmntFromDate.Focus();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('Please select Agreement From');", true);
                }
                //else
                //{
                //    objLeasPymntPrpty.Action = "VS";
                //    objLeasPymntPrpty.ShoppingComplexId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                //    objLeasPymntPrpty.AgreementFrom = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
                //    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                //    {
                //        objLst = proxy.ViewShopPaymentConfigDtls(objLeasPymntPrpty);
                //    }
                //    if (objLst.Count != 0)
                //    {
                //        txtSrvcTax.Text = objLst[0].ConfigDtls[0].ServiceTax.ToString();
                //    }
                //    else
                //    {
                //        txtSrvcTax.Text = "";
                //    }

                //}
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
        #endregion
        #region "Configuration Related Information"
        protected void ConfigInfo(int intProprtyId,int intShpId)
        {
            ShoppingComplex objShpCmplx = new ShoppingComplex();
            List<ShoppingComplex> objShpLst = new List<ShoppingComplex>();
            try
            {
                objShpCmplx.Action = "CI";
                if (Request.QueryString["PymntConfigId"] != null)
                {
                    objShpCmplx.ShopOwnerShipId = Convert.ToInt32(Request.QueryString["PymntConfigId"]);
                }
                objShpCmplx.ShoppingComplexId = intProprtyId;
                objShpCmplx.ShopId = intShpId;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objShpLst = proxy.ViewShopDtls(objShpCmplx);
                }
                if (objShpLst.Count != 0)
                {
                    divInfo.Visible = true;
                    divInfoDtls.InnerHtml = "";
                    string strInfoDetails = "";//" <div class='dashboardTable'>";


                    strInfoDetails = strInfoDetails + "<table width='100%' border='0' cellspacing='0' cellpadding='3' class='table-striped'>";
                    strInfoDetails = strInfoDetails + "<tbody>";
                    strInfoDetails = strInfoDetails + "<tr><th width='80'>Recent Agreement Details</th></tr>";

                    for (int i = 0; i < objShpLst.Count; i++)
                    {
                        strInfoDetails = strInfoDetails + "<tr><td height='32px'>" + objShpLst[i].ShoppingComplexName + "</td></tr>";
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
                objShpLst = null;
                objShpCmplx = null;
            }
        }
        #endregion
        #region "Function for Serverside validation"
        public string SvrSdValidation()
        {
            try
            {
                strMsg = CommonHelper.Validatedropdown(ddlShopingComplx, "Shopping Complex");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.Validatedropdown(ddlShop, "Shop No.");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.Validatedropdown(ddlShopOwner, "Shop Owner");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.CheckDate(txtAgrmntFromDate, "Agreement From");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtTotalArea, "Area (in Square Feet)", 10);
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
                strMsg = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtRntPerSqrFt, "Rent (Per 1 Square Feet)", 7);
                if (strMsg != "PASS")
                {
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
        protected List<GenerateShopXMLDetails> GetTaxAmount(decimal Amount, string date)
        {
            ShopPaymentConfig objTax = new ShopPaymentConfig();
            List<GenerateShopXMLDetails> lstTax = new List<GenerateShopXMLDetails>();
            try
            {
                objTax.Action = "TA";
                objTax.PaymentConfigId = 3;
                objTax.ShopId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                objTax.ShopRent = Amount;
                objTax.AgreementFromDate = date;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstTax = proxy.GetShopTaxValue(objTax);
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
    }
