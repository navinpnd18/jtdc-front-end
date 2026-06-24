using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using TaxRevenue;

using System.ServiceModel;


    public partial class updateRevenue : System.Web.UI.Page
    {
        List<ManageRavenueE> lstRevenueHead = new List<ManageRavenueE>();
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
        #region Page Load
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
        #endregion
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
        protected void FillDDRevHead()
        {
            ManageRavenueE enManageRev = new ManageRavenueE();
            lstRevenueHead = new List<ManageRavenueE>();
            try
            {
                enManageRev.Action = "VD";
                enManageRev.MngRevenueId=0;
                //enManageRev.PageNo = 1;
                //enManageRev.PageSize =10 ;
              
                using (TaxRevenueClient prxyTaxRev = new TaxRevenueClient())
                {
                    lstRevenueHead = prxyTaxRev.ViewManageRevenue(enManageRev);
                }
                ddRevenueHead.DataSource = lstRevenueHead;
               ddRevenueHead.DataTextField = "MngRevenueText";
               ddRevenueHead.DataValueField ="MngRevenueId";
               ddRevenueHead.DataBind();
               ddRevenueHead.Items.Insert(0,new ListItem("--Select--", "0"));

              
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
        protected void FillGridview(int pageIndex, int PageSize)
        {
            ManageRavenueE enManageRev = new ManageRavenueE();
            lstRevenueHead = new List<ManageRavenueE>();
            try
            {
                enManageRev.Action = "V";
                enManageRev.MngRevenueId = Convert.ToInt32(ddRevenueHead.SelectedValue);
                if (ddSize.SelectedValue != "10")
                {
                    enManageRev.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enManageRev.PageSize = 10;
                    
                }
                enManageRev.PageNo = pageIndex;
                using (TaxRevenueClient prxyTaxRev=new TaxRevenueClient() )
                {
                    lstRevenueHead = prxyTaxRev.ViewManageRevenue(enManageRev);
                }
                gvManageRevenueHead.DataSource = lstRevenueHead;
                gvManageRevenueHead.DataBind();

                if (gvManageRevenueHead.Rows.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstRevenueHead[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstRevenueHead[0].TotalCount));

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
                enManageRev = null;
                lstRevenueHead = null;
            }
        }
        #endregion

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string strDltMngRevId = string.Empty;
            ManageRavenueE enObjMre = new ManageRavenueE();
            string strRetval = string.Empty;
            string strErrorMsg = string.Empty;
            try
            {
                for (int rowNo = 0; rowNo < gvManageRevenueHead.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvManageRevenueHead.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strDltMngRevId +=  gvManageRevenueHead.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strDltMngRevId))
                {
                    strDltMngRevId = strDltMngRevId.Trim(',');
                    enObjMre.MngRevenueIds = strDltMngRevId;
                    enObjMre.Action = "D";
                    enObjMre.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    TaxRevenueClient dltObjProxy = new TaxRevenueClient();
                    strRetval = dltObjProxy.AddRevenueHead(enObjMre);
                    strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');", true);
                    FillGridview(pageIndex, pageSize);
                }
            }
            catch (FaultException ex)
            {

                enObjMre = null;
                strDltMngRevId = null;
                strRetval = null;
                strErrorMsg = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                enObjMre = null;
                strDltMngRevId = null;
                strRetval = null;
                strErrorMsg = null;
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            finally
            {
                enObjMre = null;
                strDltMngRevId = null;
                strRetval = null;
                strErrorMsg = null;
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

        protected void gvManageRevenueHead_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                if (e.Row.Cells[4].Text == "1")
                {
                    e.Row.Cells[4].Text = "Tangible";
                }
                else if (e.Row.Cells[4].Text == "2")
                {
                    e.Row.Cells[4].Text = "Intangible";
                }
                else
                {
                    e.Row.Cells[4].Text = string.Empty;
                }
              
            }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        protected void Action_Click(object sender, EventArgs e)
        {
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

            string url = "entryRevenueHead.aspx?RId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddSize.SelectedValue);
            Response.Redirect(url);

        }
    }
