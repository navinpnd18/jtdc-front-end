#region Page Info
//**********************************************************************************************
// File Name             : RptonVehicleBookngDtl.aspx.cs
// Description           : This page View  Booking Details date wise
// Created by            :  Swasti Shashwati Jena
// Created on            :  31/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.ServiceModel;
using System.Globalization;
using System.IO;
using TaxRevenue;
using System.Web.UI.WebControls;


public partial class RptonRevenueColl : System.Web.UI.Page
    {
         ReportRavenue objReportRavenue = new ReportRavenue();
         List<ReportRavenue> ObjList = new List<ReportRavenue>();
         DateTime FromDt;
         DateTime Todt;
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
        public string Result = string.Empty;
        string message = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (CommonHelper.GetPostBackControlId(this, "ddlProperty,ddlFinYear"))
            {

                if (grdTransport.Rows.Count > 0)
                {
                    //uclPager.AddPageLinks(tableDataCount, pageSize, pageIndex);
                    uclPager.AddPageLinks(tableDataCount, Convert.ToInt32(ddlsize.SelectedValue), pageIndex);

                }
            }
            else
            {

                ApplyPaging();
            }
         
            if (!Page.IsPostBack)
            {
                FillProperty();
                FillYear();
                txtFromDate.Attributes.Add("readonly", "");
                txtToDate.Attributes.Add("readonly", "");

                if (ddlFinYear.Items.Count > 0)
                {
                    LoadDate();
                }


                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }
                FillGridview(pageIndex, pageSize);

            }
        }
        #endregion
        #region Member Function
        protected void LoadDate()
        {
            FromDt = new DateTime(Convert.ToInt32(ddlFinYear.SelectedValue), 1, 1);
            Todt = new DateTime(Convert.ToInt32(ddlFinYear.SelectedValue), 12, 31);
            txtFromDate.Text = FromDt.ToString("dd-MMM-yyyy");
            txtToDate.Text = Todt.ToString("dd-MMM-yyyy");
        }

        protected void FillProperty()
        {

            try
            {

                objReportRavenue.Action="FP";
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    ObjList = proxy.GetRevenueRpt(objReportRavenue);
                }
                ddlProperty.DataSource = ObjList;
                ddlProperty.DataValueField = "PropertyTypeID";
                ddlProperty.DataTextField = "PropertyTypeName";
                ddlProperty.DataBind();
               
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void FillYear()
        {

            try
            {

                objReportRavenue.Action = "YR";
                objReportRavenue.PropertyTypeID =Convert.ToInt32( ddlProperty.SelectedValue);
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    ObjList = proxy.GetRevenueRpt(objReportRavenue);
                }
                ddlFinYear.DataSource = ObjList;
                ddlFinYear.DataValueField = "FinYearId";
                ddlFinYear.DataTextField = "FinYearId";
                ddlFinYear.DataBind();
                

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
       
        protected void FillGridview(int pageIndex, int PageSize)
        {

            objReportRavenue.Action = "RE";
            objReportRavenue.FromDate = txtFromDate.Text;
            objReportRavenue.FromTo = txtToDate.Text;
            objReportRavenue.PropertyTypeID = Convert.ToInt32(ddlProperty.SelectedValue);
            if (ddlFinYear.Items.Count > 0)
            {
                objReportRavenue.FinYearId = Convert.ToInt32(ddlFinYear.SelectedValue);
            }
            
            objReportRavenue.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            objReportRavenue.PageNo = pageIndex;
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                ObjList = proxy.GetRevenueRpt(objReportRavenue);
            }
            grdTransport.DataSource = ObjList;
            grdTransport.DataBind();

         


            if (grdTransport.Rows.Count > 0)
            {
                List<ReportRavenue> result = ObjList.GroupBy(l => l.TaxType).Select(cl => new ReportRavenue
                                             {TaxType = cl.First().TaxType,TaxAmount = cl.Sum(c => c.TaxAmount),}).ToList();

                List<ReportRavenue> lstresult = ObjList.GroupBy(l => l.UnitName).Select(cl => new ReportRavenue 
                                                { Revenue = cl.First().Revenue, AgentComision = cl.First().AgentComision,
                                                  Tax = cl.First().Tax,
                                                  TotalRevenue = cl.First().TotalRevenue
                                                }).ToList();
                string TotalTax=string.Empty;
                foreach (ReportRavenue item in result)
                {
                TotalTax="Total "+item.TaxType+"-"+item.TaxAmount+"</br>"+ TotalTax;
                }
                Label lblTTaxAmount = (Label)grdTransport.FooterRow.FindControl("lblTTaxAmount");
                lblTTaxAmount.Text = TotalTax;

                //decimal totalRevenue = ObjList.AsEnumerable().Sum(row => row.Revenue) ;
                //decimal xy = lstresult.AsEnumerable().Sum(row => row.Revenue);
                decimal totalRevenue = lstresult.AsEnumerable().Sum(row => row.Revenue);
                Label lblTRevenue = (Label)grdTransport.FooterRow.FindControl("lblTRevenue");
                lblTRevenue.Text = totalRevenue.ToString();
               
                //decimal totalAgentCommi = ObjList.AsEnumerable().Sum(row => row.AgentComision);
                decimal totalAgentCommi = lstresult.AsEnumerable().Sum(row => row.AgentComision);
                Label lblTAgentComm = (Label)grdTransport.FooterRow.FindControl("lblTAgentComm");
                lblTAgentComm.Text = totalAgentCommi.ToString();

                //decimal totalTax = ObjList.AsEnumerable().Sum(row => row.Tax);
                decimal totalTax = lstresult.AsEnumerable().Sum(row => row.Tax); 
                Label lblTTax = (Label)grdTransport.FooterRow.FindControl("lblTTax");
                lblTTax.Text = totalTax.ToString();

                decimal GrandRevenue = lstresult.AsEnumerable().Sum(row => row.TotalRevenue);
                Label lblTotalRevenue = (Label)grdTransport.FooterRow.FindControl("lblTotalRevenue");
                lblTotalRevenue.Text = GrandRevenue.ToString();

                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(ObjList[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjList[0].TotalCount));

            }
            else
            {
                divPagingShow.Visible = false;
                divPaging.Visible = false;
            }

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
            FillGridview(pageIndex, pageSize);
        }
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        #endregion
        protected void btnShow_Click(object sender, EventArgs e)
        {

            FillGridview(pageIndex, pageSize);

        }
        protected void ddlFinYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDate();
        }
        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillYear();
        }
        protected void grdTransport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
             LinkButton LinkUnitNm=(LinkButton)e.Row.FindControl("LinkUnitNm");
             string linkUniNm = LinkUnitNm.PostBackUrl;
             LinkUnitNm.PostBackUrl = linkUniNm + "&Fromdate=" + txtFromDate.Text + "&Todate=" + txtToDate.Text + "&Year=" + ddlFinYear.SelectedValue + "&PropertyTypeId=" + ddlProperty.SelectedValue;
            }
        }
}
