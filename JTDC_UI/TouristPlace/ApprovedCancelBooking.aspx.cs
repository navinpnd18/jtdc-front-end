#region Page Info
//**********************************************************************************************
// File Name             : ApprovedCancelBooking.aspx
// Description           : This page is for view Approved cancel tourpackage booking
// Created by            :  Subhashree Chinaray
// Created on            :  30/04/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_VIEWCANCELBOOKING
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.Globalization;
using HotelManagement;
using System.ServiceModel;

public partial class TouristPlace_ApprovedCancelBooking : System.Web.UI.Page
{
    #region Memeber Variables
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
            FillApprovedBookingDetails(pageIndex, pageSize);
            txtFromDt.Attributes.Add("readonly", "true");
            txtToDt.Attributes.Add("readonly", "true");
        }
    }

    #region Member Function
    protected void FillApprovedBookingDetails(int pageIndex, int PageSize)
    {
        objpackage = new TourPackage();
        lstpackage = new List<TourPackage>();
        try
        {

            objpackage.Action = "NA";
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
               // btnSubmit.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstpackage[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstpackage[0].TotalCount));
            }
            else
            {
                //btnSubmit.Visible = false;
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
            objpackage = null;
            lstpackage = null;
        }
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
            objUpdateHotelBooking.Action = "PC";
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
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ApprovedCancelBooking.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
        FillApprovedBookingDetails(pageIndex, pageSize);
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillApprovedBookingDetails(pageIndex, pageSize);
    }
  #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillApprovedBookingDetails(pageIndex, pageSize);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //ApproveCancelRequest();
        Button btnSubmit = ((Button)sender);
        GridViewRow gvr = (GridViewRow)btnSubmit.Parent.Parent;
        HiddenField hdnCancelID = (HiddenField)gvr.FindControl("hdnCancelID");
        HiddenField hdnBookingID = (HiddenField)gvr.FindControl("hdnBookingID");
        HiddenField hdnBookingNo = (HiddenField)gvr.FindControl("hdnBookingNo");
        HiddenField hdnTotalAmount = (HiddenField)gvr.FindControl("hdnTotalAmount");
        HiddenField hdnRefundAmount = (HiddenField)gvr.FindControl("hdnRefundAmount");
        HiddenField hdnTransactionNo = (HiddenField)gvr.FindControl("hdnTransactionNo");
        HiddenField hdnTransactionDate = (HiddenField)gvr.FindControl("hdnTransactionDate");
        btnSubmit.Visible = false;
        // href="../WebPortal/Payment/PaymentRequest.aspx?TType=R&ServiceType=HotelRefund&BRefNo=<%# DataBinder.Eval(Container.DataItem,"BookingRefNo") %>&SId=11&BId=<%# DataBinder.Eval(Container.DataItem,"BookingID") %>&CId=<%# DataBinder.Eval(Container.DataItem,"CancelID") %>&TXNAmt=<%# DataBinder.Eval(Container.DataItem,"TotalAmount") %>&RAmount=<%# DataBinder.Eval(Container.DataItem,"Amount") %>&TranNo=<%# DataBinder.Eval(Container.DataItem,"ChequeDDNo") %>&TranDate=<%# DataBinder.Eval(Container.DataItem,"BillDate") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>"
        string strFileName = "../WebPortal/Payment/PaymentRequest.aspx?TType=R&ServiceType=TourPackageRefund&BRefNo=" + hdnBookingNo.Value + "&SId=12&BId=" + hdnBookingID.Value + "&CId=" + hdnCancelID.Value + "&TXNAmt=" + hdnTotalAmount.Value + "&RAmount=" + hdnRefundAmount.Value + "&TranNo=" + hdnTransactionNo.Value + "&TranDate=" + hdnTransactionDate.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"];
        CommonHelper.Redirect(strFileName, "_blank", "");
    }
}