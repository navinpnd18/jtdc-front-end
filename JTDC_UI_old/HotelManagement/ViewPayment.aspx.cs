#region Page Info
//**********************************************************************************************
// File Name             : ViewPayment.aspx
// Description           : This page is for view Payment 
// Created by            :  Subhashree Chinaray
// Created on            :  14/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_OFFLINE_HOTELBOOKING_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.Globalization;
public partial class HotelManagement_ViewPayment : System.Web.UI.Page
{
    #region Member Variable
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


    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        ApplyPaging();
        if (!IsPostBack)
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
         

            //------------------Fetching Entity Type and EntityId from User
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                OfflineHotelBooking objHotelBooking1 = new OfflineHotelBooking();
                List<OfflineHotelBooking> lstHotelBooking1 = new List<OfflineHotelBooking>();
                objHotelBooking1.Action = "UI";
                objHotelBooking1.BookingID = Convert.ToInt32(Session["UserId"].ToString());
                lstHotelBooking1 = proxy.GetOfflineHotelBooking(objHotelBooking1);
                hdnEntityId.Value = lstHotelBooking1[0].RoomID.ToString();
                hdnEntityType.Value = lstHotelBooking1[0].RoomType.ToString();
            }
            FillBookingNo();

            FillGridview(pageIndex, pageSize);

           
        }
    }
#endregion



    #region Member Function
    protected void FillBookingNo()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "RFN";
            //if (Convert.ToInt32(Session["UserId"].ToString().Trim()) == 1)
            //{
            //    objHotelBooking.BookingType = 1;
            //    objHotelBooking.PropertyID = 0;
            //}
            //else
            //{
            //    objHotelBooking.BookingType = Convert.ToInt32(hdnEntityType.Value);
            //    objHotelBooking.PropertyID = Convert.ToInt32(hdnEntityId.Value);
            //}
            if (hdnEntityType.Value != "1")
            {
                objHotelBooking.BookingType = 1;
                objHotelBooking.PropertyID = 0;
            }
            else
            {
                objHotelBooking.BookingType = Convert.ToInt32(hdnEntityType.Value);
                objHotelBooking.PropertyID = Convert.ToInt32(hdnEntityId.Value);
            }
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            ddlBookNo.DataSource = lstHotelBooking;
            ddlBookNo.DataValueField = "BookingID";
            ddlBookNo.DataTextField = "BookingRefNo";
            ddlBookNo.DataBind();
            ddlBookNo.Items.Insert(0, new ListItem("--All--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();


        try
        {

            objHotelBooking.Action = "PR";
            objHotelBooking.BookingID =Convert.ToInt32( ddlBookNo.SelectedValue);
            //if (Session["UserId"].ToString() == "1")
            //{
            //    objHotelBooking.BookingType = 1;
            //    objHotelBooking.PropertyID = 0;
            //}
            //else
            //{
            //    objHotelBooking.BookingType =Convert.ToInt32( hdnEntityType.Value);
            //    objHotelBooking.PropertyID = Convert.ToInt32(hdnEntityId.Value);
            //}

            if (hdnEntityType.Value != "1")
            {
                objHotelBooking.BookingType = 1;
                objHotelBooking.PropertyID = 0;
            }
            else
            {
                objHotelBooking.BookingType = Convert.ToInt32(hdnEntityType.Value);
                objHotelBooking.PropertyID = Convert.ToInt32(hdnEntityId.Value);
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
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

                    grdPkg.DataSource = lstHotelBooking;
                   grdPkg.DataBind();
            if (lstHotelBooking.Count > 0)
            {

                

               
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
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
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
        FillGridview(pageIndex, pageSize);
        grdPkg.Focus();
    }
    #endregion

#region Control Event
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }

    protected void grdPkg_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
#endregion
}