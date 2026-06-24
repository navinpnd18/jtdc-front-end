#region Page Info
//**********************************************************************************************
// File Name             : viewAffiFeeConfig.aspx.cs
// Description           : This page view Affiliation Fee Configuration
// Created by            :  Subhashree Chinaray
// Created on            :  07/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_Aff_ManageAffFeeConfig]
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Globalization;
public partial class TaxesRevenue_viewAffiFeeConfig : System.Web.UI.Page
{
    #region MemberFunction

    HotelAffiliationE objAff = null;
    List<HotelAffiliationE> ListAff = null;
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
    public string Result = string.Empty;
    string message = string.Empty;
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["PageIndex"]))
            {
                pageIndex = int.Parse(Request.QueryString["PageIndex"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PageSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PageSize"]);
                ddlsize.SelectedValue = Request.QueryString["PageSize"].ToString();
            }

            FillGridview(pageIndex, pageSize);
        }

    }
    #endregion



    #region Member Function


    protected void FillGridview(int pageIndex, int PageSize)
    {
        objAff = new HotelAffiliationE();
        ListAff = new List<HotelAffiliationE>();
        objAff.Action = "V";

        if (ddlsize.SelectedValue != "10")
        {
            objAff.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objAff.PageSize = 10;
        }
        objAff.PageNo = pageIndex;
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            ListAff = proxy.GetAffiliationConfiguration(objAff);
        }
        grdDriver.DataSource = ListAff;
        grdDriver.DataBind();
        if (grdDriver.Rows.Count > 0)
        {

            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ListAff[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ListAff[0].TotalCount));
        }
        else
        {

            divPagingShow.Visible = false;
            divPaging.Visible = false;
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
    #endregion

    #region Grid rowdatabound
    protected void grdDriver_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnEffectTo = (HiddenField)e.Row.FindControl("hdnEffectTo");
            LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");
            if (hdnEffectTo.Value != "")
            {
                anchAction.Visible = false;
            }
            else
            {
                anchAction.Visible = true;
            }

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
    #endregion

    #region DropDownEvent
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

        string url = "addAffiFeeConfig.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PageIndex=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PageSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    #endregion
}