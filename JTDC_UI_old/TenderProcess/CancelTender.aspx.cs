#region Page Info
//**********************************************************************************************
// File Name             : CancelTender.aspx.cs
// Description           : Add  Upload Document Details
// Created by            : Rakesh Rana
// Created on            : 04-Feb-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_UPLDDOC
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using CommonService;
using TenderProcess;


    public partial class CancelTender : System.Web.UI.Page
    {
        #region Member Variables
        Tender objTender = new Tender();
        List<Tender> list = new List<Tender>();
        string strRetVal = "";
        private int pageSize = 10;
        private int pageIndex = 1;
        #endregion
        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }
        protected void FillGrid(int pageIndex, int PageSize)
        {
            objTender.Action = "V";
            objTender.BidType = Convert.ToInt32(ddSelectTemplate.SelectedValue);
            objTender.PageNo = pageIndex;
            objTender.PageSize = int.Parse(ddlsize.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                list = proxy.ViewCancelledTender(objTender);
            }
            grdTender.DataSource = list;
            grdTender.DataBind();
            if (grdTender.Rows.Count > 0)
            {
                ShowGirdCol();
                chkList.Visible = true;
                divPagingShow.Visible = true;
                //btnDelete.Visible = true;
                uclPager.Visible = true;
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
            }
            else
            {
                uclPager.Visible = false;
                chkList.Visible = false;
                divPagingShow.Visible = false;
                //btnDelete.Visible = false;
            }

        }
        private void ShowGirdCol()
        {
            if (chkList.Items[0].Selected == true)
                grdTender.Columns[6].Visible = true;
            else
                grdTender.Columns[6].Visible = false;

            if (chkList.Items[1].Selected == true)
                grdTender.Columns[7].Visible = true;
            else
                grdTender.Columns[7].Visible = false;

            if (chkList.Items[2].Selected == true)
                grdTender.Columns[8].Visible = true;
            else
                grdTender.Columns[8].Visible = false;

            if (chkList.Items[3].Selected == true)
                grdTender.Columns[9].Visible = true;
            else
                grdTender.Columns[9].Visible = false;

            if (chkList.Items[4].Selected == true)
                grdTender.Columns[10].Visible = true;
            else
                grdTender.Columns[10].Visible = false;
        }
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
        private void TenderDetails(int TenderId)
        {
            try
            {
                objTender = new Tender();
                list = new List<Tender>();
                objTender.Action = "V";
                objTender.BidType = 1;
                objTender.TenderId = TenderId;
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    list = proxy.ViewTender(objTender);
                }
                if (list.Count > 0)
                {
                    txtTenderNo.Text = list[0].TenderNo;
                    txtTenderDate.Text = list[0].TenderCreationDate;
                    txtWorkNo.Text = list[0].WorkNo;
                    lblTYpe.Text = list[0].Procurement.ToString();
                    txtNoofStages.Text = list[0].NoofStage.ToString();
                    lblDocCat.Text = list[0].DocCategory.ToString();
                    txtTenderCalledFor.Text = list[0].TenderCalledFor.ToString();
                    txtMobileNo.Text = list[0].MobileNo.Trim();
                    txtEmailId.Text = list[0].EmailId.Trim();
                    txtPhoneNo.Text = list[0].PhoneNo.Trim();
                    txtEstimatedCost.Text = list[0].EstimatedCost.ToString();
                    txtEMD.Text = list[0].EMD.ToString();
                    txtCostofBOQ.Text = list[0].CostofBOQ.ToString();
                    txtServiceCharge.Text = list[0].ServiceCharge.ToString();
                    lblRegion.Text = list[0].RegionName.ToString();
                    lblCOT.Text = list[0].COTDesc.ToString();
                    lblMultipleSubmission.Text = list[0].MulSubmission.ToString();
                    lblGenDoc.Text = list[0].GenDocReq.ToString();
                    txtDescWork.Text = list[0].WorkDec.ToString();
                    txtRemarks.Text = list[0].Remarks.ToString();
                    txtTenderReq.Text = list[0].TenderRequstFrom.ToString();
                    txtTenderReqTo.Text = list[0].TenderRequestTo.ToString();
                    txtTenderReqTimeFr.Text = list[0].RequestTimeFrom.ToString();
                    txtTenderReqTimeTo.Text = list[0].RequestTimeTo.ToString();
                    txtBOQCreationDate.Text = list[0].BOQCreation.ToString();
                    txtBOQCreationTime.Text = list[0].BOQTime.ToString();
                    txtBidDate.Text = list[0].BidClar.ToString();
                    txtBidTime.Text = list[0].BidClarTime.ToString();
                    txtTenderClosingDate.Text = list[0].TenderCreationDate.ToString();
                    txtTenderClosingTime.Text = list[0].TenderClosingTime.ToString();
                    txtCostBidDate.Text = list[0].CostBidOpen.ToString();
                    txtCostBidTime.Text = list[0].CostBidOpenTime.ToString();
                }

            }
            catch (Exception ex)
            { }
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
            pageIndex = uclPager.CurrentClickedIndex;
            FillGrid(pageIndex, pageSize);
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ApplyPaging();
                FillGrid(pageIndex, pageSize);
            }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGrid(pageIndex, pageSize);
        }

        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGrid(pageIndex, pageSize);
        }
        protected void lbtnD_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            TenderDetails(int.Parse(grdTender.DataKeys[row.RowIndex].Values[0].ToString()));
            popup.Show();
        }
        #region CheckBox List Event
        protected void chkList_SelectedIndexChanged(object sender, EventArgs e)
        {

            ShowGirdCol();
            //((UpdatePanel)mainContent.FindControl("UpdatePanel1")).Update();
        }
        #endregion
    }
