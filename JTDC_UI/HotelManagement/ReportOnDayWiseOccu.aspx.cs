#region Page Info
//**********************************************************************************************
// File Name             : ReportOnDayWiseOccu.aspx.cs
// Description           : This page display report of unit wise hotel
// Created by            :  Subhashree Chinaray
// Created on            :  17/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                              1                       03-Mar-2017         Sonasri Tripathy           Put Expert to Excel and PDF for download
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
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using HotelManagement;
using System.Text;

public partial class HotelManagement_ReportOnDayWiseOccu : System.Web.UI.Page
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
        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.img_export);

        ApplyPaging();
        if (!IsPostBack)
        {
            txtfromdt.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }

            
            FillGridView(pageIndex, pageSize);
            txtfromdt.Attributes.Add("readonly","true");
            Session["FromDt"] = string.Empty;
        }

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
        pageIndex = uclPager.CurrentClickedIndex;
        FillGridView(pageIndex, pageSize);
    }
    #endregion

    #region MemberFunction
    protected void FillGridView(int pageIndex, int PageSize)
    {
        objhtl.Action = "DHR";

        if (Session["EntityType"].ToString() == "1")
        {
            //objhtl.PropertyID = Convert.ToInt32(Session["EntityID"].ToString());
        }
        else
        {
            objhtl.PropertyID = 0;
        }

        if (ddlsize.SelectedValue != "10")
        {
            objhtl.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objhtl.PageSize = 10;
        }

        objhtl.PageNo = pageIndex;

        if (!string.IsNullOrEmpty(txtfromdt.Text))
        {

            objhtl.CheckinDate = txtfromdt.Text;
        }
        
        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
        {
            list = proxy.GetHotelReport(objhtl);
        }
        grdDatewiseHtl.DataSource = list;
        grdDatewiseHtl.DataBind();

        if (grdDatewiseHtl.Rows.Count > 0)
        {
            divReport.Visible = true;
            img_export.Visible = true;
            //imgPdf.Visible = true;
            // btnDelete.Visible = true;
            //-------------------------------------------------Paging------------------------------------///
            //
            //
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
        }
        else
        {
            img_export.Visible = false;
            //imgPdf.Visible = false;
            //btnDelete.Visible = false;
            //-------------------------------------------------Paging------------------------------------///
            //
            //
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }

    }
    #endregion

    #region PageEvent

    protected void grdDatewiseHtl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {


            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (txtfromdt != null)
            lblmsg.Text = "Datewise hotel report in" + " " + txtfromdt.Text;      
        Session["FromDt"] = txtfromdt.Text;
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
            strFileName = "Datewise Hotel Report";      
        
        grdDatewiseHtl.Columns[3].Visible = false;
        ExportGridToExcel(strFileName, grdDatewiseHtl);
    }

    private void ExportGridToExcel(string strFileName, GridView lGridview)
    {
        try
        {
            string Header = string.Empty;
            if (lblmsg.Text != "")
                Header = lblmsg.Text;
            else
                Header = "Datewise Hotel Report";
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = strFileName.Replace(",", " ").Replace(":", " ").Replace("/", " ") + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            grdDatewiseHtl.GridLines = GridLines.Both;
            grdDatewiseHtl.HeaderRow.Style.Add("background-color", "BurlyWood");
            grdDatewiseHtl.HeaderStyle.Font.Bold = true;
            grdDatewiseHtl.RenderControl(htmltextwrtter);
            string headerTable = @"<Table style='font-size:14.0pt; font-family:Calibri; background:LightCoral;'><tr><td colspan='3' rowspan='2' style='text-align:center'><B> " + strFileName + " </B></td></tr></Table>";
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

    //protected void imgPdf_Click(object sender, ImageClickEventArgs e)
    //{
    //    try
    //    {
    //        string Header = string.Empty;
    //        if (lblmsg.Text != "")
    //            Header = lblmsg.Text;
    //        else
    //            Header = "Datewise Hotel Report";

    //        string strFileName = string.Empty;
    //        if (lblmsg.Text != "")
    //            strFileName = lblmsg.Text;
    //        else
    //            strFileName = "Datewise Hotel Report";

    //        string Filename = strFileName + ".pdf";
    //        grdDatewiseHtl.Columns[3].Visible = false;
    //        Response.ContentType = "application/pdf";
    //        Response.AddHeader("content-disposition", "attachment;filename=" + Filename.Replace(",", " ").Replace(":", " ").Replace("/", " ") + " ");
    //        Response.Cache.SetCacheability(HttpCacheability.NoCache);

    //        StringBuilder resp = new StringBuilder("<html><head><link href='../css/print.css' rel='stylesheet'></head><body>");
    //        resp.Append("<div align='center' id='printLine'></div>");
    //        resp.Append("<div align='center' id='printLine'>" + Header + "</div>");
    //        resp.Append("<div align='left' id='printLine'><br></div>");
    //        resp.Append("</body></html>");
    //        Response.Charset = String.Empty;

    //        StringWriter stringWriter = new StringWriter(resp);
    //        HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
    //        divReport.RenderControl(htmlTextWriter);

    //        StringReader stringReader = new StringReader(stringWriter.ToString());
    //        Document Doc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
    //        HTMLWorker htmlparser = new HTMLWorker(Doc);
    //        PdfWriter.GetInstance(Doc, Response.OutputStream);

    //        Doc.Open();
    //        htmlparser.Parse(stringReader);
    //        Doc.Close();
    //        Response.Output.Write(stringWriter);
    //        Response.Flush();
    //        Response.End();
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>  jAlert('Sorry " + ex.Message.Replace("'", "").Replace("-", "").Replace(":", "").Replace(".", "").Take(100) + "' , 'JTDC');   </script>", false);
    //    }
    //}

    //protected void imgPdf_Init(object sender, EventArgs e)
    //{
    //    ImageButton btnPrint = (ImageButton)sender;
    //    ScriptManager.GetCurrent(this).RegisterPostBackControl(btnPrint);
    //}
    #endregion      
}