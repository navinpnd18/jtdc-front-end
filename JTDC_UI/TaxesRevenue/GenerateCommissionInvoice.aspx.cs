#region Page Info
//**********************************************************************************************
// File Name             : GenerateCommissionInvoice.aspx.cs
// Description           : GenerateInvoice for Commission Amount
// Created by            : Gaytri Prasad Das
// Created on            : 23-Mar-2016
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

    public partial class GenerateCommissionInvoice : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        string message = string.Empty;
        List<GenerateCommissionXMLDetails> objGnrtXMLDtls = new List<GenerateCommissionXMLDetails>();
        GenerateCommissionXMLDetails objGnrtXML = new GenerateCommissionXMLDetails();
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillAuthorityType();
                //CommonHelper.PopulateCommissionInvoiceYear(ddlYear);
                //CommonHelper.PopulateCommissionInvoiceMonth(ddlMonth);
                FillYear();
                for (int i = DateTime.Now.Month + 1; i <= 12; i++)
                {
                    ddlMonth.Items.RemoveAt(DateTime.Now.Month + 1);
                }
                lblShowText.Text = "Please Select a Authority Type,Authority,Year & Month to Generate Invoice Details ";
                divViewInvoiceDtls.Visible = false;
            }
        }
        #endregion
        #region "Fill Year DropDown List"
        protected void FillYear()
        {
            try
            {
                ddlYear.Items.Clear();
                ddlYear.Items.Add(new ListItem("--Select--", "0"));
                ddlYear.Items.Add(new ListItem((DateTime.Now.Year).ToString(), (DateTime.Now.Year).ToString()));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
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
                ddlYear.ClearSelection();
                ddlYear.SelectedValue = "0";
                ddlMonth.ClearSelection();
                ddlMonth.SelectedValue = "0";
                lblShowText.Visible = true;
                divViewInvoiceDtls.Visible = false;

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
                }
                ddlYear.ClearSelection();
                ddlYear.SelectedValue = "0";
                ddlMonth.ClearSelection();
                ddlMonth.SelectedValue = "0";
                lblShowText.Visible = true;
                divViewInvoiceDtls.Visible = false;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region "Year DropDown Selected Index Changed Event"
        protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblShowText.Visible = true;
            divViewInvoiceDtls.Visible = false;
            ddlMonth.ClearSelection();
            ddlMonth.SelectedValue = "0";
        }
        #endregion
        #region "Month DropDown Selected Index Changed Event"
        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAuthorityType.SelectedValue == "0")
            {
                lblShowText.Visible = true;
                divViewInvoiceDtls.Visible = false;
                ddlMonth.ClearSelection();
                ddlMonth.SelectedValue = "0";
                ScriptManager.RegisterStartupScript(ddlAuthorityType, this.GetType(), "Myalert", "alert('Please select Authority Type ');", true);
                ddlAuthorityType.Focus();
            }
            else if (ddlAuthority.SelectedValue == "0")
            {
                lblShowText.Visible = true;
                divViewInvoiceDtls.Visible = false;
                ddlMonth.ClearSelection();
                ddlMonth.SelectedValue = "0";
                ScriptManager.RegisterStartupScript(ddlMonth, this.GetType(), "Myalert", "alert('Please select Authority');", true);
                ddlAuthority.Focus();
            }
            else if (ddlYear.SelectedValue == "0")
            {
                lblShowText.Visible = true;
                divViewInvoiceDtls.Visible = false;
                ddlMonth.ClearSelection();
                ddlMonth.SelectedValue = "0";
                ScriptManager.RegisterStartupScript(ddlMonth, this.GetType(), "Myalert", "alert('Please select Year');", true);
                ddlYear.Focus();
            }
            else if (ddlMonth.SelectedValue == "0")
            {
                lblShowText.Visible = true;
                divViewInvoiceDtls.Visible = false;
                ScriptManager.RegisterStartupScript(ddlMonth, this.GetType(), "Myalert", "alert('Please select Month');", true);
                ddlYear.Focus();
            }
            else
            {
                lblShowText.Visible = false;
                divViewInvoiceDtls.Visible = true;
                FillGridview();
            }

        }
        #endregion
        #region "Fill GridView"
        protected void FillGridview()
        {
            List<ConfigCommission> objLst = new List<ConfigCommission>();
            ConfigCommission objConfigComs = new ConfigCommission();
            try
            {
                objConfigComs.Action = "GC";
                objConfigComs.CommissionEntityTypeId = Convert.ToInt32(ddlAuthorityType.SelectedValue);
                objConfigComs.CommissionEntityId = Convert.ToInt32(ddlAuthority.SelectedValue);
                objConfigComs.Year = Convert.ToInt32(ddlYear.SelectedValue);
                objConfigComs.Month = Convert.ToInt32(ddlMonth.SelectedValue);
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    objLst = proxy.ViewComisonPymntDtls(objConfigComs);
                }
              
                if(objLst.Count !=0)
                {
                    if(Convert.ToInt32(objLst[0].ComisonInvocSts)==1)
                    {
                        lblShowText.Text = "Commission Invoice is already generated ! ";
                        lblShowText.Visible = true;
                        grdInvoiceDtls.DataSource = null;
                        grdInvoiceDtls.DataBind();
                        divViewInvoiceDtls.Visible = false;
                    }
                    else if ((Convert.ToInt32(objLst[0].ComisonInvocSts) != 1) && (Convert.ToDecimal(objLst[0].BookingAmount) == 0))
                    {
                        lblShowText.Text = "Please Select a Authority Type,Authority,Year & Month to Generate Invoice Details ";
                        lblShowText.Visible = false;
                        divViewInvoiceDtls.Visible = true;
                        grdInvoiceDtls.DataSource = null;
                        grdInvoiceDtls.DataBind();
                        btnGenerate.Visible = false;

                    }
                    else
                    {
                        lblShowText.Text = "Please Select a Authority Type,Authority,Year & Month to Generate Invoice Details ";
                        lblShowText.Visible = false;
                        divViewInvoiceDtls.Visible = true;
                        grdInvoiceDtls.DataSource = null;
                        grdInvoiceDtls.DataBind();
                        btnGenerate.Visible = true;

                    }

                }
                else
                {
                    grdInvoiceDtls.DataSource = null;
                    grdInvoiceDtls.DataBind();
                }
                //if (grdInvoiceDtls.Rows.Count > 0)
                //{
                //    btnGenerate.Visible = true;
                //}
                //else
                //{
                //    btnGenerate.Visible = false;
                //}

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLst = null;
                objConfigComs = null;
            }

        }
        #endregion
        #region "Generate Payment Schedule Button Click Event"
        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            ConfigCommission objConfigComs = new ConfigCommission();
            try
            {
                objConfigComs.Action = "GI";
                objConfigComs.CommissionEntityTypeId = Convert.ToInt32(ddlAuthorityType.SelectedValue);
                objConfigComs.CommissionEntityId = Convert.ToInt32(ddlAuthority.SelectedValue);
                objConfigComs.Year = Convert.ToInt32(ddlYear.SelectedValue);
                objConfigComs.Month = Convert.ToInt32(ddlMonth.SelectedValue);
                objConfigComs.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objConfigComs.CommissionConfigDetails = CommonHelper.SerializeToXMLString(ConvertToList());
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    strMsg = proxy.MngComisonPymnt(objConfigComs);
                }
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                ScriptManager.RegisterStartupScript(btnGenerate, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='GenerateCommissionInvoice.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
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
        #region "Convert To List function"
        private List<GenerateCommissionXMLDetails> ConvertToList()
        {
            foreach (GridViewRow rw in grdInvoiceDtls.Rows)
            {
                objGnrtXML = new GenerateCommissionXMLDetails();
                objGnrtXML.DetailsId = Convert.ToInt32(grdInvoiceDtls.DataKeys[rw.RowIndex].Values[0].ToString());
                objGnrtXML.AgntBaseBookingAmt = Convert.ToInt32(grdInvoiceDtls.DataKeys[rw.RowIndex].Values[1].ToString());
                objGnrtXML.ServiceTypId = Convert.ToInt32(grdInvoiceDtls.DataKeys[rw.RowIndex].Values[2].ToString()); 
                objGnrtXML.CommissionPercentage = Convert.ToDecimal(rw.Cells[2].Text.Trim());
                objGnrtXMLDtls.Add(objGnrtXML);

            }
            return objGnrtXMLDtls;

        }
        #endregion
    }
