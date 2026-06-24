#region Page Info
//**********************************************************************************************
// File Name             : VisitorReviewStatus.aspx
// Description           : This page used display visitors review
// Created by            :  Subhashree Chinaray
// Created on            :  0/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_USER_USERREGISTRATION
// ***************************************************************************************************************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using PropertyManagement;

public partial class VisitorReviewStatus : System.Web.UI.Page
{
    CustomerReviewE ObjCust = new CustomerReviewE();
    List<CustomerReviewE> list;
    int pageIndex = 1;
    int pageSize = 10;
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

            FillGridView(pageIndex, pageSize);
        }
    }

    protected void FillGridView(int pageIndex, int PageSize)
    {
        ObjCust.Action = "VPC";

        if (ddlsize.SelectedValue != "10")
        {
            ObjCust.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            ObjCust.PageSize = 10;
        }
        ObjCust.PageNo = pageIndex;

        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        {
            list = proxy.GetCustomerReview(ObjCust);
        }
        grdReview.DataSource = list;
        grdReview.DataBind();

        if (grdReview.Rows.Count > 0)
        {
            // btnDelete.Visible = true;
            //-------------------------------------------------Paging------------------------------------///
            //
            //
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
        }
        else
        {
            //btnDelete.Visible = false;
            //-------------------------------------------------Paging------------------------------------///
            //
            //
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }

    }

    protected void grdReview_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnApproveSts = (HiddenField)e.Row.FindControl("hdnApproveSts");
            HiddenField hdnRejectSts = (HiddenField)e.Row.FindControl("hdnRejectSts");
            if (hdnApproveSts.Value == "1")
            {
                e.Row.Cells[4].Text = "Approved";
            }

            else if (hdnRejectSts.Value == "1")
            {
                e.Row.Cells[4].Text = "Rejected";
            }
            else
            {
                e.Row.Cells[4].Text = "";
            }
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();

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
        FillGridView(pageIndex, pageSize);
    }

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {


        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);


    }

    protected void ddlsize_SelectedIndexChanged1(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
    }


    protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

        string url = "takeActionCustomerReview.aspx?ReviewId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
}
