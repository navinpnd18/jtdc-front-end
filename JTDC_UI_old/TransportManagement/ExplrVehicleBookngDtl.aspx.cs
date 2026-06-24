#region Page Info
//**********************************************************************************************
// File Name             : ExplrVehicleBookngDtl.aspx.cs
// Description           : This page Explore Vehicle Details
// Created by            :  Swasti Shashwati Jena
// Created on            :  10/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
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


public partial class ExplrVehicleBookngDtl : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    TransporterRegd objTransporterRegd = new TransporterRegd();
    List<TransporterRegd> ObjList = new List<TransporterRegd>();
    private int pageSize = 10;
    private int pageIndex = 1;
    string TransportId;
    string CatId;
    string SubCatId;
    string VehicleDtlId;
    string City;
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

        if (CommonHelper.GetPostBackControlId(this, "ddlCity,ddlCategory,ddlSubCat"))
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
            //FillTransporter();
            //GetEntityId();
            //ddlTransporter.SelectedValue = hdnEntity.Value;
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
            FillCity();

            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion
    //public void GetEntityId()
    //{
    //    objTransporterRegd.Action = "UE";
    //    objTransporterRegd.User = Convert.ToInt32(Session["UserId"].ToString());
    //    //objTransporterRegd.User = 3;
    //    List<TransporterRegd> list = new List<TransporterRegd>();
    //    using (TransportManagementClient proxy = new TransportManagementClient())
    //    {
    //        list = proxy.GetAllTransporter(objTransporterRegd);

    //    }
    //    foreach (var item in list)
    //    {
    //        hdnEntity.Value = item.EntityId.ToString();

    //    }
    //}
    //protected void FillTransporter()
    //{

    //    try
    //    {

    //        objTransporterRegd.Action = "FT";
    //        using (TransportManagementClient proxy = new TransportManagementClient())
    //        {
    //            ObjList = proxy.GetStateCity(objTransporterRegd);
    //        }
    //        ddlTransporter.DataSource = ObjList;
    //        ddlTransporter.DataValueField = "TransporterId";
    //        ddlTransporter.DataTextField = "TransporterName";
    //        ddlTransporter.DataBind();
    //        ddlTransporter.Items.Insert(0, new ListItem("--Select--", "0"));

    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception(ex.Message);
    //    }
    //}
    protected void FillCategory()
    {
        try
        {
            objMangeVehicle.Action = "FC";
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetCategory(objMangeVehicle);
            }
            ddlCategory.DataSource = ObjCat;
            ddlCategory.DataValueField = "CategoryId";
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataBind();
            ddlCategory.Items.Insert(0, new ListItem("--All--", "0"));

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
            objMangeVehicle.CategoryId = Convert.ToInt32(ddlCategory.SelectedValue);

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
    protected void FillCity()
    {

        try
        {

            objTransporterRegd.Action = "FC";
            objTransporterRegd.State = 1;
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetStateCity(objTransporterRegd);
            }
            ddlCity.DataSource = ObjList;
            ddlCity.DataValueField = "City";
            ddlCity.DataTextField = "CityNm";
            ddlCity.DataBind();
            ddlCity.Items.Insert(0, new ListItem("--All--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objMangeVehicle.Action = "VV";
        objMangeVehicle.City = Convert.ToInt32(ddlCity.SelectedValue);
        //objMangeVehicle.TransporterId = Convert.ToInt32(ddlTransporter.SelectedValue);
        objMangeVehicle.CategoryId = Convert.ToInt32(ddlCategory.SelectedValue);
        objMangeVehicle.SubCategoryId = Convert.ToInt32(ddlSubCat.SelectedValue);
        objMangeVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        objMangeVehicle.PageNo = pageIndex;
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.ExploreVehicle(objMangeVehicle);
        }
        grdCategory.DataSource = ObjCat;
        grdCategory.DataBind();

        if (grdCategory.Rows.Count > 0)
        {
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ObjCat[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjCat[0].TotalCount));

        }
        else
        {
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
        grdCategory.Focus();
    }
    #region Grid rowdatabound
    protected void grdCategory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            Button btn = (Button)e.Row.FindControl("btnBooking");
        }
    }
    #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }
    protected void btnBooking_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        GridViewRow row = (GridViewRow)btn.NamingContainer;
        int rowIndex = row.RowIndex;

        //HiddenField hdnOutTarriff = (HiddenField)row.FindControl("hdnOutTarriff");

        //if (hdnOutTarriff.Value == "0")
        //{
        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Out Station');", true);
        //}
        //else
        //{


            //TransportId = grdCategory.DataKeys[row.RowIndex].Values["TransporterId"].ToString();
            CatId = grdCategory.DataKeys[row.RowIndex].Values["CategoryId"].ToString();
            SubCatId = grdCategory.DataKeys[row.RowIndex].Values["SubCategoryId"].ToString();
            VehicleDtlId = grdCategory.DataKeys[row.RowIndex].Values["VehicleDtlId"].ToString();
            City = grdCategory.DataKeys[row.RowIndex].Values["City"].ToString();
            string CategoryNm = row.Cells[1].Text;
            string VehicleType = row.Cells[4].Text;
            HiddenField hdnOutTarriff = (HiddenField)row.FindControl("hdnOutTarriff");
            //Response.Redirect("bookTransport.aspx?Tid=" + TransportId + "&CId=" + CatId + "&SId=" + SubCatId + "&VId=" + VehicleDtlId + "&CIId=" + City + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString());
            Response.Redirect("bookTransport.aspx?CId=" + Server.UrlEncode( CatId) + "&SId=" +Server.UrlEncode( SubCatId) + "&CIId=" +Server.UrlEncode( City )+ "&VId=" + Server.UrlEncode( VehicleDtlId) + "&CategoryNm=" +Server.UrlEncode( CategoryNm) + "&VehicleType=" +Server.UrlEncode( VehicleType )+ "&OutStnConfig=" +Server.UrlEncode( hdnOutTarriff.Value )+ "&linkm=" +Server.UrlEncode( Request.QueryString["linkm"].ToString() )+ "&linkn=" +Server.UrlEncode( Request.QueryString["linkn"].ToString()) + "&btn=" +Server.UrlEncode( Request.QueryString["btn"].ToString()) + "&tab=" +Server.UrlEncode( Request.QueryString["tab"].ToString()));

        //}
    }
    #region Selected Index Changed
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillSubCategory();
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    #endregion

}
