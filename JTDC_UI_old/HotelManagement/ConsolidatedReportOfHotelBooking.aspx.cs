#region Page Info
//**********************************************************************************************
// File Name             : ReportonDailyOccupancy.aspx.cs
// Description           : This page displays Consolidated Report Of HotelBooking
// Created by            : Sonasri Tripathy
// Created on            : 28-Apr-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                         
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

public partial class HotelManagement_ConsolidatedReportOfHotelBooking : System.Web.UI.Page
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

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.img_export);
        System.Threading.Thread.Sleep(1000);

      //  txtFromDate.Attributes.Add("readonly", "readonly");
       // txtToDate.Attributes.Add("readonly", "readonly");
        ApplyPaging();
        if (!IsPostBack)
        {
            FillUnit();
            if (Session["EntityType"].ToString() == "1")
            {
                ddlHotelName.SelectedValue = Session["EntityID"].ToString();
                ddlHotelName.Enabled = true;
            }
            txtFromDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

            lblmsg.Text = "Consolidated Report of Hotel Booking from" + " " + DateTime.Now.ToString("dd-MMM-yyyy") + " " + "to" + DateTime.Now.ToString("dd-MMM-yyyy");

            FillGridView(pageIndex, pageSize);
        }
    }
    #region Paging
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlsize.SelectedValue == "1")
        {
            pageSize = 0;
        }
        else
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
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

    protected void FillGridView(int pageIndex, int PageSize)
    {
        objHotelBooking.Action = "CDRHB";
        objHotelBooking.CheckinDate = txtFromDate.Text;
        objHotelBooking.CheckOutDate = txtToDate.Text;
        objHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
        if (ddlHotelName.SelectedValue != "0")
        {
            objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue.ToString());
        }
        if (ddlBookingType.SelectedValue != "0")
        {
            objHotelBooking.DTINTERVAL = Convert.ToInt32(ddlBookingType.SelectedValue.ToString());
        }
        else
        {
            objHotelBooking.DTINTERVAL = 0;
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
        grdConsolidated.DataSource = lstHotelBooking;
        grdConsolidated.DataBind();


        if (grdConsolidated.Rows.Count > 0)
        {
            //  datatable(lstHotelBooking);
            divReport.Visible = true;
            img_export.Visible = true;

            List<OfflineHotelBooking> result = lstHotelBooking.GroupBy(l => l.TaxType).Select(cl => new OfflineHotelBooking
            {
                TaxType = cl.First().TaxType,
                TaxAmount = cl.Sum(c => c.TaxAmount),
            }).ToList();

            List<OfflineHotelBooking> lstresult = lstHotelBooking.GroupBy(l => l.BookingID).Select(cl => new OfflineHotelBooking
            {
                //NoofBooking = cl.First().NoofBooking,
                //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                TotalAmount = cl.First().TotalAmount
            }).ToList();

            List<OfflineHotelBooking> lstNoOfPerson = lstHotelBooking.GroupBy(l => l.BookingID).Select(cl => new OfflineHotelBooking
            {
                //NoofBooking = cl.First().NoofBooking,
                //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                NoOfPerson = cl.First().NoOfPerson,
                NoOfChild = cl.First().NoOfChild
            }).ToList();

            List<OfflineHotelBooking> lstTotal = lstHotelBooking.GroupBy(l => l.PropertyID).Select(cl => new OfflineHotelBooking
                {
                    NoofBooking = cl.First().NoofBooking
                }).ToList();
            List<OfflineHotelBooking> lstTotalRoom = lstHotelBooking.GroupBy(l => l.BookingID).Select(cl => new OfflineHotelBooking
            {
                TotalNoOfRoom = cl.First().TotalNoOfRoom
            }).ToList();
            string TotalTax = string.Empty;
            foreach (OfflineHotelBooking item in result)
            {
                TotalTax = "Total " + item.TaxType + "-" + item.TaxAmount + "</br>" + TotalTax;
            }
            Label lblTTaxAmount = (Label)grdConsolidated.FooterRow.FindControl("lblTTaxAmount");
            lblTTaxAmount.Text = TotalTax;

            decimal TotalAmount = lstresult.AsEnumerable().Sum(row => row.TotalAmount);
            Label lblTTotalAmount = (Label)grdConsolidated.FooterRow.FindControl("lblTTotalAmount");
            lblTTotalAmount.Text = TotalAmount.ToString();

            int TotalBookingHistory = lstTotal.AsEnumerable().Sum(row => row.NoofBooking);
            Label lblTTotlBkdHis = (Label)grdConsolidated.FooterRow.FindControl("lblTTotlBkdHis");
            lblTTotlBkdHis.Text = TotalBookingHistory.ToString();

            int TotalRoomBooked = lstTotalRoom.AsEnumerable().Sum(row => row.TotalNoOfRoom);
            Label lblTTotalRomBkd = (Label)grdConsolidated.FooterRow.FindControl("lblTTotalRomBkd");
            lblTTotalRomBkd.Text = TotalRoomBooked.ToString();

            int TotalAdult = lstNoOfPerson.AsEnumerable().Sum(row => row.NoOfPerson);
            Label lblTTotalAdult = (Label)grdConsolidated.FooterRow.FindControl("lblTTotalAdult");
            lblTTotalAdult.Text = TotalAdult.ToString();

            int TotalChild = lstNoOfPerson.AsEnumerable().Sum(row => row.NoOfChild);
            Label lblTTotalChild = (Label)grdConsolidated.FooterRow.FindControl("lblTTotalChild");
            lblTTotalChild.Text = TotalChild.ToString();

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
            img_export.Visible = false;
            //imgPdf.Visible = false;                   
        }
    }
    #endregion

    #region Click Event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (txtFromDate != null && txtToDate != null)
        {
            lblmsg.Text = "Consolidated Report of Hotel Booking from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text;
        }
        if (ddlHotelName.SelectedValue != "0")
        {
            lblmsg.Text = lblmsg.Text + " For " + ddlHotelName.SelectedItem.ToString();
        }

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
            strFileName = "Consolidated Report of Hotel Booking";
       
        ExportGridToExcel(strFileName, grdConsolidated);
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    private void ExportGridToExcel(string strFileName, GridView lGridview)
    {
        try
        {
            
            string Header = string.Empty;
            Header = strFileName;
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
            grdConsolidated.GridLines = GridLines.Both;
            grdConsolidated.HeaderRow.Style.Add("background-color", "BurlyWood");
            grdConsolidated.HeaderStyle.Font.Bold = true;
            grdConsolidated.RenderControl(htmltextwrtter);
            string headerTable = @"<Table style='font-size:14.0pt; font-family:Calibri; background:LightCoral;'><tr><td colspan='19' rowspan='2' style='text-align:center'><B> " + Header + " </B></td></tr></Table>";
            Response.Write(headerTable);
            Response.Write(strwritter.ToString());
            Response.End();

        }
        catch (Exception ex)
        {
            throw ex;
        }





    #endregion
    }
    


}