#region Page Info
//**********************************************************************************************
// File Name             :  ViewCancelBookingStatus.aspx
// Description           :  This page is for view Approved cancel hotel booking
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

public partial class HotelManagement_ViewCancelBookingPaymentSatus : System.Web.UI.Page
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
            //DateTime today = DateTime.Today;
            //int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            //DateTime startOfMonth = new DateTime(today.Year, today.Month, 1);

            //txtFromDt.Text = startOfMonth.ToString("dd-MMM-yyyy");
            //DateTime endOfMonth = new DateTime(today.Year, today.Month, daysInMonth);
            //txtToDt.Text = endOfMonth.ToString("dd-MMM-yyyy");

            FillCancelBookingDetails(pageIndex, pageSize);
        }
        txtFromDt.Attributes.Add("readonly","true");
        txtToDt.Attributes.Add("readonly", "true");

    }
    #endregion

    #region Paiging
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

    private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
    {

        litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
        litTotalRecord.Text = totalRecords.ToString();
        int last = (((pageNumber - 1) * pageSize) + pageSize);
        litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
        hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
    }

    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        pageIndex = uclPager.CurrentClickedIndex;
        FillCancelBookingDetails(pageIndex, pageSize);
    }
    #endregion

    #region Member Function
    protected void FillCancelBookingDetails(int pageIndex, int PageSize)
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {

            objBooking.Action = "AP";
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
            //objBooking.PageNo = 1;
            //objBooking.PageSize = 10;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetCancelHotelBooking(objBooking);
            }
            if (lstBooking.Count > 0)
            {
                grdCancelDetails.DataSource = lstBooking;
                grdCancelDetails.DataBind();

                if (grdCancelDetails.Rows.Count > 0)
                {
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstBooking[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstBooking[0].TotalCount));

                }
                else
                {
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }
            }
            else
            {
                grdCancelDetails.DataSource = null;
                grdCancelDetails.DataBind();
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
    #endregion

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillCancelBookingDetails(pageIndex, pageSize);
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillCancelBookingDetails(pageIndex, pageSize);
    }
}