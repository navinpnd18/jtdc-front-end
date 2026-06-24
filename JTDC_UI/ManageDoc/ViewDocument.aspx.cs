
#region Page Info
//**********************************************************************************************
// File Name             : ViewDocument.aspx.cs
// Description           : Add Document Details
// Created by            : Rakesh Rana
// Created on            : 06-Jan-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_DOCUMENT_MANAGE
// **********************************************************************************************'*****************
#endregion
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

public partial class ViewDocument : System.Web.UI.Page
{
    #region Member Variables
    ManageDocE objmnge = new ManageDocE();
    List<ManageDocE> list = new List<ManageDocE>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    ManageTicE objTIC = new ManageTicE();
    List<ManageTicE> objList = null;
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
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objmnge.Action = "V";
        objmnge.PageNo = pageIndex;
        objmnge.PageSize = int.Parse(ddlsize.SelectedValue);
        objmnge.CatagoryId = Convert.ToInt32(ddlCatagoryNm.SelectedValue);
        using (ManageDocBALClient proxy = new ManageDocBALClient())
        {
            list = proxy.ViewDoc(objmnge);
        }
        grdMngDoc.DataSource = list;
        grdMngDoc.DataBind();
        if (grdMngDoc.Rows.Count > 0)
        {
            divPaging.Visible = true;
            divPagingShow.Visible = true;
            btnArchive.Visible = true;
            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
        }
        else
        {
            divPaging.Visible = false;
            divPagingShow.Visible = false;
            btnArchive.Visible = false;
        }

    }
    private void fillDocumentCategory()
    {
        try
        {
            objTIC = new ManageTicE();
            objTIC.Action = "C";
            objList = new List<ManageTicE>();
            using (ManageTicBalClient proxy = new ManageTicBalClient())
            {
                objList = proxy.ViewDocCategory(objTIC);
            }

            ddlCatagoryNm.DataSource = objList;
            ddlCatagoryNm.DataValueField = "CatgoryId";
            ddlCatagoryNm.DataTextField = "CatgoryName";
            ddlCatagoryNm.DataBind();
            ddlCatagoryNm.Items.Insert(0, new ListItem("-Select-", "0"));
        }
        catch (Exception ex)
        { objTIC = null; objList = null; }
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
        FillGridview(pageIndex, pageSize);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack) { Page.Trace.IsEnabled = false; } else if (ScriptManager.GetCurrent(this.Page).IsInAsyncPostBack) { Page.Trace.IsEnabled = false; }
        {
            fillDocumentCategory();
            ApplyPaging();
            FillGridview(pageIndex, pageSize);
        }

    }
    //protected void grdMngDoc_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    grdMngDoc.PageIndex = e.NewPageIndex;
    //    FillGridview(pageIndex,pageSize);
    //}
    protected void btnArchive_Click(object sender, EventArgs e)
    {
        string cbSelect = string.Empty;
        strRetVal = "";
        foreach (GridViewRow row in grdMngDoc.Rows)
        {
            if (((CheckBox)row.FindControl("chkSelectSingle")).Checked)
            {
                cbSelect += grdMngDoc.DataKeys[row.RowIndex].Value.ToString() + "," + cbSelect;
                strRetVal = "1";
            }
        }
        if (strRetVal == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Please select a Record to Archive !');", true);
            return;
        }

        if (!string.IsNullOrEmpty(cbSelect))
        {
            cbSelect = cbSelect.Trim(',');
            objmnge.Action = "D";
            objmnge.DocumentIds = cbSelect;
            objmnge.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

            using (ManageDocBALClient proxy = new ManageDocBALClient())
            {
                strRetVal = proxy.AddDoc(objmnge);
            }
            if (strRetVal == "3")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Record Archived Successfully!');window.location='ViewDocument.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            }

            FillGridview(pageIndex, pageSize);
        }

    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }


    protected void Edit_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

        string url = "AddDocument.aspx?SID=" + Server.UrlEncode(Edit.CommandName.ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }

    protected void grdMngDoc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
            //System.Web.UI.HtmlControls.HtmlAnchor ancDwld = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDwld");
            Label lblFile = (Label)e.Row.FindControl("lblFile");
            if (lblFile.Text != "")
            {
                //ancDwld.Visible = true;
                lblFile.Visible = false;
                //ancDwld.InnerHtml = lblFile.Text;
                //ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/ManageDoc/UploadedFiles/" + lblFile.Text;
            }
            else
            {
                //ancDwld.Visible = false; 
                lblFile.Visible = true;
            }
        }
    }

    protected void Download_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
        Label lblFile = (Label)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("lblFile");

        if (lblFile.Text != "")
        {

            //anchView.InnerHtml = hdnFilePath.Value;
           
            //anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
            Downloadurl = "../Download.ashx?fid=" + lblFile.Text + "&fnm=ManageDoc/UploadedFiles&TIC=1&GUIDSTR=" + GUIDSTR;
            //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        }
       
        //string url = "UploadPhotoVideo.aspx?CId=" + Server.UrlEncode(DownloadLnk.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&TourType=" + ddltourtype.SelectedValue + "&PkgNm=" + Server.UrlEncode(ddlTourPackage.SelectedValue);
        Response.Redirect(Downloadurl);

    }

}
