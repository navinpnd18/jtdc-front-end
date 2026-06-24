#region Page Info
//**********************************************************************************************
// File Name             : addItemMaster.aspx
// Description           : This page Add Item Master
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_INV_ITEM_AED,USP_JTDC_INV_ITEM_VIEW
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



    public partial class addItemMaster : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetItemCat();
                
                if (!string.IsNullOrEmpty(Request.QueryString["IId"]))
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
            Item enObjItem = new Item();
            List<Item> lstItem = new List<Item>();
            try
            {

                enObjItem.Action = "V";
                enObjItem.ItemId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["IId"]));
                enObjItem.PageNo = 1;
                enObjItem.PageSize = 10;
               
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItem = proxyItem.ViewItem(enObjItem);
                   
                }
                if (lstItem.Count > 0)
                {

                    
                    hdnId.Value = lstItem[0].ItemId.ToString();
                    ddItemCategory.SelectedValue = lstItem[0].ItemCategoryId.ToString();
                    GetItemSubCat();
                    ddItemSubCategory.SelectedValue = lstItem[0].ItemSubCategoryId.ToString();
                    txtItemName.Text = lstItem[0].ItemName;
                   


                }
               
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItem = null;
                lstItem = null;
            }
        }

        private void GetItemSubCat()
        {
            Item enObjItem = new Item();
            List<Item> lstItem = new List<Item>();
            try
            {

                enObjItem.Action = "SC";
                enObjItem.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);

                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItem = proxyItem.ViewItem(enObjItem);
                }
                ddItemSubCategory.Items.Clear();
                ddItemSubCategory.Items.Insert(0, new ListItem("--Select--", "0"));
                if (lstItem.Count > 0)
                {


                    ddItemSubCategory.DataSource = lstItem;
                    ddItemSubCategory.DataTextField = "ItemSubCategoryName";
                    ddItemSubCategory.DataValueField = "ItemSubCategoryId";
                    ddItemSubCategory.DataBind();
                    ddItemSubCategory.Items.Insert(0, new ListItem("--Select--", "0"));
                    

                }
                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItem = null;
                lstItem = null;
            }
        }
        private void GetItemCat()
        {
            Item enObjItem = new Item();
            List<Item> lstItem = new List<Item>();
            try
            {

                enObjItem.Action = "IC";


                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItem = proxyItem.ViewItem(enObjItem);
                }
                if (lstItem.Count > 0)
                {


                    ddItemCategory.DataSource = lstItem;
                    ddItemCategory.DataTextField = "ItemCategoryName";
                    ddItemCategory.DataValueField = "ItemCategoryId";
                    ddItemCategory.DataBind();
                    ddItemCategory.Items.Insert(0, new ListItem("--Select--", "0"));

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItem = null;
                lstItem = null;
            }
        }
        private string ValidateControls()
        {
            if (ddItemCategory.SelectedIndex == 0)
            {
                return ddItemCategory.ClientID + ";Please select Item Category !";
            }
            
            if (txtItemName.Text.Trim() == string.Empty)
            {
                return txtItemName.ClientID + ";Please enter Item  !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtItemName, "Item") != "PASS")
                {
                    return txtItemName.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtItemName, "Item");
                }

            }
            return "1";
        }
        private void AddItemMaster()
        {
            Item enObjItem = null;
            string strErrorMsg = string.Empty;
            string strRetval = string.Empty;
            try
            {
                if ((strErrorMsg = ValidateControls()) == "1")
                {
                    enObjItem = new Item();
                   
                    if (hdnId.Value == "0")
                    {
                        enObjItem.Action = "A";
                        enObjItem.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                        enObjItem.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                        enObjItem.ItemSubCategoryId = Convert.ToInt32(ddItemSubCategory.SelectedValue);
                        enObjItem.ItemName = txtItemName.Text.Trim();
                        using (InventoryClient proxyItem = new InventoryClient())
                        {
                            strRetval = proxyItem.AddItem(enObjItem);
                            strRetval = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strRetval + "');window.location='addItemMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }

                    }
                    else
                    {
                        enObjItem.Action = "U";
                        enObjItem.ItemId = Convert.ToInt32(hdnId.Value);
                        enObjItem.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                        enObjItem.ItemSubCategoryId = Convert.ToInt32(ddItemSubCategory.SelectedValue);
                        enObjItem.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjItem.ItemName= txtItemName.Text.Trim();

                        using (InventoryClient proxyItemcat = new InventoryClient())
                        {
                            strRetval = proxyItemcat.AddItem(enObjItem);
                            strRetval = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strRetval + "');window.location='viewItemMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }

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
                enObjItem = null;
                strErrorMsg = null;
                strRetval = null;
              
            }

        }
        protected void ddItemCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetItemSubCat();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddItemMaster();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='addItemMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='viewItemMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }

       
    }
