#region Page Info
//**********************************************************************************************
// File Name             : ReportOnUnitWiseOccu.aspx.cs
// Description           : This page display report on unit wise hotel occupancy
// Created by            :  Subhashree Chinaray
// Created on            :  17/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PRO_HOTEL_BOOKING_REPORT
// **********************************************************************************************'*****************
#endregion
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
using System.Drawing;


public partial class HotelManagement_ReportOnUnitWiseOccu : System.Web.UI.Page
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
        if (rdoUnit.SelectedValue != "")
        {
            objhtl.Action = "D";
            objhtl.DTINTERVAL = Convert.ToInt32(rdoUnit.SelectedValue);
            if (objhtl.DTINTERVAL == 1)
                Session["Month"] =1;
            else if (objhtl.DTINTERVAL == 2)
                Session["Month"] =2;
            else if (objhtl.DTINTERVAL == 3)
                Session["Month"] =3;
        }
        else
        {
            Session["Month"] =string.Empty;
            objhtl.Action = "D";
        }
        //objhtl.PropertyID = !(Session["EntityType"].ToString() == "1") ? 0 : Convert.ToInt32(Session["EntityID"].ToString());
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
        if (rdoUnit.SelectedValue != "")
            lblmsg.Text = "Unitwise hotel report of " + rdoUnit.SelectedItem.Text;
        FillGridView(pageIndex, pageSize);
    }

    #endregion

    #region Download Format
    protected void img_export_Click(object sender, ImageClickEventArgs e)
    {
        string strFileName = string.Empty;
        if (lblmsg.Text != "")
            strFileName = lblmsg.Text;
        else
            strFileName = "Unitwise Hotel Report";

        grdUnitwiseHtl.Columns[3].Visible = false;
        ExportGridToExcel(strFileName, grdUnitwiseHtl);
        
    }
    private void ExportGridToExcel(string strFileName, GridView lGridview)
    {
        try
        {
            string empty = string.Empty;
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string str = strFileName.Replace(",", " ").Replace(":", " ").Replace("/", " ") + ".xls";
            StringWriter stringWriter = new StringWriter();
            HtmlTextWriter writer = new HtmlTextWriter((TextWriter)stringWriter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + str);
            grdUnitwiseHtl.HeaderRow.Style.Add("background-color", "BurlyWood");
            grdUnitwiseHtl.HeaderRow.Style.Add("ForeColor", "Black");
            grdUnitwiseHtl.GridLines = GridLines.Both;
            grdUnitwiseHtl.HeaderStyle.Font.Bold = true;
            grdUnitwiseHtl.HeaderStyle.Wrap = true;
            grdUnitwiseHtl.RowStyle.Wrap = true;
            grdUnitwiseHtl.RenderControl(writer);
            Response.Write("<Table style='font-size:14.0pt; font-family:Calibri; background:LightCoral;'><tr><td colspan='3' rowspan='2' style='text-align:center;'><B> " + strFileName + " </B></td></tr></Table>");
            Response.Write(stringWriter.ToString());
            Response.End();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
    }
   

    #endregion

    protected void rdoUnit_SelectedIndexChanged(object sender, EventArgs e)
    {
      
    }
}