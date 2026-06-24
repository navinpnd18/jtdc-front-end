#region Page Info
//**********************************************************************************************
// File Name             : viewTourStatistic.aspx.cs
// Description           : This page is to view Tourist Statistic
// Created by            :  Subhashree Chinaray
// Created on            :  23/01/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Tour_Statistic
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
public partial class OnlneAflsnApval_viewTourStatistic : System.Web.UI.Page
{
    AgencyRegistration objAgency = new AgencyRegistration();
    List<AgencyRegistration> lst = new List<AgencyRegistration>();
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
            FillMonth();
            FillYear();
            //if (!string.IsNullOrEmpty(Request.QueryString["PkgNm"]))
            //{

            //    ddlpackagename.SelectedValue = Request.QueryString["PkgNm"];

            //}

            FillGridview(pageIndex, pageSize);

        }
    }

    #region Member Function
    private void FillMonth()
    {
        try
        {
            objAgency.Action = "FM";
            lst = new List<AgencyRegistration>();
            using (HotelAffiliationBalClient clientobj = new HotelAffiliationBalClient())
            {
                lst = clientobj.GetTouristStatistic(objAgency);

            }

            ddlMnth.DataSource = lst;
            ddlMnth.DataTextField = "BankName";
            ddlMnth.DataValueField = "intMonth";
            ddlMnth.DataBind();
            ddlMnth.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    private void FillYear()
    {
        try
        {
            objAgency.Action = "FY";
            lst = new List<AgencyRegistration>();
            using (HotelAffiliationBalClient clientobj = new HotelAffiliationBalClient())
            {
                lst = clientobj.GetTouristStatistic(objAgency);

            }

            ddlYr.DataSource = lst;
            ddlYr.DataTextField = "intYear";
            ddlYr.DataValueField = "intYear";
            ddlYr.DataBind();
            ddlYr.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objAgency.Action = "V";
        objAgency.intMonth = Convert.ToInt32(ddlMnth.SelectedValue);
        objAgency.intYear = Convert.ToInt32(ddlYr.SelectedValue);
        //if (!string.IsNullOrEmpty(Request.QueryString["PkgNm"]))
        //{

        //    if (!(Request.QueryString["PkgNm"] == ddlpackagename.SelectedValue))
        //    {

        //        objLocalSite.LocalSitePackageId = Convert.ToInt32(ddlpackagename.SelectedValue);

        //    }

        //    else
        //    {
        //        objLocalSite.LocalSitePackageId = Convert.ToInt32(Request.QueryString["PkgNm"]);
        //    }


        //}

        //else
        //{

        //    objLocalSite.LocalSitePackageId = Convert.ToInt32(ddlpackagename.SelectedValue);

        //}





        objAgency.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        objAgency.PageNo = pageIndex;
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            lst= proxy.GetTouristStatistic(objAgency);
        }
        grdPackage.DataSource = lst;
        grdPackage.DataBind();
        if (grdPackage.Rows.Count > 0)
        {
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(lst[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lst[0].TotalCount));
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
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    #region Buuton Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }
    protected void grdPackage_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
    #endregion
}