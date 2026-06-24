using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

public partial class WebPortal_Tender_TenderAdvertisement : System.Web.UI.Page
{
    #region Member Variable
    Tender objTender = null;
    List<Tender> objList = null;
    string retVal = "";
    public string url = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion

    #region Member Function
    private void FillGrid()
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "P";
            objList = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.NewTender(objTender);
            }
            if (objList.Count > 0)
            {
                grdTender.DataSource = objList;
                divPaging.Visible = true;
                divPagingShow.Visible = true;
                //hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                //uclPager.AddPageLinks(objList[0].TotalCount, pageSize, pageIndex);
                //ShowPageIndex(pageIndex, int.Parse(ddlsize.SelectedValue), objList[0].TotalCount);
            }
            else
            {
                grdTender.DataSource = null;
                divPaging.Visible = false;
                divPagingShow.Visible = false;
            }
            grdTender.DataBind();
        }
        catch (Exception ex)
        { }
    }
    //private void CallPaging()
    //{

    //    this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);

    //    //During all postbacks - Add the pagination links to the page
    //    int tableDataCount = 1;// DatabaseSimulator.GetEmployeesCount(txtEmpName.Text);

    //    string defaultInitialValueForHiddenControl = "Blank Value";
    //    int indexFromPreviousDataRetrieval = 1;
    //    if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
    //    {
    //        indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
    //    }

    //    //Set property of user control
    //    uclPager.PreviousIndex = indexFromPreviousDataRetrieval;

    //    //Call method in user control
    //    uclPager.PreAddAllLinks(tableDataCount, pageSize, indexFromPreviousDataRetrieval);

    //}
    //protected void paginationLink_Click(object sender, EventArgs e)
    //{
    //    //When link is clicked, set the pageIndex from user control property
    //    pageIndex = uclPager.CurrentClickedIndex;
    //    FillGrid(pageIndex);
    //}
    //private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
    //{

    //    litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
    //    litTotalRecord.Text = totalRecords.ToString();
    //    int last = (((pageNumber - 1) * pageSize) + pageSize);
    //    litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
    //    hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
    //}

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
      
        //CallPaging();
        if (!IsPostBack)
        {
            FillGrid();
        }
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGrid();
    }
}