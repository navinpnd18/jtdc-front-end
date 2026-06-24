#region Page Info
//**********************************************************************************************
// File Name             : ApprovedCancelBooking.aspx
// Description           : This page is for Approve cancel hotel booking for 
// Created by            :  Kunja Bihari Sahoo
// Created on            :  22/04/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_CANCEL_HOTELBOOKING,USP_JTDC_HM_CANCEL_HOTELBOOKING_VIEW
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
using CommonService;

public partial class HotelManagement_ApprovedCancelBooking : System.Web.UI.Page
{
    #region Memeber Variables
    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    string strRetval = string.Empty;
    string message = string.Empty;
    Refund objref = null;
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
        txtFromDt.Attributes.Add("readonly", "true");
        txtToDt.Attributes.Add("readonly", "true");
        System.Threading.Thread.Sleep(1000);
        if (CommonHelper.GetPostBackControlId(this, "btnSubmit"))
        {

            if (grdCancelDetails.Rows.Count > 0)
            {
                //uclPager.AddPageLinks(tableDataCount, pageSize, pageIndex);
                uclPager.AddPageLinks(tableDataCount, Convert.ToInt32(ddlsize.SelectedValue), pageIndex);

            }
        }
        else
        {

            ApplyPaging();
        }

        if (!Page.IsPostBack)
        {
            //DateTime today = DateTime.Today;
            //int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            //DateTime startOfMonth = new DateTime(today.Year, today.Month, 1);

            //txtFromDt.Text = startOfMonth.ToString("dd-MMM-yyyy");
            //DateTime endOfMonth = new DateTime(today.Year, today.Month, daysInMonth);
            //txtToDt.Text = endOfMonth.ToString("dd-MMM-yyyy");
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
        }
    }
    #endregion

    #region Member Function
    protected void FillCancelBookingDetails(int pageIndex, int PageSize)
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {

            objBooking.Action = "VA";
            objBooking.CheckinDate = txtFromDt.Text == "" ? "" : txtFromDt.Text;
            objBooking.CheckOutDate = txtToDt.Text == "" ? "" : txtToDt.Text;
            objBooking.BookingType = 2;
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
                lstBooking = proxy.GetCancelHotelBooking(objBooking);
            }
            grdCancelDetails.DataSource = lstBooking;
            grdCancelDetails.DataBind();
            //if (lstBooking.Count > 0)
            //{
            //    btnSubmit.Visible = true;
            //}
            //else
            //{
            //    btnSubmit.Visible = false;
            //}
            if (lstBooking.Count > 0)
            {
                divPagingShow.Visible = true;
                divPaging.Visible = true;
                
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                if (ddlsize.SelectedValue != "10")
                {
                    pageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    pageSize = 10;
                }
                uclPager.AddPageLinks(Convert.ToInt32(lstBooking[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstBooking[0].TotalCount));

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
            objBooking = null;
            lstBooking = null;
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
        if (ddlsize.SelectedValue != "10")
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            pageSize = 10;
        }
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
        foreach (GridViewRow row in this.grdCancelDetails.Rows)
        {
            CheckBox chkItem = (CheckBox)grdCancelDetails.Rows[row.RowIndex].FindControl("chkSelectSingle");
            HiddenField hdnCancelID = (HiddenField)grdCancelDetails.Rows[row.RowIndex].FindControl("hdnCancelID");
            HiddenField hdnBookingID = (HiddenField)grdCancelDetails.Rows[row.RowIndex].FindControl("hdnBookingID");

            if (chkItem.Checked == true)
            {
                objHotelBooking = new OfflineHotelBooking();
                objHotelBooking.CancelID = Convert.ToInt32(hdnCancelID.Value);
                objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                lstHotelBooking.Add(objHotelBooking);
                // Included By Bindeswari on 31-Oct-2016 to get booking ids.
                hdnBookingIds.Value += hdnBookingID.Value;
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
            objUpdateHotelBooking.Action = "PC";
            List<OfflineHotelBooking> lstXML = ConvertToList();
            objUpdateHotelBooking.XMLHotelBookingDetails = CommonHelper.SerializeToXMLString(lstXML);
            objUpdateHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                //RetValue = proxy.CancelHotelBooking(objUpdateHotelBooking);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            //message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='NewCancelBookingRequest.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillCancelBookingDetails(pageIndex, pageSize);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        //ApproveCancelRequest();
        // Included By Bindeswari on 31-Oct-2016 to refund.
        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='../WebPortal/Payment/PaymentRequest.aspx?sId=1&bId=" + hdnBookingIds.Value.TrimEnd(',') + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

        //ResponseHelper.Redirect(strFileName, "_blank", "");

        Button btnSubmit = ((Button)sender);
        GridViewRow gvr = (GridViewRow)btnSubmit.Parent.Parent;
        HiddenField hdnCancelID = (HiddenField)gvr.FindControl("hdnCancelID");
        HiddenField hdnBookingID = (HiddenField)gvr.FindControl("hdnBookingID");
        HiddenField hdnBookingNo = (HiddenField)gvr.FindControl("hdnBookingNo");
        HiddenField hdnTotalAmount = (HiddenField)gvr.FindControl("hdnTotalAmount");
        HiddenField hdnRefundAmount = (HiddenField)gvr.FindControl("hdnRefundAmount");
        HiddenField hdnTransactionNo = (HiddenField)gvr.FindControl("hdnTransactionNo");
        HiddenField hdnTransactionDate = (HiddenField)gvr.FindControl("hdnTransactionDate");
       
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        OfflineHotelBooking objUpdateHotelBooking = new OfflineHotelBooking();
        try
        {
            objUpdateHotelBooking.Action = "RPC";
            objUpdateHotelBooking.BookingType = Convert.ToInt32(hdnCancelID.Value);
            objUpdateHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            objUpdateHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                RetValue = proxy.CancelHotelBooking(objUpdateHotelBooking);
            }
            if (RetValue != "1")
            {
                message = "One refund process is pending.Please complete that process.";
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ApprovedCancelBooking.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                btnSubmit.Visible = false;
                string strFileName = "../WebPortal/Payment/PaymentRequest.aspx?TType=R&ServiceType=HotelRefund&BRefNo=" + hdnBookingNo.Value + "&SId=11&BId=" + hdnBookingID.Value + "&CId=" + hdnCancelID.Value + "&TXNAmt=" + hdnTotalAmount.Value + "&RAmount=" + hdnRefundAmount.Value + "&TranNo=" + hdnTransactionNo.Value + "&TranDate=" + hdnTransactionDate.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"];
                CommonHelper.Redirect(strFileName, "_blank", "");
            }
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
        finally { objUpdateHotelBooking = null; }

       
    }
    protected void grdCancelDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}