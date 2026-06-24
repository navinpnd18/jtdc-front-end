#region Page Info
//**********************************************************************************************
// File Name             : ViewNotification.aspx.cs
// Description           : View Notification category details
// Created by            : Gaytri Prasad Das
// Created on            : 23-May-2016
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

public partial class ManageUser_ViewNotificationDoc : System.Web.UI.Page
{
    #region "Declaration"
    List<GenerateNotficXMLDetails> objDtls = new List<GenerateNotficXMLDetails>();
    GenerateNotficXMLDetails objDtl = new GenerateNotficXMLDetails();
    string strMsg = string.Empty;
    string message = string.Empty;
    public string Downloadurl = string.Empty;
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
            if (Request.QueryString["DocId"] != null)
            {
                if (ddlCatgory.Items.FindByValue(Request.QueryString["ddlCatVal"].ToString()) == null)
                {
                    ddlCatgory.SelectedValue = "0";
                }
                else
                {
                    ddlCatgory.Items.FindByValue(Request.QueryString["ddlCatVal"].ToString()).Selected = true;
                }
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
                btnDelete.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(objLst[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objLst[0].TotalCount));

            }
            else
            {
                btnDelete.Visible = false;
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


    protected void Download_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
        HiddenField hdnDoc = (HiddenField)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("hdnDoc");
        DownloadLnk.Text = "Download Link";
            //anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
        Downloadurl = "../Download.ashx?fid=" + hdnDoc.Value + "&fnm=DashBoardNotifDoc&GUIDSTR=" + GUIDSTR;
            //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
      
        //string url = "UploadPhotoVideo.aspx?CId=" + Server.UrlEncode(DownloadLnk.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&TourType=" + ddltourtype.SelectedValue + "&PkgNm=" + Server.UrlEncode(ddlTourPackage.SelectedValue);
        Response.Redirect(Downloadurl);

    }
    #endregion
    #region "Delete button click event"
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        Notification objNotfic = new Notification();
        try
        {
            objNotfic.Action = "UD";
            objNotfic.DetailsIds = CommonHelper.SerializeToXMLString(ConvertToList());
            objNotfic.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                strMsg = proxy.MngNotficCatgory(objNotfic);
            }
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
            ScriptManager.RegisterStartupScript(btnDelete, this.GetType(), "Myalert", "alert('" + message + "');", true);
            FillGridview(pageIndex, pageSize);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objNotfic = null;
        }
    }
    #endregion
    #region "Convert To List function"
    private List<GenerateNotficXMLDetails> ConvertToList()
    {
        foreach (GridViewRow rw in grdCatgoryDtls.Rows)
        {
            CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
            if (chkSelectSingle.Checked == true)
            {
                objDtl = new GenerateNotficXMLDetails();
                objDtl.DetailsId = Convert.ToInt32(grdCatgoryDtls.DataKeys[rw.RowIndex].Values[0].ToString());
                objDtls.Add(objDtl);
            }

        }
        return objDtls;
    }
    #endregion
    #region "GridView Row DataBound"
    protected void grdCatgoryDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            HiddenField hdnDoc = (HiddenField)e.Row.FindControl("hdnDoc");
            Image hyprLnkDocs = (Image)e.Row.FindControl("Image1");
            if ((hdnDoc.Value.IndexOf(".doc", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".docx", StringComparison.CurrentCultureIgnoreCase) != -1))
            {
                hyprLnkDocs.ImageUrl = "~/img/doc-file.png";
            }
            else if ((hdnDoc.Value.IndexOf(".xls", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".xlsx", StringComparison.CurrentCultureIgnoreCase) != -1))
            {
                hyprLnkDocs.ImageUrl = "~/img/xlsx-file.png";
            }
            else if ((hdnDoc.Value.IndexOf(".jpg", StringComparison.CurrentCultureIgnoreCase) != -1) || (hdnDoc.Value.IndexOf(".jpeg", StringComparison.CurrentCultureIgnoreCase) != -1))
            {
                hyprLnkDocs.ImageUrl = "~/img/jpg-file.png";
            }
            else
            {
                hyprLnkDocs.ImageUrl = "~/img/pdf.png";
            }
            if (!File.Exists(Server.MapPath("~/Files/DashBoardNotifDoc/" + hdnDoc.Value.ToString())))
            {
                hyprLnkDocs.ToolTip = "File is not exist";
            }
           

        }
    }
    #endregion
    #region "Gridview Row Command event"
    protected void grdCatgoryDtls_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Edt")
        {
            Response.Redirect("UploadNotificationDoc.aspx?DocId=" +Server.UrlEncode( e.CommandArgument.ToString()) + "&ddlCatVal=" + Server.UrlEncode(ddlCatgory.SelectedValue) + "&PgIndx=" +Server.UrlEncode( hdnCurrentIndex.Value.ToString()) + "&PgSize=" +Server.UrlEncode( ddlsize.SelectedValue) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"].ToString()) + "&linkn=" +Server.UrlEncode( Request.QueryString["linkn"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" +Server.UrlEncode( Request.QueryString["tab"]) + "");
        }
    }
    #endregion
}