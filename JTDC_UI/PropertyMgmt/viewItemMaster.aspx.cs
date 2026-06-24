using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using Inventory;

using System.ServiceModel;


    public partial class viewItemMaster : System.Web.UI.Page
    {

        List<Item> lstItem;
        int pageIndex = 1;
        int pageSize = 10;
        public string strMessage = string.Empty;

        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyPaging();
            if (!Page.IsPostBack)
            {

                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }

                
                GetItemCat();
                FillGridview(pageIndex,pageSize);
            }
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
            Item enItem = new Item();
            lstItem = new List<Item>();
            try
            {
                enItem.Action = "V";
                enItem.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
                enItem.ItemSubCategoryId = Convert.ToInt32(ddItemSubCategory.SelectedValue);
                if (ddSize.SelectedValue != "10")
                {
                    enItem.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enItem.PageSize = 10;

                }
                enItem.PageNo = pageIndex;
                using (InventoryClient prxyItem = new InventoryClient())
                {
                    lstItem = prxyItem.ViewItem(enItem);
                }
                gvItem.DataSource = lstItem;
                gvItem.DataBind();

                if (gvItem.Rows.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstItem[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstItem[0].TotalCount));

                }
                else
                {
                    btnDelete.Visible = false;
                    divPaging.Visible = false;
                    divPagingShow.Visible = false;
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enItem = null;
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


#endregion

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string strDltItem = string.Empty;
            Item enItem = new Item();
            string strRetval = string.Empty;
            
            try
            {
                for (int rowNo = 0; rowNo < gvItem.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvItem.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strDltItem += gvItem.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strDltItem))
                {
                    strDltItem = strDltItem.Trim(',');
                    enItem.ItemIds = strDltItem;
                    enItem.Action = "D";
                    enItem.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (InventoryClient dltObjProxy = new InventoryClient())
                    {
                        strRetval = dltObjProxy.AddItem(enItem);
                    }
                    strRetval = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strRetval + "');", true);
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
                enItem = null;
                strDltItem = null;
                strRetval = null;
                
            }
        }
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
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

        protected void ddItemCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetItemSubCat();
        }


        protected void gvItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }
        protected void Action_Click(object sender, EventArgs e)
        {
            

            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
            string url = "addItemMaster.aspx?IId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddSize.SelectedValue);
            Response.Redirect(url);

        }
}
