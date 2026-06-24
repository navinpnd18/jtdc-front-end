using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using TaxRevenue;

using System.ServiceModel;


    public partial class UpdateConfigTaxRange : System.Web.UI.Page
    {
        List<ManageRavenueE> lstTaxConfig = new List<ManageRavenueE>();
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
            ManageRavenueE enConfigTax = new ManageRavenueE();
            lstTaxConfig = new List<ManageRavenueE>();
            try
            {
                enConfigTax.Action = "V";
                enConfigTax.RevenueId = Convert.ToInt32(ddRevenueHead.SelectedValue);
                if (ddSize.SelectedValue != "10")
                {
                    enConfigTax.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enConfigTax.PageSize = 10;

                }
                enConfigTax.PageNo = pageIndex;
                using (TaxRevenueClient prxyTaxRev = new TaxRevenueClient())
                {
                    lstTaxConfig = prxyTaxRev.ViewTaxConfig(enConfigTax);
                }
                gvTaxConfig.DataSource = lstTaxConfig;
                gvTaxConfig.DataBind();

                if (gvTaxConfig.Rows.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstTaxConfig[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstTaxConfig[0].TotalCount));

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
                enConfigTax = null;
                lstTaxConfig = null;
            }
        }

        /// <summary>
        /// Fetching data on Revenue Head dropdown
        /// </summary>

        protected void FillDDRevHead()
        {
            ManageRavenueE enManageRev = new ManageRavenueE();
            List<ManageRavenueE> lstRevenueHead = new List<ManageRavenueE>();
            try
            {
                enManageRev.Action = "RH";
                enManageRev.MngRevenueId = 0;
                //enManageRev.PageNo = 1;
                //enManageRev.PageSize =10 ;

                using (TaxRevenueClient prxyTaxRev = new TaxRevenueClient())
                {
                    lstRevenueHead = prxyTaxRev.ViewTaxConfig(enManageRev);
                }
                ddRevenueHead.DataSource = lstRevenueHead;
                ddRevenueHead.DataTextField = "MngRevenueText";
                ddRevenueHead.DataValueField = "MngRevenueId";
                ddRevenueHead.DataBind();
                ddRevenueHead.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enManageRev = null;
                lstRevenueHead = null;
            }
        }
        #endregion

        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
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
                FillDDRevHead();

            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string strTaxConfigId = string.Empty;
            ManageRavenueE enObjMre = new ManageRavenueE();
            string strRetval = string.Empty;
            string strErrorMsg = string.Empty;
            try
            {
                for (int rowNo = 0; rowNo < gvTaxConfig.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvTaxConfig.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strTaxConfigId += gvTaxConfig.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strTaxConfigId))
                {
                    strTaxConfigId = strTaxConfigId.Trim(',');
                    enObjMre.TaxConfigIDS = strTaxConfigId;
                    enObjMre.Action = "D";
                    enObjMre.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    TaxRevenueClient dltObjProxy = new TaxRevenueClient();
                    strRetval = dltObjProxy.AddTaxConfig(enObjMre);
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
                enObjMre = null;
                strTaxConfigId = null;
                strRetval = null;
                strErrorMsg = null;
            }
        }

        protected void gvTaxConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                e.Row.Cells[4].Text = DateTime.Parse(e.Row.Cells[4].Text).ToString("dd-MMM-yyyy");
               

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
