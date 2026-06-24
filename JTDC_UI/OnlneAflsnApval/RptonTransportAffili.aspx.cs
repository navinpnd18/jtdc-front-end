#region Page Info
//**********************************************************************************************
// File Name             : RptonTransportAffili.aspx
// Description           : This page display detail of Transport Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  04/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_TRANSPORT_AFFILIATION_DETAILS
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
    public partial class RptonTransportAffili : System.Web.UI.Page
    {
        #region MemberVariable
        TransportAffiliationE objAffl = new TransportAffiliationE();
        List<TransportAffiliationE> list = new List<TransportAffiliationE>();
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
            txtfromdt.Attributes.Add("readonly", "true");
            txtodt.Attributes.Add("readonly","true");
            
        }

        #endregion


        #region Paging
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
        #endregion


        #region MemberFunction
        protected void FillGridView(int pageIndex, int PageSize)
        {
            objAffl.Action = "RPTT";
            if (ddlsize.SelectedValue != "10")
            {
                objAffl.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objAffl.PageSize = 10;
            }
            objAffl.PageNo = pageIndex;
            objAffl.vchApplicationNo = txtAppNo.Text;
            if (rdoPayment.SelectedValue != "")
            {
                objAffl.intPaymentSts = Convert.ToInt32(rdoPayment.SelectedValue);
            }
            if (rdoApplication.SelectedValue != "")
            {
                objAffl.intApprovalSts = Convert.ToInt32(rdoApplication.SelectedValue);
            }
            objAffl.dtmcontractstarteddt = txtfromdt.Text;
            objAffl.dtmcontractendeddt = txtodt.Text;
            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetTransportAffiliation(objAffl);
            }
            grdTransportAffl.DataSource = list;
            grdTransportAffl.DataBind();

            if (grdTransportAffl.Rows.Count > 0)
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


        #region PageEvent

        protected void grdTransportAffl_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                HiddenField hdnintactiontobetakenby = (HiddenField)e.Row.FindControl("hdnintactiontobetakenby");
                LinkButton anchAction = (LinkButton)e.Row.FindControl("anchAction");
                if (e.Row.Cells[4].Text == "0")
                {
                    e.Row.Cells[4].Text = "Approved";

                }
                else if (e.Row.Cells[4].Text == "10")
                {
                    e.Row.Cells[4].Text = "Rejected";
                }
              
                else
                {
                    e.Row.Cells[5].Text = "Inprogress";
                }
                if (e.Row.Cells[7].Text == "1")
                {
                    e.Row.Cells[7].Text = "Paid";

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

        #endregion
    }
