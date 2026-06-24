
#region Page Info
//**********************************************************************************************
// File Name             : ViewPhotoVideo.aspx.cs
// Description           : This page View Tour Package
// Created by            : Subhashree Chinaray
// Created on            :  21/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_TourPackage
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.Globalization;


public partial class ViewPhotoVideo : System.Web.UI.Page
{

    TourPackage objtour = new TourPackage();
    List<TourPackage> lst = new List<TourPackage>();
    public string Result = string.Empty;
    public string Downloadurl=string.Empty;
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

    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        //System.Threading.Thread.Sleep(1000);

        if (CommonHelper.GetPostBackControlId(this, "ddltourtype"))
        {

            if (grdTourPackage.Rows.Count > 0)
            {
                //uclPager.AddPageLinks(tableDataCount, pageSize, pageIndex);
                uclPager.AddPageLinks(tableDataCount, Convert.ToInt32(ddlsize.SelectedValue), pageIndex);

            }
        }
        else
        {

            ApplyPaging();
        }
        if (!Page.IsPostBack)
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


            if (!string.IsNullOrEmpty(Request.QueryString["TourType"]))
            {

                ddltourtype.SelectedValue = Request.QueryString["TourType"];


                if (ddltourtype.SelectedValue == "1")
                {
                    FillTour();
                }
                else if (ddltourtype.SelectedValue == "2")
                {
                    FillLocalTour();
                }

                if (!string.IsNullOrEmpty(Request.QueryString["PkgNm"]))
                {
                    ddlTourPackage.SelectedValue = Request.QueryString["PkgNm"];


                }

            }


            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion
    #region Selected Index Changed

    #endregion
    protected void FillTour()
    {
        objtour = new TourPackage();
        lst = new List<TourPackage>();
        try
        {
            objtour.Action = "FPP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lst = proxy.GetTourPackage(objtour);
            }
            ddlTourPackage.DataSource = lst;
            ddlTourPackage.DataValueField = "TourPackageId";
            ddlTourPackage.DataTextField = "PackageName";
            ddlTourPackage.DataBind();
            ddlTourPackage.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objtour = null;
            lst = null;
        }
    }

    protected void FillLocalTour()
    {
        LocalSite objlocal = new LocalSite();
        List<LocalSite> lstlocal = new List<LocalSite>();
        try
        {
            objlocal.Action = "FP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lstlocal = proxy.GetPackage(objlocal);
            }
            ddlTourPackage.DataSource = lstlocal;
            ddlTourPackage.DataValueField = "LocalSitePackageId";
            ddlTourPackage.DataTextField = "PackageName";
            ddlTourPackage.DataBind();
            ddlTourPackage.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objtour = null;
            lst = null;
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objtour = new TourPackage();
        lst = new List<TourPackage>();
        objtour.Action = "PV";
        if (!string.IsNullOrEmpty(Request.QueryString["TourType"]))
        {
            if (!((Request.QueryString["TourType"]) == ddltourtype.SelectedValue))
            {
                objtour.intTourLocalType = Convert.ToInt32(ddltourtype.SelectedValue);
            }

            else
            {

                objtour.intTourLocalType = Convert.ToInt32(Request.QueryString["TourType"]);

            }
        }
        else
        {
            objtour.intTourLocalType = Convert.ToInt32(ddltourtype.SelectedValue);
        }


        if (!string.IsNullOrEmpty(Request.QueryString["PkgNm"]))
        {

            if (!(Request.QueryString["PkgNm"] == ddlTourPackage.SelectedValue))
            {

                objtour.TourPackageId = Convert.ToInt32(ddlTourPackage.SelectedValue);

            }
            else
            {
                objtour.TourPackageId = Convert.ToInt32(Request.QueryString["PkgNm"]);
            }


        }
        else
        {
            objtour.TourPackageId = Convert.ToInt32(ddlTourPackage.SelectedValue);
        }




        if (ddlsize.SelectedValue != "10")
        {
            objtour.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objtour.PageSize = 10;
        }
        objtour.PageNo = pageIndex;
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            lst = proxy.GetTourPackage(objtour);
        }
        grdTourPackage.DataSource = lst;
        grdTourPackage.DataBind();
        if (grdTourPackage.Rows.Count > 0)
        {
            btnDelete.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(lst[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lst[0].TotalCount));
            ViewState["PAGE.SIZE"] = lst[0].TotalCount;
        }
        else
        {
            btnDelete.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }

    }

    #region Grid rowdatabound
    protected void grdTourPackage_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
           // System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
            //System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
            //HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
            //if (hdnFilePath.Value != "")
            //{
            //    divDoc.Visible = true;
            //    //anchView.InnerHtml = hdnFilePath.Value;
            //    anchView.InnerHtml = "Download Link";
            //    //anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
            //    anchView.HRef = "../Download.ashx?fid=" + hdnFilePath.Value + "&fnm=TourPackage";
            //    //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
            //}
            //else
            //{
            //    divDoc.Visible = false;
            //}


            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();

        }
    }

    protected void Download_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
        System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("divDoc");
        HiddenField hdnFilePath = (HiddenField)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("hdnFilePath");
        if (hdnFilePath.Value != "")
        {
            divDoc.Visible = true;
            //anchView.InnerHtml = hdnFilePath.Value;
            DownloadLnk.Text = "Download Link";
            //anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
            Downloadurl = "../Download.ashx?fid=" + hdnFilePath.Value + "&fnm=TourPackage&GUIDSTR=" + GUIDSTR;
            //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        }
        else
        {
            divDoc.Visible = false;
        }
        //string url = "UploadPhotoVideo.aspx?CId=" + Server.UrlEncode(DownloadLnk.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&TourType=" + ddltourtype.SelectedValue + "&PkgNm=" + Server.UrlEncode(ddlTourPackage.SelectedValue);
        Response.Redirect(Downloadurl);

    }
    #endregion


    #region Buuton Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        ddlsize.ClearSelection();
        ddlsize.SelectedValue = "10";

        FillGridview(1, pageSize);
    }
    protected void Edit_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "UploadPhotoVideo.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue)+"&TourType="+ ddltourtype.SelectedValue+ "&PkgNm=" + Server.UrlEncode(ddlTourPackage.SelectedValue);
        Response.Redirect(url);

    }
    #endregion

    #region Paging Event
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
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    #endregion
    protected void ddltourtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddltourtype.SelectedValue == "1")
        {
            FillTour();
        }
        else if (ddltourtype.SelectedValue == "2")
        {
            FillLocalTour();
        }
        else
        {
            ddlTourPackage.Items.Clear();
            ddlTourPackage.Items.Insert(0, new ListItem() { Text = "--Select--", Value = "0" });
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string List = string.Empty;
        for (int x = 0; x <= grdTourPackage.Rows.Count - 1; x++)
        {
            CheckBox chk = (CheckBox)grdTourPackage.Rows[x].FindControl("chkSelectSingle");
            if (chk.Checked == true)
            {
                List = grdTourPackage.DataKeys[grdTourPackage.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
            }
        }
        if (!string.IsNullOrEmpty(List))
        {
            List = List.Trim(',');

            objtour.Action = "DD";
            objtour.PackageName = List;
            objtour.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                Result = proxy.AddTourPackage(objtour);
            }
            string[] rtnVal = new string[2];
            rtnVal = Result.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewPhotoVideo.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        }
        FillGridview(pageIndex, pageSize);
    }
}
