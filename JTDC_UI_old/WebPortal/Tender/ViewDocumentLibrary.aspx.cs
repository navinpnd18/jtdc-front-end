using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;
using System.Globalization;

public partial class Tender_ViewDocumentLibrary : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = null;
    List<Tender> objList = null;
    private int pageSize = 10;
    private int pageIndex = 1;
    string retVal = "";
    string documentIds = "";
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        CallPaging();
        if (!IsPostBack)
        {
            FillGrid(pageIndex);
            //btnDelete.Visible = false;
            //divPaging.Visible = false;
            //divPagingShow.Visible = false;
        }
    }

    #region Member Functions
 
   
    protected void FillGrid(int pageIndex)
    {
        try
        {
            objTender = new Tender();
            objTender = new Tender();
            objTender.Action = "V";
            objTender.PageNo = pageIndex;
            objTender.PageSize = int.Parse(ddlsize.SelectedValue);
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewLibrary(objTender);
            }
            grdDocs.DataSource = objList;
            grdDocs.DataBind();
            if (grdDocs.Rows.Count > 0)
            {
                btnDelete.Visible = true;
                divPaging.Visible = true;
                divPagingShow.Visible = true;
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(objList[0].TotalCount, pageSize, pageIndex);
                ShowPageIndex(pageIndex, int.Parse(ddlsize.SelectedValue), objList[0].TotalCount);
            }
            else
            {
                btnDelete.Visible = false;
                divPaging.Visible = false;
                divPagingShow.Visible = false;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }

    }
    private void CallPaging()
    {

        this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);

        //During all postbacks - Add the pagination links to the page
        int tableDataCount = 1;// DatabaseSimulator.GetEmployeesCount(txtEmpName.Text);

        string defaultInitialValueForHiddenControl = "Blank Value";
        int indexFromPreviousDataRetrieval = 1;
        if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
        {
            indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
        }

        //Set property of user control
        uclPager.PreviousIndex = indexFromPreviousDataRetrieval;

        //Call method in user control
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
    private void DeleteBOQ()
    {
        try
        {
            // To get all selected Ids to be deleted.
            foreach (GridViewRow row in grdDocs.Rows)
            {
                if (((CheckBox)row.FindControl("chkSelectSingle")).Checked)
                {
                    documentIds += grdDocs.DataKeys[row.RowIndex].Value.ToString() + "," + documentIds;
                    retVal = "1";
                }
            }
            if (retVal == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Please select a Record to Delete !');", true);
                return;
            }
            if (!string.IsNullOrEmpty(documentIds))
            {
                // Delete document(s)
                documentIds = documentIds.Trim(',');
                objTender = new Tender();
                objTender.Action = "D";
                objTender.UploadDocIds = documentIds;
                objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objTender.TenderList = null;
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageLibrary(objTender);
                }
                switch (retVal)
                {
                    case "3":
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        FillGrid(pageIndex);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + ex.Message + "');", true);
        }
    }
  
    #endregion

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGrid(pageIndex);
    }
    #region Linkbutton Event
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        pageIndex = uclPager.CurrentClickedIndex;
        FillGrid(pageIndex);
    }
    #endregion

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGrid(pageIndex);
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        DeleteBOQ();
    }
}