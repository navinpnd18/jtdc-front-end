using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using Inventory;

using System.ServiceModel;


    public partial class ArchiveItemStock : System.Web.UI.Page
    {
        List<Inventory.ItemStock> lstItemStock;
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


                TogDropDown();
                FillGridview(pageIndex, pageSize);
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
        private void GetHotel()
        {
            Inventory.ItemStock objItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> liItemStock = new List<Inventory.ItemStock>();
            objItemStock.Action = "H";
            using (InventoryClient ic = new InventoryClient())
            {
                liItemStock = ic.ViewItemStock(objItemStock);
            }
            ddHotelName.DataSource = liItemStock;
            ddHotelName.DataValueField = "HotelId";
            ddHotelName.DataTextField = "HotelName";
            ddHotelName.DataBind();
            ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
        }
        protected void FillGridview(int pageIndex, int PageSize)
        {
            Inventory.ItemStock enItemStock = new Inventory.ItemStock();
            lstItemStock = new List<Inventory.ItemStock>();
            try
            {
                enItemStock.Action = "VA";
                
                if (ddUser.SelectedIndex == 1)
                {
                    enItemStock.HOId = 1;
                }
                else if (ddUser.SelectedIndex == 2)
                {
                    enItemStock.TICId = Convert.ToInt32(ddLocation.SelectedValue);
                }
                else if (ddUser.SelectedIndex == 3)
                {
                    enItemStock.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                    enItemStock.LocationId = Convert.ToInt32(ddHotelName.SelectedValue);
                }


                if (ddSize.SelectedValue != "10")
                {
                    enItemStock.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enItemStock.PageSize = 10;

                }
                enItemStock.PageNo = pageIndex;

                enItemStock.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                using (InventoryClient prxyItem = new InventoryClient())
                {
                    lstItemStock = prxyItem.ViewItemStock(enItemStock);
                }
                gvItemStock.DataSource = lstItemStock;
                gvItemStock.DataBind();

                if (gvItemStock.Rows.Count > 0)
                {

                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstItemStock[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstItemStock[0].TotalCount));

                }
                else
                {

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
                enItemStock = null;
                lstItemStock = null;
            }
        }

        /// <summary>
        /// Dropdown visible and invisible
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

                ddLocation.Items.Clear();


                ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
                divLocation.Visible = true;
                divHotel.Visible = false;
                lblLocation.Text = "TIC";

                GetTIC();
            }
            else if (ddUser.SelectedIndex == 3)
            {

                ddHotelName.Items.Clear();
                ddLocation.Items.Clear();
                ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
                divLocation.Visible = true;
                divHotel.Visible = true;
                lblLocation.Text = "Location";
                GetLocAndHotel();
            }
        }

        /// <summary>
        /// Location and Hotel details
        /// </summary>
        private void GetLocAndHotel()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> lstItemStock = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "LH";
                enObjItemStock.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                enObjItemStock.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                //enObjItemStock.CreatedBy = 12;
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
        /// Tic Details
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        #endregion

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string strDltItem = string.Empty;
            Inventory.ItemStock enItemStock = new Inventory.ItemStock();
            string strRetval = string.Empty;
            int intParam = 0;
            try
            {
                for (int rowNo = 0; rowNo < gvItemStock.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvItemStock.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strDltItem += gvItemStock.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strDltItem))
                {
                    strDltItem = strDltItem.Trim(',');
                    enItemStock.ItemStockEntryIds = strDltItem;
                    enItemStock.Action = "D";
                    enItemStock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (InventoryClient dltObjProxy = new InventoryClient())
                    {
                        strRetval = dltObjProxy.AddItemStock(enItemStock);
                    }
                    strRetval = int.TryParse(strRetval, out intParam) ? CommonHelper.GetEnumDescription((CommonMessages)intParam) : strRetval;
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
                enItemStock = null;
                strDltItem = null;
                strRetval = null;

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

        protected void btnArchive_Click(object sender, EventArgs e)
        {
            string strDltItem = string.Empty;
            Inventory.ItemStock enItemStock = new Inventory.ItemStock();
            string strRetval = string.Empty;
            int intParam = 0;
            try
            {
                for (int rowNo = 0; rowNo < gvItemStock.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvItemStock.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strDltItem += gvItemStock.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strDltItem))
                {
                    strDltItem = strDltItem.Trim(',');
                    enItemStock.ItemStockEntryIds = strDltItem;
                    enItemStock.Action = "AR";
                    enItemStock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (InventoryClient dltObjProxy = new InventoryClient())
                    {
                        strRetval = dltObjProxy.AddItemStock(enItemStock);
                    }

                    strRetval = int.TryParse(strRetval, out intParam) ? CommonHelper.GetEnumDescription((CommonMessages)intParam) : strRetval;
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
                enItemStock = null;
                strDltItem = null;
                strRetval = null;

            }
        }

        protected void ddUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            TogDropDown();
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            //FillGridview(pageIndex, pageSize);
        }

        protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            //FillGridview(pageIndex, pageSize);
        }



        protected void ddLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddUser.SelectedIndex == 3)
            {
                ddHotelName.Items.Clear();

                ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                GetLocAndHotel();
            }
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            //FillGridview(pageIndex, pageSize);
        }
      
        protected void gvItemStock_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }
}
