#region Page Info
//**********************************************************************************************
// File Name             : NotificRpt.aspx.cs
// Description           : View Notification details
// Created by            : Gaytri Prasad Das
// Created on            : 07-Jun-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_MANAGE_NOTIFIC_CATEGORY
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using ManageUserSVC;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class ManageUser_NotificRpt : System.Web.UI.Page
{
    #region "Declaration"
    List<GenerateNotficXMLDetails> objDtls = new List<GenerateNotficXMLDetails>();
    GenerateNotficXMLDetails objDtl = new GenerateNotficXMLDetails();
    string strMsg = string.Empty;
    string message = string.Empty;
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
    #endregion
    #region "Page Load event"
    protected void Page_Load(object sender, EventArgs e)
    {
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            FillDropDown();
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
    #endregion
    #region "Fill DropDown List"
    protected void FillDropDown()
    {
        FillList objFillLst = new FillList();
        try
        {
            CommonHelper.PopulateList("NC", ddlCatgory);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objFillLst = null;
        }
    }
    #endregion
    protected void FillGridview(int pageIndex, int PageSize)
    {
        Notification objNotfic = new Notification();
        List<Notification> objLst = new List<Notification>();
        try
        {
            objNotfic.Action = "UV";
            objNotfic.CategoryId = Convert.ToInt32(ddlCatgory.SelectedValue);
            if (ddlsize.SelectedValue != "10")
            {
                objNotfic.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objNotfic.PageSize = 10;
            }
            objNotfic.PageNo = pageIndex;
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objLst = proxy.ViewNotficCatgoryDtls(objNotfic);
            }
            grdCatgoryDtls.DataSource = objLst;
            grdCatgoryDtls.DataBind();

            if (grdCatgoryDtls.Rows.Count > 0)
            {
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(objLst[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objLst[0].TotalCount));

            }
            else
            {
                divPagingShow.Visible = false;
                divPaging.Visible = false;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objNotfic = null;
            objLst = null;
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
    #region "Page Size DropDown selected index changed"
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    #endregion
    #region "Show button click event"
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }
    #endregion
    #region "GridView Row DataBound"
    protected void grdCatgoryDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            HiddenField hdnDoc = (HiddenField)e.Row.FindControl("hdnDoc");
            //HyperLink hyprLnkDocs = (HyperLink)e.Row.FindControl("hyprLnkDocs");
            LinkButton hyprLnkDocs = (LinkButton)e.Row.FindControl("DownloadLnk");
            Image Imagedwn = (Image)e.Row.FindControl("Imagedwn");
            if ((hdnDoc.Value.IndexOf(".doc", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".docx", StringComparison.CurrentCultureIgnoreCase) != -1))
            {
                Imagedwn.ImageUrl = "~/img/doc-file.png";
            }
            else if ((hdnDoc.Value.IndexOf(".xls", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".xlsx", StringComparison.CurrentCultureIgnoreCase) != -1))
            {
                Imagedwn.ImageUrl = "~/img/xlsx-file.png";
            }
            else if ((hdnDoc.Value.IndexOf(".jpg", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".jpeg", StringComparison.CurrentCultureIgnoreCase) != -1))
            {
                Imagedwn.ImageUrl = "~/img/jpg-file.png";
            }
            else
            {
                Imagedwn.ImageUrl = "~/img/pdf.png";
            }
            if (!File.Exists(Server.MapPath("~/Files/DashBoardNotifDoc/" + hdnDoc.Value.ToString())))
            {
                hyprLnkDocs.ToolTip = "File is not exist";
            }
            //if (!File.Exists(Server.MapPath("~/Files/DashBoardNotifDoc/" + hdnDoc.Value.ToString())))
            //{
            //    hyprLnkDocs.NavigateUrl = "~/Files/DashBoardNotifDoc/" + hdnDoc.Value.ToString();
            //}
            //else
            //{
            //    hyprLnkDocs.ToolTip = "File is not exist";
            //}
           
        }
    }
    #endregion
    string Downloadurl = string.Empty;
    protected void Download_Click(object sender, EventArgs e)
    {

        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");

        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=DashBoardNotifDoc&GUIDSTR=" + GUIDSTR;
        Response.Redirect(Downloadurl);

    }

}