#region Page Info
//**********************************************************************************************
// File Name             : viewChildCanlsnPlocy.aspx
// Description           : This page view Child Booking policy
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TR_CHILD_BOOKING_POL_VIEW,USP_JTDC_TR_CHILD_BOOKING_POL_AED
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using TaxRevenue;

using System.ServiceModel;


    public partial class viewChildCanlsnPlocy : System.Web.UI.Page
	{
        List<ChildBooking> lstCb;
        int pageIndex = 1;
        int pageSize = 10;
        public string strMessage = string.Empty;

        
        protected void Page_Load(object sender, EventArgs e)
        {

            ApplyPaging();
            
            if (!Page.IsPostBack)
            {

                GetBookingCat();
                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }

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
        /// <summary>
        /// Get Booking Category
        /// </summary>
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
                    ddBookingCategory.Items.Insert(0, new ListItem("-- Select --", "0"));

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
            ChildBooking enCb = new ChildBooking();
            lstCb = new List<ChildBooking>();
            try
            {
                enCb.Action = "V";
                enCb.BookingCatId = Convert.ToInt32(ddBookingCategory.SelectedValue);

                if (ddSize.SelectedValue != "10")
                {
                    enCb.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enCb.PageSize = 10;

                }
                enCb.PageNo = pageIndex;

                enCb.BookingCatId = Convert.ToInt32(ddBookingCategory.SelectedValue);
                using (TaxRevenueClient tc = new TaxRevenueClient())
                {
                    lstCb = tc.ViewChildBookingPol(enCb);
                }
                gvChildPol.DataSource = lstCb;
                gvChildPol.DataBind();

                if (gvChildPol.Rows.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;
                    ViewState["TotalCount"] = lstCb[0].TotalCount;
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstCb[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstCb[0].TotalCount));

                }
                else
                {
                    
                    btnDelete.Visible = false;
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string strDltItem = string.Empty;
            ChildBooking enCb = new ChildBooking();
            string strRetval = string.Empty;
            int intParam = 0;
            try
            {
                for (int rowNo = 0; rowNo < gvChildPol.Rows.Count; rowNo++)
                {
                    CheckBox gvChkBox = (CheckBox)gvChildPol.Rows[rowNo].FindControl("chkSelectSingle");
                    if (gvChkBox.Checked)
                    {
                        strDltItem += gvChildPol.DataKeys[rowNo].Value.ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(strDltItem))
                {
                    strDltItem = strDltItem.Trim(',');
                    enCb.ChildBookingPolIds = strDltItem;
                    enCb.Action = "D";
                    enCb.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (TaxRevenueClient dltc= new TaxRevenueClient())
                    {
                        strRetval = dltc.AddChildBookingPol(enCb);
                    }
                    strRetval = int.TryParse(strRetval, out intParam) ? CommonHelper.GetEnumDescription((CommonMessages)intParam) : strRetval;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strRetval + "');", true);
                    FillGridview(pageIndex, pageSize);
                }
            }
            catch (FaultException ex)
            {


                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {

                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            finally
            {
                enCb = null;
                strDltItem = null;
                strRetval = null;

            }
        }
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
       

        protected void Action_Click(object sender, EventArgs e)
        {
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

            string url = "ChildCancelationPolicy.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddSize.SelectedValue);
            Response.Redirect(url);

        }
       

	}
