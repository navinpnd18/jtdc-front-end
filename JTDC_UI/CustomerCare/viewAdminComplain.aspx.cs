#region Page Info
//**********************************************************************************************
// File Name             : viewAdminComplain.aspx
// Description           : This page displays complaints and its detail view
// Created by            :  Subhashree Chinaray
// Created on            :  01/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_CC_ManageComplaint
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


public partial class viewAdminComplain : System.Web.UI.Page
{
    ComplaintE objCom = new ComplaintE();
    List<ComplaintE> list = new List<ComplaintE>();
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

            FillDDStatus(); //-------------------------FillDropDown Status
            FillDDComplaintCategory(); //-------------------------FillDropDown ComplaintCategory
            FillGridView(pageIndex, pageSize);
            txtRegddt.Attributes.Add("readonly","true");
        }
    }

    protected void FillGridView(int pageIndex, int PageSize)
    {
        objCom.Action = "V";
        objCom.TokenId = txtTokenId.Text.Trim().ToString();
        objCom.StatusId = Convert.ToInt32(ddlStatus.SelectedValue);
        objCom.ComplaintCategoryId = Convert.ToInt32(ddlCompCateg.SelectedValue);
        objCom.ComplaintDt = txtRegddt.Text;

        if (ddlsize.SelectedValue != "10")
        {
            objCom.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objCom.PageSize = 10;
        }
        objCom.PageNo = pageIndex;



        using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
        {
            list = proxy.GetComplaintList(objCom);
        }
        grdAdminComplaint.DataSource = list;
        grdAdminComplaint.DataBind();

        if (grdAdminComplaint.Rows.Count > 0)
        {
            // btnDelete.Visible = true;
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

    protected void Action_Click(object sender, EventArgs e)
        {
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

            string url = "viewAdminComplaintPopup.aspx?ComId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
            Response.Redirect(url);

        }
    protected void grdAdminComplaint_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        List<ComplainStatus> lstComStatus;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnComId = (HiddenField)e.Row.FindControl("hdnComId");//----------------------------- Get Complaint Id 
            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                objCom.Action = "EU";
                objCom.ComplaintId = Convert.ToInt32(hdnComId.Value);
                lstComStatus = proxy.GetComplaintStatusFromComplaintId(objCom);
            }


            foreach (var item in lstComStatus)
            {
                //System.Web.UI.HtmlControls.HtmlAnchor anchAction = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchAction");
                LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");
                Label lblActionTobetakenBy = (Label)e.Row.FindControl("lblActionTobetakenBy");
                Label lblActiontakenBy = (Label)e.Row.FindControl("lblActiontakenBy");
                // --------------------------------------------------------------Action Visible true false on DesigID

                if (item.ActionToBeTakenBy == Convert.ToInt32(Session["UserId"].ToString()))
                {

                    anchAction.Visible = true;
                }
                else
                {
                    anchAction.Visible = false;
                }


                ///----------------------------------------------------------------According to Status Action taken by---------------------------------------------
                if (e.Row.Cells[5].Text == "DISCARD")
                {
                    lblActiontakenBy.Text = item.ActionTakenBy;
                    anchAction.Visible = false;
                }
                else if (e.Row.Cells[5].Text == "RESOLVED")
                {
                    lblActiontakenBy.Text = item.ActionTakenBy;
                    anchAction.Visible = false;
                }
                else if (e.Row.Cells[5].Text == "FORWARD")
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
                    lblActionTobetakenBy.Text = item.ActionToBeTakenByNm == "0" ? "" : item.ActionToBeTakenByNm;

                }


            }
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Number(txtTokenId, "Enter Token No.") == "PASS")
        {
            FillGridView(pageIndex, pageSize);
        }
        else
        {
            txtTokenId.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Number(txtTokenId, "Enter Token No.") + "');", true);
        }
    }
    protected void FillDDStatus()
    {
        List<ComplaintE> list = new List<ComplaintE>();

        using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
        {
            objCom.Action = "ST";
            list = proxy.GetComplaintList(objCom);
        }
        ddlStatus.DataSource = list;
        ddlStatus.DataValueField = "StatusId";
        ddlStatus.DataTextField = "StatusName";
        ddlStatus.DataBind();
        ddlStatus.Items.Insert(0, new ListItem("--Select--", "0"));
    }


    protected void FillDDComplaintCategory()
    {
        List<ComplaintE> list = new List<ComplaintE>();

        using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
        {
            objCom.Action = "CC";
            list = proxy.GetComplaintList(objCom);
        }
        ddlCompCateg.DataSource = list;
        ddlCompCateg.DataValueField = "ComplaintCategoryId";
        ddlCompCateg.DataTextField = "ComplaintCategoryName";
        ddlCompCateg.DataBind();
        ddlCompCateg.Items.Insert(0, new ListItem("--Select--", "0"));
    }


    private void ClearAll()
    {
        txtTokenId.Text = string.Empty;

        ddlStatus.SelectedIndex = 0;
        ddlCompCateg.SelectedIndex = 0;
        txtRegddt.Text = string.Empty;
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearAll();
    }

    protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTokenId.Text = string.Empty;
    }

    protected void ddlCompCateg_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTokenId.Text = string.Empty;
    }

    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTokenId.Text = string.Empty;
    }

    protected void txtRegddt_TextChanged(object sender, EventArgs e)
    {
        txtTokenId.Text = string.Empty;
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

    protected void ddlsize_SelectedIndexChanged1(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
    }




}
