#region Page Info
//**********************************************************************************************
// File Name             : entryRevenueHead.aspx
// Description           : This page add Revenue head
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TR_MANAGE_RAVENUE_AED,USP_JTDC_TR_MANAGE_RAVENUE_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using System.Globalization;

using TaxRevenue;



    public partial class entryRevenueHead : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                //txtRevenueHead.Focus();
                Form.DefaultFocus = txtRevenueHead.ClientID;
                Form.DefaultButton = btnSubmit.UniqueID;
                if (!string.IsNullOrEmpty(Request.QueryString["RId"]))
                {
                    GetData();
                    ButtonText();
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddRevenueHead();
        }
        protected string ValidateControls()
        {
            if (txtRevenueHead.Text== "")
            {
                return txtRevenueHead.ClientID + ";Please enter Revenue Head !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtRevenueHead, "Enter Revenue Head") != "PASS")
                {
                    return txtRevenueHead.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRevenueHead, "Enter Revenue Head");
                }

            }
            if (ddRevHeadType.SelectedValue == "0")
            {
                return ddRevHeadType.ClientID + ";Please Select Revenue Head Type !";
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
             ManageRavenueE objMngRev=new ManageRavenueE();
             List<ManageRavenueE> lstMngRev = new List<ManageRavenueE>();
            try
            {
                
                objMngRev.Action = "V";
                objMngRev.MngRevenueId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["RId"]));
                objMngRev.PageNo = 1;
                objMngRev.PageSize = 10;
                using (TaxRevenueClient proxyTaxRev = new TaxRevenueClient())
                {
                    lstMngRev = proxyTaxRev.ViewManageRevenue(objMngRev);
                }
                if (lstMngRev.Count > 0)
                {
                    foreach (var item in lstMngRev)
                    {
                        hdnId.Value = item.MngRevenueId.ToString();
                        txtRevenueHead.Text = item.MngRevenueText;
                        ddRevHeadType.SelectedValue = item.RevHeadType.ToString();
                        txtDescription.Text = item.Description;
                      
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objMngRev = null;
                lstMngRev = null;
            }
        }
        private void ButtonText()
        {

            if (hdnId.Value== "0")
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


        private void AddRevenueHead()
        {
            TaxRevenue.ManageRavenueE mngRev=null;
            string strErrorMsg = string.Empty;
            try
            {
                if ((strErrorMsg = ValidateControls()) == "1")
                {
                    string strRetval = string.Empty;
                    string strMessage = string.Empty;
                    mngRev = new TaxRevenue.ManageRavenueE();
                    if (hdnId.Value == "0")
                    {
                        mngRev.Action = "A";
                        mngRev.bitStatus = 0;
                        mngRev.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        mngRev.Description = txtDescription.Text;
                        mngRev.MngRevenueText = txtRevenueHead.Text.Trim();
                        mngRev.RevHeadType = Convert.ToInt32(ddRevHeadType.SelectedValue);
                        TaxRevenue.TaxRevenueClient trc = new TaxRevenue.TaxRevenueClient();
                        strRetval = trc.AddRevenueHead(mngRev);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='entryRevenueHead.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                       
                    }
                    else
                    {
                        mngRev.Action = "U";
                        mngRev.RevenueId = Convert.ToInt32(hdnId.Value);
                        mngRev.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        mngRev.Description = txtDescription.Text;
                        mngRev.RevHeadType = Convert.ToInt32(ddRevHeadType.SelectedValue);
                        mngRev.MngRevenueText = txtRevenueHead.Text.Trim();
                        TaxRevenue.TaxRevenueClient trc = new TaxRevenue.TaxRevenueClient();
                        strRetval = trc.AddRevenueHead(mngRev);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='updateRevenueHead.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        
                    }
                   
                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "", "$('#"+strErrorMsg.Split(';')[0]+"').focus();alert('" + strErrorMsg.Split(';')[1] + "');", true);
                }
                strErrorMsg = null;
                mngRev = null;
            }
            catch (FaultException ex) 
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            finally { mngRev = null; }
           
        }
        public void ResetControls()
        {
            txtRevenueHead.Text= "";
            txtDescription.Text = "";
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset the page?'))window.location='entryRevenueHead.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
           else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='updateRevenueHead.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
       
    }
