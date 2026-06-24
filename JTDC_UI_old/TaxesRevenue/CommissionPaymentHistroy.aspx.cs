#region Page Info
//**********************************************************************************************
// File Name             : CommissionPaymentHistroy.aspx.cs
// Description           : View Commission Payment details 
// Created by            : Gaytri Prasad Das
// Created on            : 31-Mar-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_TR_MANAGE_COMMISSION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using TaxRevenue;
    public partial class CommissionPaymentHistroy : System.Web.UI.Page
    {
        #region "Declaration"
        string message = string.Empty;
        private int pageSize = 10;
        private int pageIndex = 1;
        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (CommonHelper.GetPostBackControlId(this, "ddlAuthorityType,ddlAuthority"))
                {

                    if (grdInvoiceDtls.Rows.Count > 0)
                    {
                        uclPager.AddPageLinks(tableDataCount, Convert.ToInt32(ddlsize.SelectedValue), pageIndex);
                    }
                }
                else
                {
                    ApplyPaging();
                }
                if (!IsPostBack)
                {
                    FillAuthorityType();
                    lblShowText.Text = "Please Select a Authority Type & Authority to view paymant History Details ";
                    divViewInvoiceDtls.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('" + ex.Message.ToString() + "');", true);
            }
        }
        #endregion
        #region "Fill AuthorityTypeDropDown List"
        protected void FillAuthorityType()
        {
            try
            {
                CommonHelper.PopulateList("CE", ddlAuthorityType);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region "Authority Type DropDown Selected Index Changed Event"
        protected void ddlAuthorityType_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlAuthorityType.SelectedValue);
                CommonHelper.PopulateList("CA", ddlAuthority, objFillLst);
                if (ddlAuthorityType.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(ddlAuthorityType, this.GetType(), "Myalert", "alert('Please select Authority Type ');", true);
                    ddlAuthorityType.Focus();
                }
                lblShowText.Visible = true;
                //divViewInvoiceDtls.Visible = false;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFillLst = null;
            }
        }
        #endregion
        #region "Authority DropDown Selected Index Changed Event"
        protected void ddlAuthority_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlAuthority.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(ddlAuthority, this.GetType(), "Myalert", "alert('Please select Authority');", true);
                    ddlAuthority.Focus();
                    lblShowText.Visible = true;
                    divViewInvoiceDtls.Visible = false;
                }
                else
                {
                    lblShowText.Visible = false;
                    divViewInvoiceDtls.Visible = true;
                    FillGridview(pageIndex, pageSize);
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region "Fill GridView"
        protected void FillGridview(int pageIndex, int PageSize)
        {
            List<ConfigCommission> objLst = new List<ConfigCommission>();
            ConfigCommission objConfigComs = new ConfigCommission();
            try
            {
                objConfigComs.Action = "PH";
                objConfigComs.CommissionEntityTypeId = Convert.ToInt32(ddlAuthorityType.SelectedValue);
                objConfigComs.CommissionEntityId = Convert.ToInt32(ddlAuthority.SelectedValue);
                if (ddlsize.SelectedValue != "10")
                {
                    objConfigComs.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    objConfigComs.PageSize = 10;
                }
                objConfigComs.PageNo = pageIndex;
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    objLst = proxy.ViewComisonPymntDtls(objConfigComs);
                }
                grdInvoiceDtls.DataSource = objLst;
                grdInvoiceDtls.DataBind();

                if (grdInvoiceDtls.Rows.Count > 0)
                {
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(objLst[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objLst[0].TotalCount));
                    ViewState["PAGE.SIZE"] = objLst[0].TotalCount;

                }
                else
                {
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objConfigComs = null;
                objLst = null;
            }
        }
        #endregion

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
            pageIndex = uclPager.CurrentClickedIndex;
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        #region "Page Size DropDown selected index changed"
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        #endregion
    }
