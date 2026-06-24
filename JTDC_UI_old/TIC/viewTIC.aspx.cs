using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DocumentManage;
using System.IO;
using System.Globalization;
using TIC;



public partial class viewTIC : System.Web.UI.Page
{
    #region Member Variables
    ManageTicE objt = new ManageTicE();
    List<ManageTicE> listT = new List<ManageTicE>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    public string Downloadurl = string.Empty;
    #endregion

    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }

    public void FillDropDown()
    {
        objt.Action = "P";
        List<ManageTicE> lstdp = new List<ManageTicE>();
        using (ManageTicBalClient proxy = new ManageTicBalClient())
        {
            lstdp = proxy.Fillddlst(objt);
        }
        ddlOfficeNm.DataSource = lstdp;
        ddlOfficeNm.DataValueField = "TicId";
        ddlOfficeNm.DataTextField = "NameOffice";
        ddlOfficeNm.DataBind();
        ddlOfficeNm.Items.Insert(0, new ListItem("--SELECT--", "0"));
    }
    public void FillgridMngTic(int pageIndex)
    {
        objt.Action = "V";
        objt.PageNo = pageIndex;
        objt.PageSize = int.Parse(ddlsize.SelectedValue);
        objt.TicId = Convert.ToInt32(ddlOfficeNm.SelectedValue);
        using (ManageTicBalClient proxy = new ManageTicBalClient())
        {
            listT = proxy.ViewTic(objt);
        }

        grdVwMngTic.DataSource = listT;
        grdVwMngTic.DataBind();

        if (grdVwMngTic.Rows.Count > 0)
        {
            btnDelete.Visible = true;
            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(listT[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(listT[0].TotalCount));
        }
        else
        {
            btnDelete.Visible = false;
        }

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
        FillgridMngTic(pageIndex);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ApplyPaging();
            FillDropDown();
            FillgridMngTic(pageIndex);
        }

    }
    protected void btnShow_Click(object sender, EventArgs e)
    {

        FillgridMngTic(pageIndex);
    }
   
    protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

        string url = "addTIC.aspx?TID=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string cbSelect = string.Empty;
        strRetVal = "";
        foreach (GridViewRow row in grdVwMngTic.Rows)
        {
            if (((CheckBox)row.FindControl("chkSelectSingle")).Checked)
            {
                cbSelect += grdVwMngTic.DataKeys[row.RowIndex].Value.ToString() + "," + cbSelect;
                strRetVal = "1";
            }
        }
        if (strRetVal == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Please select a Record to Delete !');", true);
            return;
        }

        if (!string.IsNullOrEmpty(cbSelect))
        {
            cbSelect = cbSelect.Trim(',');
            objt.Action = "D";
            objt.TicIds = cbSelect;
            objt.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (ManageTicBalClient proxy = new ManageTicBalClient())
            {
                strRetVal = proxy.AddTic(objt);
            }

            if (strRetVal == "3")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Record deleted Successfully!');window.location='viewTIC.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            }

            FillgridMngTic(pageIndex);
        }
    }

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillgridMngTic(pageIndex);
    }

    protected void grdVwMngTic_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
            //System.Web.UI.HtmlControls.HtmlAnchor ancDwld = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDwld");
            //Label lblFile = (Label)e.Row.FindControl("lblFile");
            //if (lblFile.Text != "")
            //{
            //    ancDwld.Visible = true;
            //    lblFile.Visible = false;
            //    ancDwld.InnerHtml = lblFile.Text;
            //    ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/TIC/FileUpload/" + lblFile.Text;
            //}
            //else
            //{
            //    ancDwld.Visible = false; lblFile.Visible = true;
            //}
        }
    }
    protected void Download_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
        Label hdnFilePath = (Label)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("lblFile");
        DownloadLnk.Text = "Download Link";
        //anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
        Downloadurl = "../Download.ashx?fid=" + hdnFilePath.Text + "&fnm=TIC/FileUpload" + "&TIC=1&GUIDSTR=" + GUIDSTR;
        Response.Redirect(Downloadurl);

    }
}
