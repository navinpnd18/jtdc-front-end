#region Page Info
//**********************************************************************************************
// File Name             : ViewVehicleSubCategory.aspx.cs
// Description           : This page View SubCategory
// Created by            :  Swasti Shashwati Jena
// Created on            :  07/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_TM_SubCategory
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;

using System.Globalization;


public partial class ViewVehicleSubCategory : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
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
    public string Downloadurl = string.Empty;
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {

        if (CommonHelper.GetPostBackControlId(this, "ddlVecleCatgory"))
        {

            if (grdCategory.Rows.Count > 0)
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
            FillCategory();


            if (!string.IsNullOrEmpty(Request.QueryString["CatId"]))
            {

                ddlVecleCatgory.SelectedValue = Request.QueryString["CatId"];
                FillSubCategory();

            }
            if (!string.IsNullOrEmpty(Request.QueryString["SubCatId"]))
            {

                ddlSubCat.SelectedValue = Request.QueryString["SubCatId"];

            }
            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion
    #region Selected Index Changed
    protected void ddlVecleCatgory_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillSubCategory();
    }
    #endregion
    #region Member Function
    protected void FillCategory()
    {

        try
        {
            objMangeVehicle.Action = "FC";
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetCategory(objMangeVehicle);
            }
            ddlVecleCatgory.DataSource = ObjCat;
            ddlVecleCatgory.DataValueField = "CategoryId";
            ddlVecleCatgory.DataTextField = "CategoryName";
            ddlVecleCatgory.DataBind();
            ddlVecleCatgory.Items.Insert(0, new ListItem("--All--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    protected void FillSubCategory()
    {

        try
        {

            objMangeVehicle.Action = "FS";
            objMangeVehicle.CategoryId = Convert.ToInt32(ddlVecleCatgory.SelectedValue);

            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetSubCategory(objMangeVehicle);
            }
            ddlSubCat.DataSource = ObjCat;
            ddlSubCat.DataValueField = "SubCategoryId";
            ddlSubCat.DataTextField = "SubCategoryName";
            ddlSubCat.DataBind();
            ddlSubCat.Items.Insert(0, new ListItem("--All--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    protected void FillGridview(int pageIndex, int PageSize)
    {
        objMangeVehicle.Action = "V";


        if (!string.IsNullOrEmpty(Request.QueryString["CatId"]))
        {

            if (!(Request.QueryString["CatId"] == ddlVecleCatgory.SelectedValue))
            {

                objMangeVehicle.CategoryId = Convert.ToInt32(ddlVecleCatgory.SelectedValue);

            }

            else
            {
                objMangeVehicle.CategoryId = Convert.ToInt32(Request.QueryString["CatId"]);
            }


        }

        else
        {

            objMangeVehicle.CategoryId = Convert.ToInt32(ddlVecleCatgory.SelectedValue);

        }

        if (!string.IsNullOrEmpty(Request.QueryString["SubCatId"]))
        {

            if (!(Request.QueryString["SubCatId"] == ddlSubCat.SelectedValue))
            {

                objMangeVehicle.SubCategoryId = Convert.ToInt32(ddlSubCat.SelectedValue);

            }

            else
            {
                objMangeVehicle.SubCategoryId = Convert.ToInt32(Request.QueryString["SubCatId"]);
            }


        }

        else
        {

            objMangeVehicle.SubCategoryId = Convert.ToInt32(ddlSubCat.SelectedValue);

        }



        //objMangeVehicle.CategoryId = Convert.ToInt32(ddlVecleCatgory.SelectedValue);
        //objMangeVehicle.SubCategoryId = Convert.ToInt32(ddlSubCat.SelectedValue);
        if (ddlsize.SelectedValue != "10")
        {
            objMangeVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objMangeVehicle.PageSize = 10;
        }
        objMangeVehicle.PageNo = pageIndex;
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.GetSubCategory(objMangeVehicle);
        }
        grdCategory.DataSource = ObjCat;
        grdCategory.DataBind();

        if (grdCategory.Rows.Count > 0)
        {
            btnDelete.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ObjCat[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjCat[0].TotalCount));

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
    protected void grdCategory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            //System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
            //System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
            //HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
            //if (hdnFilePath.Value != "")
            //{
            //    divDoc.Visible = true;
            //    anchView.InnerHtml = hdnFilePath.Value;
            //    anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TransportManagement/" + hdnFilePath.Value;
            //}
            //else
            //{
            //    divDoc.Visible = false;
            //}
        }
    }
    #endregion
    #region Buuton Click event

    protected void Download_Click(object sender, EventArgs e)
    {

        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("divDoc");
        HiddenField hdnFilePath = (HiddenField)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("hdnFilePath");
        if (hdnFilePath.Value != "")
        {
            divDoc.Visible = true;

            Downloadurl = "../Download.ashx?fid=" + hdnFilePath.Value + "&fnm=TransportManagement&GUIDSTR=" + GUIDSTR;
            Response.Redirect(Downloadurl);
            //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        }
        else
        {
            divDoc.Visible = false;
        }
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }

    protected void Edit_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "addVehicleSubCategory.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&CatId=" +Server.UrlDecode( ddlVecleCatgory.SelectedValue) + "&SubCatId=" +Server.UrlDecode( ddlSubCat.SelectedValue);
        Response.Redirect(url);

    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string List = string.Empty;
        for (int x = 0; x <= grdCategory.Rows.Count - 1; x++)
        {
            CheckBox chk = (CheckBox)grdCategory.Rows[x].FindControl("chkSelectSingle");
            if (chk.Checked == true)
            {
                List = grdCategory.DataKeys[grdCategory.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
            }
        }
        if (!string.IsNullOrEmpty(List))
        {
            List = List.Trim(',');
            objMangeVehicle.Action = "D";
            objMangeVehicle.SubCategoryName = List;
            objMangeVehicle.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                Result = proxy.AddSubCategory(objMangeVehicle);
            }
            string[] rtnVal = new string[2];
            rtnVal = Result.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVehicleSubCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        }
        FillGridview(pageIndex, pageSize);
    }
    #endregion
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
}
