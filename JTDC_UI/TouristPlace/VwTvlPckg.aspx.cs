#region Page Info
//**********************************************************************************************
// File Name             :  VwTvlPckg.aspx.cs
// Description           :  This page View Package details
// Created by            :  Abhishek Behera
// Created on            :  19/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_LocalSitePackage
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using System.Globalization;
using System.IO;
using TourManagementSVC;


public partial class VwTvlPckg : System.Web.UI.Page
{
    LocalSite objLocalSite = new LocalSite();
    List<LocalSite> ObjCat = new List<LocalSite>();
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
    public string Result = string.Empty;
    string message = string.Empty;
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        ApplyPaging();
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
            FillPackage();
            if (!string.IsNullOrEmpty(Request.QueryString["PkgNm"]))
            {

                ddlpackagename.SelectedValue = Request.QueryString["PkgNm"];

            }

            FillGridview(pageIndex, pageSize);

        }
    }
    #endregion
    #region Member Function
    protected void FillPackage()
    {

        try
        {
            ObjCat = new List<LocalSite>();
            objLocalSite.Action = "FP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                ObjCat = proxy.GetPackage(objLocalSite);
            }
            ddlpackagename.DataSource = ObjCat;
            ddlpackagename.DataValueField = "LocalSitePackageId";
            ddlpackagename.DataTextField = "PackageName";
            ddlpackagename.DataBind();
            ddlpackagename.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objLocalSite.Action = "VB";
        objLocalSite.LocalSitePackageId = Convert.ToInt32(ddlpackagename.SelectedValue);

        if (!string.IsNullOrEmpty(Request.QueryString["PkgNm"]))
        {

            if (!(Request.QueryString["PkgNm"] == ddlpackagename.SelectedValue))
            {

                objLocalSite.LocalSitePackageId = Convert.ToInt32(ddlpackagename.SelectedValue);

            }

            else
            {
                objLocalSite.LocalSitePackageId = Convert.ToInt32(Request.QueryString["PkgNm"]);
            }


        }

        else
        {

            objLocalSite.LocalSitePackageId = Convert.ToInt32(ddlpackagename.SelectedValue);

        }





        objLocalSite.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        objLocalSite.PageNo = pageIndex;
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            ObjCat = proxy.GetPackage(objLocalSite);
        }
        grdPackage.DataSource = ObjCat;
        grdPackage.DataBind();
        if (grdPackage.Rows.Count > 0)
        {
            divPagingShow.Visible = true;
            divPaging.Visible = true;
            btnDelete.Visible = true;
            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ObjCat[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjCat[0].TotalCount));
        }
        else
        {
            divPagingShow.Visible = false;
            divPaging.Visible = false;
            btnDelete.Visible = false;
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
    #endregion
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    #region Buuton Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }
    protected void Edit_Click(object sender, EventArgs e)
    {
        //href="AddTrvlPckg.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"LocalSitePackageId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>&PkgNm=<%=ddlpackagename.SelectedValue%>
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "AddTrvlPckg.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&PkgNm=" + Server.UrlEncode(ddlpackagename.SelectedValue);
        Response.Redirect(url);

    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string List = string.Empty;
        for (int x = 0; x <= grdPackage.Rows.Count - 1; x++)
        {
            CheckBox chk = (CheckBox)grdPackage.Rows[x].FindControl("chkSelectSingle");
            if (chk.Checked == true)
            {
                List = grdPackage.DataKeys[grdPackage.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
            }
        }
        if (!string.IsNullOrEmpty(List))
        {
            List = List.Trim(',');
            objLocalSite.Action = "DP";
            objLocalSite.PackageList = List;
            objLocalSite.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                Result = proxy.AddLocalSite(objLocalSite);
            }
            string[] rtnVal = new string[2];
            rtnVal = Result.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='VwTvlPckg.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        }
        FillGridview(pageIndex, pageSize);
    }
    #endregion
    protected void grdPackage_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}
