using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using TenderProcess;

	public partial class CommitteSetupView : System.Web.UI.Page
	{
        #region Member Variables
        Tender objt = new Tender();
        List<Tender> listT = new List<Tender>();
        string strRetVal = "";
        private int pageSize = 10;
        private int pageIndex = 1;
        #endregion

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

                FillddTenderNo();
                FillGridview(pageIndex, pageSize);
               
            }

		}
        private void FillddTenderNo()
        {
            objt.Action = "P";
            List<Tender> lstdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstdp = proxy.Fillddlst(objt);
            }
            ddlTenderNo.DataSource = lstdp;
            ddlTenderNo.DataValueField = "TenderNo";
            ddlTenderNo.DataTextField = "TenderNo";
            ddlTenderNo.DataBind();
            ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

        }
        public void FillWork()
        {
            objt.Action = "F";
            objt.TenderNo = ddlTenderNo.SelectedValue;
            List<Tender> lstwdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstwdp = proxy.FillWNddlst(objt);
            }
            ddlWorkNo.DataSource = lstwdp;
            ddlWorkNo.DataValueField = "TenderId";
            ddlWorkNo.DataTextField = "WorkNo";
            ddlWorkNo.DataBind();
            ddlWorkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

        }
        protected void FillGridview(int pageIndex, int PageSize)
        {
            objt.Action = "V";
            objt.PageNo = pageIndex;
            objt.PageSize = int.Parse(ddlsize.SelectedValue);
            objt.TenderId =int.Parse(ddlWorkNo.SelectedValue);
            //objt.WorkNo = ddlWorkNo.SelectedValue;
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                listT = proxy.ViewCommittee(objt);
            }
            //Filter_List_Result(listT);
            if (listT.Count>0)
            grdComteSetup.DataSource = listT;
            else
                grdComteSetup.DataSource = null;
            grdComteSetup.DataBind();
            if (grdComteSetup.Rows.Count > 0)
            {
                btnDelete.Visible = true;
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(listT[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(listT[0].TotalCount));
                divPaging.Visible = true;
                divPagingShow.Visible = true;
            }
            else
            {
                btnDelete.Visible = false;
                divPaging.Visible = false;
                divPagingShow.Visible = false;
            }

        }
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
        /// To show the no of records in a label 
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
        /// TO handle page index click event 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageIndex = uclPager.CurrentClickedIndex;
            FillGridview(pageIndex, pageSize);
        }
        //private void Filter_List_Result(List<Tender> lstTesnder)
        //{
        //    try
        //    {
        //        List<Tender> lstTender = new List<Tender>();

        //        var filter = (from i in lstTesnder select i).ToList();
        //        if (ddlTenderNo.SelectedIndex > 0)
        //        {
        //            filter = filter.Where(x => x.TenderNo == ddlTenderNo.SelectedItem.Text).ToList();
        //        }

        //        lstTender = filter.ToList();
        //        grdComteSetup.DataSource = lstTender;
        //        grdComteSetup.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGridview(pageIndex, pageSize);
        }
        protected void Action_Click(object sender, EventArgs e)
        {

            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

            string url = "CommitteSetup.aspx?CID=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
            Response.Redirect(url);

        }
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string cbSelect = string.Empty;
            strRetVal = "";
            foreach (GridViewRow row in grdComteSetup.Rows)
            {
                if (((CheckBox)row.FindControl("chkSelectSingle")).Checked)
                {
                    cbSelect += grdComteSetup.DataKeys[row.RowIndex].Value.ToString() + "," + cbSelect;
                    strRetVal = "1";
                }
            }
            if (strRetVal == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Please select a Record to Delete !');", true);
                return;
            }

            if (!string.IsNullOrEmpty(cbSelect))
            {
                cbSelect = cbSelect.Trim(',');
                objt.Action = "D";
                objt.commitsetids = cbSelect;
                objt.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    strRetVal = proxy.ManageCommittee(objt);
                }


                if (strRetVal == "3")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Record deleted Successfully!');window.location='CommitteSetupView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                }

                FillGridview(pageIndex, pageSize);
            }
        }
        #region Dropdownlist Event
        protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillWork();
        }
        #endregion
	}
