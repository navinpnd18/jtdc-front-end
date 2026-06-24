#region Page Info
//**********************************************************************************************
// File Name             : ViewVisitor.aspx
// Description           : This page used to display visitors
// Created by            :  Subhashree Chinaray
// Created on            :  05/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_USER_USERREGISTRATION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ManageUserSVC;
using System.Globalization;

public partial class ManageUser_ViewVisitor : System.Web.UI.Page
{
    #region MemberVariable
    ManageUserE ObjCust = new ManageUserE();
    List<ManageUserE> list;
    string Result, message;
    int pageIndex = 1;
    int pageSize = 10;
    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }
    #endregion

    #region PageLoad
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

    #region MemberFunction

    protected void FillGridView(int pageIndex, int PageSize)
    {
        try
        {
            ObjCust.Action = "V";

            if (ddlsize.SelectedValue != "10")
            {
                ObjCust.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                ObjCust.PageSize = 10;
            }
            ObjCust.PageNo = pageIndex;
            ObjCust.vchUserName = txtVisitor.Text;
            ObjCust.intBlockUnblockId =Convert.ToInt32( ddlStatus.SelectedValue);
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                list = proxy.GetVisitor(ObjCust);
            }
            grdReview.DataSource = list;
            grdReview.DataBind();

            if (grdReview.Rows.Count > 0)
            {
                btnDelete.Visible = true;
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
                btnDelete.Visible = false;
                //-------------------------------------------------Paging------------------------------------///
                //
                //
                divPagingShow.Visible = false;
                divPaging.Visible = false;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    #endregion



    protected void grdReview_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            Label lblBlkSts = (Label)e.Row.FindControl("lblBlkSts");
            LinkButton lnkbtn = (LinkButton)e.Row.FindControl("lnkbtn");
            if (lblBlkSts.Text == "1")
            {
                lblBlkSts.Text = "Blocked";
                lnkbtn.Text = "Unblock";
                lnkbtn.ToolTip = "Unblock";
            }

            else if (lblBlkSts.Text == "0")
            {
                lblBlkSts.Text = "UnBlocked";
                lnkbtn.Text = "Block";
                lnkbtn.ToolTip = "Block";
            }

            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();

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
        FillGridView(pageIndex, pageSize);
    }

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {


        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);


    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            string List = string.Empty;
            for (int x = 0; x <= grdReview.Rows.Count - 1; x++)
            {
                CheckBox chk = (CheckBox)grdReview.Rows[x].FindControl("chkSelectSingle");
                if (chk.Checked == true)
                {
                    List = grdReview.DataKeys[grdReview.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                }
            }
            if (!string.IsNullOrEmpty(List))
            {
                List = List.Trim(',');
                ObjCust.Action = "D";
                ObjCust.vchUserName = List;
                ObjCust.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (ManageUserBalClient proxy = new ManageUserBalClient())
                {
                    Result = proxy.ManageVisitor(ObjCust);
                }
                string[] rtnVal = new string[2];
                rtnVal = Result.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVisitor.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            }
            FillGridView(pageIndex, pageSize);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (txtVisitor.Text != string.Empty)
        {
            if (CommonHelper.Validate_Regex_Alphanumeric_SplChar_Space(txtVisitor, "Visitor Name") != "PASS")
            {
                txtVisitor.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric_SplChar_Space(txtVisitor, "Visitor Name") + "');", true);
                return;
            }
        }
      

            FillGridView(pageIndex, pageSize);
         
      
    }
  

     protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

        string url = "ManageVisitor.aspx?RegistrationId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    
     protected void lnkbtn_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("lnkbtn");
         string[] commandname=Edit.CommandName.Split(',');
        string url = "VisitorBlkUblk.aspx?RegistrationId=" + Server.UrlEncode(commandname[0].ToString())+"&intBlockSts="+(commandname[1].ToString())+ "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        txtVisitor.Text = string.Empty;
    }
}