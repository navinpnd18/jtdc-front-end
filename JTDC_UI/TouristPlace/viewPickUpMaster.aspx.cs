
#region Page Info
//**********************************************************************************************
// File Name             : viewPickUpMaster.aspx.cs
// Description           : This page is showing PickUp Point
// Created by            : Subhashree Chinaray
// Created on            : 03/10/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_PICKUPPOINT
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

public partial class TouristPlace_viewPickUpMaster : System.Web.UI.Page
{

    #region Member Variable

    PickUp objpick = new PickUp();
    List<PickUp> lstPick = new List<PickUp>();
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

    #region pge Load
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
            //FillHotel();
            FillGridview(pageIndex, pageSize);
        }
    }

    #endregion


    #region Member Function

    protected void FillGridview(int pageIndex, int PageSize)
    {
        objpick = new PickUp();
        lstPick = new List<PickUp>();
        try
        {
            objpick.Action = "V";
            //objFacility.HotelID = Convert.ToInt32(ddHotelName.SelectedValue);
            if (ddlsize.SelectedValue != "10")
            {
                objpick.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objpick.PageSize = 10;
            }
            objpick.PageNo = pageIndex;
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lstPick = proxy.GetPickUpPoint(objpick);
            }
            grdPick.DataSource = lstPick;
            grdPick.DataBind();

            if (grdPick.Rows.Count > 0)
            {
                btnDelete.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                //hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                hdnCurrentIndex.Value = pageIndex.ToString();
                if (ddlsize.SelectedValue != "10")
                {
                    PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    PageSize = 10;
                }
                uclPager.AddPageLinks(Convert.ToInt32(lstPick[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstPick[0].TotalCount));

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
            objpick = null;
            lstPick = null;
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
        FillGridview(pageIndex, pageSize);
    }
    #endregion

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }


    #region Grid rowdatabound
    protected void grdPick_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
    #endregion
    #region Button Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string List = string.Empty;
        for (int x = 0; x <= grdPick.Rows.Count - 1; x++)
        {
            CheckBox chk = (CheckBox)grdPick.Rows[x].FindControl("chkSelectSingle");
            if (chk.Checked == true)
            {
                List = grdPick.DataKeys[grdPick.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
            }
        }
        if (!string.IsNullOrEmpty(List))
        {
            objpick = new PickUp();
            List = List.Trim(',');
            string RetValue = string.Empty;
            try
            {
                objpick.Action = "D";
                objpick.intPickUpIds = List;
                objpick.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    RetValue = proxy.AddPickUpPoint(objpick);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewPickUpMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objpick = null;
            }
        }
        FillGridview(pageIndex, pageSize);
    }

    protected void Edit_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "AddPickUpPointMaster.aspx?PId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    #endregion
}