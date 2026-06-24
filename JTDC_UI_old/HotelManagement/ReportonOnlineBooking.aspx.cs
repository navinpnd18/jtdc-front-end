#region Page Info
//**********************************************************************************************
// File Name             : ReportonDailyOccupancy.aspx.cs
// Description           : This page is for Daily Occupancy of hotel
// Created by            :  Kunja Bihari Sahoo
// Created on            :  02-Jan-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using PropertyManagement;
using System.Text;
using System.IO.Compression;

public partial class HotelManagement_ReportonOnlineBooking : System.Web.UI.Page
{
    #region MemberVariable
    ManageProperty objProperty = new ManageProperty();
    List<ManageProperty> lstProperty = new List<ManageProperty>();
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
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
        System.Threading.Thread.Sleep(1000);
        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.img_export);
      //  txtFromDate.Attributes.Add("readonly", "readonly");
        //txtToDate.Attributes.Add("readonly", "readonly");
        ApplyPaging();
        if (!IsPostBack)
        {
            txtFromDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            FillUnit();
            FillLocation();
            if (Session["EntityType"].ToString() == "1")
            {
                ddlHotelName.SelectedValue = Session["EntityID"].ToString();
                ddlHotelName.Enabled = false;
                ddlLocation.SelectedValue = Session["HotelLocation"].ToString();
                ddlLocation.Enabled = false;
            }
            FillGridView(pageIndex, pageSize);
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

    #region Member Function
    protected void FillUnit()
    {
        objProperty = new ManageProperty();
        lstProperty = new List<ManageProperty>();
        try
        {
            objProperty.Action = "GU";
            objProperty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstProperty = proxy.ViewPropertyManage(objProperty);
            }
            ddlHotelName.DataSource = lstProperty;
            ddlHotelName.DataValueField = "PropertyID";
            ddlHotelName.DataTextField = "UnitName";
            ddlHotelName.DataBind();
            ddlHotelName.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objProperty = null;
            lstProperty = null;
        }
    }

    protected void FillLocation()
    {
        objProperty = new ManageProperty();
        lstProperty = new List<ManageProperty>();
        try
        {

            objProperty.Action = "AL";
           // objProperty.LocationID = Convert.ToInt32(ddlDistrict.SelectedValue);
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstProperty = proxy.ViewPropertyManage(objProperty);
            }
            ddlLocation.DataSource = lstProperty;
            ddlLocation.DataValueField = "LocationID";
            ddlLocation.DataTextField = "LocationName";
            ddlLocation.DataBind();
            ddlLocation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objProperty = null;
            lstProperty = null;
        }
    }

    protected void FillGridView(int pageIndex, int PageSize)
    {
        objHotelBooking.Action = "OB";
        objHotelBooking.CheckinDate = txtFromDate.Text;
        objHotelBooking.CheckOutDate = txtToDate.Text;

        //if (Session["EntityType"].ToString() == "1")
        //{
        //    objHotelBooking.PropertyID = Convert.ToInt32(Session["EntityID"].ToString());
        //}
        //else
        //{
        //    objHotelBooking.PropertyID = 0;
        //}

        if (ddlHotelName.SelectedValue != "0")
        {
            objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
        }
        if (ddlLocation.SelectedValue != "0")
        {
            objHotelBooking.DTINTERVAL = Convert.ToInt32(ddlLocation.SelectedValue);
        }
        if (ddlsize.SelectedValue != "10")
        {
            objHotelBooking.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objHotelBooking.PageSize = 10;
        }
        objHotelBooking.PageNo = pageIndex;
        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
        {
            lstHotelBooking = proxy.GetHotelReport(objHotelBooking);
        }
        grdDailyOccupancy.DataSource = lstHotelBooking;
        grdDailyOccupancy.DataBind();

        if (grdDailyOccupancy.Rows.Count > 0)
        {
            img_export.Visible = true;
            divReport.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;
            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(lstHotelBooking[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstHotelBooking[0].TotalCount));
        }
        else
        {
            img_export.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }

    }
    #endregion

    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (ddlHotelName.SelectedValue != "0" && ddlLocation.SelectedValue != "0")
        {
            lblmsg.Text = "Report on Online Hotel Booking from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text + " " + "of" + " " + ddlHotelName.SelectedItem.Text + " " + "of" + " " + ddlLocation.SelectedItem.Text;
        }
        else if (ddlLocation.SelectedValue != "0")
        {
            lblmsg.Text = "Report on Online Hotel Booking from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text + " " + "of" + " " + ddlLocation.SelectedItem.Text;
        }
        else if (ddlHotelName.SelectedValue != "0")
        {
            lblmsg.Text = "Report on Online Hotel Booking from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text + " " + "of" + " " + ddlHotelName.SelectedItem.Text;
        }
        else if (txtFromDate != null && txtToDate != null)
        {
            lblmsg.Text = "Report on Online Hotel Booking from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text;
        }
        FillGridView(pageIndex, pageSize);
    }
   
    protected void grdDailyOccupancy_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

    #region Download Format
    protected void img_export_Click(object sender, ImageClickEventArgs e)
    {
        string strFileName = string.Empty;
        if (lblmsg.Text != "")
            strFileName = lblmsg.Text;
        else
            strFileName = "Report on Online Hotel Booking";        

        ExportGridToExcel(strFileName, grdDailyOccupancy);
    }

    private void ExportGridToExcel(string strFileName, GridView lGridview)
    {
        try
        {
            string Header = string.Empty;
            if (lblmsg.Text != "")
                Header = lblmsg.Text;
            else
                Header = "Report on Online Hotel Booking";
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
            grdDailyOccupancy.GridLines = GridLines.Both;
            grdDailyOccupancy.HeaderRow.Style.Add("background-color", "BurlyWood");
            grdDailyOccupancy.HeaderStyle.Font.Bold = true;
            grdDailyOccupancy.RenderControl(htmltextwrtter);
            string headerTable = @"<Table style='font-size:14.0pt; font-family:Calibri; background:LightCoral;'><tr><td colspan='13' rowspan='2' style='text-align:center;'><B> " + strFileName + " </B></td></tr></Table>";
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