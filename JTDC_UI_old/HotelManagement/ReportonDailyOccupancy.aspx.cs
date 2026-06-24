#region Page Info
//**********************************************************************************************
// File Name             : ReportonDailyOccupancy.aspx.cs
// Description           : This page is for Daily Occupancy of hotel
// Created by            :  Kunja Bihari Sahoo
// Created on            :  02-Jan-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                              1                       03-Mar-2017         Sonasri Tripathy           Put Expert to Excel and PDF for download
//Function Name          : 
// Procedures Used       :  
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
using PropertyManagement;
using System.Text;
using System.Data;
using System.Data.SqlClient;

#endregion
public partial class HotelManagement_ReportonDailyOccupancy : System.Web.UI.Page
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

  

  


    DataTable dt = new DataTable();
    #endregion

    #region PageLoad

    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);

       // ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        //scriptManager.RegisterPostBackControl(this.img_export1);
       ScriptManager.GetCurrent(Page).RegisterPostBackControl((Control)img_export1);
        //txtFromDate.Attributes.Add("readonly", "readonly");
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
               //ddlHotelName.Enabled = false;
                ddlLocation.SelectedValue = Session["HotelLocation"].ToString();
                //ddlLocation.Enabled = false;
            }
            lblmsg.Text = "Dailly Occupancy Report from" + " " + DateTime.Now.ToString("dd-MMM-yyyy") + " " + "to" + DateTime.Now.ToString("dd-MMM-yyyy");


           
            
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
        objHotelBooking.Action = "DB";
        objHotelBooking.CheckinDate = txtFromDate.Text;
        objHotelBooking.CheckOutDate = txtToDate.Text;
       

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
            if (ddlsize.SelectedValue != "1")
            {
                objHotelBooking.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objHotelBooking.PageSize = 0;
            }
        }
        else
        {
            objHotelBooking.PageSize = 10;
        }
        if (ddlsize.SelectedValue != "1")
        {
            objHotelBooking.PageNo = pageIndex;
        }
        else
        {
            objHotelBooking.PageNo = 0;
        }
        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
        {
            lstHotelBooking = proxy.GetHotelReport(objHotelBooking);
        }
        grdDailyOccupancy.DataSource = lstHotelBooking;
        grdDailyOccupancy.DataBind();


        if (grdDailyOccupancy.Rows.Count > 0)
        {
        //  datatable(lstHotelBooking);
            divReport.Visible = true;
            img_export1.Visible = true;
           
            List<OfflineHotelBooking> result = lstHotelBooking.GroupBy(l => l.TaxType).Select(cl => new OfflineHotelBooking { TaxType = cl.First().TaxType, TaxAmount = cl.Sum(c => c.TaxAmount), }).ToList();
            List<OfflineHotelBooking> lstresult = lstHotelBooking.GroupBy(l => l.BookingID).Select(cl => new OfflineHotelBooking
            {
                TotalAmount = cl.First().TotalAmount
            }).ToList();
            string TotalTax = string.Empty;
            foreach (OfflineHotelBooking item in result)
            {
                TotalTax = "Total " + item.TaxType + "-" + item.TaxAmount + "</br>" + TotalTax;
            }
            Label lblTTaxAmount = (Label)grdDailyOccupancy.FooterRow.FindControl("lblTTaxAmount");

            lblTTaxAmount.Text = TotalTax;

            decimal TotalAmount = lstresult.AsEnumerable().Sum(row => row.TotalAmount);
            Label lblTTotalAmount = (Label)grdDailyOccupancy.FooterRow.FindControl("lblTTotalAmount");
            lblTTotalAmount.Text = TotalAmount.ToString();

            divPagingShow.Visible = true;
            divPaging.Visible = true;
            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            if (ddlsize.SelectedValue == "1")
            {
                uclPager.AddPageLinks(Convert.ToInt32(lstHotelBooking[0].TotalCount), Convert.ToInt32(lstHotelBooking[0].TotalCount), pageIndex);
                ShowPageIndex(pageIndex, Convert.ToInt32(lstHotelBooking[0].TotalCount), Convert.ToInt32(lstHotelBooking[0].TotalCount));
            }
            else
            {
                uclPager.AddPageLinks(Convert.ToInt32(lstHotelBooking[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstHotelBooking[0].TotalCount));
            }
        }
        else
        {
            divPagingShow.Visible = false;
            divPaging.Visible = false;
            img_export1.Visible = false;
            //imgPdf.Visible = false;                   
        }
    }

    
    #endregion

    #region Click Event

    protected void btnShow_Click(object sender, EventArgs e)
    {

        if (ddlHotelName.SelectedValue != "0" && ddlLocation.SelectedValue != "0")
        {
            lblmsg.Text = "Dailly Occupancy Report from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text + " " + "of" + " " + ddlHotelName.SelectedItem.Text + " " + "of" + " " + ddlLocation.SelectedItem.Text;
        }
        else if (ddlLocation.SelectedValue != "0")
        {
            lblmsg.Text = "Dailly Occupancy Report from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text + " " + "of" + " " + ddlLocation.SelectedItem.Text;
        }
        else if (ddlHotelName.SelectedValue != "0")
        {
            lblmsg.Text = "Dailly Occupancy Report from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text + " " + "of" + " " + ddlHotelName.SelectedItem.Text;
        }
        else if (txtFromDate != null && txtToDate != null)
        {
            lblmsg.Text = "Dailly Occupancy Report from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text;
        }
        FillGridView(pageIndex, pageSize);
    }
    #endregion

    //protected void grdDailyOccupancy_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        //}

        //int RowSpan = 2;
        //for (int i = grdDailyOccupancy.Rows.Count - 2; i >= 0; i--)
        //{
        //    GridViewRow currRow = grdDailyOccupancy.Rows[i];
        //    GridViewRow prevRow = grdDailyOccupancy.Rows[i + 1];
        //    if (currRow.Cells[0].Text == prevRow.Cells[0].Text)
        //    {
        //        currRow.Cells[0].RowSpan = RowSpan;
        //        prevRow.Cells[0].Visible = false;
        //        RowSpan += 1;
        //    }
        //    else
        //    {
        //        RowSpan = 2;
        //    }
        //}
    //}

    #region Download Format
    protected void img_export1_Click(object sender, ImageClickEventArgs e)
    {
        string strFileName = string.Empty;
        if (lblmsg.Text != "")
            strFileName = lblmsg.Text;
        else
            strFileName = "Daily Occupancy";

        //grdDailyOccupancy.Columns[3].Visible = false;
        ExportGridToExcel(strFileName, grdDailyOccupancy);
    }

    private void ExportGridToExcel(string strFileName, GridView lGridview)
    {
        try
        {
            //string Header = string.Empty;
            //if (lblmsg.Text != "")
            //    Header = lblmsg.Text;
            //else
            //    Header = "Dailly Occupancy";
            string empty = string.Empty;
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
            grdDailyOccupancy.HeaderRow.Style.Add("background-color", "BurlyWood");
            grdDailyOccupancy.HeaderRow.Style.Add("ForeColor", "Black");
            grdDailyOccupancy.GridLines = GridLines.Both;
            //grdDailyOccupancy.HeaderStyle.Font.Bold = true;
            //grdDailyOccupancy.HeaderStyle.Wrap = true;
            grdDailyOccupancy.RowStyle.Wrap = true;
            grdDailyOccupancy.RenderControl(htmltextwrtter);
            string headerTable = @"<Table style='font-size:14.0pt; font-family:Calibri; background:LightCoral;'><tr><td colspan='20' rowspan='2' style='text-align:center;'><B><span style='text-align:center'>" + strFileName + "</span></B></td></tr></Table>";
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