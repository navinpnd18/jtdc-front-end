using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using Inventory;

using System.ServiceModel;


    public partial class viewItemCategory : System.Web.UI.Page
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
        
        protected void FillGridview(int pageIndex, int PageSize)
        {
            ItemCategory enItemCat = new ItemCategory();
            List<ItemCategory> lstItemCategory = new List<ItemCategory>();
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
                using (InventoryClient prxyItemCat = new InventoryClient())
                {
                    lstItemCategory = prxyItemCat.ViewItemCategory(enItemCat);
                }
                gvItemCategory.DataSource = lstItemCategory;
                gvItemCategory.DataBind();

                if (gvItemCategory.Rows.Count > 0)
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
            ItemCategory enObjItemCat = new ItemCategory();
            string strRetval = string.Empty;
            string strMessage = string.Empty;
            try
            {
                for (int rowNo = 0; rowNo < gvItemCategory.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvItemCategory.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strDltMngRevId += gvItemCategory.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strDltMngRevId))
                {
                    strDltMngRevId = strDltMngRevId.Trim(',');
                    enObjItemCat.ItemCategoryIds = strDltMngRevId;
                    enObjItemCat.Action = "D";
                    enObjItemCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    InventoryClient dltObjProxy = new InventoryClient();
                    strRetval = dltObjProxy.AddItemCategory(enObjItemCat);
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



        protected void gvItemCategory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }

        protected void Action_Click(object sender, EventArgs e)
        {
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
            string url = "addItemCategory.aspx?ICId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddSize.SelectedValue);
            Response.Redirect(url);

        }
}
