using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using CustomerCareSVC;
using CommonService;

public partial class CustomerCare_UploadRTIFile : System.Web.UI.Page
{
    RTIE objRTI = new RTIE();
    string result, strMsg;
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
        System.Threading.Thread.Sleep(1000);
         ApplyPaging();
         if (!IsPostBack)
         {
             FillGridView(pageIndex, pageSize);
         }
    }
    protected void FillGridView(int pageIndex, int PageSize)
    {
        objRTI.Action = "UGV";

        if (ddlsize.SelectedValue != "10")
        {
            objRTI.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objRTI.PageSize = 10;
        }
        objRTI.PageNo = pageIndex;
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
        try
        {
            string MaxID = string.Empty;
            objRTI.Action = "UGF";
            objRTI.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            if (FleUpLdGuideline.HasFile)
            {
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    MaxID = proxy.GetMaxUploadId("A").ToString();
                }
                string a = FleUpLdGuideline.PostedFile.FileName;
                objRTI.UploadedGuideLine = a;
                var FileExtension = System.IO.Path.GetExtension(FleUpLdGuideline.PostedFile.FileName);

                string NewFileName = MaxID + Convert.ToString(FileExtension);
                ViewState["PicName"] = NewFileName;
                objRTI.DOCUFileName = NewFileName;
            }
            else
            {
                ViewState["PicName"] = hdnImage.Value;
                objRTI.DOCUFileName = hdnImage.Value;
            }
            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                result = proxy.ManageRTI(objRTI);
            }
            if (!string.IsNullOrEmpty(result))
            {
                FleUpLdGuideline.SaveAs(Server.MapPath("~/Files/RTI/" + ViewState["PicName"].ToString()));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(result)) + "');window.location='UploadRTIFile.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
        catch (Exception ex)
        {

            objRTI = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(result)) + "');window.location='viewUploadGuideLine.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

        }

    }
    protected void grdGuideLine_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
            System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
            HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
            if (hdnFilePath.Value != "")
            {
                divDoc.Visible = true;
                anchView.InnerHtml = hdnFilePath.Value;
                anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/RTI/" + hdnFilePath.Value;
            }
            else
            {
                divDoc.Visible = false;
            }
        }
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
    }
}