
#region Page Info
//**********************************************************************************************
// File Name             : VehicleBookingHistory.aspx.cs
// Description           : This page is displaying Vehicle booking history
// Created by            : Subhashree Chinaray
// Created on            :  03/08/2016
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
using Transport;
using System.Globalization;

public partial class AgentMgmt_VehicleBookingHistory : System.Web.UI.Page
{
    #region Member Variable
    ManageVehicle objVehicle = new ManageVehicle();

    List<ManageVehicle> ListVehicle = new List<ManageVehicle>();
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
            if (!string.IsNullOrEmpty(Session["Userid"].ToString()))
            {

                FillGridview(pageIndex, pageSize);

            }
        }
    }

    #region MemberFunction
    protected void FillGridview(int pageIndex, int PageSize)
    {
        objVehicle = new ManageVehicle();

        objVehicle.Action = "BH";
        // ------------------User type vale assigning------------------------------
        objVehicle.UserTypeId = 2;
        objVehicle.CategoryId = Convert.ToInt32(Session["UserId"]);
        objVehicle.TicketNo = txtbookingRef.Text;
        if (ddlsize.SelectedValue != "10")
        {
            objVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objVehicle.PageSize = 10;
        }
        objVehicle.PageNo = pageIndex;
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ListVehicle = proxy.ExploreVehicle(objVehicle);
        }
        grdPkgbookingHistory.DataSource = ListVehicle;
        grdPkgbookingHistory.DataBind();
        if (grdPkgbookingHistory.Rows.Count > 0)
        {

            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ListVehicle[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ListVehicle[0].TotalCount));
        }
        else
        {

            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }
    }
    #endregion


    #region Paging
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

    #region Buuton Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric(txtbookingRef, "Ticket No./Booking Ref No.") == "PASS")
        {
            FillGridview(pageIndex, pageSize);
        }
        else
        {
            txtbookingRef.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtbookingRef, "Ticket No./Booking Ref No.") + "');", true);
        }
    }

     protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

        string url = "VehicleBookingCancellation.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
   
     protected void Extend_Click(object sender, EventArgs e)
     {
         LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchActionExtend");

         string url = "VehicleBookingExtended.aspx?BId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
         Response.Redirect(url);

     }
    #endregion


    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }



    protected void grdPkgbookingHistory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //System.Web.UI.HtmlControls.HtmlAnchor anch = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anch");

            //Cancel button
            LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");

            //Extended Button
            LinkButton anchActionExtend = (LinkButton)e.Row.FindControl("anchActionExtend");


            HiddenField hdnCancel = (HiddenField)e.Row.FindControl("hdnCancelSts");
            DateTime bookeddt = Convert.ToDateTime(e.Row.Cells[3].Text).Date;
            DateTime pickupdt = Convert.ToDateTime(e.Row.Cells[6].Text).Date;
            if ((pickupdt.Date - DateTime.Now.Date).Days >= 2)
            {
                if (hdnCancel.Value == "0")
                {
                    anchAction.Visible = true;
                    anchActionExtend.Visible = true;
                }
                else if (hdnCancel.Value == "1")
                {
                    anchAction.Visible = false;
                    anchActionExtend.Visible = false;
                    e.Row.Cells[9].Text = "Cancelled";

                }

            }
            else
            {

                anchAction.Visible = false;
                anchActionExtend.Visible = false;
                if (hdnCancel.Value == "1")
                {

                    e.Row.Cells[9].Text = "Cancelled";
                    anchAction.Visible = false;
                    anchActionExtend.Visible = false;
                }
                //else
                //{

                //    e.Row.Cells[8].Text = string.Empty;
                //}

            }

            if ((pickupdt - DateTime.Now.Date).Days < 0)
            {
                e.Row.Cells[8].Text = "Visited";

            }
            else
            {
                e.Row.Cells[8].Text = "Yet to visit";
            }
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

}