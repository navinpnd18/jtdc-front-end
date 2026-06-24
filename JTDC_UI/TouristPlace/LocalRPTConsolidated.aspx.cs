//<%--#region Page Info
//**********************************************************************************************
// File Name             : LocalRPTConsolidated.aspx.cs
// Description           : View Local sightseeing consolidation report 
// Created by            : Subhashree Chinaray
// Created on            : 17-Feb-2018
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_TOUR_CANCEL_LOCAL_SITE_SEEING
// *********************************************************************************************
//#endregion--%>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.Globalization;
public partial class TouristPlace_LocalRPTConsolidated : System.Web.UI.Page
{
    #region Memeber Variables

    LocalSite objlocal = new LocalSite();
    List<LocalSite> listlocal = new List<LocalSite>();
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
            txtFromDate.Attributes.Add("readonly", "true");
            txtToDate.Attributes.Add("readonly", "true");
            txtFromDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

            FillCancelBookingDetails(pageIndex, pageSize);
        }
    }
    #region Member Function
    protected void FillCancelBookingDetails(int pageIndex, int PageSize)
    {
        lblmsg.Text = "Consolidated Report of Local Sightseeing Booking from" + " " + txtFromDate.Text + " " + "to" + txtToDate.Text;
        objlocal = new LocalSite();
        listlocal = new List<LocalSite>();
        try
        {

            objlocal.Action = "LSSC";
            objlocal.FromDate = txtFromDate.Text == "" ? "" : txtFromDate.Text;
            objlocal.ToDate = txtFromDate.Text == "" ? "" : txtToDate.Text;
            if (ddlsize.SelectedValue != "10")
            {
                objlocal.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objlocal.PageSize = 10;
            }
            objlocal.PageNo = pageIndex;
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listlocal = proxy.GetLocalSiteCancel(objlocal);
            }
            grdConsolidated.DataSource = listlocal;
            grdConsolidated.DataBind();
            if (grdConsolidated.Rows.Count > 0)
            {
                //divReport.Visible = true;
                img_export.Visible = true;

                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(listlocal[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(listlocal[0].TotalCount));

                List<LocalSite> result = listlocal.Where(l=>l.Dptime !=null).GroupBy(l => l.Dptime).Select(cl => new LocalSite
                {
                    Dptime = cl.First().Dptime,
                    numServixTaxAmt = cl.Sum(c => c.numServixTaxAmt),
                }).ToList();

                List<LocalSite> lstresult = listlocal.GroupBy(l => l.intBookingId).Select(cl => new LocalSite
                {
                    //NoofBooking = cl.First().NoofBooking,
                    //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                    numTotalAmt = cl.First().numTotalAmt
                }).ToList();

                string TotalTax = string.Empty;
                foreach (LocalSite item in result)
                {
                    TotalTax = "Total " + item.Dptime + "-" + item.numServixTaxAmt + "</br>" + TotalTax;
                }
                Label lblTTaxAmount = (Label)grdConsolidated.FooterRow.FindControl("lblTTaxAmount");
                lblTTaxAmount.Text = TotalTax;

                decimal TotalAmount = lstresult.AsEnumerable().Sum(row => row.numTotalAmt);
                Label lblTTotalAmount = (Label)grdConsolidated.FooterRow.FindControl("lblTTotalAmount");
                lblTTotalAmount.Text = TotalAmount.ToString();

                //int TotalBookingHistory = lstTotal.AsEnumerable().Sum(row => row.NoofBooking);
                //Label lblTTotlBkdHis = (Label)grdConsolidated.FooterRow.FindControl("lblTTotlBkdHis");
                //lblTTotlBkdHis.Text = TotalBookingHistory.ToString();

                //int TotalRoomBooked = lstTotal.AsEnumerable().Sum(row => row.TotalNoOfRoom);
                //Label lblTTotalRomBkd = (Label)grdConsolidated.FooterRow.FindControl("lblTTotalRomBkd");
                //lblTTotalRomBkd.Text = TotalRoomBooked.ToString();

            }
            else
            {
                //divReport.Visible = false;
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
            objlocal = null;
            listlocal = null;           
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

   

}