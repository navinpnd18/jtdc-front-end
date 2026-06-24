#region Page Info
//**********************************************************************************************
// File Name             : ReleaseHotelRoomsView.aspx.cs
// Description           : This page is for release block hotel rooms
// Created by            :  Kunja Bihari Sahoo
// Created on            :  28/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class HotelManagement_ReleaseHotelRoomsView : System.Web.UI.Page
{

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

    protected void Page_Load(object sender, EventArgs e)
    {
        ApplyPaging();
        if (!Page.IsPostBack)
        {

            btnDelete.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;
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
        }
    }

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

    protected void FillGridview(int pageIndex, int PageSize)
    {
        objBlock = new BlockHotelRoom();
        lstBlock = new List<BlockHotelRoom>();
        try
        {

            objBlock.Action = "RD";
            objBlock.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            objBlock.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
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
            grdReleaseRooms.DataSource = lstBlock;
            grdReleaseRooms.DataBind();

            if (grdReleaseRooms.Rows.Count > 0)
            {
                btnDelete.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstBlock[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstBlock[0].TotalCount));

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
            objBlock = null;
            lstBlock = null;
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

    #endregion

    protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillRoomType();
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }

    protected void Edit_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "ReleaseHotelRooms.aspx?RId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);

        Response.Redirect(url);

    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string List = string.Empty;
        for (int x = 0; x <= grdReleaseRooms.Rows.Count - 1; x++)
        {
            CheckBox chk = (CheckBox)grdReleaseRooms.Rows[x].FindControl("chkSelectSingle");
            if (chk.Checked == true)
            {
                List = grdReleaseRooms.DataKeys[grdReleaseRooms.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
            }
        }
        if (!string.IsNullOrEmpty(List))
        {
            objBlock = new BlockHotelRoom();
            List = List.Trim(',');
            string RetValue = string.Empty;
            try
            {
                objBlock.Action = "DR";
                objBlock.ReleaseIDs = List;
                objBlock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.AddBlockHotelRooms(objBlock);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ReleaseHotelRoomsView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
        FillGridview(pageIndex, pageSize);
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    protected void grdReleaseRooms_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}