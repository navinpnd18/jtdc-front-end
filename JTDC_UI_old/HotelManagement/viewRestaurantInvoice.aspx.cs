#region Page Info
//**********************************************************************************************
// File Name             : viewRestaurantInvoice.aspx.cs
// Description           : This page is for view Restaurant Invoice details
// Created by            :  Kunja Bihari Sahoo
// Created on            :  08/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_RESTAURANTBILL_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class HotelManagement_viewRestaurantInvoice : System.Web.UI.Page
{
    #region Member Variables
    RestaurantBillDetils objBill = new RestaurantBillDetils();
    List<RestaurantBillDetils> lstBill = new List<RestaurantBillDetils>();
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
        this.Form.DefaultButton = this.btnShow.UniqueID.ToString();
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            FillDropDown();
            
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            FillGridview(pageIndex, pageSize);
        }
    }
    #region "Fill DropDown List"
    protected void FillDropDown()
    {
        try
        {
           objBill = new RestaurantBillDetils();
           lstBill = new List<RestaurantBillDetils>();
       
            objBill.Action = "ON";
            objBill.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBill = proxy.GetRestaurantBillDetails(objBill);
            }
            ddlORSNo.DataSource = lstBill;
            ddlORSNo.DataValueField = "BookingID";
            ddlORSNo.DataTextField = "ReferenceNo";
            ddlORSNo.DataBind();
            ddlORSNo.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBill = null;
            lstBill = null;
        }
    }
    #endregion
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objBill = new RestaurantBillDetils();
        lstBill = new List<RestaurantBillDetils>();
        try
        {
            objBill.Action = "VI";
            objBill.BookingID = Convert.ToInt32(ddlORSNo.SelectedValue);
            objBill.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            if (ddlsize.SelectedValue != "10")
            {
                objBill.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objBill.PageSize = 10;
            }
            objBill.PageNo = pageIndex;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBill = proxy.GetRestaurantBillDetails(objBill);
            }
            if (lstBill.Count != 0)
            {
                grdResturantInvoice.DataSource = lstBill;
                grdResturantInvoice.DataBind();

                if (grdResturantInvoice.Rows.Count > 0)
                {
                   
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstBill[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstBill[0].TotalCount));

                }
                else
                {
                  
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }
            }
            else
            {
               
                divPagingShow.Visible = false;
                divPaging.Visible = false;
                grdResturantInvoice.DataSource = null;
                grdResturantInvoice.DataBind();
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBill = null;
            lstBill = null;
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
        pageIndex = uclPager.CurrentClickedIndex;
        FillGridview(pageIndex, pageSize);
    }
    #region "Page Size DropDown selected index changed"
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    #endregion
    #region "Show button click event"
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }
    #endregion

    #region "GridView Row DataBound"
    protected void grdResturantInvoice_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
          
        }
    }
    #endregion
}