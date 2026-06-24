#region Page Info
//**********************************************************************************************
// File Name             : addItemSubCategory.aspx
// Description           : This page Add Item Sub Category
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_INV_ITEM_SUB_CATEGORY_AED,USP_JTDC_INV_ITEM_SUB_CATEGORY_VIEW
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



    public partial class addItemSubCategory : System.Web.UI.Page
    {
        
        
        
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetItemSubCat();
                
                if (!string.IsNullOrEmpty(Request.QueryString["ISId"]))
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
            ItemSubCategory enObjItemSubCat = new ItemSubCategory();
            List<ItemSubCategory> lstItemSubCat = new List<ItemSubCategory>();
            try
            {

                enObjItemSubCat.Action = "V";
                enObjItemSubCat.ItemSubCategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["ISId"]));
                enObjItemSubCat.PageNo = 1;
                enObjItemSubCat.PageSize = 10;
                using (InventoryClient proxyItemCat = new InventoryClient())
                {
                    lstItemSubCat = proxyItemCat.ViewItemSubCategory(enObjItemSubCat);
                }
                if (lstItemSubCat.Count > 0)
                {

                    hdnId.Value = lstItemSubCat[0].ItemSubCategoryId.ToString();
                    ddItemCategory.SelectedValue = lstItemSubCat[0].ItemCategoryId.ToString();
                    txtItemSubCategory.Text = lstItemSubCat[0].ItemSubCategoryName;
                    txtDescription.Text = lstItemSubCat[0].Description.ToString();


                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemSubCat = null;
                lstItemSubCat = null;
            }
        }

        private void AddItemSubCategory()
        {
            ItemSubCategory enObjItemSubCat = null;
            
            string strErrorMsg = string.Empty;
            try
            {
                if ((strErrorMsg = ValidateControls()) == "1")
                {
                    string strRetval = string.Empty;
                    string strMessage = string.Empty;
                    enObjItemSubCat = new ItemSubCategory();
                    if (hdnId.Value == "0")
                    {
                        enObjItemSubCat.Action = "A";
                        enObjItemSubCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                        enObjItemSubCat.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                        enObjItemSubCat.ItemSubCategoryName = txtItemSubCategory.Text.Trim();
                        enObjItemSubCat.Description = txtDescription.Text;
                        InventoryClient proxyItemcat = new InventoryClient();
                        strRetval = proxyItemcat.AddItemSubCategory(enObjItemSubCat);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='addItemSubCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                       
                    }
                    else
                    {
                        enObjItemSubCat.Action = "U";
                        enObjItemSubCat.ItemSubCategoryId = Convert.ToInt32(hdnId.Value);
                        enObjItemSubCat.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                        enObjItemSubCat.ItemCategoryName = txtItemSubCategory.Text.Trim();
                        enObjItemSubCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjItemSubCat.Description = txtDescription.Text.Trim();
                        enObjItemSubCat.ItemSubCategoryName = txtItemSubCategory.Text.Trim();
                        InventoryClient proxyItemcat = new InventoryClient();
                        strRetval = proxyItemcat.AddItemSubCategory(enObjItemSubCat);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='viewItemSubCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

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
                enObjItemSubCat = null;
                strErrorMsg = null;
                enObjItemSubCat = null;
            }

        }
        private void GetItemSubCat()
        {
            ItemSubCategory enObjItemSubCat = new ItemSubCategory();
            List<ItemSubCategory> lstItemCat = new List<ItemSubCategory>();
            try
            {

                enObjItemSubCat.Action = "VD";
               
               
                using (InventoryClient proxyItemCat = new InventoryClient())
                {
                    lstItemCat = proxyItemCat.ViewItemSubCategory(enObjItemSubCat);
                }
                if (lstItemCat.Count > 0)
                {


                    ddItemCategory.DataSource = lstItemCat;
                    ddItemCategory.DataTextField = "ItemCategoryName";
                    ddItemCategory.DataValueField = "ItemCategoryId";
                    ddItemCategory.DataBind();
                     ddItemCategory.Items.Insert(0,new ListItem("--Select--","0"));

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemSubCat = null;
                lstItemCat = null;
            }
        }

        protected string ValidateControls()
        {
            if (ddItemCategory.SelectedIndex == 0)
            {
                return ddItemCategory.ClientID + ";Please select Item Category !";
            }
            if (txtItemSubCategory.Text.Trim() == string.Empty)
            {
                return txtItemSubCategory.ClientID + ";Please enter Item Sub Category Name !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtItemSubCategory, "Item Sub Category Name") != "PASS")
                {
                    return txtItemSubCategory.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtItemSubCategory, "Item Sub Category Name");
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
        protected void Submit_Click(object sender, EventArgs e)
        {
            AddItemSubCategory();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='addItemSubCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='viewItemSubCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }


       
    }
