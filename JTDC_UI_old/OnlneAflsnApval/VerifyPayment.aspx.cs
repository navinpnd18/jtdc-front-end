#region Page Info
//**********************************************************************************************
// File Name             : VerifyPayment.aspx.cs
// Description           : This page is use to display success and failed payment records
// Created by            : Subhashree Chinaray
// Created on            : 18/08/2017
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
using HotelAffiliationSVC;
using System.Globalization;
public partial class OnlneAflsnApval_VerifyPayment : System.Web.UI.Page
{
    #region MemberVariable
    AgentAffiliationE objAffl = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string strresult = string.Empty;
    string message = string.Empty;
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

    protected void FillGridView(int pageIndex, int PageSize)
    {
        objAffl.Action = "APS";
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
        objAffl.vchPaymentSts =Convert.ToInt32(rdoPaySts.SelectedValue);
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgentAffiliationPaymentDtl(objAffl);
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


    protected void grdAgentAffl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            //HiddenField hdnvchactiontobetakenby = (HiddenField)e.Row.FindControl("hdnintactiontobetakenby");
            LinkButton lnkReactivePay = (LinkButton)e.Row.FindControl("anchReactivePay");
            HiddenField hdnAuthorityId = (HiddenField)e.Row.FindControl("hdnAuthorityId");
            System.Web.UI.HtmlControls.HtmlAnchor anchUpdatePayInfo = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchUpdatePayInfo");
            //System.Web.UI.HtmlControls.HtmlAnchor anchGenCerf = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchGenCerf");
            HiddenField hdnPaySts = (HiddenField)e.Row.FindControl("hdnPaySts");
            //HiddenField hdnGenerateSts = (HiddenField)e.Row.FindControl("hdnGenerateSts");
            //LinkButton linkAssignContract = (LinkButton)e.Row.FindControl("linkAssignContract");
            string[] authrities = hdnAuthorityId.Value.Split('/');


            if (e.Row.Cells[4].Text == "0")
            {
                e.Row.Cells[4].Text = "Approved";

            }
            else if (e.Row.Cells[4].Text == "10")
            {
                e.Row.Cells[4].Text = "Rejected";
            }
            else if (e.Row.Cells[4].Text == "1")
            {
                e.Row.Cells[4].Text = "Pending";
            }
            else
            {
                e.Row.Cells[4].Text = "Inprogress";
            }

            //Payment Sts
            if (e.Row.Cells[6].Text == "1")
            {
                e.Row.Cells[6].Text = "Paid";
                lnkReactivePay.Visible = false;
                anchUpdatePayInfo.Visible = false;
            }
            else if (e.Row.Cells[6].Text == "2")
            {
                e.Row.Cells[6].Text = "Fail";
                lnkReactivePay.Visible = true;
                anchUpdatePayInfo.Visible = true;
            }
            else if (e.Row.Cells[6].Text == "0")
            {
                e.Row.Cells[6].Text = "Pending";
                lnkReactivePay.Visible = false;
                anchUpdatePayInfo.Visible = false;
            }
           

            if (e.Row.Cells[3].Text == "01 Jan 0001")
            {
                e.Row.Cells[3].Text = "-";
            }


            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }

    }


    protected void Action_Click(object sender, EventArgs e)
    {
        AgentAffiliationE objAgent = new AgentAffiliationE();
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchReactivePay");
        string commandname = Edit.CommandName;
        try
        {
           
            objAgent.Action = "RP";
            objAgent.intaffilId = Convert.ToInt32(commandname);
                
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {

                    strresult = proxy.ManageAgentAffiliation(objAgent);
                }
            
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
            FillGridView(pageIndex, pageSize);

        }

        catch (Exception ex) { throw ex; }
        finally { objAgent = null; }

    }
}