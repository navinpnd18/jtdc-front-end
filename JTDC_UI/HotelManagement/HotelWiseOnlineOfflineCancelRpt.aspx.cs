
#region Page Info
//**********************************************************************************************
// File Name             : HotelWiseOnlineOfflineCancelRpt.aspx.cs
// Description           : View Hotel Wise cancel Details
// Created by            : Subhashree Chinaray
// Created on            : 19-09-2017
// Modification History  :
//                         
//                            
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
using System.Globalization;
using HotelManagement;
public partial class HotelManagement_HotelWiseOnlineOfflineCancelRpt : System.Web.UI.Page
{
    #region Member Variable
    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    ManageProperty objProperty = new ManageProperty();
    List<ManageProperty> lstProperty = new List<ManageProperty>();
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

        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.img_export);


        txtFromdt.Attributes.Add("readonly", "true");
        txtTodt.Attributes.Add("readonly", "true");
        System.Threading.Thread.Sleep(1000);
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            txtFromdt.Text = startDate.ToString("dd-MMM-yyyy");
            txtTodt.Text = endDate.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            FillUnit();
            FillGridview(pageIndex, pageSize);

        }

    }

    #region MemberFunction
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
            ddlHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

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
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {
            if (ddlBookingType.SelectedValue == "1")
            {
                objBooking.Action = "ONC";
            }
            else
            {
                objBooking.Action = "OFC";
            }
            objBooking.CheckinDate = txtFromdt.Text;
            objBooking.CheckOutDate = txtTodt.Text;
            objBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            //objBooking.BookingType = 2;



            if (ddlsize.SelectedValue != "10")
            {
                objBooking.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objBooking.PageSize = 10;
            }
            objBooking.PageNo = pageIndex;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetHotelReport(objBooking);
            }
            if (lstBooking.Count > 0)
            {
                grdCatgoryDtls.DataSource = lstBooking;
                grdCatgoryDtls.DataBind();
                divReport.Visible = true;
                img_export.Visible = true;
                //imgPdf.Visible = true;

                if (grdCatgoryDtls.Rows.Count > 0)
                {

                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstBooking[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstBooking[0].TotalCount));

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
            lstBooking = null;
            objBooking = null;
        }
    }

    #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }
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

    protected void grdCatgoryDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();

        }
    }
}