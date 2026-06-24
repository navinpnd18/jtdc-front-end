#region Page Info
//**********************************************************************************************
// File Name             : viewGenerateCertifAgentAffili.aspx.cs
// Description           : This page is used to display generated certificate and upload signed copy
// Created by            :  Subhashree Chinaray
// Created on            :  16/08/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_AGENT_AFFILIATION_DETAILS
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
public partial class OnlneAflsnApval_viewGenerateCertifAgentAffili : System.Web.UI.Page
{
    #region MemberVariable
    public string Downloadurl = string.Empty;
    AgentAffiliationE objAffl = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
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

    protected void FillGridView(int pageIndex, int PageSize)
    {
        objAffl.Action = "AGGS";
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
            list = proxy.GetAgentAffiliation(objAffl);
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

    /// <summary>
    /// To handle record size click event
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
    }

    /// <summary>
    /// To apply Paging to GridView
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





    protected void grdAgentAffl_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hdnAuthorityId = (HiddenField)e.Row.FindControl("hdnAuthorityId");
            System.Web.UI.HtmlControls.HtmlAnchor anchuploadCertif = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchuploadCertif");
            System.Web.UI.HtmlControls.HtmlAnchor anchGenCerf = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchGenCerf");
           // System.Web.UI.HtmlControls.HtmlAnchor anchSignedCerf = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchSignedCerf");
            HiddenField hdnSignedCertfName = (HiddenField)e.Row.FindControl("hdnSignedCertf");
            LinkButton  DownloadLnk = (LinkButton)e.Row.FindControl("DownloadLnk");
            HiddenField hdnVerify = (HiddenField)e.Row.FindControl("hdnVerify");
            HiddenField hdnGenerateSts = (HiddenField)e.Row.FindControl("hdnGenerateSts");
            HiddenField hdnSignedertfSts = (HiddenField)e.Row.FindControl("hdnSignedertfSts");
            string[] authrities = hdnAuthorityId.Value.Split('/');


            ////MD/Account Officer can verify ,assign contract and generate certificate
            //if (Session["DesigID"].ToString() == "2")
            //{

                if (hdnGenerateSts.Value == "1")
                {
                    anchGenCerf.Visible = true;

                    if (hdnSignedertfSts.Value == "0")
                    {
                        anchuploadCertif.Visible = true;
                        DownloadLnk.Visible = false;
                    }
                    else
                    {
                        anchuploadCertif.Visible = false;
                        if (hdnSignedCertfName.Value != string.Empty)
                        {
                            DownloadLnk.Visible = true;
                        }
                        else
                        {
                            DownloadLnk.Visible = false;
                        }
                    }

                }
                else
                {
                    anchGenCerf.Visible = false;
                    anchuploadCertif.Visible = false;
                    DownloadLnk.Visible = false;
                }

            //}
            //else
            //{
                
            //    anchGenCerf.Visible = false;
            //    anchuploadCertif.Visible = false;
            //    DownloadLnk.Visible = false;
            //}

            //Approve status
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

            //Payment status
            if (e.Row.Cells[6].Text == "1")
            {
                e.Row.Cells[6].Text = "Paid";
            }
            else if (e.Row.Cells[6].Text == "2")
            {
                e.Row.Cells[6].Text = "Fail";
            }
            else if (e.Row.Cells[6].Text == "0")
            {
                e.Row.Cells[6].Text = "Pending";
            }

            //Verify status
            if (e.Row.Cells[7].Text == "1")
            {
                e.Row.Cells[7].Text = "Verified";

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

    protected void DownloadLnk_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR; 
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
        HiddenField hdnSignedCertf = (HiddenField)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("hdnSignedCertf");
        if (hdnSignedCertf.Value != "")
        {
           
            //anchView.InnerHtml = hdnFilePath.Value;
            DownloadLnk.Text = "Download Link";
            //anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
            Downloadurl = "../Download.ashx?fid=" + hdnSignedCertf.Value + "&fnm=Affiliation&GUIDSTR=" + GUIDSTR;
            //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        }
        else
        {
            DownloadLnk.Visible = false;
        }
        //Downloadurl = "../Download.ashx?fid=" + hdnSignedCertf.Value + "&fnm=Affiliation&GUIDSTR=" + GUIDSTR;
        ////anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);
    }
}