#region Page Info
//**********************************************************************************************
// File Name             : RptJTDCShoppingComplex.aspx.cs
// Description           : Report for View Shopping Complex information details
// Created by            : Gaytri Prasad Das
// Created on            : 12-Mar-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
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
using CommonService;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class PropertyMgmt_RptJTDCShoppingComplex : System.Web.UI.Page
{
    #region "Declaration"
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
        try
        {
            if (CommonHelper.GetPostBackControlId(this, "ddlShopingComplx"))
            {

                if (grdShopComplxDtls.Rows.Count > 0)
                {
                    uclPager.AddPageLinks(tableDataCount, Convert.ToInt32(ddlsize.SelectedValue), pageIndex);

                }
            }
            else
            {
                ApplyPaging();
            }
            if (!Page.IsPostBack)
            {
                FillShoppingComplex();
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
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('" + ex.Message.ToString() + "');", true);
        }

    }
    #endregion
    #region "Fill GridView"
    protected void FillGridview(int pageIndex, int PageSize)
    {
        ShopPaymentConfig objShopPrpty = new ShopPaymentConfig();
        List<ClsShopPropertyDtls> objLst = new List<ClsShopPropertyDtls>();
        try
        {
            objShopPrpty.Action = "VS";
            objShopPrpty.ShoppingComplexId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
            objShopPrpty.ShopId = Convert.ToInt32(ddlShop.SelectedValue);
            if (ddlsize.SelectedValue != "10")
            {
                objShopPrpty.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objShopPrpty.PageSize = 10;
            }
            objShopPrpty.PageNo = pageIndex;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                objLst = proxy.ViewShoppingComplxMisDtls(objShopPrpty);
            }
            if (objLst.Count > 0)
            {
                grdShopComplxDtls.DataSource = objLst[0].ConfigDtls;
                grdShopComplxDtls.DataBind();

                if (grdShopComplxDtls.Rows.Count > 0)
                {
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(objLst[0].ConfigDtls[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objLst[0].ConfigDtls[0].TotalCount));
                    ViewState["PAGE.SIZE"] = objLst[0].ConfigDtls[0].TotalCount;

                }
                else
                {
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }
            }
            else 
            {
                grdShopComplxDtls.DataSource = null;
                grdShopComplxDtls.DataBind();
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
            objShopPrpty = null;
            objLst = null;
        }
    }
    #endregion
    #region "Apply Paging"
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
    #endregion
    #region "To show the no of records in a label"
    private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
    {

        litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
        litTotalRecord.Text = totalRecords.ToString();
        int last = (((pageNumber - 1) * pageSize) + pageSize);
        litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
        hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
    }
    #endregion
    #region "To handle page index click event "
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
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
    #region "Show button click event"
    protected void btnShow_Click(object sender, EventArgs e)
    {
        ddlsize.ClearSelection();
        ddlsize.SelectedValue = "10";
        FillGridview(1, pageSize);
    }
    #endregion
    #region "Fill Shopping Complex"
    protected void FillShoppingComplex()
    {
        FillList objFillLst = new FillList();
        try
        {
            objFillLst.FrstConditionId = 3;
            CommonHelper.PopulateList("P", ddlShopingComplx, objFillLst);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objFillLst = null;
        }
    }
    #endregion
    #region "Fill Shop DropDown List"
    protected void ddlShopingComplx_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillList objFillLst = new FillList();
        try
        {
            objFillLst.FrstConditionId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
            CommonHelper.PopulateList("LS", ddlShop, objFillLst);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "GridView RowData Bound Event"
    protected void grdShopComplxDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
    #endregion
}