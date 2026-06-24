#region Page Info
//**********************************************************************************************
// File Name             : NewCancelRequestTourPackage.aspx
// Description           : This page is for cancel tour package booking
// Created by            :  Subhashree Chinaray
// Created on            :  30/04/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_CANCEL_HOTELBOOKING,USP_JTDC_TOUR_VIEWCANCELBOOKING
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using TourManagementSVC;
using System.ServiceModel;
using System.Globalization;

public partial class TouristPlace_NewCancelRequestTourPackage : System.Web.UI.Page
{
    #region Memeber Variables
    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    TourPackage objpackage = new TourPackage();
    List<TourPackage> lstpackage = new List<TourPackage>();
    string strRetval = string.Empty;
    string message = string.Empty;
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

    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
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
            FillCancelBookingDetails(pageIndex, pageSize);
            txtFromDt.Attributes.Add("readonly", "true");
            txtToDt.Attributes.Add("readonly", "true");
        }
    }
    #endregion

    #region Member Function
    protected void FillCancelBookingDetails(int pageIndex, int PageSize)
    {
        objpackage = new TourPackage();
        lstpackage = new List<TourPackage>();
        try
        {

            objpackage.Action = "BH";
            objpackage.PageNo = 1;
            objpackage.PageSize = 10;
            objpackage.ValidFrom = txtFromDt.Text == "" ? "" : txtFromDt.Text;
            objpackage.ValidTo = txtFromDt.Text == "" ? "" : txtToDt.Text;
            if (ddlsize.SelectedValue != "10")
            {
                objpackage.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objpackage.PageSize = 10;
            }
            objpackage.PageNo = pageIndex;
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lstpackage = proxy.GetTourPackageCancelApprovePaid(objpackage);
            }
            grdPkg.DataSource= lstpackage;
            grdPkg.DataBind();
            if (grdPkg.Rows.Count > 0)
            {
               
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstpackage[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstpackage[0].TotalCount));
            }
            else
            {
                
                divPagingShow.Visible = false;
                divPaging.Visible = false;
            }
            if (lstpackage.Count > 0)
            {
                btnSubmit.Visible = true;
            }
            else
            {
                btnSubmit.Visible = false;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objpackage = null;
            lstpackage = null;
        }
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
        pageIndex = uclPager.CurrentClickedIndex;
        FillCancelBookingDetails(pageIndex, pageSize);
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillCancelBookingDetails(pageIndex, pageSize);
    }
    private List<OfflineHotelBooking> ConvertToList()
    {
        List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
        foreach (GridViewRow row in this.grdPkg.Rows)
        {
            CheckBox chkItem = (CheckBox)grdPkg.Rows[row.RowIndex].FindControl("chkSelectSingle");
            HiddenField hdnCancelID = (HiddenField)grdPkg.Rows[row.RowIndex].FindControl("hdnCancelID");
            HiddenField hdnBookingID = (HiddenField)grdPkg.Rows[row.RowIndex].FindControl("hdnBookingID");

            if (chkItem.Checked == true)
            {
                objHotelBooking = new OfflineHotelBooking();
                objHotelBooking.CancelID = Convert.ToInt32(hdnCancelID.Value);
                objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                lstHotelBooking.Add(objHotelBooking);
            }
        }
        return lstHotelBooking;
    }

    protected void ApproveCancelRequest()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        OfflineHotelBooking objUpdateHotelBooking = new OfflineHotelBooking();
        try
        {
            objUpdateHotelBooking.Action = "AC";
            List<OfflineHotelBooking> lstXML = ConvertToList();
            objUpdateHotelBooking.XMLHotelBookingDetails = CommonHelper.SerializeToXMLString(lstXML);
            objUpdateHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                RetValue = proxy.CancelHotelBooking(objUpdateHotelBooking);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='NewCancelRequestTourPackage.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }

        catch (FaultException ex)
        {
            objUpdateHotelBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objUpdateHotelBooking = null; }
    }

    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        ApproveCancelRequest();

    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillCancelBookingDetails(pageIndex, pageSize);
    }
}