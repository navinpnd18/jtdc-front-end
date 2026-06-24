#region Page Info
//**********************************************************************************************
// File Name             : ViewFerifictnToDirector.aspx.cs
// Description           : This page display Verification report to Director JTDC
// Created by            :  Subhashree Chinaray
// Created on            :  30/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion--%>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Globalization;
public partial class OnlneAflsnApval_ViewVerifictnToDirector : System.Web.UI.Page
{
    #region MemberVariable
    AgencyRegistration objAgent = new AgencyRegistration();
    List<AgencyRegistration> list = new List<AgencyRegistration>();
    string message, strresult = string.Empty;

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



    #region Member Function
    protected void FillGridView(int pageIndex, int PageSize)
    {
        objAgent.Action = "VVR";
        if (ddlsize.SelectedValue != "10")
        {
            objAgent.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objAgent.PageSize = 10;
        }
        objAgent.PageNo = pageIndex;

        objAgent.vchAgencyRegNo = txtRegdNo.Text;
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgencyRegistration(objAgent);
        }
        grdHotelAffl.DataSource = list;
        grdHotelAffl.DataBind();

        if (grdHotelAffl.Rows.Count > 0)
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
    #endregion

    #region GridViewEvent
    protected void grdHotelAffl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnApprove = (HiddenField)e.Row.FindControl("hdnApprove");
            LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");
            Label lblSts = (Label)e.Row.FindControl("lblSts");
            System.Web.UI.HtmlControls.HtmlAnchor AnchViewCert = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("AnchViewCert");
            //HiddenField hdnAuthorityId = (HiddenField)e.Row.FindControl("hdnAuthorityId");
            //System.Web.UI.HtmlControls.HtmlAnchor anchRemark = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchRemark");
            //LinkButton linkAssignContract = (LinkButton)e.Row.FindControl("linkAssignContract");

            //string[] authrities = hdnAuthorityId.Value.Split('/');

           
            if (Session["DesigID"].ToString() == "11")
            {
                if (hdnApprove.Value == "1")
                {
                  
                    anchAction.Visible = false;
                   
                }
                else if (hdnApprove.Value == "2")
                {
                   
                    anchAction.Visible = false;
                  
                }
                else
                {
                  
                    anchAction.Visible = true;
                }
            }
            else
            {
                anchAction.Visible = false;

            }

            if (hdnApprove.Value == "1")
            {
                lblSts.Text = "Approved";

                AnchViewCert.Visible = true;

            }
            else if (hdnApprove.Value == "2")
            {
                lblSts.Text = "Rejected";

                AnchViewCert.Visible = false;
            }
            else
            {
                lblSts.Text = "";

                AnchViewCert.Visible = false;
            }

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }

    }

    #endregion

    #region ClickEvent
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridView(pageIndex, pageSize);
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
        FillGridView(pageIndex, pageSize);
    }
    #endregion


}