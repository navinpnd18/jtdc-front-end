#region Page Info
//**********************************************************************************************
// File Name             : RptonTransptwiseVehicleDtl.aspx.cs
// Description           : This page View  Booking Details transporter wise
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
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.IO;


    public partial class RptonTransptwiseVehicleDtl : System.Web.UI.Page
	{
        ManageVehicle objManageVehicle = new ManageVehicle();
        List<ManageVehicle> ObjList = new List<ManageVehicle>();
        TransporterRegd objTransporterRegd = new TransporterRegd();
        List<TransporterRegd> ObjListt = new List<TransporterRegd>();
        private int pageSize = 10;
        private int pageIndex = 1;
        int TransorterId = 0;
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
            ApplyPaging();
            if (!Page.IsPostBack)
            {
                FillTransporter();
                txtFromDate.Attributes.Add("readonly", "");
                txtToDate.Attributes.Add("readonly", "");
                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }
                viewTable.Visible = true;
                FillGridview(pageIndex, pageSize); 
            }
        }
        #endregion
        #region Member Function

        protected void FillTransporter()
        {
            try
            {
                objTransporterRegd.Action = "FT";
                List<TransporterRegd>  List = new List<TransporterRegd>();
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    List = proxy.GetStateCity(objTransporterRegd);
                }
                ddlTransporter.DataSource = List;
                ddlTransporter.DataValueField = "TransporterId";
                ddlTransporter.DataTextField = "TransporterName";
                ddlTransporter.DataBind();
                ddlTransporter.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected void FillGridview(int pageIndex, int PageSize)
        {
            objManageVehicle.Action = "RR";
            objManageVehicle.LocationFrom = txtFromDate.Text;
            objManageVehicle.LocationTo = txtToDate.Text;
            objManageVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            objManageVehicle.PageNo = pageIndex;
            objManageVehicle.TransporterId =Convert.ToInt32(ddlTransporter.SelectedValue);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.ExploreVehicle(objManageVehicle);
            }
            grdTransport.DataSource = ObjList;
            grdTransport.DataBind();

            if (grdTransport.Rows.Count > 0)
            {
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
        protected void FillGridview1(int pageIndex, int PageSize)
        {
            objManageVehicle.Action = "RR";
            objManageVehicle.LocationFrom = txtFromDate.Text;
            objManageVehicle.LocationTo = txtToDate.Text;
            objManageVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            objManageVehicle.PageNo = pageIndex;
            objManageVehicle.TransporterId =Convert.ToInt32 (Request.QueryString["var"]);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.ExploreVehicle(objManageVehicle);
            }
            grdTransport1.DataSource = ObjList;
            grdTransport1.DataBind();

            if (grdTransport.Rows.Count > 0)
            {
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
        //protected void grdTransport_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        HiddenField hdnValues = (HiddenField)e.Row.FindControl("hdnValues");
        //        TransorterId = Convert.ToInt32(hdnValues.Value);
        //        LinkButton lnkBtn = (LinkButton)e.Row.FindControl("lnkBtn");
                
        //    }
        //}
        //protected void lnkBtn_Click(object sender, EventArgs e)
        //{
        //    ViewTable1.Visible = true;
        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='RptonTransptwiseVehicleDtl.aspx?var=" + TransorterId + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        //    FillGridview1(pageIndex, pageSize);
        //}
	}
