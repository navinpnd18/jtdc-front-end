using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Models;
using System.Globalization;
using System.Data;

public partial class Registration_ViewRegApplication : System.Web.UI.Page
{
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


    protected void FillGridView(int pageIndex, int PageSize)
    {
        using (DAL.DAL dal = new DAL.DAL())
        {
            string lsAction=Convert.ToString(dal.ExecuteScalarQry("SELECT nvchTabOL FROM M_ADM_Tab WHERE intButtonID=" + Request.QueryString["btn"] +" AND intTabId="+ Request.QueryString["tab"],null));
            RegEntity.RegRequest foReq = new RegEntity.RegRequest
            {
                Action = lsAction,
                PageIndex = pageIndex,
                PageSize = Convert.ToInt32(ddlsize.SelectedValue)
            };
            using (RegBLL loRegBLL = new RegBLL())
            {
                var loResult = loRegBLL.GetAccomDetail(foReq);
                grdHotelAffl.DataSource = loResult;
                grdHotelAffl.DataBind();

               
               
                if (grdHotelAffl.Rows.Count > 0)
                {
                    // btnDelete.Visible = true;
                    //-------------------------------------------------Paging------------------------------------///
                    //
                    //
                    if (Session["DesigID"].ToString() == "3" || Session["DesigID"].ToString() == "4")
                    {
                        grdHotelAffl.Columns[12].Visible = false;
                    }
                    else if (Session["DesigID"].ToString() == "2")
                    {
                        grdHotelAffl.Columns[11].Visible = false;
                        grdHotelAffl.Columns[12].Visible = true;
                    }

                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(loResult.Rows[0]["inTotalCount"]), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(loResult.Rows[0]["inTotalCount"]));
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
        }
    }
    protected void grdHotelAffl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
                GridViewRow row = e.Row;
            Label lblGMAction = (Label)row.Cells[6].FindControl("lblGMAction");
            Label lblDGMAction = (Label)row.Cells[4].FindControl("lblDGMAction");

            //Label lblNoGeneralMember = (Label)row.Cells[1].FindControl("lblNoGeneralMember");
            if (lblGMAction.Text == "Approved")
            {
                lblGMAction.Attributes.Add("class", "fa fa-check");
                lblGMAction.Attributes.CssStyle.Add("color", "green");
            }
            else if (lblGMAction.Text == "Rejected")
            {
                lblGMAction.Attributes.Add("class", "fa fa-times");
                lblGMAction.Attributes.CssStyle.Add("color", "red");
            }
            else if (lblGMAction.Text == "Not Taken Action")
            {
                lblGMAction.Attributes.Add("class", "fa fa-eye");
                lblGMAction.Attributes.CssStyle.Add("color", "blue");

            }

            if (lblDGMAction.Text == "Approved")
            {
                lblDGMAction.Attributes.Add("class", "fa fa-check");
                lblDGMAction.Attributes.CssStyle.Add("color", "green");
            }
            else if (lblDGMAction.Text == "Rejected")
            {
                lblDGMAction.Attributes.Add("class", "fa fa-times");
                lblDGMAction.Attributes.CssStyle.Add("color", "red");
            }
            else if (lblDGMAction.Text == "Not Taken Action")
            {
                lblDGMAction.Attributes.Add("class", "fa fa-eye");
                lblDGMAction.Attributes.CssStyle.Add("color", "blue");

            }
            // HiddenField hdnvchactiontobetakenby = (HiddenField)e.Row.FindControl("hdnintactiontobetakenby");
            //LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");
            //System.Web.UI.HtmlControls.HtmlAnchor anchRemark = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchRemark");
            //LinkButton linkAssignContract = (LinkButton)e.Row.FindControl("linkAssignContract");

            //string[] authrities = hdnAuthorityId.Value.Split('/');


            //MD Loging
            if (Session["DesigID"].ToString() == "3")
            {
                if (lblDGMAction.Text == "Rejected" || lblGMAction.Text == "Rejected")
                {
                    e.Row.Cells[11].Text = "";
                }
                if (lblDGMAction.Text == "Approved")
                {
                    if (lblGMAction.Text == "Approved")
                    {
                        e.Row.Cells[11].Text = "";
                    }
                }
                if (lblDGMAction.Text != "Approved")
                {
                    e.Row.Cells[11].Text = "";
                }
            }
            if (Session["DesigID"].ToString() == "4")
            {
                if (lblDGMAction.Text== "Approved")
                {
                    e.Row.Cells[11].Text = "";
                }
                if (lblDGMAction.Text == "Rejected")
                {
                    e.Row.Cells[11].Text = "";
                }
                if (lblGMAction.Text == "Approved" || lblGMAction.Text == "Rejected")
                {
                    e.Row.Cells[11].Text = "";
                }
            }
            if (Session["DesigID"].ToString() == "2")
            {
                if (lblDGMAction.Text !="Approved" )
                {
                    e.Row.Cells[12].Text = "";
                }
                if (lblGMAction.Text !="Approved")
                {
                    e.Row.Cells[12].Text = "";
                }
                if(e.Row.Cells[8].Text == "Approved")
                {
                    e.Row.Cells[12].Text = "";
                }
            }

            //  e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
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

    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric(txtAppNo, " Enter Application No") == "PASS")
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
        string[] commandname = Edit.CommandName.Split(',');
        string url = "../Registration/RegistrationAction.aspx?RegId=" + Server.UrlEncode(commandname[0].ToString()) + "&AppNo=" + Server.UrlEncode(commandname[1].ToString()) + "&AppFee=" + Server.UrlEncode(commandname[2].ToString()) + "&MobileNo=" + Server.UrlEncode(commandname[3].ToString()) + "&EmailId=" + Server.UrlEncode(commandname[4].ToString()) + "&AppFor=" + Server.UrlEncode(commandname[5].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    protected void Action_D_GMClick(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");
        string[] commandname = Edit.CommandName.Split(',');
        string url = "../Registration/TakeAction.aspx?RegId=" + Server.UrlEncode(commandname[0].ToString()) + "&AppNo=" + Server.UrlEncode(commandname[1].ToString()) + "&AppFee=" + Server.UrlEncode(commandname[2].ToString()) + "&MobileNo=" + Server.UrlEncode(commandname[3].ToString()) + "&EmailId=" + Server.UrlEncode(commandname[4].ToString()) + "&AppFor=" + Server.UrlEncode(commandname[5].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);
    }
    protected void Assign_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("linkAssignContract");
        string[] commandname = Edit.CommandName.Split(',');
        string url = "AssignContractToHotelAffiliation.aspx?intpropertyid=" + Server.UrlEncode(commandname[0].ToString()) + "&vchapplicationno=" + Server.UrlEncode(commandname[1].ToString()) + "&intaffilid=" + Server.UrlEncode(commandname[2].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }

    protected void grdHotelAffl_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            
            //((DataControlField)grdHotelAffl.Columns
            //   .Cast<DataControlField>()
            //   .Where(fld => fld.HeaderText == "Action")
            //   .SingleOrDefault()).Visible = false;
        }
    }
}