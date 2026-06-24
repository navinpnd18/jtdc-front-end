#region Page Info
//**********************************************************************************************
// File Name             : takeactionAdminRTI.aspx
// Description           : This page displays applied RTI and gives take action option
// Created by            :  Subhashree Chinaray
// Created on            :  01/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Function Name          : 
// Procedures Used       :  USP_JTDC_CC_ManageRTI
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.Globalization;


public partial class takeactionAdminRTI : System.Web.UI.Page
{

    RTIE objRTI = new RTIE();
    List<RTIE> list = new List<RTIE>();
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
        var a = Session["UserId"];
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
        objRTI.Action = "V";
        objRTI.TokenId = txtTokenNo.Text.Trim().ToString();
        if (!string.IsNullOrEmpty(Session["DesigID"].ToString()))
        {
            objRTI.DesigId = Convert.ToInt32(Session["DesigID"]);
        }

        //if (Session["UserId"].ToString() == "23")
        //{
        //    //----------Department director-----------------
        //    objRTI.intPIOType = 2;

        //}

        //else
        //{
        //    //---------------------JTDC User (DGM,GM)-------------------
        //    objRTI.intPIOType = 1;
        //}


        if (ddlsize.SelectedValue != "10")
        {
            objRTI.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objRTI.PageSize = 10;
        }
        objRTI.PageNo = pageIndex;

        using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
        {
            list = proxy.GetRTIList(objRTI);
        }
        grdAdminRTI.DataSource = list;
        grdAdminRTI.DataBind();

        if (grdAdminRTI.Rows.Count > 0)
        {
            //btnDelete.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
        }
        else
        {
            // btnDelete.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }

    }


    List<RTIStatus> lstRTIStatus;
    protected void grdAdminRTI_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnRTIID = (HiddenField)e.Row.FindControl("hdnRTIId");

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                objRTI.Action = "EU";
                objRTI.RTIId = Convert.ToInt32(hdnRTIID.Value);
                lstRTIStatus = proxy.GetRTIIUserId(objRTI);
            }

            foreach (var item in lstRTIStatus)
            {
                // System.Web.UI.HtmlControls.HtmlAnchor anchAction = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchAction");
                LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");

                Label lblActionTobetakenBy = (Label)e.Row.FindControl("lblActionTobetakenBy");
                Label lblActiontakenBy = (Label)e.Row.FindControl("lblActiontakenBy");
                HiddenField hdnLevelId = (HiddenField)e.Row.FindControl("hdnLevelId");
                HiddenField hdnDesigId = (HiddenField)e.Row.FindControl("hdnDesigId");
                HiddenField hdnApprovalSts = (HiddenField)e.Row.FindControl("hdnApprovalSts");


                // --------------------------------------------------------------Action Visible true false on UserId

                if (item.ActionToBeTakenBy == Convert.ToInt32(Session["UserId"].ToString()))
                {

                    anchAction.Visible = true;
                }
                else
                {
                    anchAction.Visible = false;
                }


                ///----------------------------------------------------------------According to Status Action takeb by---------------------------------------------
                if (e.Row.Cells[6].Text == "DISCARD")
                {
                    lblActiontakenBy.Text = item.ActionTakenBy;
                    anchAction.Visible = false;
                }
                else if (e.Row.Cells[6].Text == "RESOLVED")
                {
                    lblActiontakenBy.Text = item.ActionTakenBy;
                    anchAction.Visible = false;
                }
                else if (e.Row.Cells[6].Text == "FORWARD")
                {
                    lblActionTobetakenBy.Text = Convert.ToString(item.ActionToBeTakenByNm);
                    lblActiontakenBy.Text = item.ActionTakenBy;
                    if (item.ActionToBeTakenBy == Convert.ToInt32(Session["UserId"].ToString()))
                    {

                        anchAction.Visible = true;
                    }
                    else
                    {
                        anchAction.Visible = false;
                    }
                }
                else
                {
                    lblActionTobetakenBy.Text = item.ActionToBeTakenByNm;

                }


            }


            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Number(txtTokenNo, "Enter Token No") == "PASS")
        {
            FillGridView(pageIndex, pageSize);
        }
        else
        {
            txtTokenNo.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Number(txtTokenNo, "Enter Token No") + "');", true);
        }

    }
    protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

        string url = "RTItakeactionPopUp.aspx?RTIId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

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







}
