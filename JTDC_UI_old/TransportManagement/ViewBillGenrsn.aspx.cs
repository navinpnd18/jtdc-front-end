using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;



public partial class ViewBillGenrsn : System.Web.UI.Page
{
    #region MemberFunction
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    TransporterRegd objTransporterRegd = new TransporterRegd();
    List<TransporterRegd> ObjList = new List<TransporterRegd>();
    string message = string.Empty;
    string message2 = string.Empty;
    string strRetval = string.Empty;
    private int pageSize = 10;
    private int pageIndex = 1;
    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }
    #endregion

    #region Page load event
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
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion
    #region Member Function


     protected void FillGridview(int pageIndex, int PageSize)
        {
            objMangeVehicle.Action = "I";
            objMangeVehicle.TicketNo = txtTickt.Text;
            objMangeVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            objMangeVehicle.PageNo = pageIndex;
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }
            grdBus.DataSource = ObjCat;
            grdBus.DataBind();
            if (grdBus.Rows.Count > 0)
            {
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(ObjCat[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjCat[0].TotalCount));
            }
            else
            {
                divPagingShow.Visible = false;
                divPaging.Visible = false;
            }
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
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            pageIndex = uclPager.CurrentClickedIndex;
            FillGridview(pageIndex, pageSize);
            grdBus.Focus();
        }
      
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }



   
    #endregion
    protected void Submit_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric(txtTickt, "Ticket No") == "PASS")
        {
            FillGridview(pageIndex, pageSize);
        }
        else
        {
            txtTickt.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtTickt, "Ticket No") + "');", true);
        }
    }
   
}
