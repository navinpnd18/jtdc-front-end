#region Page Info
//**********************************************************************************************
// File Name             : addMiscellaniousRevenue.aspx
// Description           : This page store miscellanious revenue
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TR_MISC_REV_AED,USP_JTDC_TR_MISC_REV_VIEW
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



    public partial class addMiscellaniousRevenue : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Form.DefaultFocus = txtRevenue.ClientID;
                Form.DefaultButton = btnSubmit.UniqueID; 
                txtDate.Attributes.Add("readonly", "readonly");
                SetInitialRow();
                if (!string.IsNullOrEmpty(Request.QueryString["MId"]))
                {
                    GetData();
                    ButtonText();
                }
            }
        }


        private void SetInitialRow()
        {
            List<MiscRev> lstTaxConfig = new List<MiscRev>();
            try
            {
                ViewState["CurrentList"] = lstTaxConfig;
                gvMiscRev.DataSource = lstTaxConfig;
                gvMiscRev.DataBind();

            }
            catch { }
            finally { lstTaxConfig = null; }
        }
        private void ButtonText()
        {

            if (hdnId.Value == "0")
            {

                btnSubmit.Text = "Submit";
                btnReset.Text = "Reset";
                ancAddMore.Visible = true;
                btnAddmore.Visible = true;

            }
            else
            {
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
                ancAddMore.Visible= false;
                btnAddmore.Visible = false;

            }
        }
        private void GetData()
        {
            MiscRev objMiscRev = new MiscRev();
            List<MiscRev> lstMisRev = new List<MiscRev>();
            try
            {

                objMiscRev.Action = "V";
                objMiscRev.MiscRevId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["MId"]));

                objMiscRev.PageNo = 1;
                objMiscRev.PageSize = 10;
                using (TaxRevenueClient proxyMiscRev = new TaxRevenueClient())
                {
                    lstMisRev = proxyMiscRev.ViewMiscRev(objMiscRev);
                }
                if (lstMisRev.Count > 0)
                {

                    hdnId.Value = lstMisRev[0].MiscRevId.ToString();

                    txtDate.Text = lstMisRev[0].Date;
                    txtRevenue.Text = lstMisRev[0].Revenue.ToString();
                    txtAmount.Text = lstMisRev[0].RevAmount.ToString();
                    txtRemarks.Text = lstMisRev[0].Remarks.ToString();


                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objMiscRev = null;
                lstMisRev = null;
            }
        }

        public string ValidateControls()
        {
            if(string.IsNullOrEmpty(txtRevenue.Text))
            {
                return txtRevenue.ClientID + ";Please enter Revenue !";
            }
            else if (string.IsNullOrEmpty(txtAmount.Text))
            {
                return txtAmount.ClientID + ";Please enter Amount !";
            }
            else if (string.IsNullOrEmpty(txtDate.Text))
            {
                return txtAmount.ClientID + ";Please enter Date !";
            }
            else if (string.IsNullOrEmpty(txtRemarks.Text))
            {
                return txtRemarks.ClientID + ";Please enter Remarks !";
            }
            return "1";
        }
        public void ResetControls()
        {
            txtRevenue.Text = "";
            txtRemarks.Text = "";
            txtDate.Text = string.Empty;
            txtAmount.Text = string.Empty;
        }
        private void ClearFileds()
        {
            txtRevenue.Text = string.Empty;
            txtAmount.Text = string.Empty;
            txtDate.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }
        private void AddMore()
        {
            string strRetval = string.Empty;
            string message = string.Empty;
            MiscRev objMiscRev = new MiscRev();
            List<MiscRev> lstMiscRev = new List<MiscRev>();
            try
            {
                if ((strRetval = ValidateControls()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        lstMiscRev = (List<MiscRev>)ViewState["CurrentList"];
                        objMiscRev.Revenue = txtRevenue.Text.Trim();
                        objMiscRev.RevAmount = Convert.ToDecimal(txtAmount.Text);
                        objMiscRev.Date = txtDate.Text;
                        objMiscRev.Remarks = txtRemarks.Text.Trim();
                        if (btnAddmore.Text == "Add More")
                        {
                            lstMiscRev.Add(objMiscRev);
                            ClearFileds();
                        }

                        ViewState["CurrentList"] = lstMiscRev;
                        gvMiscRev.DataSource = lstMiscRev;
                        gvMiscRev.DataBind();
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
            finally { lstMiscRev = null; objMiscRev = null; }
        }
        private string ValidateGrid()
        {
            if (gvMiscRev.Rows.Count == 0)
            {
                return gvMiscRev.ClientID+";Please Add at least one detail !";
            }
            return "1";
        }
        public void AddMiscRev()
        {
            MiscRev enObjMiscRev = null;
            TaxRevenueClient trc = null;
            string strErrorMsg = string.Empty;

            string strMessage = string.Empty;
            try
            {
                if (hdnId.Value == "0")
                {
                    if ((strErrorMsg = ValidateGrid()) == "1")
                    {


                        enObjMiscRev = new MiscRev();
                        enObjMiscRev.Action = "A";
                        enObjMiscRev.MiscRev_XML = (List<MiscRev>)ViewState["CurrentList"];
                        enObjMiscRev.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        trc = new TaxRevenueClient();
                        strMessage = trc.AddMiscRev(enObjMiscRev);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMessage));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='addMiscellaniousRevenue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);


                    }
                    else
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "", "alert('" + strErrorMsg.Split(';')[1] + "');", true);
                    }
                }
                else
                {
                    if ((strErrorMsg = ValidateControls()) == "1")
                    {
                        enObjMiscRev = new MiscRev();
                        enObjMiscRev.Action = "U";
                        enObjMiscRev.MiscRevId = Convert.ToInt32(hdnId.Value);
                        enObjMiscRev.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjMiscRev.Revenue = txtRevenue.Text.Trim();
                        enObjMiscRev.Remarks = txtRemarks.Text.Trim();
                        enObjMiscRev.Date = txtDate.Text;
                        enObjMiscRev.RevAmount = Convert.ToDecimal(txtAmount.Text);
                        trc = new TaxRevenueClient();
                        strMessage = trc.AddMiscRev(enObjMiscRev);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMessage));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='viewMiscellaniousRevenue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);


                    }
                    else
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "", "alert('" + strErrorMsg.Split(';')[1] + "');", true);
                    }
                }



            }
            catch (FaultException ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            finally
            {
                enObjMiscRev = null;
                strErrorMsg = null;
                trc = null;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddMiscRev();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset the page?'))window.location='addMiscellaniousRevenue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click","window.location='viewMiscellaniousRevenue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }

        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            AddMore();
        }
    }
