#region Page Info
//**********************************************************************************************
// File Name             : viewFoodItemCategory.aspx
// Description           : This page view food item category
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :22-03-2016
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_FOOD_ITEM_CAT_AED,USP_JTDC_HM_FOOD_ITEM_CAT_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using FoodItem;

using System.ServiceModel;


    public partial class viewFoodItemCategory : System.Web.UI.Page
    {
        int pageIndex = 1;
        int pageSize = 10;
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyPaging();
            if (!Page.IsPostBack)
            {
                //FillHotel();
                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }
                FillFoodCategory();
                FillGridview(pageIndex, pageSize);


            }
        }
        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }
        #region Mamber Function
        protected void ApplyPaging()
        {
            this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);
            int tableDataCount = 1;
            string defaultInitialValueForHiddenControl = "Blank Value";
            int indexFromPreviousDataRetrieval = 1;
            if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
            {
                indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
            }
            uclPager.PreviousIndex = indexFromPreviousDataRetrieval;
            uclPager.PreAddAllLinks(tableDataCount, pageSize, indexFromPreviousDataRetrieval);
        }
        /// <summary>
        /// To show page index and total records
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecords"></param>
        private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
        {

            litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
            litTotalRecord.Text = totalRecords.ToString();
            int last = (((pageNumber - 1) * pageSize) + pageSize);
            litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
            hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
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
        protected void FillGridview(int pageIndex, int PageSize)
        {
            FoodItemE enItemCat = new FoodItemE();
            List<FoodItemE> lstItemCategory = new List<FoodItemE>();
            try
            {
                enItemCat.Action = "V";

                if (ddSize.SelectedValue != "10")
                {
                    enItemCat.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enItemCat.PageSize = 10;

                }
                enItemCat.PageNo = pageIndex;

                if (CommonHelper.ValidateTextbox_First_Char(txtFoodItem, "Food Item")!="PASS")
                {
                    txtFoodItem.Focus();
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.ValidateTextbox_First_Char(txtFoodItem, "Food Item") + "');", true);
                }
                enItemCat.FoodItem = txtFoodItem.Text.Trim();
                enItemCat.FoodItemCatId = Convert.ToInt32(ddlFoodItemCategory.SelectedValue);
                using (FoodItemClient prxyItemCat = new FoodItemClient())
                {
                    lstItemCategory = prxyItemCat.ViewFoodItem(enItemCat);
                }
                gvFoodItemCategory.DataSource = lstItemCategory;
                gvFoodItemCategory.DataBind();

                if (gvFoodItemCategory.Rows.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstItemCategory[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstItemCategory[0].TotalCount));

                }
                else
                {
                    btnDelete.Visible = false;
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enItemCat = null;
                lstItemCategory = null;
            }
        }
        #endregion

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string strDltMngRevId = string.Empty;
            FoodItemE enObjItemCat = new FoodItemE();
            string strRetval = string.Empty;
            string strMessage = string.Empty;
            try
            {
                for (int rowNo = 0; rowNo < gvFoodItemCategory.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvFoodItemCategory.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strDltMngRevId += gvFoodItemCategory.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strDltMngRevId))
                {
                    strDltMngRevId = strDltMngRevId.Trim(',');
                    enObjItemCat.FoodItemCatIds = strDltMngRevId;
                    enObjItemCat.Action = "D";
                    enObjItemCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (FoodItemClient dltObjProxy = new FoodItemClient())
                    {
                        strRetval = dltObjProxy.AddFoodItem(enObjItemCat);
                    }
                    
                    strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');", true);
                    FillGridview(pageIndex, pageSize);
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
                strDltMngRevId = null;
                strRetval = null;
                strMessage = null;
            }
        }




        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageIndex = uclPager.CurrentClickedIndex;
            FillGridview(pageIndex, pageSize);
        }

        protected void ddsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            if (CommonHelper.Validate_Regex_Alphanumeric_SplChar1(txtFoodItem, "Food Item") == "PASS")
            {
                FillGridview(pageIndex, pageSize);
            }
            else
            {

                txtFoodItem.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric_SplChar1(txtFoodItem, "Food Item") + "');", true);

            }
        }
       
           protected void Action_Click(object sender, EventArgs e)
        {
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

            string url = "addFoodItemCategory.aspx?FId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddSize.SelectedValue);
            Response.Redirect(url);

        }
    }
