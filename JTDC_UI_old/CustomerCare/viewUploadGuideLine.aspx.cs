using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.Globalization;
public partial class viewUploadGuideLine : System.Web.UI.Page
{
    RTIE objRTI = new RTIE();
    List<RTIE> list = new List<RTIE>();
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
        txtFromdt.Attributes.Add("readonly", "true");
        txtTodt.Attributes.Add("readonly", "true");
    }
    protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

        string url = "uploadRTIGuideLine.aspx?UGId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    protected void FillGridView(int pageIndex, int PageSize)
    {
        objRTI.Action = "VUG";

        if (ddlsize.SelectedValue != "10")
        {
            objRTI.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objRTI.PageSize = 10;
        }
        objRTI.PageNo = pageIndex;



        if (txtFromdt.Text != "")
        {
            objRTI.Fromdt = txtFromdt.Text.Trim();
            objRTI.Todt = txtTodt.Text;
        }


        using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
        {
            list = proxy.GetRTIList(objRTI);
        }
        grdGuideLine.DataSource = list;
        grdGuideLine.DataBind();

        if (grdGuideLine.Rows.Count > 0)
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
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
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

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        FillGridView(pageIndex, pageSize);
    }

    protected void grdGuideLine_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //string  GuideLine =((Label) e.Row.FindControl("Label1")).Text;
            //if (GuideLine.Count() > 60)
            //{
            //    ((Label)e.Row.FindControl("Label1")).Text = GuideLine.Substring(0, 60) + "  .....";

            //}
            //else
            //{
            //    ((Label)e.Row.FindControl("Label1")).Text = GuideLine;
            //}

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }}
