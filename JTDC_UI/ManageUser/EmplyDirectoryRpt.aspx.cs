#region Page Info
//**********************************************************************************************
// File Name             : EmplyDirectoryRpt.aspx.cs
// Description           : View Employee Directory details
// Created by            : Gaytri Prasad Das
// Created on            : 07-Jun-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_DASHBOARD_REPORT
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using ManageUserSVC;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class ManageUser_EmplyDirectoryRpt : System.Web.UI.Page
{
    #region "Declaration"
    string strMsg = string.Empty;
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
    #region "Page Load event"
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
            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion
    protected void FillGridview(int pageIndex, int PageSize)
    {
        Notification objNotic = new Notification();
        List<Notification> objLst = new List<Notification>();
        try
        {
            objNotic.Action = "EDR";
            objNotic.CategoryName = txtEmployee.Text.Trim() == "Enter Name / Mobile No. / Designation" ? "" : txtEmployee.Text.Trim(); 
            if (ddlsize.SelectedValue != "10")
            {
                objNotic.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objNotic.PageSize = 10;
            }
            objNotic.PageNo = pageIndex;
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objLst = proxy.GetDashBoardNotific(objNotic);
            }
            if (objLst.Count > 0)
            {
                grdCatgoryDtls.DataSource = objLst;
                grdCatgoryDtls.DataBind();

                if (grdCatgoryDtls.Rows.Count > 0)
                {
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(objLst[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objLst[0].TotalCount));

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
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objLst = null;
            objNotic = null;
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
        if (CommonHelper.Validate_Regex_Alphanumeric_SplChar(txtEmployee, "Search") == "PASS")
        {
            FillGridview(pageIndex, pageSize);
        }
        else
        {
            txtEmployee.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric_SplChar(txtEmployee, "Search") + "');", true);
        }
    }
    #endregion
    #region "GridView Row DataBound"
    protected void grdCatgoryDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            //HiddenField hdnDoc = (HiddenField)e.Row.FindControl("hdnDoc");
            //HyperLink hyprLnkDocs = (HyperLink)e.Row.FindControl("hyprLnkDocs");
            //if ((hdnDoc.Value.IndexOf(".doc", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".docx", StringComparison.CurrentCultureIgnoreCase) != -1))
            //{
            //    hyprLnkDocs.ImageUrl = "~/img/doc-file.png";
            //}
            //else if ((hdnDoc.Value.IndexOf(".xls", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".xlsx", StringComparison.CurrentCultureIgnoreCase) != -1))
            //{
            //    hyprLnkDocs.ImageUrl = "~/img/xlsx-file.png";
            //}
            //else if ((hdnDoc.Value.IndexOf(".jpg", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".jpeg", StringComparison.CurrentCultureIgnoreCase) != -1))
            //{
            //    hyprLnkDocs.ImageUrl = "~/img/jpg-file.png";
            //}
            //else
            //{
            //    hyprLnkDocs.ImageUrl = "~/img/pdf.png";
            //}
            //hyprLnkDocs.NavigateUrl = "~/Files/DashBoardNotifDoc/" + hdnDoc.Value.ToString();
        }
    }
    #endregion
}