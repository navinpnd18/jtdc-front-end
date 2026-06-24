#region Page Info
//**********************************************************************************************
// File Name             : HotelExpAlert.aspx
// Description           : This page display expiry alert of Hotel Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  09/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_HOTEL_AFFILIATION_DETAILS
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

using HotelAffiliationSVC;


    public partial class HotelExpAlert : System.Web.UI.Page
    {
        HotelAffiliationE objAffl = new HotelAffiliationE();
        List<HotelAffiliationE> ObjList = new List<HotelAffiliationE>();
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
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyPaging();
            if (!Page.IsPostBack)
            {
                txtFrom.Attributes.Add("readonly", "");
                txtTo.Attributes.Add("readonly", "");
                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }
                FillHtl();
                FillGridview(pageIndex, pageSize);

            }
        }


        protected void FillHtl()
        {

            try
            {

                objAffl.Action = "HTL";
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    ObjList = proxy.GetHotelAffiliation(objAffl);
                }
                ddlHtl.DataSource = ObjList;
                ddlHtl.DataValueField = "PropertyID";
                ddlHtl.DataTextField = "UnitName";
                ddlHtl.DataBind();
                ddlHtl.Items.Insert(0, new ListItem("--Select--", "0"));


            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void FillGridview(int pageIndex, int PageSize)
        {
            objAffl.Action = "EX";
            objAffl.PropertyID = Convert.ToInt32(ddlHtl.SelectedValue);
            objAffl.dtmcontractstarteddt = txtFrom.Text;
            objAffl.dtmcontractendeddt = txtTo.Text;
            objAffl.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            objAffl.PageNo = pageIndex;
            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                ObjList = proxy.GetHotelAffiliation(objAffl);
            }
            grdBus.DataSource = ObjList;
            grdBus.DataBind();

            if (grdBus.Rows.Count > 0)
            {
                btnSend.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(ObjList[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjList[0].TotalCount));

            }
            else
            {
                btnSend.Visible = false;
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

        #region Buuton Click event
        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGridview(pageIndex, pageSize);
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string List = string.Empty;
            for (int x = 0; x <= grdBus.Rows.Count - 1; x++)
            {
                CheckBox chk = (CheckBox)grdBus.Rows[x].FindControl("chkSelectSingle");
                if (chk.Checked == true)
                {
                    List = grdBus.DataKeys[grdBus.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                }
            }
            if (!string.IsNullOrEmpty(List))
            {
                //    List = List.Trim(',');
                //    objTransporterRegd.Action = "S";
                //    objTransporterRegd.TransporterName = List;
                //    objTransporterRegd.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
                //    using (TransportManagementClient proxy = new TransportManagementClient())
                //    {
                //        Result = proxy.AddTransportRegd(objTransporterRegd);
                //    }
                //    string[] rtnVal = new string[2];
                //    rtnVal = Result.Split(',');
                //    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVehicleCompRegistrn.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            }
            FillGridview(pageIndex, pageSize);
        }
        #endregion
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        #region Grid rowdatabound
        protected void grdBus_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                if (grdBus.DataKeys[e.Row.RowIndex].Values["User"].ToString() == "1")
                {
                    e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#AECD6F");
                }
            }
        }
        #endregion

    }
