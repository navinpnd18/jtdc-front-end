#region Page Info
//**********************************************************************************************
// File Name             : viewAplcsnStusAgnt.aspx
// Description           : This page display detail of Agent Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  26/02/2016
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


    public partial class viewAplcsnStusAgnt : System.Web.UI.Page
    {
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
            objAffl.Action = "AGS";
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



        protected void grdAgentAffl_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                HiddenField hdnvchactiontobetakenby = (HiddenField)e.Row.FindControl("hdnintactiontobetakenby");
                LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");
                HiddenField hdnAuthorityId = (HiddenField)e.Row.FindControl("hdnAuthorityId");
                System.Web.UI.HtmlControls.HtmlAnchor anchRemark = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl ("anchRemark");
                //System.Web.UI.HtmlControls.HtmlAnchor anchGenCerf = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchGenCerf");
                HiddenField hdnVerify = (HiddenField)e.Row.FindControl("hdnVerify");
                HiddenField hdnGenerateSts = (HiddenField)e.Row.FindControl("hdnGenerateSts");
                //LinkButton linkAssignContract = (LinkButton)e.Row.FindControl("linkAssignContract");
                HiddenField hdnPermission = (HiddenField)e.Row.FindControl("hdnPermission");
                string[] authrities = hdnAuthorityId.Value.Split('/');


                //MD Loging
                //if (Session["DesigID"].ToString() == "2")
                //{

                //    if (e.Row.Cells[7].Text == "1")
                //    {

                //        linkAssignContract.Visible = true;
                //    }
                //    else
                //    {
                //        linkAssignContract.Visible = false;

                //    }

                //    if (hdnGenerateSts.Value == "1")
                //    {
                //        anchGenCerf.Visible = true;
                //    }
                //    else
                //    {
                //        anchGenCerf.Visible = false;
                //    }

                //}
                //else
                //{
                //    linkAssignContract.Visible = false;
                //    anchGenCerf.Visible = false;
                //}


                if (authrities.Contains(Session["DesigID"].ToString()))
                {
                    anchRemark.Visible = true;
                }
                else
                {
                    anchRemark.Visible = false;
                }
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
                if (hdnvchactiontobetakenby.Value == Session["DesigID"].ToString() && hdnPermission.Value=="0")
                {
                    if (e.Row.Cells[5].Text == "10")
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

                if (e.Row.Cells[3].Text == "01 Jan 0001")
                {
                    e.Row.Cells[3].Text = "-";
                }


                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }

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

        protected void Action_Click(object sender, EventArgs e)
        {
            
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");
            string[] commandname = Edit.CommandName.Split(',');
            string url = "AgentAffiliationAction.aspx?intpropertyid=" + Server.UrlEncode(commandname[0].ToString()) + "&intNoofApproval=" + Server.UrlEncode(commandname[1].ToString()) + "&intaffilid=" + Server.UrlEncode(commandname[2].ToString()) + "&intlevelid=" + Server.UrlEncode(commandname[3].ToString()) + "&vchapplicationno=" + Server.UrlEncode(commandname[4].ToString()) + "&vchApprovests=" + Server.UrlEncode(commandname[5].ToString()) + "&strtdt=" + Server.UrlEncode(commandname[6].ToString()) + "&enddt=" + Server.UrlEncode(commandname[7].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
            Response.Redirect(url);

        }
        protected void Assign_Click(object sender, EventArgs e)
        {

            
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("linkAssignContract");
            string[] commandname = Edit.CommandName.Split(',');
            string url = "AssignContractToAgentAffiliation.aspx?intpropertyid=" + Server.UrlEncode(commandname[0].ToString()) + "&vchapplicationno=" + Server.UrlEncode(commandname[1].ToString()) + "&intaffilid=" + Server.UrlEncode(commandname[2].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
            Response.Redirect(url);

        }
       
	}
