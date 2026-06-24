#region Page Info
//**********************************************************************************************
// File Name             : ViewCancelBookingStatus.aspx
// Description           : This page is for view Approved cancel hotel booking
// Created by            :  Kunja Bihari Sahoo
// Created on            :  22/04/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_CANCEL_HOTELBOOKING,USP_JTDC_HM_CANCEL_HOTELBOOKING_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class HotelManagement_ViewCancelBookingStatus : System.Web.UI.Page
{
    #region Memeber Variables
    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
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
        System.Threading.Thread.Sleep(1000);
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            //DateTime today = DateTime.Today;
            //int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            //DateTime startOfMonth = new DateTime(today.Year, today.Month, 1);

            //txtFromDt.Text = startOfMonth.ToString("dd-MMM-yyyy");
            //DateTime endOfMonth = new DateTime(today.Year, today.Month, daysInMonth);
            //txtToDt.Text = endOfMonth.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            FillCancelBookingDetails(pageIndex, pageSize);
        }
        txtFromDt.Attributes.Add("readonly","true");
        txtToDt.Attributes.Add("readonly", "true");
    }
    #endregion

    #region Member Function
    protected void FillCancelBookingDetails(int pageIndex, int PageSize)
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {

            objBooking.Action = "AC";
            objBooking.CheckinDate = txtFromDt.Text == "" ? "" : txtFromDt.Text;
            objBooking.CheckOutDate = txtToDt.Text == "" ? "" : txtToDt.Text;
            objBooking.BookingType = 2;
            if (ddlsize.SelectedValue != "10")
            {
                objBooking.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objBooking.PageSize = 10;
            }
            objBooking.PageNo = pageIndex;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetCancelHotelBooking(objBooking);
            }
           
                grdCancelDetails.DataSource = lstBooking;
                grdCancelDetails.DataBind();

                if (lstBooking.Count > 0)
                {
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;
                   
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    if (ddlsize.SelectedValue != "10")
                    {
                        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
                    }
                    else
                    {
                        pageSize = 10;
                    }
                    uclPager.AddPageLinks(Convert.ToInt32(lstBooking[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstBooking[0].TotalCount));

                }
                else
                {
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
            objBooking = null;
            lstBooking = null;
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
        if (ddlsize.SelectedValue != "10")
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            pageSize = 10;
        }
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
        FillCancelBookingDetails(pageIndex, pageSize);
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillCancelBookingDetails(pageIndex, pageSize);
    }

    #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillCancelBookingDetails(pageIndex, pageSize);
    }
    protected void grdCancelDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();

        }
    }
}