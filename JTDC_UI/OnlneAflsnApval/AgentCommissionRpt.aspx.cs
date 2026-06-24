using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using TravelAgent;
using System.Collections;
using System.Linq;

public partial class AgentCommissionRpt : System.Web.UI.Page
{
    #region Member Function
    ManageTravelAgent objAffl = new ManageTravelAgent();
    List<ManageTravelAgent> list = new List<ManageTravelAgent>();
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
    #endregion

    #region PageLoad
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
            FillAgents();
            // FillGridView(pageIndex, pageSize);
        }
    }
    protected void FillAgents()
    {
        List<ManageTravelAgent> loListManageTravelAgent = new List<ManageTravelAgent>();
        try
        {
            ManageTravelAgent loManageTravelAgent = new ManageTravelAgent
            {
                Action = "SA"
            };
            using (TravelAgentBLClient proxy = new TravelAgentBLClient())
            {
                loListManageTravelAgent = proxy.GetAgentCommission(loManageTravelAgent);
            }
            ddlAgent.DataSource = loListManageTravelAgent;
            ddlAgent.DataValueField = "AgentID";
            ddlAgent.DataTextField = "AgentName";
            ddlAgent.DataBind();
            ddlAgent.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            loListManageTravelAgent = null;
            loListManageTravelAgent = null;
        }
    }
    #endregion

    #region MemberFunction
    protected void FillGridView(int pageIndex, int PageSize)
    {
        objAffl = new ManageTravelAgent();
        if (ddlsize.SelectedValue != "10")
        {
            objAffl.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objAffl.PageSize = 10;
        }
        objAffl.PageNo = pageIndex;

        //objAffl.vchapplicationno = txtAppNo.Text;
        //if (rdoPayment.SelectedValue != "")
        //{
        //    objAffl.intPaymentSts = Convert.ToInt32(rdoPayment.SelectedItem.Value);
        //}
        using (TravelAgentBLClient proxy = new TravelAgentBLClient())
        {
            list = proxy.GetAgentCommission(objAffl);
        }
        grdHotelAffl.DataSource = list;
        grdHotelAffl.DataBind();
        
       
        if (grdHotelAffl.Rows.Count > 0)
        {
            decimal total = 0; ;
            grdHotelAffl.FooterRow.Cells[0].Text = "Total Comm.";
            grdHotelAffl.FooterRow.Cells[1].Font.Bold = true;
            grdHotelAffl.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;

            total = list.Sum(row => row.TotalAmtSales);
            grdHotelAffl.FooterRow.Cells[3].Text = total.ToString();
            grdHotelAffl.FooterRow.Cells[4].Font.Bold = true;
            grdHotelAffl.FooterRow.BackColor = System.Drawing.Color.Beige;


            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
        }
        else
        {
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }

    }
    #endregion

    #region PageEvent
    protected void grdHotelAffl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].ColumnSpan = 2;
        }

    }
    protected void btnShow_Click(object sender, EventArgs e)
    {

        //if (CommonHelper.Validate_Regex_Alphanumeric(txtAppNo, "Enter Application No") == "PASS")
        //{
        //    FillGridView(pageIndex, pageSize);
        //}
        //else
        //{
        //    txtAppNo.Focus();
        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtAppNo, "Enter Application No") + "');", true);
        //}
    }
    #endregion


    #region Paging
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
    }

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
    private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
    {

        litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
        litTotalRecord.Text = totalRecords.ToString();
        int last = (((pageNumber - 1) * pageSize) + pageSize);
        litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
        hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
    }
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        pageIndex = uclPager.CurrentClickedIndex;
        FillGridView(pageIndex, pageSize);
    }
    #endregion

    protected void ddlAgent_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdHotelAffl.DataSource = null;
        grdHotelAffl.DataBind();
        if (ddlYr.SelectedValue == "0")
            return;
        string lsFromDate = null, lsToDate = null;
        if (ddlYr.SelectedValue=="1")
        {
            lsFromDate = "2019-04-01";
            lsToDate = "2020-03-31";
        }
        if (ddlYr.SelectedValue == "2")
        {
            lsFromDate = "2020-04-01";
            lsToDate = "2021-03-31";
        }
        if (ddlYr.SelectedValue == "3")
        {
            lsFromDate = "2021-04-01";
            lsToDate = "2022-03-31";
        }
        List<ManageTravelAgent> loListManageTravelAgent = new List<ManageTravelAgent>();
        try
        {
            ManageTravelAgent loManageTravelAgent = new ManageTravelAgent
            {
                Action = "R",
                AgentID = Convert.ToInt16(ddlAgent.SelectedValue),
                Year = Convert.ToInt16(ddlYr.SelectedValue),
                FromDate = lsFromDate,
                ToDate = lsToDate
            };
            using (TravelAgentBLClient proxy = new TravelAgentBLClient())
            {
                loListManageTravelAgent = proxy.GetAgentCommission(loManageTravelAgent);
            }
            grdHotelAffl.DataSource = loListManageTravelAgent;
            grdHotelAffl.DataBind();
            // HighlightDuplicate(grdHotelAffl);
            GenerateUniqueData(2);
            if (grdHotelAffl.Rows.Count > 0)
            {
                decimal total = 0;
                grdHotelAffl.FooterRow.Cells[0].ColumnSpan = 1;
                grdHotelAffl.FooterRow.Cells[0].Text = "Total Comm.";
                grdHotelAffl.FooterRow.Cells[1].Font.Bold = true;
                grdHotelAffl.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;

                total = loListManageTravelAgent.Sum(row => row.TotalAmtSales);
                grdHotelAffl.FooterRow.Cells[3].Text = total.ToString();
                grdHotelAffl.FooterRow.Cells[3].Font.Bold = true;
                grdHotelAffl.FooterRow.BackColor = System.Drawing.Color.Beige;
                //ShowingGroupingDataInGridView(grdHotelAffl.Rows, 1, 3);
            }
        }
        catch (Exception ex)
        {

        }
    }
    void ShowingGroupingDataInGridView(GridViewRowCollection gridViewRows, int startIndex, int totalColumns)
    {
        if (totalColumns == 0) return;
        int i, count = 1;
        ArrayList lst = new ArrayList();
        lst.Add(gridViewRows[0]);
        var ctrl = gridViewRows[0].Cells[startIndex];
        for (i = 1; i < gridViewRows.Count; i++)
        {
            TableCell nextTbCell = gridViewRows[i].Cells[startIndex];
            if (ctrl.Text == nextTbCell.Text)
            {
                count++;
                nextTbCell.Visible = false;
                lst.Add(gridViewRows[i]);
            }
            else
            {
                if (count > 1)
                {
                    ctrl.RowSpan = count;
                    ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
                }
                count = 1;
                lst.Clear();
                ctrl = gridViewRows[i].Cells[startIndex];
                lst.Add(gridViewRows[i]);
            }
        }
        if (count > 1)
        {
            ctrl.RowSpan = count;
            ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
        }
        count = 1;
        lst.Clear();
    }
    public void HighlightDuplicate(GridView gridview)
    {
        for (int currentRow = 0; currentRow < gridview.Rows.Count - 1; currentRow++)
        {
            GridViewRow rowToCompare = gridview.Rows[currentRow+1];
            for (int otherRow = currentRow + 1; otherRow < gridview.Rows.Count; otherRow++)
            {
                GridViewRow row = gridview.Rows[otherRow];
                bool duplicateRow = true;
                if (Convert.ToString(rowToCompare.Cells[2].Text) != Convert.ToString(row.Cells[2].Text))
                {
                    duplicateRow = false;
                }
                else if (duplicateRow)
                {
                    row.Cells[2].Text = "";
                }
            }
        }
    }
    private void GenerateUniqueData(int cellno)
    {
        //Logic for unique names

        //Step 1:

        string initialnamevalue = grdHotelAffl.Rows[0].Cells[cellno].Text;

        //Step 2:

        for (int i = 1; i < grdHotelAffl.Rows.Count; i++)
        {

            if (grdHotelAffl.Rows[i].Cells[cellno].Text == initialnamevalue)
                grdHotelAffl.Rows[i].Cells[cellno].Text = string.Empty;
            else
                initialnamevalue = grdHotelAffl.Rows[i].Cells[cellno].Text;
        }
    }
    protected void grdHotelAffl_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        
    }



    protected void grdHotelAffl_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].ColumnSpan = 2;
        }
    }
}
