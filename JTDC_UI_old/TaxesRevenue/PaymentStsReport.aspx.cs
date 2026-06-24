#region Page Info
//**********************************************************************************************
// File Name             : PaymentStsReport.aspx.cs
// Description           : This page View payment status Report
// Created by            :  Subhashree Chinaray
// Created on            :  31/10/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PaymentGetwayReport
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using proxyHotelBooking;
using System.Globalization;

public partial class TaxesRevenue_PaymentStsReport : System.Web.UI.Page
{
    HotelBook objHotel = new HotelBook();
    List<PaymentDetails> list = new List<PaymentDetails>();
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
    {
        if (!Page.IsPostBack) { Page.Trace.IsEnabled = false; } else if (ScriptManager.GetCurrent(this.Page).IsInAsyncPostBack) { Page.Trace.IsEnabled = false; }
        ApplyPaging();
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


            FillPaymentType(); //-------------------------FillDropDown Status

            FillGridView(pageIndex, pageSize);
        }
        txtFrmDt.Attributes.Add("readonly","true");
        txtToDt.Attributes.Add("readonly", "true");

    }
    protected void FillGridView(int pageIndex, int PageSize)
    {
        objHotel.Action = "Pay";
        objHotel.BookingType = Convert.ToInt32(ddlpaytype.SelectedValue);
        objHotel.UserType = Convert.ToInt32(rdopaysts.SelectedValue);
        objHotel.strAttribute = txtFrmDt.Text;
        objHotel.strAttribute1 = txtToDt.Text;

        if (ddlsize.SelectedValue != "10")
        {
            objHotel.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objHotel.PageSize = 10;
        }
        objHotel.PageNo = pageIndex;

        using (HotelBooking_BLLClient proxy = new HotelBooking_BLLClient())
        {
            list = proxy.GetPaymentStatus(objHotel);
        }
        grdPayrpt.DataSource = list;
        grdPayrpt.DataBind();

        if (grdPayrpt.Rows.Count > 0)
        {
            // btnDelete.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
        }
        else
        {
            // btnDelete.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;

        }

    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridView(pageIndex, pageSize);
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
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        pageIndex = uclPager.CurrentClickedIndex;
        FillGridView(pageIndex, pageSize);
    }
    protected void FillPaymentType()
    {
        List<PaymentDetails> list = new List<PaymentDetails>();

        using (HotelBooking_BLLClient proxy = new HotelBooking_BLLClient())
        {
            objHotel.Action = "Ser";
            list = proxy.GetPaymentStatus(objHotel);
        }
        ddlpaytype.DataSource = list;
        ddlpaytype.DataValueField = "intBookingId";
        ddlpaytype.DataTextField = "additionalInfo1";
        ddlpaytype.DataBind();
        ddlpaytype.Items.Insert(0, new ListItem("--All--", "0"));
    }



    protected void grdPayrpt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {


            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();

        }
    }
}