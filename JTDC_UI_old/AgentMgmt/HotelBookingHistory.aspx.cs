#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingHistory.aspx.cs
// Description           : This page is to view Hotel booking History
// Created by            : Subhashree Chinaray
// Created on            :  05/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  [USP_JTDC_GET_BOOKING_HISTORY]
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using PropertyManagement;
using HotelManagement;
using CommonService;

public partial class AgentMgmt_HotelBookingHistory : System.Web.UI.Page
{

    #region Member Variable

    BookingHistoryE objBookingHis = new BookingHistoryE();
    List<BookingHistoryE> ListBookingHis = new List<BookingHistoryE>();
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
            FillAgnt();
            txtFromDate.Attributes.Add("readonly", "readonly");
            txtToDate.Attributes.Add("readonly", "readonly");
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            if (!string.IsNullOrEmpty(Session["Userid"].ToString()))
            {

                FillGridview(pageIndex, pageSize);

            }
        }

    }
    protected void FillAgnt()
    {
        FillList objFillLst = new FillList();
        try
        {
            objFillLst.FrstConditionId = 2;
            CommonHelper.PopulateList("CA", ddlAgnt, objFillLst);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objFillLst = null;
        }
    }
    #region MemberFunction
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objBookingHis = new BookingHistoryE();
        objBookingHis.Action = "V";
        objBookingHis.intEntityType = 2;
        objBookingHis.CustomerId = ddlAgnt.SelectedValue;
        objBookingHis.BookingRefNo = txtBookingNo.Text;
        objBookingHis.CheckInDate = txtFromDate.Text;
        objBookingHis.CheckOutDate = txtToDate.Text;
        //Response.Write("hi"+txtFromDate.Text);
        if (ddlsize.SelectedValue != "10")
        {
            objBookingHis.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objBookingHis.PageSize = 10;
        }
        objBookingHis.PageNo = pageIndex;
        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        {
            ListBookingHis = proxy.GetBookingHistory(objBookingHis);
        }
        grdPkgbookingHistory.DataSource = ListBookingHis;
        grdPkgbookingHistory.DataBind();
        lblTotalBooking.Text = null;
        if (grdPkgbookingHistory.Rows.Count > 0)
        {
            lblTotalBooking.Text = "Total Booking-" + ListBookingHis[0].TotalCount;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ListBookingHis[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ListBookingHis[0].TotalCount));
        }
        else
        {

            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }
    }
    #endregion


    #region Paging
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

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {

        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }



    #region Buuton Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric(txtBookingNo, "Booking Ref. No.") == "PASS")
        {
            FillGridview(pageIndex, pageSize);
        }
        else
        {
            txtBookingNo.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtBookingNo, "Booking Ref. No.") + "');", true);
        }
    }
    protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

        string url = "HotelBookingHistoryCancellation.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }

    protected void Extend_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchActionExtend");
        string[] commandname = Edit.CommandName.Split(',');
        string url = "HotelBookingHistoryExtend.aspx?BId=" + Server.UrlEncode(commandname[0].ToString()) + "&Checkindt=" + Server.UrlEncode(commandname[1].ToString()) + "&Checkoutdt=" + Server.UrlEncode(commandname[2].ToString()) + "&HtlId=" + Server.UrlEncode(commandname[3].ToString()) + "&CustId=" + Server.UrlEncode(commandname[4].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    #endregion

    protected void grdPkgbookingHistory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //System.Web.UI.HtmlControls.HtmlAnchor anch = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anch");

            //Cancel button
            LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");

            //Extended Button
            LinkButton anchActionExtend = (LinkButton)e.Row.FindControl("anchActionExtend");


            HiddenField hdnCancel = (HiddenField)e.Row.FindControl("hdnCancelSts");
            HiddenField hdnExtendSts = (HiddenField)e.Row.FindControl("hdnExtendSts");
            HiddenField hdnCheckinDt = (HiddenField)e.Row.FindControl("hdnCheckinDt");
            DateTime bookeddt = Convert.ToDateTime(hdnCheckinDt.Value).Date;

            if ((bookeddt.Date - DateTime.Now.Date).Days >= 2)
            {
                if (hdnCancel.Value == "0")
                {
                    anchAction.Visible = true;
                    anchActionExtend.Visible = true;
                }


            }
            else
            {

                anchAction.Visible = false;
                anchActionExtend.Visible = false;


            }
            if (hdnCancel.Value == "1")
            {
                anchAction.Visible = false;
                anchActionExtend.Visible = false;
                e.Row.Cells[7].Text = "Cancelled";

            }
            if (hdnExtendSts.Value == "1")
            {

                anchActionExtend.Visible = false;

            }

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

}
