#region Page Info
//**********************************************************************************************
// File Name             : RestaurantBillView.aspx.cs
// Description           : This page is for view Resturant Bill Details 
// Created by            :  Kunja Bihari Sahoo
// Created on            :  05/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_RESTAURANTBILL_ADD,USP_JTDC_HM_RESTAURANTBILL_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using CommonService;


	public partial class RestaurantBillView : System.Web.UI.Page
	{
        #region Member Variables
        RestaurantBillDetils objBill = new RestaurantBillDetils();
        List<RestaurantBillDetils> lstBill = new List<RestaurantBillDetils>();
        string strRetval = string.Empty;
        string message = string.Empty;
        decimal lgTots = 0;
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

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
		{
            ApplyPaging();
            if (!Page.IsPostBack)
            {
                FillBookingNo();
                btnDelete.Visible = false;
                divPagingShow.Visible = false;
                divPaging.Visible = false;
            }
        }
        #endregion

        #region Member Function
        protected void FillBookingNo()
        {
            objBill = new RestaurantBillDetils();
            lstBill = new List<RestaurantBillDetils>();
            try
            {
                objBill.Action = "BR";
                objBill.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstBill = proxy.GetRestaurantBillDetails(objBill);
                }
                ddlBookNo.DataSource = lstBill;
                ddlBookNo.DataValueField = "BookingID";
                ddlBookNo.DataTextField = "ReferenceNo";
                ddlBookNo.DataBind();
                ddlBookNo.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objBill = null;
                lstBill = null;
            }
        }
        protected void GetBillDetails(int pageIndex, int PageSize)
        {
            objBill = new RestaurantBillDetils();
            lstBill = new List<RestaurantBillDetils>();
            try
            {
                objBill.Action = "V";
                objBill.BookingID = Convert.ToInt32(ddlBookNo.SelectedValue);
                if (ddlsize.SelectedValue != "10")
                {
                    objBill.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    objBill.PageSize = 10;
                }
                objBill.PageNo = pageIndex;
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstBill = proxy.GetRestaurantBillDetails(objBill);
                }
                grdFoodDetails.DataSource = lstBill;
                grdFoodDetails.DataBind();
                if (lstBill.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstBill[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstBill[0].TotalCount));
                }
                else
                {
                    btnDelete.Visible = false;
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
                objBill = null;
                lstBill = null;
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
            pageIndex = uclPager.CurrentClickedIndex;
            GetBillDetails(pageIndex, pageSize);
        }
        #endregion

        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            GetBillDetails(pageIndex, pageSize);
        }
        protected void ddlBookNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            GetBillDetails(pageIndex, pageSize);
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string List = string.Empty;
            objBill = new RestaurantBillDetils();
            string RetValue = string.Empty;
            try
            {
                for (int x = 0; x <= grdFoodDetails.Rows.Count - 1; x++)
                {
                    CheckBox chk = (CheckBox)grdFoodDetails.Rows[x].FindControl("chkSelectSingle");
                    if (chk.Checked == true)
                    {
                        List = grdFoodDetails.DataKeys[grdFoodDetails.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                    }
                }
                if (!string.IsNullOrEmpty(List))
                {
                    List = List.Trim(',');
                    objBill.Action = "D";
                    objBill.ResturantBillIDs = List;
                    objBill.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                    {
                        RetValue = proxy.GenerateRestaurantBill(objBill);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='RestaurantBillView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                GetBillDetails(pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objBill = null;
               
            }
        }
}
