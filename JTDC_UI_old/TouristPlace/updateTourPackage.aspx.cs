#region Page Info
//**********************************************************************************************
// File Name             : updateTourPackage.aspx.cs
// Description           : This page View Tour Package
// Created by            :  Swasti Shashwati Jena
// Created on            :  13/01/2016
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
using System.ServiceModel;

using System.Globalization;


public partial class updateTourPackage : System.Web.UI.Page
{
    TourPackage objTourPackage = new TourPackage();
    List<TourPackage> ListTourPackage = new List<TourPackage>();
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

        if (CommonHelper.GetPostBackControlId(this, "Edit"))
        {

            if (grdPkg.Rows.Count > 0)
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
            FillPkg();

            if (!string.IsNullOrEmpty(Request.QueryString["PkgNm"]))
            {

                ddlPkgNm.SelectedValue = Request.QueryString["PkgNm"];

            }

            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion
    #region Member Function
    protected void FillPkg()
    {

        try
        {
            objTourPackage.Action = "FPP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                ListTourPackage = proxy.GetTourPackage(objTourPackage);
            }
            ddlPkgNm.DataSource = ListTourPackage;
            ddlPkgNm.DataValueField = "TourPackageId";
            ddlPkgNm.DataTextField = "PackageName";
            ddlPkgNm.DataBind();
            ddlPkgNm.Items.Insert(0, new ListItem("--All--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objTourPackage.Action = "V";

        if (!string.IsNullOrEmpty(Request.QueryString["PkgNm"]))
        {

            if (!(Request.QueryString["PkgNm"] == ddlPkgNm.SelectedValue))
            {

                objTourPackage.TourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);

            }

            else
            {
                objTourPackage.TourPackageId = Convert.ToInt32(Request.QueryString["PkgNm"]);
            }


        }

        else
        {

            objTourPackage.TourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);

        }




        if (ddlsize.SelectedValue != "10")
        {
            objTourPackage.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objTourPackage.PageSize = 10;
        }
        objTourPackage.PageNo = pageIndex;
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            ListTourPackage = proxy.GetTourPackage(objTourPackage);
        }
        grdPkg.DataSource = ListTourPackage;
        grdPkg.DataBind();
        if (grdPkg.Rows.Count > 0)
        {
            btnDelete.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ListTourPackage[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ListTourPackage[0].TotalCount));
        }
        else
        {
            btnDelete.Visible = false;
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
        FillGridview(pageIndex, pageSize);
    }
    #endregion


    #region Grid rowdatabound
    protected void grdPkg_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton Edit = (LinkButton)e.Row.FindControl("Edit");

            //Edit.PostBackUrl = "entryTourPackage.aspx?CId=" + Edit.CommandName + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + hdnCurrentIndex.Value + "&PgSize=" + ddlsize.SelectedValue + "&PkgNm=" + ddlPkgNm.SelectedValue;
            //Edit.PostBackUrl = Server.UrlEncode(Edit.PostBackUrl);

            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
    #endregion


    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }


    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string List = string.Empty;
        for (int x = 0; x <= grdPkg.Rows.Count - 1; x++)
        {
            CheckBox chk = (CheckBox)grdPkg.Rows[x].FindControl("chkSelectSingle");
            if (chk.Checked == true)
            {
                List = grdPkg.DataKeys[grdPkg.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
            }
        }
        if (!string.IsNullOrEmpty(List))
        {
            List = List.Trim(',');
            objTourPackage.Action = "D";
            objTourPackage.PackageName = List;
            objTourPackage.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                Result = proxy.AddTourPackage(objTourPackage);
            }
            string[] rtnVal = new string[2];
            rtnVal = Result.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='updateTourPackage.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        }
        FillGridview(pageIndex, pageSize);
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }


    protected void LinkButton1_Click(object sender, EventArgs e)
    {   
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "entryTourPackage.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&PkgNm=" + Server.UrlEncode(ddlPkgNm.SelectedValue);
        Response.Redirect(url);

    }
}
