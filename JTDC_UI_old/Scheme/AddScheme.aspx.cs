#region Page Info
//**********************************************************************************************
// File Name             : AddScheme.aspx
// Description           : This page Add the scheme 
// Created by            :  Swapan Banerjee
// Created on            :  19-May-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_SM_SCHEME_ADD,USP_JTDC_SM_SCHEME_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SchemeMonitor;
using CommonService;
using System.ServiceModel;

public partial class SchemeMonitoring_AddScheme : System.Web.UI.Page
{
    string strMsg = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddDistrict.Focus();
            GetState();
            GetDistrict();
            txtSanctionDate.Attributes.Add("readonly", "true");
            txtStartDate.Attributes.Add("readonly", "true");
            txtEndDate.Attributes.Add("readonly", "true");
            txtExtendEndDate.Attributes.Add("readonly", "true");
            if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
            {
                GetData();
                GetBank();
                ButtonText();
            }
        }
    }
    private void GetState()
    {
        List<SchemeE> liState = null;
        SchemeE enState = null;
        try
        {
            enState = new SchemeE();
            enState.Action = "S";
            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liState = proxySM.ViewScheme(enState);
            }
            ddState.DataSource = liState;
            ddState.DataTextField = "State";
            ddState.DataValueField = "StateID";
            ddState.DataBind();
            ddState.Items.Insert(0, new ListItem("-- Select --", "0"));
            ddState.SelectedValue = "34";
            ddState.Enabled = false;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error')", true);
           
        }
        finally
        {
            enState = null;
            liState = null;
        }
    }
    private void GetBank()
    {
        List<SchemeE> liDis = null;
        SchemeE enDis = null;
        try
        {
            enDis = new SchemeE();
            enDis.Action = "BD";

            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liDis = proxySM.ViewScheme(enDis);
            }
            ddlBankName.DataSource = liDis;
            ddlBankName.DataTextField = "BankName";
            ddlBankName.DataValueField = "BankId";
            ddlBankName.DataBind();
            ddlBankName.Items.Insert(0, new ListItem("-- Select --", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error')", true);

        }
        finally
        {
            liDis = null;
            enDis = null;
        }
    }

    private void GetDistrict()
    {
        List<SchemeE> liDis = null;
        SchemeE enDis = null;
        try
        {
            enDis = new SchemeE();
            enDis.Action = "D";

            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liDis = proxySM.ViewScheme(enDis);
            }
            ddDistrict.DataSource = liDis;
            ddDistrict.DataTextField = "District";
            ddDistrict.DataValueField = "DistrictID";
            ddDistrict.DataBind();
            ddDistrict.Items.Insert(0, new ListItem("-- Select --", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error')", true);
           
        }
        finally
        {
            liDis = null;
            enDis = null;
        }
    }
    private void GetLocation()
    {
        List<SchemeE> liLoc = null;
        SchemeE enLoc = null;
        try
        {
            enLoc = new SchemeE();
            enLoc.Action = "L";
            enLoc.DistrictID = Convert.ToInt32(ddDistrict.SelectedValue);
            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liLoc = proxySM.ViewScheme(enLoc);
            }
            ddLocation.DataSource = liLoc;
            ddLocation.DataTextField = "Location";
            ddLocation.DataValueField = "LocationID";
            ddLocation.DataBind();
            ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error in Location')", true);
        }
        finally
        {
            liLoc = null;
            enLoc = null;
        }
    }
    #region "Function for Serverside validation"
    public string SvrSdValidation()
    {
        try
        {
            strMsg = CommonHelper.Validatedropdown(ddState, "State ");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.Validatedropdown(ddDistrict, "District ");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.Validatedropdown(ddLocation, "Location ");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address ", 500);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtSchemeName, "Scheme Name  ",100);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidDateCurrentdate(txtSanctionDate, "Sanction Date ");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            if (txtSasnctionAmount.Text == string.Empty)
            {
                txtSasnctionAmount.Focus();
                return "Sanction Amount. can not be left blank ";
            }
            if (txtSasnctionAmount.Text == "0.00")
            {
                txtSasnctionAmount.Focus();
                return "Sanction Amount. can not be left 0.00 ";
            }
            strMsg = CommonHelper.ValidateTextbox_NonMandatory_Decimal(txtSasnctionAmount, "Sanction Amount.", 12);
            if (strMsg != "PASS")
            {
                return strMsg;
            }

            strMsg = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtWODetails, "Work Order Details ", 100);
            if (strMsg != "PASS")
            {
                return strMsg;
            }

            strMsg = CommonHelper.ValidDateCurrentdate(txtStartDate, "Start Date ");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            if (txtEndDate.Text.Trim() == string.Empty)
            {
                txtEndDate.Focus();
                return   "Please enter End Date";
            }
            strMsg = CommonHelper.DateDifferenceValidator(txtStartDate,txtEndDate,"End date");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtConstrucionArea, "Construction Area ", 10);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtDescription, "Description  ", 500);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtConsPeriod, "Construction Period ", 3);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
           
            strMsg = CommonHelper.ValidateTextbox_NonMandatory_AlphaNumeric(txtContractorName, "Contractor Name  ", 100);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidateMobile(txtMobileNo, "Mobile No   ","No");
            if (strMsg != "PASS")
            {
                return strMsg;
            }
           
            strMsg = CommonHelper.ValidateTextbox_NonMandatory_AlphaNumeric(txtContractorAddress , "Address   ", 500);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            strMsg = CommonHelper.ValidateTextbox_NonMandatory_AlphaNumeric(txtLicenseNo, "License No   ", 100);
            if (strMsg != "PASS")
            {
                return strMsg;
            }
            return "1";
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
   
    /// <summary>
    /// Add Scheme
    /// </summary>
    private void AddScheme()
    {
        
        SchemeE enSchm = null;
       
       
        int intOut = 0;
        try
        {
            enSchm = new SchemeE();
            if (SvrSdValidation() == "1")
            {
                if (hdnId.Value == "0")
                {
                    enSchm.Action = "A";
                    enSchm.StateID = Convert.ToInt32(ddState.SelectedValue);
                    enSchm.DistrictID = Convert.ToInt32(ddDistrict.SelectedValue);
                    enSchm.LocationID = Convert.ToInt32(ddLocation.SelectedValue);
                    enSchm.Address = txtAddress.Text.Trim();
                    enSchm.SchmName = txtSchemeName.Text.Trim();
                    enSchm.SanctionDate = txtSanctionDate.Text.Trim();
                    enSchm.SanctionAmount = Convert.ToDecimal(txtSasnctionAmount.Text.Trim());
                    enSchm.ConsArea = Convert.ToDecimal(txtConstrucionArea.Text.Trim());
                    enSchm.ConsPeriod = Convert.ToInt32(txtConsPeriod.Text);
                    enSchm.StartDate = txtStartDate.Text.Trim();
                    enSchm.EndDate = txtEndDate.Text.Trim();
                    enSchm.Description = txtDescription.Text.Trim();
                    enSchm.ContractorName = txtContractorName.Text.Trim();
                    enSchm.MobileNo = txtMobileNo.Text.Trim();
                    enSchm.PhoneNo = txtPhoneNo.Text.Trim();
                    enSchm.ConstructorAddress = txtContractorAddress.Text.Trim();
                    enSchm.LicenseNo = txtLicenseNo.Text.Trim();
                    enSchm.WorkOrderNo = txtWODetails.Text.Trim();
                    enSchm.PanNo = txtPanNo.Text.Trim();
                    enSchm.ServiceTaxNo = txtServiceTaxNo.Text.Trim();
                    enSchm.TinNo = txtTinNo.Text.Trim();
                    enSchm.AgencyName = txtAgencyName.Text.Trim();
                    enSchm.SanctionOrderNo = txtSanctionOrderNo.Text.Trim();
                    enSchm.AccountNo = txtAccountNo.Text.Trim();
                    enSchm.BankId = int.Parse(ddlBankName.SelectedValue);
                    enSchm.Branch = txtBranch.Text.Trim();
                    enSchm.IFSCCode = txtIFSCCode.Text.Trim();
                    if (txtExtendEndDate.Text.Trim() == "")
                    {
                        enSchm.ExtendDate = txtEndDate.Text.Trim();

                    }
                    else
                    {
                        enSchm.ExtendDate = txtExtendEndDate.Text.Trim();
                    }
                    enSchm.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
                    {
                        strMsg = proxySM.AddScheme(enSchm);

                    }
                    if (int.TryParse(strMsg, out intOut))
                    {
                        strMsg = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    }

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg + "');window.location='AddScheme.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                else
                {
                    enSchm.Action = "U";
                    enSchm.SchmMastId = Convert.ToInt32(hdnId.Value);
                    enSchm.StateID = Convert.ToInt32(ddState.SelectedValue);
                    enSchm.DistrictID = Convert.ToInt32(ddDistrict.SelectedValue);
                    enSchm.LocationID = Convert.ToInt32(ddLocation.SelectedValue);
                    enSchm.Address = txtAddress.Text.Trim();
                    enSchm.SchmName = txtSchemeName.Text.Trim();
                    enSchm.SanctionDate = txtSanctionDate.Text.Trim();
                    enSchm.SanctionAmount = Convert.ToDecimal(txtSasnctionAmount.Text.Trim());
                    enSchm.ConsArea = Convert.ToDecimal(txtConstrucionArea.Text.Trim());
                    enSchm.ConsPeriod = Convert.ToInt32(txtConsPeriod.Text);
                    enSchm.StartDate = txtStartDate.Text.Trim();
                    enSchm.EndDate = txtEndDate.Text.Trim();
                    enSchm.Description = txtDescription.Text.Trim();
                    enSchm.ContractorName = txtContractorName.Text.Trim();
                    enSchm.MobileNo = txtMobileNo.Text.Trim();
                    enSchm.PhoneNo = txtPhoneNo.Text.Trim();
                    enSchm.ConstructorAddress = txtContractorAddress.Text.Trim();
                    enSchm.LicenseNo = txtLicenseNo.Text.Trim();
                    enSchm.WorkOrderNo = txtWODetails.Text.Trim();
                    enSchm.PanNo = txtPanNo.Text.Trim();
                    enSchm.ServiceTaxNo = txtServiceTaxNo.Text.Trim();
                    enSchm.TinNo = txtTinNo.Text.Trim();
                    enSchm.AgencyName = txtAgencyName.Text.Trim();
                    enSchm.SanctionOrderNo = txtSanctionOrderNo.Text.Trim();
                    enSchm.AccountNo = txtAccountNo.Text.Trim();
                    enSchm.BankId = int.Parse(ddlBankName.SelectedValue);
                    enSchm.Branch = txtBranch.Text.Trim();
                    enSchm.IFSCCode = txtIFSCCode.Text.Trim();
                    enSchm.ExtendDate = txtExtendEndDate.Text.Trim();
                    enSchm.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
                    {
                        strMsg = proxySM.AddScheme(enSchm);

                    }
                    if (int.TryParse(strMsg, out intOut))
                    {
                        strMsg = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    }

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg + "');window.location='ViewScheme.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
            }
            else
            {
                strMsg = SvrSdValidation();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
            }
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Excception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enSchm = null;
          
        }
    }
    private void ButtonText()
    {

        if (hdnId.Value == "0")
        {

            btnSubmit.Text = "Submit";
            btnReset.Text = "Reset";


        }
        else
        {
            btnSubmit.Text = "Update";
            btnReset.Text = "Cancel";
        }
    }
    private void GetData()
    {
        SchemeE enSM = new SchemeE();
        List<SchemeE> liSM = new List<SchemeE>();
        try
        {

            enSM.Action = "V";
            enSM.SchmMastId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["SId"]));
            enSM.PageNo = 1;
            enSM.PageSize = 10;

            using (SchemeMonitorBLLClient proxyItem = new SchemeMonitorBLLClient())
            {
                liSM = proxyItem.ViewScheme(enSM);

            }
            if (liSM.Count > 0)
            {

                hdnId.Value = liSM[0].SchmMastId.ToString();
                ddState.SelectedValue = liSM[0].StateID.ToString();
                ddDistrict.SelectedValue = liSM[0].DistrictID.ToString();
                GetLocation();
                ddLocation.SelectedValue = liSM[0].LocationID.ToString();
                txtAddress.Text = liSM[0].Address.ToString();
                txtSchemeName.Text = liSM[0].SchmName.ToString();
                txtSanctionDate.Text = liSM[0].SanctionDate.ToString();
                txtSasnctionAmount.Text = liSM[0].SanctionAmount.ToString();
                txtWODetails.Text = liSM[0].WorkOrderNo.ToString();
                txtStartDate.Text = liSM[0].StartDate.ToString();
                txtEndDate.Text = liSM[0].EndDate.ToString();
                txtConstrucionArea.Text = liSM[0].ConsArea.ToString();
                txtConsPeriod.Text = liSM[0].ConsPeriod.ToString();
                txtDescription.Text = liSM[0].Description.ToString();
                txtContractorName.Text = liSM[0].ContractorName.ToString();
                txtMobileNo.Text = liSM[0].MobileNo.ToString();
                txtPhoneNo.Text = liSM[0].PhoneNo.ToString();
                txtContractorAddress.Text = liSM[0].ConstructorAddress.ToString();
                txtLicenseNo.Text = liSM[0].LicenseNo.ToString();
                txtPanNo.Text = liSM[0].PanNo;
                txtServiceTaxNo.Text = liSM[0].ServiceTaxNo;
                txtTinNo.Text = liSM[0].TinNo;
                txtAgencyName.Text = liSM[0].AgencyName;
                txtSanctionOrderNo.Text = liSM[0].SanctionOrderNo;
                txtAccountNo.Text = liSM[0].AccountNo;
                ddlBankName.SelectedValue = liSM[0].BankId.ToString();
                txtBranch.Text = liSM[0].Branch;
                txtIFSCCode.Text = liSM[0].IFSCCode;
                txtExtendEndDate.Text = liSM[0].ExtendDate;
                //GetItemSubCat();
                //ddItemSubCategory.SelectedValue = liSM[0].ItemSubCategoryId.ToString();
                //txtItemName.Text = liSM[0].ItemName;



            }

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enSM = null;
            liSM = null;
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddScheme();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (hdnId.Value == "0")
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='AddScheme.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='ViewScheme.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
    }
    protected void ddDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetLocation();
    }
    protected void ddState_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetDistrict();
    }
}