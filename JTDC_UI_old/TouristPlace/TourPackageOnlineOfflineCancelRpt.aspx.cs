#region Page Info
//**********************************************************************************************
// File Name             : TourPackageOnlineOfflineCancelRpt.aspx
// Description           : View TourPackage Monthly Booking Cancel Details
// Created by            : Subhashree Chinaray
// Created on            : 16-11-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       : 
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.Globalization;
public partial class TouristPlace_TourPackageOnlineOfflineCancelRpt : System.Web.UI.Page
{
    #region Memeber Variables

    TourPackage objpackage = new TourPackage();
    List<TourPackage> lstpackage = new List<TourPackage>();
    string strRetval = string.Empty;
    string message = string.Empty;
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
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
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
            FillPkg();
            txtFromdt.Attributes.Add("readonly", "true");
            txtTodt.Attributes.Add("readonly", "true");
            txtFromdt.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            txtTodt.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            FillCancelBookingDetails(pageIndex, pageSize);
        }
    }
    #region Member Function
    protected void FillPkg()
    {

        try
        {
            objpackage.Action = "FPP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lstpackage = proxy.GetTourPackage(objpackage);
            }
            ddlpckgName.DataSource = lstpackage;
            ddlpckgName.DataValueField = "TourPackageId";
            ddlpckgName.DataTextField = "PackageName";
            ddlpckgName.DataBind();
            ddlpckgName.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void FillCancelBookingDetails(int pageIndex, int PageSize)
    {
        objpackage = new TourPackage();
        lstpackage = new List<TourPackage>();
        try
        {
            if (ddlBookingType.SelectedValue == "1")
            {
                objpackage.Action = "OVCB";
            }
            else
            {
                objpackage.Action = "VCB";
            }
            objpackage.ValidFrom = txtFromdt.Text == "" ? "" : txtFromdt.Text;
            objpackage.ValidTo = txtTodt.Text == "" ? "" : txtTodt.Text;
            objpackage.TourPackageId =Convert.ToInt32(ddlpckgName.SelectedValue);
            if (ddlsize.SelectedValue != "10")
            {
                objpackage.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objpackage.PageSize = 10;
            }
            objpackage.PageNo = pageIndex;
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lstpackage = proxy.GetTourPackageCancelApprovePaid(objpackage);
            }
            grdCatgoryDtls.DataSource = lstpackage;
            grdCatgoryDtls.DataBind();
            if (grdCatgoryDtls.Rows.Count > 0)
            {
                img_export.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstpackage[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstpackage[0].TotalCount));
            }
            else
            {
                img_export.Visible = false;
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
            objpackage = null;
            lstpackage = null;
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

    #endregion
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
        FillCancelBookingDetails(pageIndex, pageSize);
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillCancelBookingDetails(pageIndex, pageSize);
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillCancelBookingDetails(pageIndex, pageSize);
    }

    protected void grdCatgoryDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}