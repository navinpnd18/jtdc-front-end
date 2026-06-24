#region Page Info
//**********************************************************************************************
// File Name             : addItemCategory.aspx
// Description           : This page Add item category
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_INV_ITEM_CATEGORY_AED,USP_JTDC_INV_ITEM_CATEGORY_VIEW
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

using Inventory;


    public partial class addItemCategory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                if (!string.IsNullOrEmpty(Request.QueryString["ICId"]))
                {
                    GetData();
                    ButtonText();
                }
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
            ItemCategory objItemCat = new ItemCategory();
            List<ItemCategory> lstItemCat = new List<ItemCategory>();
            try
            {

                objItemCat.Action = "V";
                objItemCat.ItemCategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["ICId"]));
                objItemCat.PageNo = 1;
                objItemCat.PageSize = 10;
                using (InventoryClient proxyItemCat = new InventoryClient())
                {
                    lstItemCat=proxyItemCat.ViewItemCategory(objItemCat);
                }
                if (lstItemCat.Count > 0)
                {

                        hdnId.Value = lstItemCat[0].ItemCategoryId.ToString();
                        txtItemCategoryName.Text = lstItemCat[0].ItemCategoryName;

                        txtDescription.Text = lstItemCat[0].Description.ToString();

                   
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objItemCat = null;
                lstItemCat = null;
            }
        }

        protected string ValidateControls()
        {
            if (txtItemCategoryName.Text.Trim() == string.Empty)
            {
                return txtItemCategoryName.ClientID + ";Please enter Item Category Name !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtItemCategoryName, "Item Category Name") != "PASS")
                {
                    return txtItemCategoryName.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtItemCategoryName, "Item Category Name");
                }

            }
            if (txtDescription.Text.Trim() == string.Empty)
            {
                return txtDescription.ClientID + ";Please enter Description !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtDescription, "Description ") != "PASS")
                {
                    return txtDescription.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescription, "Description ");
                }

            }
            return "1";
        }

        private void AddItemCategory()
        {
            ItemCategory enObjItemCat = null;
            string strErrorMsg = string.Empty;
            try
            {
                if ((strErrorMsg = ValidateControls()) == "1")
                {
                    string strRetval = string.Empty;
                    string strMessage = string.Empty;
                    enObjItemCat = new ItemCategory();
                    if (hdnId.Value == "0")
                    {
                        enObjItemCat.Action = "A";
                        enObjItemCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjItemCat.Description = txtDescription.Text;
                        enObjItemCat.ItemCategoryName = txtItemCategoryName.Text.Trim();
                        InventoryClient proxyItemcat = new InventoryClient();
                        strRetval = proxyItemcat.AddItemCategory(enObjItemCat);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');", true);
                        ResetControls();
                    }
                    else
                    {
                        enObjItemCat.Action = "U";
                        enObjItemCat.ItemCategoryId = Convert.ToInt32(hdnId.Value);
                        enObjItemCat.ItemCategoryName = txtItemCategoryName.Text.Trim();
                        enObjItemCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjItemCat.Description = txtDescription.Text.Trim();
                        enObjItemCat.ItemCategoryName = txtItemCategoryName.Text.Trim();
                        InventoryClient proxyItemcat = new InventoryClient();
                        strRetval = proxyItemcat.AddItemCategory(enObjItemCat);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='viewItemCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

                    }

                }
                else
                {

                    string[] outValues = strErrorMsg.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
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
                enObjItemCat = null;
                strErrorMsg = null;
                enObjItemCat = null;
            }

        }
        public void ResetControls()
        {
            txtItemCategoryName.Text = string.Empty;
            txtDescription.Text = string.Empty;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddItemCategory();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='addItemCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='viewItemCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
    }
