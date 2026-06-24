#region Page Info
//**********************************************************************************************
// File Name             : addFoodItemCategory.aspx
// Description           : This page add Food category
// Created by            :  Swapan Banerjee
// Created on            :  22/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_FOOD_ITEM_CAT_AED
//                          USP_JTDC_HM_FOOD_ITEM_CAT_VIEW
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

using FoodItem;


    public partial class addFoodItemCategory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillFoodCategory();
                if (!string.IsNullOrEmpty(Request.QueryString["FId"]))
                {
                    GetData();
                    ButtonText();
                }
            }
        }
        private void FillFoodCategory()
        {
            FoodItemE objFoodItemE = new FoodItemE();
            List<FoodItemE> lstItemCat = new List<FoodItemE>();
            try
            {

                objFoodItemE.Action = "C";
                
                using (FoodItemClient proxyItemCat = new FoodItemClient())
                {
                    lstItemCat = proxyItemCat.ViewFoodItem(objFoodItemE);
                }
                ddlFoodItemCategory.Items.Clear();
                ddlFoodItemCategory.DataSource = lstItemCat;
                ddlFoodItemCategory.DataTextField = "FoodItemCategory";
                ddlFoodItemCategory.DataValueField = "FoodItemCategoryId";
                ddlFoodItemCategory.DataBind();
                ddlFoodItemCategory.Items.Insert(0, new ListItem("-- Select --", "0"));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFoodItemE = null;
                lstItemCat = null;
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
        /// Fetching data for selected id
        /// </summary>
        private void GetData()
        {
            FoodItemE objFoodItemE = new FoodItemE();
            List<FoodItemE> lstItemCat = new List<FoodItemE>();
            try
            {

                objFoodItemE.Action = "E";
                objFoodItemE.FoodItemCatId= Convert.ToInt32(Server.UrlDecode( Request.QueryString["FId"]));
                objFoodItemE.PageNo = 1;
                objFoodItemE.PageSize = 10;
                using (FoodItemClient proxyItemCat = new FoodItemClient())
                {
                    lstItemCat = proxyItemCat.ViewFoodItem(objFoodItemE);
                }
                if (lstItemCat.Count > 0)
                {
                    hdnId.Value = lstItemCat[0].FoodItemCatId.ToString();
                    ddlFoodItemCategory.SelectedValue = lstItemCat[0].FoodItemCategoryId.ToString();
                    txtFoodItem.Text = lstItemCat[0].FoodItem;
                    rbtnColorType.SelectedValue = lstItemCat[0].ColorId.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFoodItemE = null;
                lstItemCat = null;
            }
        }

        protected string ValidateControls()
        {
            if (txtFoodItem.Text.Trim() == string.Empty)
            {
                return txtFoodItem.ClientID + ";Please enter Food Item Category Name !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtFoodItem, "Food Item") != "PASS")
                {
                    return txtFoodItem.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtFoodItem, "Food Item");
                }

            }

           
            return "1";
        }
        /// <summary>
        /// Adding food item category
        /// </summary>
        private void AddFoodItemCategory()
        {
            FoodItemE enObjItemCat = null;
            string strErrorMsg = string.Empty;
            try
            {
                if ((strErrorMsg = ValidateControls()) == "1")
                {
                    string strRetval = string.Empty;
                    string strMessage = string.Empty;
                    enObjItemCat = new FoodItemE();
                    if (hdnId.Value == "0")
                    {
                        enObjItemCat.Action = "A";
                        enObjItemCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjItemCat.FoodItemCategoryId = Convert.ToInt32(ddlFoodItemCategory.SelectedValue);
                        enObjItemCat.FoodItem = txtFoodItem.Text.Trim();
                        enObjItemCat.ColorId = Convert.ToInt32(rbtnColorType.SelectedValue);
                        using (FoodItemClient proxyItemcat = new FoodItemClient())
                        {
                            strRetval = proxyItemcat.AddFoodItem(enObjItemCat);
                        }
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='addFoodItemCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                       
                    }
                    else
                    {
                        enObjItemCat.Action = "U";
                        enObjItemCat.FoodItemCatId = Convert.ToInt32(hdnId.Value);
                        enObjItemCat.FoodItemCategoryId = Convert.ToInt32(ddlFoodItemCategory.SelectedValue);
                        enObjItemCat.FoodItem = txtFoodItem.Text.Trim();
                        enObjItemCat.ColorId = Convert.ToInt32(rbtnColorType.SelectedValue);
                        enObjItemCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                        using (FoodItemClient proxyItemcat = new FoodItemClient())
                        {
                            strRetval = proxyItemcat.AddFoodItem(enObjItemCat);
                        }
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='viewFoodItemCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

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
            txtFoodItem.Text = string.Empty;
           
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddFoodItemCategory();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='addFoodItemCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='viewFoodItemCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
    }
