#region Page Info
//**********************************************************************************************
// File Name             : viewFoodItemRate.aspx
// Description           : This page view and delete food item rate
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :23-03-2016
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_FOOD_ITEM_RATE_AED,USP_JTDC_HM_FOOD_ITEM_RATE_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FoodItem;

using System.ServiceModel;
using System.Globalization;


    public partial class viewFoodItemRate : System.Web.UI.Page
    {
        int pageIndex = 1;
        int pageSize = 10;
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyPaging();
            if (!Page.IsPostBack)
            {
                GetHotel();
                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }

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
        /// Fetching all the hotels
        /// </summary>
        private void GetHotel()
        {

            List<FoodItemE> liFoodItemE = new List<FoodItemE>();
            FoodItemE objFoodItemE = new FoodItemE();
            try
            {
                objFoodItemE.Action = "H";
                objFoodItemE.CreatedBy=Convert.ToInt32(Session["UserId"].ToString());
                using (FoodItemClient proxyFc = new FoodItemClient())
                {
                    liFoodItemE = proxyFc.ViewFoodItemRate(objFoodItemE);
                }
                ddHotel.Items.Clear();
                ddHotel.DataSource = liFoodItemE;
                ddHotel.DataTextField = "HotelName";
                ddHotel.DataValueField = "HotelId";
                ddHotel.DataBind();
                ddHotel.Items.Insert(0, new ListItem("-- Select --", "0"));
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", ex.ToString(), true);
            }
            finally
            {
                liFoodItemE = null;
                objFoodItemE = null;
            }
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
        /// <summary>
        /// Fill gridview with Food item rate details
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="PageSize"></param>
        protected void FillGridview(int pageIndex, int PageSize)
        {
            FoodItemE enItemCat = new FoodItemE();
            List<FoodItemE> lstItemCategory = new List<FoodItemE>();
            try
            {
                enItemCat.Action = "V";
                enItemCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                if (ddSize.SelectedValue != "10")
                {
                    enItemCat.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enItemCat.PageSize = 10;

                }
                enItemCat.PageNo = pageIndex;
                enItemCat.HotelId = Convert.ToInt32(ddHotel.SelectedValue);
                using (FoodItemClient prxyItemCat = new FoodItemClient())
                {
                    lstItemCategory = prxyItemCat.ViewFoodItemRate(enItemCat);
                }
                gvFoodItemRate.DataSource = lstItemCategory;
                gvFoodItemRate.DataBind();

                if (gvFoodItemRate.Rows.Count > 0)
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
                for (int rowNo = 0; rowNo < gvFoodItemRate.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvFoodItemRate.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strDltMngRevId += gvFoodItemRate.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strDltMngRevId))
                {
                    strDltMngRevId = strDltMngRevId.Trim(',');
                    enObjItemCat.FoodItemRateIds = strDltMngRevId;
                    enObjItemCat.Action = "D";
                    enObjItemCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (FoodItemClient dltObjProxy = new FoodItemClient())
                    {
                        strRetval = dltObjProxy.AddFoodItemRate(enObjItemCat);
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
            FillGridview(pageIndex, pageSize);
        }

    }
