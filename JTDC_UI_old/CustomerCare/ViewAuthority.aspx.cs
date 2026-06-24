using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.Globalization;


    public partial class ViewAuthority : System.Web.UI.Page
    {
        RTIE objRTI = new RTIE();
        List<RTIE> list = new List<RTIE>();
        int pageIndex = 1;
        int pageSize = 10;
        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        { ApplyPaging();
        if (!IsPostBack)
        {

            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }




            FillGridView(pageIndex, pageSize);
        }
        }


             protected void FillGridView(int pageIndex, int PageSize)
        {
            objRTI.Action = "V";
           
            if (ddlsize.SelectedValue != "10")
            {
                objRTI.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objRTI.PageSize = 10;
            }
            objRTI.PageNo = pageIndex;

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                list = proxy.VIEWApproveAuthority(objRTI);
            }
            grdApproval.DataSource = list;
            grdApproval.DataBind();

            if (grdApproval.Rows.Count > 0)
            {
               // btnDelete.Visible = true;
                //-------------------------------------------------Paging------------------------------------///
                //
                //
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
            }
            else
            {
                //btnDelete.Visible = false;
                //-------------------------------------------------Paging------------------------------------///
                //
                //
                divPagingShow.Visible = false;
                divPaging.Visible = false;
            }

        }



        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridView(pageIndex, pageSize);
        }

        /// <summary>
        /// To aplly Paging to GridView
        /// </summary>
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
            FillGridView(pageIndex, pageSize);
        }

        protected void grdApproval_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

              
                objRTI.Action = "D";
                objRTI.ApprovalId = Convert.ToInt32(grdApproval.DataKeys[e.Row.RowIndex].Values[0].ToString());
                using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
                {
                    list = proxy.VIEWApproveAuthority(objRTI);

                }
                GridView gvApproval = (GridView)e.Row.FindControl("grdApprovedDesg");
                gvApproval.DataSource = list;
                gvApproval.DataBind();
                


                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }

        protected void grdApprovedDesg_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            GridView grd = (GridView)sender;
            for (int rowIndex = grd.Rows.Count - 2; rowIndex >= 0; rowIndex--)
            {
                GridViewRow gvRow = grd.Rows[rowIndex];
                GridViewRow gvPreviousRow = grd.Rows[rowIndex + 1];
                //for (int cellCount = 0; cellCount < gvRow.Cells.Count;cellCount++)
                //{
                if (gvRow.Cells[0].Text == gvPreviousRow.Cells[0].Text)
                {
                    if (gvPreviousRow.Cells[0].RowSpan < 2)
                    {
                        gvRow.Cells[0].RowSpan = 2;
                    }
                    else
                    {
                        gvRow.Cells[0].RowSpan = gvPreviousRow.Cells[0].RowSpan + 1;
                    }
                    gvPreviousRow.Cells[0].Visible = false;
                }
                //}
            }
        }
    }
