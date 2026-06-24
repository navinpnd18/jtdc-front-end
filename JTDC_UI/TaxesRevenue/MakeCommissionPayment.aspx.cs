#region Page Info
//**********************************************************************************************
// File Name             : MakeCommissionPayment.aspx.cs
// Description           : Make Payment for the Commission Amount
// Created by            : Gaytri Prasad Das
// Created on            : 28-Mar-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_TR_MANAGE_COMMISSION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using TaxRevenue;

public partial class MakeCommissionPayment : System.Web.UI.Page
{
    #region "Declaration"
    string strMsg = string.Empty;
    string message = string.Empty;
    #endregion
    #region "Page Load event"
    protected void Page_Load(object sender, EventArgs e)
    {
        txtPymntDate.Attributes.Add("readonly", "readonly");
        txtPymntDate.Enabled = false;
        if (!IsPostBack)
        {
            FillAuthorityType();
            lblShowText.Text = "Please Select a Authority Type & Authority to view payable Commission  Amount Details ";
            //divViewInvoiceDtls.Visible = false;
            trIssueDt.Visible = false;
            trChqDDNo.Visible = false;
            txtPymntDate.Text = DateTime.Now.ToString("dd-MMM-yyyy"); 
            divPaymentDetails.Visible = false;
        }
    }
    #endregion
    #region "Fill AuthorityTypeDropDown List"
    protected void FillAuthorityType()
    {
        try
        {
            CommonHelper.PopulateList("CE", ddlAuthorityType);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Authority Type DropDown Selected Index Changed Event"
    protected void ddlAuthorityType_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillList objFillLst = new FillList();
        try
        {
            objFillLst.FrstConditionId = Convert.ToInt32(ddlAuthorityType.SelectedValue);
            CommonHelper.PopulateList("CA", ddlAuthority, objFillLst);
            if (ddlAuthorityType.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(ddlAuthorityType, this.GetType(), "Myalert", "alert('Please select Authority Type ');", true);
                ddlAuthorityType.Focus();
            }
            lblShowText.Visible = true;
            divPaymentDetails.Visible = false;
            //divViewInvoiceDtls.Visible = false;

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objFillLst = null;
        }
    }
    #endregion
    #region "Authority DropDown Selected Index Changed Event"
    protected void ddlAuthority_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlAuthority.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(ddlAuthority, this.GetType(), "Myalert", "alert('Please select Authority');", true);
                ddlAuthority.Focus();
                lblShowText.Visible = true;
                divPaymentDetails.Visible = false;
                //divViewInvoiceDtls.Visible = false;
            }
            else
            {
                lblShowText.Visible = false;
                divPaymentDetails.Visible = true;
                ResetContrl();
                lblheading.Text = "Commission Details against the booking Amount of " + ddlAuthorityType.SelectedItem.Text.Trim() + "," + ddlAuthority.SelectedItem.Text.Trim();
                FillGridview();
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Mode of Payment radio button Selected Index Changed Event"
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
    #endregion
    #region "Fill Payment Details GridView"
    protected void FillGridview()
    {
        ConfigCommission objComsn = new ConfigCommission();
        List<ConfigCommission> objLst = new List<ConfigCommission>();
        try
        {
            objComsn.Action = "VP";
            objComsn.CommissionEntityTypeId = Convert.ToInt32(ddlAuthorityType.SelectedValue);
            objComsn.CommissionEntityId = Convert.ToInt32(ddlAuthority.SelectedValue);
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                objLst = proxy.ViewComisonPymntDtls(objComsn);
            }
            grdInvoiceDtls.DataSource = objLst;
            grdInvoiceDtls.DataBind();
            if (grdInvoiceDtls.Rows.Count > 0)
            {
                divPymntModeDtls.Visible = true;
            }
            else
            {
                divPymntModeDtls.Visible = false;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objComsn = null;
            objLst = null;
        }
    }
    #endregion
    #region "Fill Payment Details GridView"
    protected void ResetContrl()
    {
        rdbModPymnt.ClearSelection();
        rdbModPymnt.SelectedValue = "1";
        rdbModPymnt_SelectedIndexChanged(rdbModPymnt, null);
    }
    #endregion
    #region "Pay Button Click Event"
    protected void btnPay_Click(object sender, EventArgs e)
    {
        ConfigCommission objConfigComs = new ConfigCommission();
        try
        {
            objConfigComs.Action = "MP";
            objConfigComs.CommissionConfigId = 2;
            objConfigComs.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objConfigComs.ModeOfPymnt = Convert.ToInt32(rdbModPymnt.SelectedValue);
            objConfigComs.CommissionEntityTypeId=Convert.ToInt32(ddlAuthorityType.SelectedValue);
            objConfigComs.CommissionEntityId = Convert.ToInt32(ddlAuthority.SelectedValue);
            objConfigComs.AmountToBePaid = Convert.ToDecimal(txtAmount.Text.Trim()); 
            if (Convert.ToInt32(rdbModPymnt.SelectedValue) != 1)
            {

                objConfigComs.ChequeDDDate = txtIssueDate.Text.Trim() == "" ? Convert.ToDateTime("01-Jan-1900") : Convert.ToDateTime(txtIssueDate.Text.Trim());
                objConfigComs.ChequeDDNo = txtChqDDNo.Text.Trim();
            }
            else
            {
                objConfigComs.ChequeDDDate = Convert.ToDateTime("01-Jan-1900");
                objConfigComs.ChequeDDNo = "";
            }
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                strMsg = proxy.MngComisonPymnt(objConfigComs);
            }
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
            ScriptManager.RegisterStartupScript(btnPay, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='MakeCommissionPayment.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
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
            objConfigComs = null;
        }
    }
    #endregion
    #region "Cancel Button Click Event"
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("MakeCommissionPayment.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
    }
    #endregion
}
