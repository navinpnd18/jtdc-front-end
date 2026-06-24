#region Page Info
//**********************************************************************************************
// File Name             : PermissionForEditAgnt.aspx
// Description           : This page is used to give sales agent profile edit permission  
// Created by            :  Subhashree Chinaray
// Created on            :  04/12/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_Profile_AFFILIATION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Globalization;
using esms_client;
using System.Configuration;
public partial class OnlneAflsnApval_PermissionForEditAgnt : System.Web.UI.Page
{
    #region Member Variable
    AgentAffiliationE objAffl = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    int pageIndex = 1;
    int pageSize = 10;
    string strresult=string.Empty;
    string[] strVar;
   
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
        ApplyPaging();
        if (!IsPostBack)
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


            FillGridView(pageIndex, pageSize);
        }
    }
    #endregion

   
    protected void FillGridView(int pageIndex, int PageSize)
    {
        objAffl.Action = "EPA";
        if (ddlsize.SelectedValue != "10")
        {
            objAffl.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objAffl.PageSize = 10;
        }
        objAffl.PageNo = pageIndex;
        objAffl.vchapplicationNo = txtAppNo.Text;
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgentAffiliationForProfileEditPermit(objAffl);
        }
        grdAgentAffl.DataSource = list;
        grdAgentAffl.DataBind();

        if (grdAgentAffl.Rows.Count > 0)
        {
            // btnDelete.Visible = true;
            //-------------------------------------------------Paging------------------------------------///
            //
            //
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
        }
        else
        {
            //btnDelete.Visible = false;
            //-------------------------------------------------Paging------------------------------------///
            //
            //
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }

    }

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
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
        FillGridView(pageIndex, pageSize);
    }


    #region Button Click Event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric(txtAppNo, "Enter Application No") == "PASS")
        {
            FillGridView(pageIndex, pageSize);
        }
        else
        {
            txtAppNo.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtAppNo, "Enter Application No") + "');", true);
        }
    }

    protected void Action_Click(object sender, EventArgs e)    
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");
        string agentid = Edit.CommandName;
        string url = "Permission_Msg.aspx?intpropertyid=" + Server.UrlEncode(agentid) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);



       ////// LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");
       //////// string[] commandname = Edit.CommandName.Split(',');
       ////// int agentid =Convert.ToInt32(Edit.CommandName);
       ////// // string url = "AgentAffiliationAction.aspx?intpropertyid=" + Server.UrlEncode(commandname[0].ToString()) + "&intNoofApproval=" + Server.UrlEncode(commandname[1].ToString()) + "&intaffilid=" + Server.UrlEncode(commandname[2].ToString()) + "&intlevelid=" + Server.UrlEncode(commandname[3].ToString()) + "&vchapplicationno=" + Server.UrlEncode(commandname[4].ToString()) + "&vchApprovests=" + Server.UrlEncode(commandname[5].ToString()) + "&strtdt=" + Server.UrlEncode(commandname[6].ToString()) + "&enddt=" + Server.UrlEncode(commandname[7].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
       ////// //Response.Redirect(url);

    }
    #endregion



    #region GridView Event

    protected void grdAgentAffl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

           
            LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");
            Label lblPermission = (Label)e.Row.FindControl("lblPermission");
            HiddenField hdnPermission = (HiddenField)e.Row.FindControl("hdnPermission");
            if (hdnPermission.Value == "1")
            {
                lblPermission.Visible = true;
                anchAction.Visible = false;
            }
            else
            {
                lblPermission.Visible = false;
                anchAction.Visible = true;
            }
           
            //System.Web.UI.HtmlControls.HtmlAnchor anchGenCerf = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchGenCerf");
            //LinkButton linkAssignContract = (LinkButton)e.Row.FindControl("linkAssignContract");
            if (e.Row.Cells[5].Text == "0")
            {
                e.Row.Cells[5].Text = "Approved";

            }
            else if (e.Row.Cells[5].Text == "10")
            {
                e.Row.Cells[5].Text = "Rejected";
            }
            else if (e.Row.Cells[5].Text == "1")
            {
                e.Row.Cells[5].Text = "Pending";
            }
            else
            {
                e.Row.Cells[5].Text = "Inprogress";
            }
            if (e.Row.Cells[7].Text == "1")
            {
                e.Row.Cells[7].Text = "Paid";

            }
            else if (e.Row.Cells[7].Text == "2")
            {
                e.Row.Cells[7].Text = "Fail";
            }
            else if (e.Row.Cells[7].Text == "0")
            {
                e.Row.Cells[7].Text = "Pending";
            }
            if (e.Row.Cells[3].Text == "01 Jan 0001")
            {
                e.Row.Cells[3].Text = "-";
            }
           
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }

    }

    #endregion

}