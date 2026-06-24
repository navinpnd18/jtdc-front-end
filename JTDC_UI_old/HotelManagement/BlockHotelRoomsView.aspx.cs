#region Page Info
//**********************************************************************************************
// File Name             : BlockHotelRoomsView.aspx.cs
// Description           : This page is for view Block Hotel Room Details 
// Created by            :  Kunja Bihari Sahoo
// Created on            :  15/11/2016
// Modification History  :
//                           <CR no.>         <Date>             <Modified by>                   <Modification Summary>'
//                              1           26-04-2017        Sonasri Tripathy              Add date field for search Conditions
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_BLOCK_HOTELROOMS_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using PropertyManagement;
using System.Globalization;

public partial class HotelManagement_BlockHotelRoomsView : System.Web.UI.Page
{
    #region Member Variables
    FacilityMaster objFacility = new FacilityMaster();
    List<FacilityMaster> lstFacility = new List<FacilityMaster>();
    HotelTariffConfig objConfig = new HotelTariffConfig();
    List<HotelTariffConfig> lstConfig = new List<HotelTariffConfig>();
    BlockHotelRoom objBlock = new BlockHotelRoom();
    List<BlockHotelRoom> lstBlock = new List<BlockHotelRoom>();
    string strRetval = string.Empty;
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

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        txtFromDate.Attributes.Add("readonly", "readonly");
        txtToDate.Attributes.Add("readonly", "readonly");
        System.Threading.Thread.Sleep(1000);
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            //DateTime today = DateTime.Today;
            //int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            //DateTime startOfMonth = new DateTime(today.Year, today.Month, 1);
            //DateTime endOfMonth = new DateTime(today.Year, today.Month, daysInMonth);
            //txtFromDate.Text = startOfMonth.ToString("dd-MMM-yyyy");
            //txtToDate.Text = endOfMonth.ToString("dd-MMM-yyyy");

            //txtFromDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            //txtToDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            FillHotel();
           
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            GetBlockRoomDetails(pageIndex, pageSize);
        }
    }
    #endregion

    #region Member Function

    protected void FillHotel()
    {
        objFacility = new FacilityMaster();
        lstFacility = new List<FacilityMaster>();
        try
        {

            objFacility.Action = "H";
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstFacility = proxy.ViewFacilityMaster(objFacility);
            }
            ddHotelName.DataSource = lstFacility;
            ddHotelName.DataValueField = "HotelID";
            ddHotelName.DataTextField = "HotelName";
            ddHotelName.DataBind();
            ddHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objFacility = null;
            lstFacility = null;
        }
    }

    protected void FillRoomType()
    {
        objConfig = new HotelTariffConfig();
        lstConfig = new List<HotelTariffConfig>();
        try
        {

            objConfig.Action = "RT";
            objConfig.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstConfig = proxy.ViewHotelTariffConfig(objConfig);
            }
            ddlRoomType.DataSource = lstConfig;
            ddlRoomType.DataValueField = "HotelRoomConfigID";
            ddlRoomType.DataTextField = "HotelRoomConfigType";
            ddlRoomType.DataBind();
            ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objConfig = null;
            lstConfig = null;
        }
    }

    protected void GetBlockRoomDetails(int pageIndex, int PageSize)
    {
        objBlock = new BlockHotelRoom();
        lstBlock = new List<BlockHotelRoom>();
        try
        {
            objBlock.Action = "V";
            objBlock.BlockFromDate = txtFromDate.Text;
            objBlock.BlockToDate = txtToDate.Text;
            if (ddHotelName.SelectedValue != "0")
            {
                objBlock.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            }
            if (ddlRoomType.SelectedValue != "0")
            {
                objBlock.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            }
            if (ddlsize.SelectedValue != "10")
            {
                objBlock.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objBlock.PageSize = 10;
            }
            objBlock.PageNo = pageIndex;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBlock = proxy.GetHotelRoomDetails(objBlock);
            }
            grdBlockDetails.DataSource = lstBlock;
            grdBlockDetails.DataBind();
            if (lstBlock.Count > 0)
            {
                divPagingShow.Visible = true;
                divPaging.Visible = true;
                btnDelete.Visible = true;
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                if (ddlsize.SelectedValue != "10")
                {
                    pageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    pageSize = 10;
                }
                uclPager.AddPageLinks(Convert.ToInt32(lstBlock[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstBlock[0].TotalCount));
            }
            else
            {
                divPagingShow.Visible = false;
                divPaging.Visible = false;
                btnDelete.Visible = false;
            }


        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBlock = null;
            lstBlock = null;
        }
    }

    #endregion

    #region Paiging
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
        if (ddlsize.SelectedValue != "10")
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            pageSize = 10;
        }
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
        GetBlockRoomDetails(pageIndex, pageSize);
    }

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        GetBlockRoomDetails(pageIndex, pageSize);
    } 
    #endregion

    #region Dropdown selected Events
    protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillRoomType();
        //GetBlockRoomDetails(pageIndex, pageSize);
    }

    //protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    GetBlockRoomDetails(pageIndex, pageSize);
    //} 
    #endregion

    #region Button Click Events
    protected void Action_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

        string url = "BlockHotelRooms.aspx?BId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string List = string.Empty;
        for (int x = 0; x <= grdBlockDetails.Rows.Count - 1; x++)
        {
            CheckBox chk = (CheckBox)grdBlockDetails.Rows[x].FindControl("chkSelectSingle");
            if (chk.Checked == true)
            {
                List = grdBlockDetails.DataKeys[grdBlockDetails.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
            }
        }
        if (!string.IsNullOrEmpty(List))
        {
            objBlock = new BlockHotelRoom();
            List = List.Trim(',');
            string RetValue = string.Empty;
            try
            {
                objBlock.Action = "DB";
                objBlock.ReleaseIDs = List;
                objBlock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.AddBlockHotelRooms(objBlock);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='BlockHotelRoomsView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objBlock = null;
            }
        }
        GetBlockRoomDetails(pageIndex, pageSize);
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        GetBlockRoomDetails(pageIndex, pageSize);
    }
    #endregion

    #region
   
    //protected void grdBlockDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
    //    }

    //}

    #endregion

}