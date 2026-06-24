#region Page Info
//**********************************************************************************************
// File Name             : reportOnLocalSitePackageBooking.aspx
// Description           : This page Local Site Package Report
// Created by            :  Abhishek Behera
// Created on            :  31/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_LocalSitePackage
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.ServiceModel;
using System.Globalization;



public partial class TouristPlace_reportOnLocalSitePackageBooking : System.Web.UI.Page
{
    LocalSite objLocalSite = new LocalSite();
    List<LocalSite> ObjList = new List<LocalSite>();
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
        txtFromdt.Attributes.Add("readonly", "true");
        txtTodt.Attributes.Add("readonly", "true");
    }
    #region Member Function
    protected void FillGridview(int pageIndex, int PageSize)
    {

        objLocalSite.Action = "RBL";
        objLocalSite.ValidFrom = txtFromdt.Text.ToString();
        objLocalSite.ValidTo = txtTodt.Text.ToString();
        if (ddlsize.SelectedValue != "10")
        {
            objLocalSite.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objLocalSite.PageSize = 10;
        }
        objLocalSite.PageNo = pageIndex;
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            ObjList = proxy.GetPackage(objLocalSite);
        }
        grdPkg.DataSource = ObjList;
        grdPkg.DataBind();
        if (grdPkg.Rows.Count > 0)
        {

            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ObjList[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjList[0].TotalCount));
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
    }
    #endregion
    #region Grid rowdatabound
    protected void grdPkg_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            //string a = e.Row.Cells[4].Text;
            //string b = System.DateTime.Now.ToString("dd-MMM-yyyy");
            //if (Convert.ToDateTime(a) < Convert.ToDateTime(b))
            //{
            //    e.Row.Cells[7].Text = "Visited";
            //}
            //else
            //{
            //    e.Row.Cells[7].Text = "Yet not visited";
            //}

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }

    }
    #endregion


    #region Buuton Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {

        FillGridview(pageIndex, pageSize);
    }
    #endregion
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }

}
