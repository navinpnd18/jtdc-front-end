#region Page Info
//**********************************************************************************************
// File Name             : viewCanlsnPlocy.aspx
// Description           : This page is for manage cancellation policy
// Created by            :  Swapan Banerjee
// Created on            :  20/04/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_CANCELLATION_POLICY_ADD,USP_JTDC_PROPERTY_CANCELLATION_POLICY_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using TaxRevenue;
using System.ServiceModel;
using System.Globalization;



    public partial class viewCanlsnPlocy : System.Web.UI.Page
	{
        List<CancellationPolicy> lstCb;
        int pageIndex = 1;
        int pageSize = 10;
        public string strMessage = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
		{
            ApplyPaging();

            if (!Page.IsPostBack)
            {

               
                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }
                GetBookingCat();
                FillGridview(pageIndex, pageSize);

            }
		}

        #region Mamber Function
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
        /// To show page index and total records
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
       
        private void GetBookingCat()
        {
            ChildBooking objCb = new ChildBooking();
            List<ChildBooking> lstCb = new List<ChildBooking>();
            try
            {

                objCb.Action = "BC";


                using (TaxRevenueClient proxyTr = new TaxRevenueClient())
                {
                    lstCb = proxyTr.ViewChildBookingPol(objCb);
                }
                if (lstCb.Count > 0)
                {


                    ddBookingCategory.DataSource = lstCb;
                    ddBookingCategory.DataTextField = "BookingCat";
                    ddBookingCategory.DataValueField = "BookingCatId";
                    ddBookingCategory.DataBind();
                    ddBookingCategory.Items.Insert(0, new ListItem("-- All --", "0"));

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objCb = null;
                lstCb = null;
            }
        }
        protected void FillGridview(int pageIndex, int PageSize)
        {
            CancellationPolicy enCb = new CancellationPolicy();
            lstCb = new List<CancellationPolicy>();
            try
            {
                enCb.Action = "VV";
                enCb.BookingCategoryID = Convert.ToInt32(ddBookingCategory.SelectedValue);

                if (ddSize.SelectedValue != "10")
                {
                    enCb.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enCb.PageSize = 10;

                }
                enCb.PageNo = pageIndex;

                enCb.BookingCategoryID = Convert.ToInt32(ddBookingCategory.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstCb = proxy.ViewCancellationPolicy(enCb);
                }
                gvCancPol.DataSource = lstCb;
                gvCancPol.DataBind();

                if (gvCancPol.Rows.Count > 0)
                {
                    //btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;
                    ViewState["TotalCount"] = lstCb[0].TotalCount;
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstCb[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstCb[0].TotalCount));

                }
                else
                {

                    //btnDelete.Visible = false;
                    divPaging.Visible = false;
                    divPagingShow.Visible = false;
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enCb = null;
                lstCb = null;
            }
        }


        #endregion

        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            pageIndex = uclPager.CurrentClickedIndex;
            // ViewState["index"] = pageIndex;
            FillGridview(pageIndex, pageSize);
        }

        protected void ddsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        protected void gvCancPol_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[1].Text == "1")
                {
                    e.Row.Cells[1].Text = "Hotel Booking";
                }
                else if (e.Row.Cells[1].Text == "2")
                {
                    e.Row.Cells[1].Text = "Vehicle Booking";
                }
                else if (e.Row.Cells[1].Text == "3")
                {
                    e.Row.Cells[1].Text = "Bus Booking";
                }
                else if (e.Row.Cells[1].Text == "4")
                {
                    e.Row.Cells[1].Text = "Tour Package";
                }
                else if (e.Row.Cells[1].Text == "5")
                {
                    e.Row.Cells[1].Text = "Local SightSeeing";
                }
                
            }
        }
}
