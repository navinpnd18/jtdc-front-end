#region Page Info
//**********************************************************************************************
// File Name             : ReportonCancelCounterBookingPart1.aspx.cs
// Description           : View Hotel Wise Monthly Booking Cancel by User through Counter
// Created by            : Sonasri Tripathy
// Created on            : 07-Mar-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                       :     
// Procedures Used       :  USP_JTDC_DASHBOARD_REPORT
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
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Text;
using PropertyManagement;
#endregion 

public partial class HotelManagement_ReportonCancelCounterBookingPart1 : System.Web.UI.Page
{
    #region Member Variable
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

    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.img_export);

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

            if (!string.IsNullOrEmpty(Request.QueryString["Month"]))
            {
                FillGridview(pageIndex, pageSize);
            }


            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                if (!string.IsNullOrEmpty(Request.QueryString["MonthNm"]))
                {

                    if (!string.IsNullOrEmpty(Request.QueryString["HotelId"]) && (Request.QueryString["HotelId"] != "0"))
                    {
                        lblmsg.Text = "Booking cancel detail for hotel   (" + Request.QueryString["CId"] + ")  on the month of  " + Request.QueryString["MonthNm"];

                    }
                    else
                    {
                        lblmsg.Text = "Booking cancel detail on the month of  " + Request.QueryString["MonthNm"];
                    }

                }
            }
        }
    }
    #endregion

    #region Paging
    /// <summary>
    /// To aplly Paging to GridView
    /// </summary>
    /// 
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
        FillGridview(pageIndex, pageSize);
    }
    #endregion

    #region "Page Size DropDown selected index changed"
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    #endregion

    #region MemberFunction
    protected void FillGridview(int pageIndex, int PageSize)
    {
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> objLst = new List<ManageProperty>();
        try
        {
            objProperty.Action = Request.QueryString["Action"];

            objProperty.CityID = Convert.ToInt32(Request.QueryString["Month"]);

            if (!string.IsNullOrEmpty(Request.QueryString["Year"]))
            {
                objProperty.StateID = Convert.ToInt32(Request.QueryString["Year"]);
            }

            if (!string.IsNullOrEmpty(Request.QueryString["HotelId"]))
            {
                objProperty.PropertyID = Convert.ToInt32(Request.QueryString["HotelId"]);
            }

            if (ddlsize.SelectedValue != "10")
            {
                objProperty.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objProperty.PageSize = 10;
            }
            objProperty.PageNo = pageIndex;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                objLst = proxy.CancelCounterBooking(objProperty);
            }
            if (objLst.Count > 0)
            {
                grdCatgoryDtls.DataSource = objLst;
                grdCatgoryDtls.DataBind();
                divReport.Visible = true;
                img_export.Visible = true;
                //imgPdf.Visible = true;

                if (grdCatgoryDtls.Rows.Count > 0)
                {
                    if (Request.QueryString["Action"] == "BCU")
                        grdCatgoryDtls.HeaderRow.Cells[10].Text = "Cancelled DateTime";
                    else if (Request.QueryString["Action"] == "BCA")
                        grdCatgoryDtls.HeaderRow.Cells[10].Text = "Cancel Approved DateTime";
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(objLst[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objLst[0].TotalCount));

                }
                else
                {
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }
            }
            else
            {
                grdCatgoryDtls.DataSource = null;
                grdCatgoryDtls.DataBind();
                divPagingShow.Visible = false;
                divPaging.Visible = false;
                img_export.Visible = false;
                //imgPdf.Visible = false;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objLst = null;
            objProperty = null;
        }
    }    

    #endregion

    #region Download Format
    //protected void img_export_Click(object sender, ImageClickEventArgs e)
    //{
    //    string strFileName = string.Empty;
    //    if (lblmsg.Text != "")
    //        strFileName = lblmsg.Text;
    //    else
    //        strFileName = "Hotel Wise Monthly Booking Cancel";

    //    ExportGridToExcel(strFileName, grdCatgoryDtls);
    //}

    //private void ExportGridToExcel(string strFileName, GridView lGridview)
    //{
    //    try
    //    {
    //        string Header = string.Empty;
    //        Header = strFileName;

    //        Response.Clear();
    //        Response.Buffer = true;
    //        Response.ClearContent();
    //        Response.ClearHeaders();
    //        Response.Charset = "";
    //        string FileName = strFileName.Replace(",", " ").Replace(":", " ").Replace("/", " ") + ".xls";
    //        StringWriter strwritter = new StringWriter();
    //        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
    //        Response.Cache.SetCacheability(HttpCacheability.NoCache);
    //        Response.ContentType = "application/vnd.ms-excel";
    //        Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
    //        grdCatgoryDtls.GridLines = GridLines.Both;
    //        grdCatgoryDtls.HeaderRow.Style.Add("background-color", "BurlyWood");
    //        grdCatgoryDtls.HeaderStyle.Font.Bold = true;
    //        grdCatgoryDtls.RenderControl(htmltextwrtter);
    //        string headerTable = @"<Table style='font-size:14.0pt; font-family:Calibri; background:LightCoral;'><tr><td colspan='11' rowspan='2' style='text-align:center'><B>" + Header + "</B></td></tr></Table>";
    //        Response.Write(headerTable);
    //        Response.Write(strwritter.ToString());
    //        Response.End();
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    //protected void imgPdf_Click(object sender, ImageClickEventArgs e)
    //{
    //    try
    //    {
    //        string Header = string.Empty;
    //        string strFileName = string.Empty;

    //        if (lblmsg.Text != "")
    //        {
    //            Header = lblmsg.Text;
    //            strFileName = lblmsg.Text;
    //        }
    //        else
    //        {
    //            Header = "Hotel Wise Monthly Booking Cancel";
    //            strFileName = "Hotel Wise Monthly Booking Cancel";
    //        }
    //        Response.ContentType = "application/pdf";
    //        Response.AddHeader("content-disposition", "attachment;filename=Hotel Wise Monthly Booking Cancel.pdf");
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
    //        Document Doc = new Document(PageSize.A4, 10f, 10f, 80f, 0f);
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