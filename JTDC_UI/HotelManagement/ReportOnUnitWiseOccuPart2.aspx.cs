#region Page Info
//**********************************************************************************************
// File Name             : ReportOnUnitWiseOccuPart2.aspx.cs
// Description           : This page display report on unit wise hotel occupancy
// Created by            :  Subhashree Chinaray
// Created on            :  17/05/2016
// Modification History  :                                  19-Aug-2016         Swapan Banerjee                 Add popup and change in gridview column
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                              1                       03-Mar-2017         Sonasri Tripathy           Put Expert to Excel and PDF for download
//Function Name          : 
// Procedures Used       :  USP_JTDC_PRO_HOTEL_BOOKING_REPORT
// **********************************************************************************************'*****************
#endregion

#region Usings
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using HotelManagement;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Text;
#endregion

public partial class HotelManagement_ReportOnUnitWiseOccuPart2 : System.Web.UI.Page
{
    #region MemberVariable
    OfflineHotelBooking objhtl = new OfflineHotelBooking();
    List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();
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
    #endregion

    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        ScriptManager.GetCurrent(Page).RegisterPostBackControl((Control)img_export);
        ApplyPaging();
        if (IsPostBack)
            return;
        if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            pageIndex = int.Parse(Request.QueryString["PgIndx"]);
        if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
        {
            pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
            ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
        }
        if (!string.IsNullOrEmpty(Request.QueryString["CId"]) && !string.IsNullOrEmpty(Session["htlnm"].ToString()))
            lblmsg.Text = "Occupancy detail for hotel   (" + Session["htlnm"].ToString() + ")  on  date " + Request.QueryString["CId"];
        FillGridView(pageIndex, pageSize);

    }
    #endregion

    #region Paging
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
        uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);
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
    #endregion

    #region MemberFunction
    protected void FillGridView(int pageIndex, int PageSize)
    {
        objhtl.PageSize = !(ddlsize.SelectedValue != "10") ? 10 : Convert.ToInt32(ddlsize.SelectedValue);
        objhtl.PageNo = pageIndex;
        if (!string.IsNullOrEmpty(Request.QueryString["CId"]) && !string.IsNullOrEmpty(Session["hid"].ToString()))
        {
            objhtl.Action = "W";
            objhtl.CheckinDate = Request.QueryString["CId"];
            objhtl.PropertyID = Convert.ToInt32(Session["hid"]);
        }
        using (OfflineHotelBookingBLLClient bookingBllClient = new OfflineHotelBookingBLLClient())
            list = bookingBllClient.GetHotelReport(objhtl);
        grdUnitwiseHtl.DataSource = (object)list;
        grdUnitwiseHtl.DataBind();
        if (grdUnitwiseHtl.Rows.Count > 0)
        {
            divReport.Visible = true;
            img_export.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;
            hdnCurrentIndex.Value = pageIndex.ToString((IFormatProvider)CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
        }
        else
        {
            img_export.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }
    }
    #endregion

    #region PageEvent

    protected void grdUnitwiseHtl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {


            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }

    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridView(pageIndex, pageSize);
    }

    #endregion

    #region Download Format
    protected void img_export_Click(object sender, ImageClickEventArgs e)
    {
        string strFileName = lblmsg.Text;
        ExportGridToExcel(strFileName, grdUnitwiseHtl);
    }

    private void ExportGridToExcel(string strFileName, GridView lGridview)
    {
        try
        {
            string Header = lblmsg.Text;
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = strFileName.Replace(",", " ").Replace(":", " ").Replace("/", " ") + ".xls";
            //string FileName = lblmsg.Text.Replace(":", "").Replace("/","") + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            grdUnitwiseHtl.GridLines = GridLines.Both;
            grdUnitwiseHtl.HeaderRow.Style.Add("background-color", "BurlyWood");
            grdUnitwiseHtl.HeaderStyle.Font.Bold = true;
            grdUnitwiseHtl.RenderControl(htmltextwrtter);
            string headerTable = @"<Table style='font-size:14.0pt; font-family:Calibri; background:LightCoral;'><tr><td colspan='10' rowspan='2' style='text-align:center;'><B> " + Header + " </B></td></tr></Table>";
            Response.Write(headerTable);
            Response.Write(strwritter.ToString());
            Response.End();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

   
    #endregion
}