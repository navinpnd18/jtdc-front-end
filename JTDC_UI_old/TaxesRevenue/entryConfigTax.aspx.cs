#region Page Info
//**********************************************************************************************
// File Name             : entryConfigTax.aspx
// Description           : This page Create the tax master
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TR_TAXCONFIG_AED,USP_JTDC_TR_TAXCONFIG_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using TaxRevenue;



    public partial class entryConfigTaxRange : System.Web.UI.Page
    {
        string strMessage = string.Empty;
        #region pageload
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Form.DefaultFocus = ddRevenueHead.ClientID;
                Form.DefaultButton = btnSubmit.UniqueID;
                txtEffectiveFrom.Attributes.Add("readonly", "readonly");
                SetInitialRow();
                FillDDRevHead();
                
               
            }
        }
        #endregion
        #region User define function

        private void SetInitialRow()
        {
            List<ManageRavenueE> lstTaxConfig = new List<ManageRavenueE>();
            try
            {
                ViewState["CurrentList"] = lstTaxConfig;
                gvTaxConfig.DataSource = lstTaxConfig;
                gvTaxConfig.DataBind();

            }
            catch { }
            finally { lstTaxConfig = null; }
        }
        protected void ClearFileds()
        {
            
            txtTaxType.Text = string.Empty;
            txtDescription.Text = string.Empty;
            
        }
        private void AddTaxConfigDtls()
        {
            string strRetval = string.Empty;
            string message = string.Empty;
            ManageRavenueE objTaxVal = new ManageRavenueE();
            List<ManageRavenueE> lstTaxVal = new List<ManageRavenueE>();
            try
            {
                if ((strRetval = ValidateTaxDtls()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        lstTaxVal = (List<ManageRavenueE>)ViewState["CurrentList"];
                        //objTaxVal.TaxTypeId= Convert.ToInt32(hdnDetailID.Value);
                        objTaxVal.TaxConfigID = -1;
                        objTaxVal.RevenueId = Convert.ToInt32(ddRevenueHead.SelectedValue);
                        objTaxVal.TaxType = txtTaxType.Text.Trim();
                        objTaxVal.Description = txtDescription.Text.Trim();

                        if (btnAddmore.Text == "Add More")
                        {
                            lstTaxVal.Add(objTaxVal);
                            ClearFileds();
                        }
                       
                        ViewState["CurrentList"] = lstTaxVal;
                        gvTaxConfig.DataSource = lstTaxVal;
                        gvTaxConfig.DataBind();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add .", true);
                    }
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
            }
            catch { }
            finally { lstTaxVal = null; objTaxVal = null; }
        }
        protected void FillConfigTaxDetails()
        {
            ManageRavenueE objConfigTaxDetails = new ManageRavenueE();
            List<ManageRavenueE> lstConfigTaxDetails = new List<ManageRavenueE>();
            try
            {

                objConfigTaxDetails.Action = "TD";
                //objConfigTaxDetails.TaxConfigID= Convert.ToInt32(ddRevenueHead.SelectedValue);

                objConfigTaxDetails.RevenueId = Convert.ToInt32(ddRevenueHead.SelectedValue);
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    lstConfigTaxDetails = proxy.ViewTaxConfig(objConfigTaxDetails);
                }

                
                if (lstConfigTaxDetails.Count > 0 && lstConfigTaxDetails.Select(x => x.EffectiveFrom).Where(x => !string.IsNullOrEmpty(x)).Count() > 0)
                {

                    txtEffectiveFrom.Text = lstConfigTaxDetails.Select(x => x.EffectiveFrom).Where(x => !string.IsNullOrEmpty(x)).First();

                }
                else
                {
                    txtEffectiveFrom.Text = "";
                }
                ViewState["CurrentList"] = lstConfigTaxDetails;       
                gvTaxConfig.DataSource = lstConfigTaxDetails;
                        gvTaxConfig.DataBind();
                  
                    

                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objConfigTaxDetails = null;
                lstConfigTaxDetails = null;
            }
        }
        private string ValidateTaxDtls()
        {
            if (txtTaxType.Text.Trim() == string.Empty)
            {
                return txtTaxType.ClientID + ";Please enter Tax Type !";
            }
            else
            {

                if (CommonHelper.ValidateTextbox_First_Char(txtTaxType, "Tax Type") != "PASS")
                {
                    return txtTaxType.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtTaxType, "Tax Type");
                }
            }

            if (txtDescription.Text.Trim() == string.Empty)
            {
                return txtDescription.ClientID + ";Please enter Description !";
            }
            else
            {

                if (CommonHelper.ValidateTextbox_First_Char(txtDescription, "Description") != "PASS")
                {
                    return txtDescription.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescription, "Description");
                }
            }

           
            return "1";
        }
        private void GetData()
        {
            ManageRavenueE objTaxConfig = new ManageRavenueE();
            List<ManageRavenueE> lstTaxConfig = new List<ManageRavenueE>();
            try
            {

                objTaxConfig.Action = "V";
                objTaxConfig.TaxConfigID = Convert.ToInt32(Request.QueryString["TId"]);
                
                objTaxConfig.PageNo = 1;
                objTaxConfig.PageSize = 10;
                using (TaxRevenueClient proxyTaxRev = new TaxRevenueClient())
                {
                    lstTaxConfig = proxyTaxRev.ViewTaxConfig(objTaxConfig);
                }
                if (lstTaxConfig.Count > 0)
                {
                      
                        hdnId.Value = lstTaxConfig[0].TaxConfigID.ToString();
                        ddRevenueHead.SelectedIndex = ddRevenueHead.Items.IndexOf(ddRevenueHead.Items.FindByValue(lstTaxConfig[0].RevenueId.ToString()));
                        txtEffectiveFrom.Text = DateTime.Parse(lstTaxConfig[0].EffectiveFrom).ToString("dd-MMM-yyyy");
                        txtEffectiveUpto.Text = DateTime.Parse(lstTaxConfig[0].EffectiveFrom).ToString("dd-MMM-yyyy");
                        txtTaxType.Text = lstTaxConfig[0].TaxType;
                        txtDescription.Text = lstTaxConfig[0].Description.ToString();

                  
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objTaxConfig = null;
                lstTaxConfig = null;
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
        /// <summary>
        /// Reset all controls
        /// </summary>
        protected void ResetControls()
        {
            ddRevenueHead.SelectedIndex = 0;
            txtTaxType.Text = "";
            txtDescription.Text = "";
            txtEffectiveFrom.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            txtEffectiveUpto.Text = DateTime.Now.AddYears(1).ToString("dd-MMM-yyyy");
        }
        /// <summary>
        /// Fill Revenue Head Dropdown
        /// </summary>
        protected void FillDDRevHead()
        {
            ManageRavenueE enManageRev = new ManageRavenueE();
            List<ManageRavenueE> lstRevenueHead = new List<ManageRavenueE>();
            try
            {
                enManageRev.Action = "RH";
                enManageRev.MngRevenueId = 0;
                //enManageRev.PageNo = 1;
                //enManageRev.PageSize =10 ;

                using (TaxRevenueClient prxyTaxRev = new TaxRevenueClient())
                {
                    lstRevenueHead = prxyTaxRev.ViewTaxConfig(enManageRev);
                }
                ddRevenueHead.DataSource = lstRevenueHead;
                ddRevenueHead.DataTextField = "MngRevenueText";
                ddRevenueHead.DataValueField = "MngRevenueId";
                ddRevenueHead.DataBind();
                ddRevenueHead.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enManageRev = null;
                lstRevenueHead = null;
            }
        }
        private void AddConfigTax()
        {
            string strRetval = string.Empty;
            
            string strValResult = string.Empty;
            ManageRavenueE enObjTaxConfig = new ManageRavenueE();
            List<ManageRavenueE> lstObjTaxConfig = new List<ManageRavenueE>();
            try
            {
                if ((strValResult = ValidateControls()) == "1")
                {

                    using (TaxRevenueClient tc = new TaxRevenueClient())
                    {

                        if (hdnId.Value == "0")
                        {
                            enObjTaxConfig.Action = "A";
                            enObjTaxConfig.RevenueId = Convert.ToInt32(ddRevenueHead.SelectedValue);
                            enObjTaxConfig.EffectiveFrom = txtEffectiveFrom.Text;
                            //enObjTaxConfig.EffectiveTo = txtEffectiveUpto.Text;
                            enObjTaxConfig.XML = GetTaxDetails();
                            enObjTaxConfig.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                            strRetval = tc.AddTaxConfig(enObjTaxConfig);
                            strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='entryConfigTax.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                            //ResetControls();
                        }
                        else
                        {
                            enObjTaxConfig.Action = "U";
                            enObjTaxConfig.RevenueId = Convert.ToInt32(ddRevenueHead.SelectedValue);
                            enObjTaxConfig.TaxConfigID = Convert.ToInt32(hdnId.Value);
                            enObjTaxConfig.EffectiveFrom = txtEffectiveFrom.Text;
                            enObjTaxConfig.EffectiveTo = txtEffectiveUpto.Text;
                            enObjTaxConfig.TaxType = txtTaxType.Text.Trim();
                            enObjTaxConfig.Description = txtDescription.Text.Trim();
                            enObjTaxConfig.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                            strRetval = tc.AddTaxConfig(enObjTaxConfig);
                            strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                         
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='updateConfigTax.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }
                       

                    }

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + strValResult.Split(';')[0] + "').focus();alert('" + strValResult.Split(';')[1] + "');", true);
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
                strRetval = null;
                strMessage = null;
                strValResult = null;
                enObjTaxConfig = null;
            }
        }
        private List<ManageRavenueE> GetTaxDetails()
        {
            List<ManageRavenueE> lstTaxDtls = new List<ManageRavenueE>();
            ManageRavenueE me = null;
            try
            {
                foreach (GridViewRow gr in gvTaxConfig.Rows)
                {
                    me = new ManageRavenueE();
                    if (((CheckBox)gr.FindControl("chkSelectSingle")).Checked)
                    {
                        me.TaxID = Convert.ToInt32(((HiddenField)gr.FindControl("hdnTaxID")).Value);
                        me.TaxConfigID = Convert.ToInt32(((HiddenField)gr.FindControl("hdnTaxConfigID")).Value);
                        me.TaxType = ((HiddenField)gr.FindControl("hdnTaxType")).Value;
                        TextBox desc = ((TextBox)gr.FindControl("txtDescription"));
                        if (CommonHelper.ValidateTextbox_First_Char(((TextBox)gr.FindControl("txtDescription")), " Taxtype Description") != "PASS")
                        {
                            strMessage = ((TextBox)gr.FindControl("txtDescription")).ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(desc, "Taxtype Description");
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "", "$('#" + strMessage.Split(';')[0] + "').focus();alert('" + strMessage.Split(';')[1] + "');", true);

                           
                        }
                        else
                        {
                            me.Description = ((TextBox)gr.FindControl("txtDescription")).Text;
                        }
                        lstTaxDtls.Add(me);
                    }
                }

            }
            catch (Exception ex)
            {
            }
            finally
            {
                me = null;
            }
            return lstTaxDtls;
           
        }
        private string ValidateGrid()
        {
            List<ManageRavenueE> li=(List<ManageRavenueE>)ViewState["CurrentList"];
            var v = li.Select(x => x.TaxType).Where(x => x.ToLower() == txtTaxType.Text.Trim().ToLower());
            if (v.Count() > 0)
            {
                return txtTaxType.ClientID + "; Duplicate Entry !";
            }
            return "1";
        }
        /// <summary>
        /// Server side validation for all controls
        /// </summary>
        /// <returns></returns>
        private string ValidateControls()
        {
            if (ddRevenueHead.SelectedIndex == 0||ddRevenueHead.SelectedValue=="0")
            {
                return ddRevenueHead.ClientID + ";Please Select Revenue Head !";
            }
            if (txtEffectiveFrom.Text.Trim() == "")
            {
                return txtEffectiveFrom.ClientID + ";Please enter Effective From date!";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtEffectiveFrom, "Effective From date") != "PASS")
                {
                    return txtEffectiveFrom.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtEffectiveFrom, "Effective From date");
                }
            }
           
            return "1";
        }
        #endregion

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddConfigTax();
            FillConfigTaxDetails();
        }

       

        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            string msg=string.Empty;
            if ((msg = ValidateGrid()) == "1")
            {
                AddTaxConfigDtls();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + msg.Split(';')[1] + "');", true);
            }
            
        }

        protected void ddRevenueHead_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillConfigTaxDetails();
        }

        protected void gvTaxConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Convert.ToInt32(((HiddenField)e.Row.FindControl("hdnTaxConfigID")).Value)!=0)
                {
                    ((CheckBox)e.Row.FindControl("chkSelectSingle")).Checked = true;
                }
                else
                {
                    ((CheckBox)e.Row.FindControl("chkSelectSingle")).Checked = false;
                }
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset the page?'))window.location='entryConfigTax.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
       
}
