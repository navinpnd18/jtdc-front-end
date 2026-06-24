#region Page Info
//**********************************************************************************************
// File Name             : ItemStock.aspx
// Description           : This page is for Item Stock Entry
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_INV_ITEM_STROCK_ENTRY_AED,
//                          USP_JTDC_INV_ITEM_STROCK_ENTRY_VIEW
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

 

    public partial class ItemStock : System.Web.UI.Page
    {
        Inventory.ItemStock enObjItemStock=new Inventory.ItemStock();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                txtPurchaseDate.Attributes.Add("readonly", "readonly");
                SetIntialValue();
                GetLocAndHotel();
                GetItemCat();
                TogDropDown();
                if (!string.IsNullOrEmpty(Request.QueryString["ISId"]))
                {
                    GetData();
                    ButtonText();
                }
                
            }
        }
        /// <summary>
        /// Set Drop down value as per login
        /// </summary>
        public void SetDropDownValue()
        {

            if (Session["LevelID"].ToString() == "2" || Session["LevelID"].ToString() == "1")
            {
                ddUser.SelectedIndex = 1;
                ddUser.Enabled = true;
            }
            //Tic=84
            else if (Session["LevelID"].ToString() == "84")
            {
                ddUser.SelectedIndex = 2;
                
                GetTIC();
                ddLocation.SelectedValue = Session["location"].ToString();
                ddUser.Enabled = false;
                ddLocation.Enabled = false;
            }
            //Hotel=90
            else if (Session["LevelID"].ToString() == "90")
            {
                ddUser.SelectedIndex = 3;
                ddUser.Enabled = false;
                GetLocAndHotel();
                ddLocation.Enabled = false;
                GetLocAndHotel();
                //ddHotelName.SelectedValue=
            }

        }
        private void SetIntialValue()
        {
           
            ViewState["CurrentList"] = new List<Inventory.ItemStock>();
            
        }
        private void GetItemCat()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> lstItemStock = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "IC";


                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItemStock = proxyItem.ViewItemStock(enObjItemStock);
                }
                if (lstItemStock.Count > 0)
                {


                    ddItemCategory.DataSource = lstItemStock;
                    ddItemCategory.DataTextField = "ItemCategoryName";
                    ddItemCategory.DataValueField = "ItemCategoryId";
                    ddItemCategory.DataBind();
                    ddItemCategory.Items.Insert(0, new ListItem("-- Select --", "0"));

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemStock = null;
                lstItemStock = null;
            }
        }
        private void ButtonText()
        {

            if (hdnId.Value == "0")
            {

                btnSubmit.Text = "Submit";
                btnReset.Text = "Reset";
                ancAddMore.Visible = true;

            }
            else
            {
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
                ancAddMore.Visible = false;
            }
        }

        private void GetItemSubCat()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> lstItemStock = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "SC";
                enObjItemStock.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);

                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItemStock = proxyItem.ViewItemStock(enObjItemStock);
                }
                ddItemSubCategory.Items.Clear();
                if (lstItemStock.Count > 0)
                {



                    ddItemSubCategory.DataSource = lstItemStock;
                    ddItemSubCategory.DataTextField = "ItemSubCategoryName";
                    ddItemSubCategory.DataValueField = "ItemSubCategoryId";
                    ddItemSubCategory.DataBind();




                }
                ddItemSubCategory.Items.Insert(0, new ListItem("-- Select --", "0"));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemStock = null;
                lstItemStock = null;
            }
        }
        public bool ValidateGrid()
        {
            List<Inventory.ItemStock> li = null;
            try
            {
                li = (List<Inventory.ItemStock>)ViewState["CurrentList"];
                if (li.Where(x => x.ItemCategoryId == Convert.ToInt32(ddItemCategory.SelectedValue) && x.ItemSubCategoryId == Convert.ToInt32(ddItemSubCategory.SelectedValue) && x.ItemId == Convert.ToInt32(ddItemNames.SelectedValue) &&(x.InvoiceNo==txtInvoiceNo.Text.Trim() && x.SerialNo==Convert.ToInt32(txtSerialNo.Text))).Count() > 0)
                {
                    return false;
                }


                return true;
            }
            catch (Exception ex) { throw ex; }
            finally { li = null; }
        }
        /// <summary>
        /// Fetching TIC Details
        /// </summary>
        private void GetTIC()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> lstReqIndent = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "TI";

                enObjItemStock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                //enObjReqIndent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstReqIndent = proxyItem.ViewItemStock(enObjItemStock);
                }

                if (lstReqIndent.Count > 0)
                {
                    if (lstReqIndent[0].TICId > 0)
                    {


                        ddLocation.Items.Clear();
                        ddLocation.DataSource = lstReqIndent;
                        ddLocation.DataTextField = "OfcName";
                        ddLocation.DataValueField = "TICId";
                        ddLocation.DataBind();
                        ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));


                    }
                    if (lstReqIndent[0].HotelId > 0)
                    {
                        ddHotelName.Items.Clear();
                        ddHotelName.DataSource = lstReqIndent;
                        ddHotelName.DataTextField = "HotelName";
                        ddHotelName.DataValueField = "HotelId";
                        ddHotelName.DataBind();
                        ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemStock = null;
                lstReqIndent = null;
            }
        }

        private string ValidateMastControls()
        {
           
            if (ddUser.SelectedIndex == 0)
            {
                return ddUser.ClientID + ";Please select Request By !";
            }
            if (ddLocation.SelectedIndex == 0 &&((ddUser.SelectedIndex ==3)))
            {
                return ddLocation.ClientID + ";Please select Locaton !";
            }
            if (ddLocation.SelectedIndex == 0 &&  (ddUser.SelectedIndex == 2))
            {
                return ddLocation.ClientID + ";Please select TIC !";
            }
            if (ddHotelName.SelectedIndex == 0 && ddUser.SelectedIndex ==3)
            {
                return ddHotelName.ClientID + ";Please select Hotel Name !";
            }
            if (gvItemStock.Rows.Count == 0 && hdnId.Value == "0")
            {
                return ddHotelName.ClientID + ";Please add atlest one details !";
            }
            if (txtInvoiceNo.Text !=string.Empty)
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtInvoiceNo, "Invoice No.") != "PASS")
                {
                    return txtInvoiceNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtInvoiceNo, "Invoice No.");
                }
            }
            return "1";
        
        }
        /// <summary>
        /// Visible invisible on dropdown change
        /// </summary>
        private void TogDropDown()
        {
            if (ddUser.SelectedValue == "0" || ddUser.SelectedIndex == 1)
            {

                divLocation.Visible = false;
                divHotel.Visible = false;


            }
            else if (ddUser.SelectedIndex == 2)
            {

              
                divLocation.Visible = true;
                ddLocation.Items.Clear();

                ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
                divHotel.Visible = false;
                lblLocation.Text = "TIC";

                GetTIC();
            }
            else if (ddUser.SelectedIndex == 3)
            {

               
                divLocation.Visible = true;
                divHotel.Visible = true;
                ddHotelName.Items.Clear();
                ddLocation.Items.Clear();
                ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
                lblLocation.Text = "Location";
                GetLocAndHotel();
            }
        }

        private string ValidateItemStockDtls()
        {
            if (ddItemCategory.SelectedIndex == 0)
            {
                return ddItemCategory.ClientID + ";Please select Item Category !";
            }
           
                if (ddItemNames.SelectedIndex == 0)
                {
                    return ddItemNames.ClientID + ";Please select Item SubCategory !";
                }
            
           
                if (ddItemNames.SelectedIndex == 0)
                {
                    return ddItemNames.ClientID + ";Please select Item Name !";
                }
            
            //if (txtNoOfItems.Text.Trim() == string.Empty || Convert.ToInt32(txtNoOfItems.Text.Trim()) <= 0)
            //{
            //    return txtNoOfItems.ClientID + ";Please enter valid No of Items !";
            //}
            if (!ValidateGrid() && hdnDetailID.Value == "0")
            {
                return gvItemStock.ClientID + ";Duplicate Item !";
            }
            if (hdnId.Value != "0")
            {
                if (ValidateMastControls() != "1")
                {
                    return ValidateMastControls();
                }
            }
            if (txtInvoiceNo.Text != string.Empty)
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtInvoiceNo, "Invoice No.") != "PASS")
                {
                    return txtInvoiceNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtInvoiceNo, "Invoice No.");
                }
            }
            return "1";
        }

        private void GetLocAndHotel()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> lstItemStock = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "LH";
                enObjItemStock.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                enObjItemStock.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
               // enObjItemStock.CreatedBy = 12;
                enObjItemStock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItemStock = proxyItem.ViewItemStock(enObjItemStock);
                }

                if (lstItemStock.Count > 0)
                {
                    if (lstItemStock[0].LocationId > 0)
                    {


                        ddLocation.Items.Clear();
                        ddLocation.DataSource = lstItemStock;
                        ddLocation.DataTextField = "LocationName";
                        ddLocation.DataValueField = "LocationID";
                        ddLocation.DataBind();
                        ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));


                    }
                    if (lstItemStock[0].HotelId > 0)
                    {
                        ddHotelName.Items.Clear();
                        ddHotelName.DataSource = lstItemStock;
                        ddHotelName.DataTextField = "HotelName";
                        ddHotelName.DataValueField = "HotelId";
                        ddHotelName.DataBind();
                        ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemStock = null;
                lstItemStock = null;
            }
        }
        /// <summary>
        /// Getting data for editing
        /// </summary>
        private void GetData()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> lstItemStock = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "V";
                enObjItemStock.ItemStockEntryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["ISId"]));
                enObjItemStock.PageNo = 1;
                enObjItemStock.PageSize = 10;

                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItemStock = proxyItem.ViewItemStock(enObjItemStock);

                }
                if (lstItemStock.Count > 0)
                {


                    hdnId.Value = lstItemStock[0].ItemStockEntryId.ToString();
                    ddItemCategory.SelectedValue = lstItemStock[0].ItemCategoryId.ToString();
                    GetItemSubCat();
                    ddItemSubCategory.SelectedValue = lstItemStock[0].ItemSubCategoryId.ToString();
                    GetItem();
                    ddItemNames.SelectedValue = lstItemStock[0].ItemId.ToString();
                    txtNoOfItems.Text = lstItemStock[0].NoOfItems.ToString();
                    txtPurchaseDate.Text = lstItemStock[0].PurchaseDate;
                    txtSerialNo.Text = lstItemStock[0].SerialNo.ToString();
                    txtInvoiceNo.Text = lstItemStock[0].InvoiceNo;
                    if (lstItemStock[0].HOId > 0)
                    {
                        ddUser.SelectedIndex = 1;
                    }
                    else if (lstItemStock[0].TICId > 0)
                    {
                        ddUser.SelectedIndex = 2;
                    }
                    else if (lstItemStock[0].HotelId > 0)
                    {
                        ddUser.SelectedIndex = 3;
                    }
                    TogDropDown();
                    if (ddUser.SelectedIndex == 2)
                    {
                        ddLocation.SelectedValue=lstItemStock[0].TICId.ToString();
                    }
                   
                    else if (ddUser.SelectedIndex == 3)
                    {
                        ddLocation.SelectedValue = lstItemStock[0].LocationId.ToString();
                        GetLocAndHotel();
                        ddHotelName.SelectedValue = lstItemStock[0].HotelId.ToString();
                    }
                    //ddLocation.SelectedValue = lstItemStock[0].LocationId.ToString();
                    //GetLocAndHotel();
                   // ddHotelName.SelectedValue = lstItemStock[0].HotelId.ToString();



                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemStock = null;
                lstItemStock = null;
            }
        }

        private void GetItem()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();

            List<Inventory.ItemStock> lstItemStock = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "I";
                enObjItemStock.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                enObjItemStock.ItemSubCategoryId = Convert.ToInt32(ddItemSubCategory.SelectedValue);
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItemStock = proxyItem.ViewItemStock(enObjItemStock);
                }
                ddItemNames.Items.Clear();

                if (lstItemStock.Count > 0)
                {


                    ddItemNames.DataSource = lstItemStock;
                    ddItemNames.DataTextField = "ItemName";
                    ddItemNames.DataValueField = "ItemId";
                    ddItemNames.DataBind();



                }
                ddItemNames.Items.Insert(0, new ListItem("-- Select --", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemStock = null;
                lstItemStock = null;
            }
        }
        /// <summary>
        /// Default data
        /// </summary>
        private void ResetDtlsControls()
        {
            GetItemCat();
            GetItemSubCat();
            GetItem();
            txtNoOfItems.Text = "0";
            txtPurchaseDate.Text = string.Empty;
            txtInvoiceNo.Text = string.Empty;
            txtSerialNo.Text = string.Empty;
         
        }
        /// <summary>
        /// Adding details in gridview
        /// </summary>
        private void AddMore()
        {
            List<Inventory.ItemStock> liItemStock = (List<Inventory.ItemStock>)ViewState["CurrentList"];
            Inventory.ItemStock objEnItemStock = new Inventory.ItemStock();
            try
            {


                objEnItemStock.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                objEnItemStock.ItemCategoryName = ddItemCategory.SelectedItem.Text;

                objEnItemStock.ItemSubCategoryId = Convert.ToInt32(ddItemSubCategory.SelectedValue);
                objEnItemStock.ItemSubCategoryName = ddItemSubCategory.SelectedItem.Text;

                objEnItemStock.ItemId = Convert.ToInt32(ddItemNames.SelectedValue);
                objEnItemStock.ItemName = ddItemNames.SelectedItem.Text;

                objEnItemStock.PurchaseDate = txtPurchaseDate.Text;
                objEnItemStock.SerialNo = Convert.ToInt32(txtSerialNo.Text);
                objEnItemStock.InvoiceNo = txtInvoiceNo.Text.Trim();

                objEnItemStock.NoOfItems = 1;
                //objEnItemStock.NoOfItems = Convert.ToInt32(txtNoOfItems.Text.Trim());
                if (hdnDetailID.Value == "0")
                {
                    liItemStock.Add(objEnItemStock);
                }
                else if (hdnDetailID.Value == "1")
                {
                    liItemStock.RemoveAt((int)ViewState["rowindex"]);
                    liItemStock.Insert((int)ViewState["rowindex"], objEnItemStock);
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                    hdnDetailID.Value = "0";

                }
                ViewState["CurrentList"] = liItemStock;
                gvItemStock.DataSource = liItemStock;
                gvItemStock.DataBind();
                ResetDtlsControls();


            }

            catch (Exception ex)
            {
            }
            finally
            {
                liItemStock = null;
                objEnItemStock = null;
            }
        }
        private void AddItemStock()
        {
            string strMsg = string.Empty;
            Inventory.ItemStock ObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> li = new List<Inventory.ItemStock>();
            Inventory.ItemStock objXml = new Inventory.ItemStock();
            int intOut = 0;
            try
            {
                if ((strMsg = ValidateMastControls()) == "1")
                {
                    if (hdnId.Value == "0")
                    {
                        ObjItemStock.Action = "A";
                        ObjItemStock.STOCK_ENTRY_XML = (List<Inventory.ItemStock>)ViewState["CurrentList"];
                        if (ddUser.SelectedIndex == 1)
                        {
                            ObjItemStock.HOId = 1;
                        }
                        else if (ddUser.SelectedIndex == 2)
                        {
                            ObjItemStock.TICId = Convert.ToInt32(ddLocation.SelectedValue);
                        }
                        else if (ddUser.SelectedIndex == 3)
                        {
                            ObjItemStock.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                            ObjItemStock.HotelId= Convert.ToInt32(ddHotelName.SelectedValue);
                        }
                        ObjItemStock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                        using (InventoryClient proxyItemStock = new InventoryClient())
                        {
                            strMsg = proxyItemStock.AddItemStock(ObjItemStock);

                        }
                        if (int.TryParse(strMsg, out intOut))
                        {
                            strMsg = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                        }

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg + "');window.location='ItemStock.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }
                    else
                    {


                            ObjItemStock.Action = "U";
                            if (ddUser.SelectedIndex == 1)
                            {
                                ObjItemStock.HOId = 1;
                            }
                            else if (ddUser.SelectedIndex == 2)
                            {
                                ObjItemStock.TICId = Convert.ToInt32(ddLocation.SelectedValue);
                            }
                            else if (ddUser.SelectedIndex == 3)
                            {
                                objXml.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                                objXml.LocationId = Convert.ToInt32(ddHotelName.SelectedValue);
                            }
                            objXml.ItemStockEntryId = Convert.ToInt32(hdnId.Value);
                            objXml.ItemId = Convert.ToInt32(ddItemNames.SelectedValue);
                            objXml.SerialNo = Convert.ToInt32(txtSerialNo.Text);
                            objXml.InvoiceNo = txtInvoiceNo.Text.Trim();
                            objXml.PurchaseDate = txtPurchaseDate.Text;
                            objXml.NoOfItems = Convert.ToInt32(txtNoOfItems.Text);
                            li.Add(objXml);
                            ObjItemStock.STOCK_ENTRY_XML = li;
                            ObjItemStock.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                            ObjItemStock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                            using (InventoryClient proxyItemStock = new InventoryClient())
                            {
                                strMsg = proxyItemStock.AddItemStock(ObjItemStock);

                            }
                            if (int.TryParse(strMsg, out intOut))
                            {
                                strMsg = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                            }

                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg + "');window.location='viewItemStock.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        

                    }
                    

                }
               
                else
                {

                    string[] outValues = strMsg.Split(';');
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
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            finally
            {
                strMsg = null;
                ObjItemStock = null;
                objXml = null;
                li = null;
            }
        }
        protected void ddItemCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetItemSubCat();
            GetItem();
        }

        protected void ddItemSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetItem();
        }

        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            try
            {
                string msg = string.Empty;
                if ((msg = ValidateItemStockDtls()) == "1")
                {
                    AddMore();
                }
                else
                {
                    string[] outValues = msg.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }

            }
            catch (Exception ex) { throw ex; }
            finally { }
        }

        protected void gvItemStock_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            List<Inventory.ItemStock> li = (List<Inventory.ItemStock>)ViewState["CurrentList"];
            try
            {
                ViewState["rowindex"] = e.RowIndex;

                ddItemCategory.SelectedValue = li[e.RowIndex].ItemCategoryId.ToString();
                GetItemCat();
                ddItemSubCategory.SelectedValue = li[e.RowIndex].ItemSubCategoryId.ToString();
                GetItemSubCat();
                ddItemNames.SelectedValue = li[e.RowIndex].ItemId.ToString();
                txtNoOfItems.Text = li[e.RowIndex].NoOfItems.ToString();
                txtSerialNo.Text = li[e.RowIndex].SerialNo.ToString();
                txtInvoiceNo.Text = li[e.RowIndex].InvoiceNo.ToString();
                txtPurchaseDate.Text = li[e.RowIndex].PurchaseDate.ToString();
                ViewState["CurrentList"] = li;
                hdnDetailID.Value = "1";
                ancAddMore.InnerHtml = "Update";


            }
            catch
            {
            }
            finally
            {
                li = null;
            }
        }

        protected void gvItemStock_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            List<Inventory.ItemStock> li = null;
            try
            {
                li = (List<Inventory.ItemStock>)ViewState["CurrentList"];
                li.RemoveAt(e.RowIndex);
                ViewState["CurrentList"] = li;
                gvItemStock.DataSource = li;
                gvItemStock.DataBind();
                ResetDtlsControls();
                ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
               
            }
            catch (Exception ex) { throw ex; }
            finally { li = null; }
        }

     
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddItemStock();
        }

        protected void ddLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddUser.SelectedIndex == 3)
            {
                ddHotelName.Items.Clear();

                ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                GetLocAndHotel();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Are you sure, Want to Reset? '))window.location='ItemStock.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Are you sure, Want to Reset? '))window.location='viewItemStock.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }

        protected void ddUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            TogDropDown();
        }

       

       

    }
