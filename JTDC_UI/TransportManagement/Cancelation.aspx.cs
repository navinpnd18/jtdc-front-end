#region Page Info
//**********************************************************************************************
// File Name             : ViewBusdtls.aspx.cs
// Description           : This page View Bus details
// Created by            :  Swasti Shashwati Jena
// Created on            :  04/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_ManageBus
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.IO;

using System.Web.UI.HtmlControls;


    public partial class Cancelation : System.Web.UI.Page
	{
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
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
        public string Result = string.Empty;
        #region Page load event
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
                    ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }
                FillGridview(pageIndex, pageSize);

            }
        }
        #endregion
        #region Member Function
      
        protected void FillGridview(int pageIndex, int PageSize)
        {
            objMangeVehicle.Action = "LLL";
            objMangeVehicle.TicketNo = txtTickt.Text;

            if (ddlsize.SelectedValue != "10")
            {
                objMangeVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objMangeVehicle.PageSize = 10;
            }
            objMangeVehicle.PageNo = pageIndex;


            //objMangeVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            //objMangeVehicle.PageNo = pageIndex;
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }
            grdBus.DataSource = ObjCat;
            grdBus.DataBind();
            if (grdBus.Rows.Count > 0)
            {
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(ObjCat[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjCat[0].TotalCount));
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
            grdBus.Focus();
        }
        #endregion
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        protected void grdBus_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblCan = (Label)e.Row.FindControl("lblCan");
                lblCan.Visible = false;
                HiddenField hdnID = (HiddenField)e.Row.FindControl("hdnID");
                System.Web.UI.HtmlControls.HtmlControl divg = (System.Web.UI.HtmlControls.HtmlControl)e.Row.FindControl("divg");
                System.Web.UI.HtmlControls.HtmlControl divE = (System.Web.UI.HtmlControls.HtmlControl)e.Row.FindControl("divE");
                Label lblDate = (Label)e.Row.FindControl("lblDate");
                HiddenField hiddenBookingMode = (HiddenField)e.Row.FindControl("hiddenBookingMode");
                 HiddenField hdnBookingSts = (HiddenField)e.Row.FindControl("hdnBookingSts");
                 HiddenField hdnTransactionSts = (HiddenField)e.Row.FindControl("hdnTransactionSts");
                
                if (Convert.ToDateTime(lblDate.Text) > Convert.ToDateTime(DateTime.Today.ToString("dd-MMM-yyyy")))
                {
                    divg.Visible = true;
                    divE.Visible = true;
                    if (hdnID.Value == "1")
                    {
                        divg.Visible = false;
                        divE.Visible = false;
                        lblCan.Visible = true;
                    }
                    if (hdnID.Value == "2")
                    {
                        divg.Visible = false;
                        divE.Visible = false;
                    }
                    //Online record
                    if (hiddenBookingMode.Value == "2")
                    {
                        divg.Visible = false;
                        divE.Visible = false;
                    }
                }
                else
                {
                    divg.Visible = false;
                    divE.Visible = false;
                }
                if (hdnBookingSts.Value != "2" && hiddenBookingMode.Value == "2")
                {
                    divg.Visible = false;
                    divE.Visible = false;
                    e.Row.Cells[9].Text = hdnTransactionSts.Value;
                }
              

                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }
        #region Buuton Click event
        protected void btnShow_Click(object sender, EventArgs e)
        {
            if (CommonHelper.Validate_Regex_Alphanumeric(txtTickt, "Ticket No") == "PASS")
            {
                FillGridview(pageIndex, pageSize);
            }
            else
            {
                txtTickt.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtTickt, "Ticket No") + "');", true);
            }
        }
        protected void LnkCancel_Click(object sender, EventArgs e)
        {
            
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("LnkCancel");
            string[] commandname = Edit.CommandName.Split(',');
            string url = "CancelBooking.aspx?CId=" + Server.UrlEncode(commandname[0]) + "&Tkt=" + Server.UrlEncode(commandname[1])  + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
            Response.Redirect(url);

        }
        protected void LnkExtend_Click(object sender, EventArgs e)
        {
           
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("LnkExtend");
             string[] commandname = Edit.CommandName.Split(',');
            string url = "ExtendedBooking.aspx?CId=" + Server.UrlEncode(commandname[0]) +"&Tkt=" + Server.UrlEncode(commandname[1]) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) ;
            Response.Redirect(url);

        }
     
        #endregion
	}
