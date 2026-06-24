#region Page Info
//**********************************************************************************************
// File Name             : ReportOnOverBooking.aspx.cs
// Description           : This page displays Over booking Of Hotel
// Created by            : Kunja Bihari Sahoo
// Created on            : 03-Jan-2018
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

public partial class HotelManagement_ReportOnOverBooking : System.Web.UI.Page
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
        System.Threading.Thread.Sleep(1000);

        txtFromDate.Attributes.Add("readonly", "readonly");
        txtToDate.Attributes.Add("readonly", "readonly");
        //ApplyPaging();
        if (!IsPostBack)
        {
            FillUnit();
            if (Session["EntityType"].ToString() == "1")
            {
                ddlHotelName.SelectedValue = Session["EntityID"].ToString();
                ddlHotelName.Enabled = false;
            }
            txtFromDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

            divPagingShow.Visible = false;    
            lblmsg.Text = "Exception Report of Hotel Booking from" + " " + DateTime.Now.ToString("dd-MMM-yyyy") + " " + "to " + DateTime.Now.ToString("dd-MMM-yyyy");
        }
    }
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
        objHotelBooking.Action = "OB";
        objHotelBooking.CheckinDate = txtFromDate.Text;
        objHotelBooking.CheckOutDate = txtToDate.Text;
        if (ddlHotelName.SelectedValue != "0")
        {
            objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue.ToString());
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
            lstHotelBooking = proxy.GetOverBookingHotelReport(objHotelBooking);
        }
        grdConsolidated.DataSource = lstHotelBooking;
        grdConsolidated.DataBind();


        if (grdConsolidated.Rows.Count > 0)
        {
            //  datatable(lstHotelBooking);
            divReport.Visible = true;
            img_export.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;
            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(lstHotelBooking[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstHotelBooking[0].TotalCount));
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
    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (txtFromDate != null && txtToDate != null)
        {
            lblmsg.Text = "Exception Report of Hotel Booking from " + txtFromDate.Text + " " + "to" + " " + txtToDate.Text;
        }
        if (ddlHotelName.SelectedValue != "0")
        {
            lblmsg.Text = lblmsg.Text + " For " + ddlHotelName.SelectedItem.ToString();
        }
        FillGridView(pageIndex, pageSize);
    }
    
}