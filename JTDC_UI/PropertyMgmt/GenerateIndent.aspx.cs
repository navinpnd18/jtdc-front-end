using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using System.Globalization;

using Inventory;


    public partial class GenerateIndent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetIntialValue();
                TogDropDown();
                GetItemCat();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        private void TogDropDown()
        {
            if (ddUser.SelectedValue == "0" || ddUser.SelectedIndex==1)
            {
             
                divLocation.Visible = false;
                divHotel.Visible = false;
           

            }
            else if(ddUser.SelectedIndex==2)
            {

             
                divLocation.Visible = true;
                divHotel.Visible = false;
                ddLocation.Items.Clear();
                ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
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
        private void SetIntialValue()
        {
            ViewState["CurrentList"]=new List<ReqIndent>();
        }
        /// <summary>
        /// Fetching Itemcategory
        /// </summary>
        private void GetItemCat()
        {
            ReqIndent enObjReqIndent = new ReqIndent();
            List<ReqIndent> lstReqIndent = new List<ReqIndent>();
            try
            {

                enObjReqIndent.Action = "IC";


                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstReqIndent = proxyItem.ViewReqIndent(enObjReqIndent);
                }
                if (lstReqIndent.Count > 0)
                {


                    ddItemCategory.DataSource = lstReqIndent;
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
                enObjReqIndent = null;
                lstReqIndent = null;
            }
        }
        /// <summary>
        /// Fetching Subvategory
        /// </summary>
        private void GetItemSubCat()
        {
            ReqIndent enObjReqIndent = new ReqIndent();
            List<ReqIndent> lstReqIndent = new List<ReqIndent>();
            try
            {

                enObjReqIndent.Action = "SC";
                enObjReqIndent.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);

                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstReqIndent = proxyItem.ViewReqIndent(enObjReqIndent);
                }
                ddItemSubCategory.Items.Clear();
                if (lstReqIndent.Count > 0)
                {


                    
                    ddItemSubCategory.DataSource = lstReqIndent;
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
                enObjReqIndent = null;
                lstReqIndent = null;
            }
        }
        public bool ValidateGrid()
        {
            List<ReqIndent> li=null;
            try
            {
                li = (List<ReqIndent>)ViewState["CurrentList"];
                if(li.Where(x=>x.ItemCategoryId==Convert.ToInt32(ddItemCategory.SelectedValue) && x.ItemSubCategoryId==Convert.ToInt32(ddItemSubCategory.SelectedValue) && x.ItemId==Convert.ToInt32(ddItemNames.SelectedValue) ).Count()>0)
                {
                    return false;
                }


                return true;
            }
            catch (Exception ex) { throw ex; }
            finally { li = null; }
        }
        /// <summary>
        /// Validating all controls when we submit
        /// </summary>
        /// <returns></returns>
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
            if (gvReqIndent.Rows.Count == 0)
            {
                return ddHotelName.ClientID + ";Please add atlest one details !";
            }
            return "1";
        }
        /// <summary>
        /// Validating Item details controls
        /// </summary>
        /// <returns></returns>
        private string ValidateReqIndentDtls()
        {
            if (ddItemCategory.SelectedIndex == 0)
            {
                return ddItemCategory.ClientID + ";Please select Item Category !";
            }
            if (ddItemNames.SelectedIndex == 0)
            {
                return ddItemNames.ClientID + ";Please select Item Name !";
            }
            if (txtNoOfItems.Text.Trim() == string.Empty || Convert.ToInt32(txtNoOfItems.Text.Trim()) <= 0)
            {
                return txtNoOfItems.ClientID + ";Please enter valid No of Items !";
            }
            if (!ValidateGrid() && hdnDetailID.Value=="0")
            {
                return gvReqIndent.ClientID + ";Duplicate Item !";
            }
            return "1";
        }
        /// <summary>
        /// Fetching TIC Details
        /// </summary>
        private void GetTIC()
        {
            ReqIndent enObjReqIndent = new ReqIndent();
            List<ReqIndent> lstReqIndent = new List<ReqIndent>();
            try
            {

                enObjReqIndent.Action = "TI";

                enObjReqIndent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                //enObjReqIndent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstReqIndent = proxyItem.ViewReqIndent(enObjReqIndent);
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
                enObjReqIndent = null;
                lstReqIndent = null;
            }
        }
        /// <summary>
        /// Fetching Location and Hotel Name
        /// </summary>
        private void GetLocAndHotel()
        {
            ReqIndent enObjReqIndent = new ReqIndent();
            List<ReqIndent> lstReqIndent = new List<ReqIndent>();
            try
            {

                enObjReqIndent.Action = "LH";
                enObjReqIndent.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                enObjReqIndent.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                enObjReqIndent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                //enObjReqIndent.CreatedBy = 12;
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstReqIndent = proxyItem.ViewReqIndent(enObjReqIndent);
                }

                if (lstReqIndent.Count > 0)
                {
                    if (lstReqIndent[0].LocationId > 0)
                    {


                        ddLocation.Items.Clear();
                        ddLocation.DataSource = lstReqIndent;
                        ddLocation.DataTextField = "LocationName";
                        ddLocation.DataValueField = "LocationID";
                        ddLocation.DataBind();
                        ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));


                    }
                    ddHotelName.Items.Clear();
                    if (lstReqIndent[0].HotelId > 0)
                    {
                        
                        ddHotelName.DataSource = lstReqIndent;
                        ddHotelName.DataTextField = "HotelName";
                        ddHotelName.DataValueField = "HotelId";
                        ddHotelName.DataBind();
                       
                    }
                    ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjReqIndent = null;
                lstReqIndent = null;
            }
        }
        /// <summary>
        /// Fetching Item
        /// </summary>
        private void GetItem()
        {
            ReqIndent enObjReqIndent = new ReqIndent();
            List<ReqIndent> lstReqIndent = new List<ReqIndent>();
            try
            {

                enObjReqIndent.Action = "I";
                enObjReqIndent.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                enObjReqIndent.ItemSubCategoryId = Convert.ToInt32(ddItemSubCategory.SelectedValue);
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstReqIndent = proxyItem.ViewReqIndent(enObjReqIndent);
                }
                ddItemNames.Items.Clear();

                if (lstReqIndent.Count > 0)
                {


                    ddItemNames.DataSource = lstReqIndent;
                    ddItemNames.DataTextField = "ItemName";
                    ddItemNames.DataValueField = "ItemId";
                    ddItemNames.DataBind();
                   


                }
                ddItemNames.Items.Insert(0, new ListItem("-- Select --", "0"));
                
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "alert('There is an Error in this page');", true);
            }
            finally
            {
                enObjReqIndent = null;
                lstReqIndent = null;
            }
        }
        private void ResetDtlsControls()
        {
            GetItemCat();
            GetItemSubCat();
            GetItem();
            txtNoOfItems.Text= "0";
        }
        /// <summary>
        /// Adding value to gridview
        /// </summary>
        private void AddMore()
        {
            List<ReqIndent> liReqIndent = (List<ReqIndent>)ViewState["CurrentList"];
            ReqIndent objEnReqIndent = new ReqIndent();
            try
            {
               
                   
                    objEnReqIndent.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                    objEnReqIndent.ItemCategoryName = ddItemCategory.SelectedItem.Text;

                    objEnReqIndent.ItemSubCategoryId = Convert.ToInt32(ddItemSubCategory.SelectedValue);
                    objEnReqIndent.ItemSubCategoryName = ddItemSubCategory.SelectedItem.Text;

                    objEnReqIndent.ItemId = Convert.ToInt32(ddItemNames.SelectedValue);
                    objEnReqIndent.ItemName = ddItemNames.SelectedItem.Text;

                    objEnReqIndent.NoOfItems = Convert.ToInt32(txtNoOfItems.Text.Trim());
                    if (hdnDetailID.Value == "0")
                    {
                        liReqIndent.Add(objEnReqIndent);
                    }
                    else if (hdnDetailID.Value == "1")
                    {
                        liReqIndent.RemoveAt((int)ViewState["rowindex"]);
                        liReqIndent.Insert((int)ViewState["rowindex"], objEnReqIndent);
                        ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                        hdnDetailID.Value = "0";
                                        
                    }
                    ViewState["CurrentList"] = liReqIndent;
                    gvReqIndent.DataSource = liReqIndent;
                    gvReqIndent.DataBind();
                    ResetDtlsControls();
              
                
            }

            catch (Exception ex)
            {
            }
            finally
            {
                liReqIndent = null;
                objEnReqIndent = null;
            }
        }
        private void AddReqIndent()
        {
            string strMsg = string.Empty;
            string strReqNo = string.Empty;
            ReqIndent ObjReqIndent = new ReqIndent();
            try
            {
                if ((strMsg = ValidateMastControls()) == "1")
                {
                    ObjReqIndent.Action = "A";
                   
                    if (ddUser.SelectedIndex == 3)
                    {
                        ObjReqIndent.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                        ObjReqIndent.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                    }
                    else if (ddUser.SelectedIndex == 1)
                    {
                        ObjReqIndent.HOId = Convert.ToInt32(ddUser.SelectedValue);
                    }
                    else if(ddUser.SelectedIndex==2)
                    {
                        ObjReqIndent.TICId = Convert.ToInt32(ddLocation.SelectedValue);
                    }
                    
                    ObjReqIndent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    ObjReqIndent.REQ_INDENT_XML = (List<ReqIndent>)ViewState["CurrentList"];
                    using (InventoryClient proxyReqIndent = new InventoryClient())
                    {
                        strMsg = proxyReqIndent.AddReqIndent(ObjReqIndent);

                    }
                    if (strMsg.Contains(";"))
                    {
                        strReqNo = strMsg.Split(';')[1];
                        strMsg = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg.Split(';')[0]));
                        
                       // ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strReqNo + "')", true);
                    }
                    else
                    {
                        strMsg = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    }
                    
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg + "Request No is:-"+strReqNo+"');window.location='GenerateIndent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg.Split(';')[1] + "');", true);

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
                ObjReqIndent = null;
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
                if ((msg =ValidateReqIndentDtls() ) == "1")
                {
                    AddMore();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + msg.Split(';')[1] + "');", true);
                }

            }
            catch (Exception ex) { throw ex; }
            finally { }
        }

        protected void gvReqIndent_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            List<ReqIndent> li = (List<ReqIndent>)ViewState["CurrentList"];
            try
            {
                ViewState["rowindex"] = e.RowIndex;
                GetItemCat();
                ddItemCategory.SelectedValue = li[e.RowIndex].ItemCategoryId.ToString();
                GetItemSubCat();
                ddItemSubCategory.SelectedValue = li[e.RowIndex].ItemSubCategoryId.ToString();
                GetItem();
                ddItemNames.SelectedValue = li[e.RowIndex].ItemId.ToString();
                txtNoOfItems.Text = li[e.RowIndex].NoOfItems.ToString();
                ViewState["CurrentList"] = li;
                hdnDetailID.Value = "1";
                ancAddMore.InnerHtml="Update";
           

            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + ex.ToString() + "');", true);
            }
            finally
            {
                li = null;
            }
        }

        protected void gvReqIndent_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            List<ReqIndent> li = null;
            try
            {
                li=(List<ReqIndent>)ViewState["CurrentList"];
                li.RemoveAt(e.RowIndex);
                gvReqIndent.DataSource = li;
                gvReqIndent.DataBind();
                ViewState["CurrentList"] = li;
                ResetDtlsControls();
                ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                hdnDetailID.Value = "0";
                
            }
            catch (Exception ex) { throw ex; }
            finally{li=null;}
        }

        protected void gvReqIndent_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddReqIndent();
        }

        protected void ddLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddUser.SelectedIndex == 3)
            {
                ddHotelName.Items.Clear();
               
                ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                GetLocAndHotel();
            }
            if (ddUser.SelectedIndex == 2)
            {
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click","if(confirm('Do you want to Cancel?'))window.location='GenerateIndent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }

        protected void ddUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            TogDropDown();
        }

       
    }
