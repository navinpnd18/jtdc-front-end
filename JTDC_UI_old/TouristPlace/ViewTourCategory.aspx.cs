
//<%--#region Page Info
////**********************************************************************************************
//// File Name             : ViewTourCategory.aspx
//// Description           : This page is for View TOUR CATEGORY
//// Created by            :  Subhashree Chinaray
//// Created on            :  20/06/2016
//// Modification History  :
////                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
////Function Name          : 
//// Procedures Used       :  USP_JTDC_TOUR_CATEGORY
//// **********************************************************************************************'*****************
//#endregion--%>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.Globalization;

public partial class TouristPlace_ViewTourCategory : System.Web.UI.Page
{
    TourPackage objtour = new TourPackage();
    List<TourPackage> lst = new List<TourPackage>();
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



    protected void FillGridview(int pageIndex, int PageSize)
    {
        objtour = new TourPackage();
        lst = new List<TourPackage>();
        objtour.Action = "VTC";
      
        objtour.vchTouristCategoryNameE = txtCategoryE.Text;
        if (ddlsize.SelectedValue != "10")
        {
            objtour.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objtour.PageSize = 10;
        }
        objtour.PageNo = pageIndex;
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            lst = proxy.DisplayTourCatrgory(objtour);
        }
        grdTourPackage.DataSource = lst;
        grdTourPackage.DataBind();
        if (grdTourPackage.Rows.Count > 0)
        {
            // btnDelete.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(lst[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lst[0].TotalCount));
        }
        else
        {
            // btnDelete.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }

    }
   
    #region Buuton Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric_SplChar(txtCategoryE, "Enter Category (In English)") == "PASS")
        {
            FillGridview(pageIndex, pageSize);
        }
        else
        {
            txtCategoryE.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric_SplChar(txtCategoryE, "Enter Category (In English)") + "');", true);
        }
    }

    protected void Edit_Click(object sender, EventArgs e)
    {
        
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "AddTourCategory.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);

        Response.Redirect(url);

    }
    #endregion

    #region Paging Event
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
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    #endregion



    protected void grdTourPackage_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}