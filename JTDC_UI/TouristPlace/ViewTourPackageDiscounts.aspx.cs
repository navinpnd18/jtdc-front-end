using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using Transport;
using TaxRevenue;
using System.ServiceModel;
using System.Globalization;
using System.Collections;

public partial class TouristPlace_ViewTourPackageDiscounts : System.Web.UI.Page
{
    int pageIndex = 1;
    int pageSize = 10;
    protected void Page_Load(object sender, EventArgs e)
    {
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            //FillHotel();
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            GetBookingCat();
            TogDropDown();
            FillGridview(pageIndex, pageSize);


        }
    }
    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property

        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        pageIndex = uclPager.CurrentClickedIndex;
        ViewState["index"] = pageIndex;
        FillGridview(pageIndex, pageSize);
    }

    protected void ddsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    private void GetBookingCat()
    {
        ChildBooking objCb = new ChildBooking();
        List<ChildBooking> lstCb = new List<ChildBooking>();
        try
        {

            objCb.Action = "BC";


            using (TaxRevenueClient proxyTr = new TaxRevenueClient())
            {
                lstCb = proxyTr.ViewChildBookingPol(objCb);
            }
            if (lstCb.Count > 0)
            {


                ddlBookingType.DataSource = lstCb;
                ddlBookingType.DataTextField = "BookingCat";
                ddlBookingType.DataValueField = "BookingCatId";
                ddlBookingType.DataBind();
                ddlBookingType.Items.Insert(0, new ListItem("-- All --", "0"));

            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objCb = null;
            lstCb = null;
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        TourPackage objTourPkg = new TourPackage();
        IList<TourPackage> listItem = new List<TourPackage>();
        try
        {
            objTourPkg.Action = "DDD";
            objTourPkg.TourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);
            objTourPkg.intBookingId = Convert.ToInt32(ddlBookingType.SelectedValue);
            if (ddSize.SelectedValue != "10")
            {
                objTourPkg.PageSize = Convert.ToInt32(ddSize.SelectedValue);
            }
            else
            {
                objTourPkg.PageSize = 10;

            }
            objTourPkg.PageNo = pageIndex;

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetTourPackage(objTourPkg);
            }
            grvSeason.DataSource = listItem;
            grvSeason.DataBind();




            if (ddSize.SelectedValue != "10")
            {
                objTourPkg.PageSize = Convert.ToInt32(ddSize.SelectedValue);
            }
            else
            {
                objTourPkg.PageSize = 10;

            }
            objTourPkg.PageNo = pageIndex;


            if (grvSeason.Rows.Count > 0)
            {

                divPagingShow.Visible = true;
                divPaging.Visible = true;
                ViewState["TotalCount"] = listItem[0].TotalCount;
                ViewState["index"] = pageIndex.ToString(CultureInfo.InvariantCulture);
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(listItem[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(listItem[0].TotalCount));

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
            objTourPkg = null;
            listItem = null;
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
    /// To show page index and total records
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
    /// Change data in drop down acording to selection of booking type
    /// </summary>
    private void TogDropDown()
    {
        if (ddlBookingType.SelectedValue == "1")
        {
            divPkgName.Visible = true;
            lblPkgNm.Text = "Hotel Name";
            FillHotel();

        }
        else if (ddlBookingType.SelectedValue == "2")
        {
            divPkgName.Visible = true;
            lblPkgNm.Text = "Category";
            FillCat();

        }
        else if (ddlBookingType.SelectedValue == "3")
        {

            ddlPkgNm.Items.Clear();
            ddlPkgNm.Items.Insert(0, new ListItem("-- Select --", "0"));
            divPkgName.Visible = false;


            //FillGridviewNNormal();


        }
        else if (ddlBookingType.SelectedValue == "4")
        {
            divPkgName.Visible = true;
            lblPkgNm.Text = "Package Name";
            FillPkg();

        }
        else if (ddlBookingType.SelectedValue == "5")
        {
            divPkgName.Visible = true;
            lblPkgNm.Text = "Local SightSeeing";
            FillLocalSightSeeing();

        }
        else
        {
            ddlPkgNm.SelectedIndex = 0;
            divPkgName.Visible = false;
            

        }
    }

    public void FillLocalSightSeeing()
    {
        TourPackage objTourPkg = new TourPackage();
        IList<TourPackage> listItem = new List<TourPackage>();
        try
        {
            objTourPkg.Action = "FLS";

            //objTourPkg.Action = "FP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetTourPackage(objTourPkg);
            }
            ddlPkgNm.DataSource = listItem;
            ddlPkgNm.DataValueField = "TourPackageId";
            ddlPkgNm.DataTextField = "PackageName";
            ddlPkgNm.DataBind();
            ddlPkgNm.Items.Insert(0, new ListItem("-- Select --", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            listItem = null;
            objTourPkg = null;
        }
    }
    protected void FillCat()
    {
        TourPackage objTourPkg = new TourPackage();
        IList<TourPackage> listItem = new List<TourPackage>();
        try
        {
            objTourPkg.Action = "FC";



            //objTourPkg.Action = "FP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetTourPackage(objTourPkg);
            }
            ddlPkgNm.DataSource = listItem;
            ddlPkgNm.DataValueField = "CatId";
            ddlPkgNm.DataTextField = "CatS";
            ddlPkgNm.DataBind();
            ddlPkgNm.Items.Insert(0, new ListItem("-- All --", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            listItem = null;
            objTourPkg = null;
        }
    }
    protected void FillHotel()
    {
        TourPackage objTourPkg = new TourPackage();
        IList<TourPackage> listItem = new List<TourPackage>();
        try
        {
            objTourPkg.Action = "FH";

            //objTourPkg.Action = "FP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetTourPackage(objTourPkg);
            }
            ddlPkgNm.DataSource = listItem;
            ddlPkgNm.DataValueField = "HotelId";
            ddlPkgNm.DataTextField = "HotelNm";
            ddlPkgNm.DataBind();
            ddlPkgNm.Items.Insert(0, new ListItem("-- All --", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            listItem = null;
            objTourPkg = null;
        }
    }
    protected void FillPkg()
    {

        TourPackage objTourPkg = new TourPackage();
        IList<TourPackage> listItem = new List<TourPackage>();
        try
        {

            objTourPkg.Action = "FP";

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetTourPackage(objTourPkg);
            }
            ddlPkgNm.DataSource = listItem;
            ddlPkgNm.DataValueField = "TourPackageId";
            ddlPkgNm.DataTextField = "PackageName";
            ddlPkgNm.DataBind();
            ddlPkgNm.Items.Insert(0, new ListItem("-- All --", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            listItem = null;
            objTourPkg = null;
        }
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    protected void ddlPkgNm_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddlBookingType_SelectedIndexChanged(object sender, EventArgs e)
    {
        TogDropDown();
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, pageIndex);
        ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
    }
    protected void grvSeason_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}