#region Page Info
//**********************************************************************************************
// File Name             : ViewJTDCProperties.aspx.cs
// Description           : This page is for view/Delete manage properties
// Created by            :  Kunja Bihari Sahoo
// Created on            :  20/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_HOTEL_FACILITY_ADD,USP_JTDC_PROPERTY_HOTEL_FACILITY_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class viewFacilityMaster : System.Web.UI.Page
    {
        FacilityMaster objFacility = new FacilityMaster();
        List<FacilityMaster> lstFacility = new List<FacilityMaster>();
        string strRetval = string.Empty;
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

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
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
                //FillHotel();
                FillGridview(pageIndex, pageSize);
            }
        }
        #endregion

        #region Member Function
        //protected void FillHotel()
        //{
        //    objFacility = new FacilityMaster();
        //    lstFacility = new List<FacilityMaster>();
        //    try
        //    {

        //        objFacility.Action = "H";
        //        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        //        {
        //            lstFacility = proxy.ViewFacilityMaster(objFacility);
        //        }
        //        ddHotelName.DataSource = lstFacility;
        //        ddHotelName.DataValueField = "HotelID";
        //        ddHotelName.DataTextField = "HotelName";
        //        ddHotelName.DataBind();
        //        ddHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    finally
        //    {
        //        objFacility = null;
        //        lstFacility = null;
        //    }
        //}
        protected void FillGridview(int pageIndex, int PageSize)
        {
            objFacility = new FacilityMaster();
            lstFacility = new List<FacilityMaster>();
            try
            {
                objFacility.Action = "V";
                //objFacility.HotelID = Convert.ToInt32(ddHotelName.SelectedValue);
                if (ddlsize.SelectedValue != "10")
                {
                    objFacility.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    objFacility.PageSize = 10;
                }
                objFacility.PageNo = pageIndex;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstFacility = proxy.ViewFacilityMaster(objFacility);
                }
                grdCategory.DataSource = lstFacility;
                grdCategory.DataBind();

                if (grdCategory.Rows.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    if (ddlsize.SelectedValue != "10")
                    {
                        PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                    }
                    else
                    {
                        PageSize = 10;
                    }
                    uclPager.AddPageLinks(Convert.ToInt32(lstFacility[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstFacility[0].TotalCount));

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
                objFacility = null;
                lstFacility = null;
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
            if (ddlsize.SelectedValue != "10")
            {
                pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                pageSize = 10;
            }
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
            FillGridview(pageIndex, pageSize);
        }
        #endregion
        
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        #region Grid rowdatabound
        protected void grdCategory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }
        #endregion
        #region Buuton Click event
        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGridview(pageIndex, pageSize);
        }
       

          protected void Action_Click(object sender, EventArgs e)
        {
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("anchAction");

            string url = "addFacilityMaster.aspx?FId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
            Response.Redirect(url);

        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string List = string.Empty;
            for (int x = 0; x <= grdCategory.Rows.Count - 1; x++)
            {
                CheckBox chk = (CheckBox)grdCategory.Rows[x].FindControl("chkSelectSingle");
                if (chk.Checked == true)
                {
                    List = grdCategory.DataKeys[grdCategory.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                }
            }
            if (!string.IsNullOrEmpty(List))
            {
                objFacility = new FacilityMaster();
                List = List.Trim(',');
                string RetValue = string.Empty;
                try
                {
                    objFacility.Action = "D";
                    objFacility.FacilityIDs = List;
                    objFacility.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        RetValue = proxy.AddFacilityMaster(objFacility);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewFacilityMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
                finally
                {
                    objFacility = null;
                }
            }
            FillGridview(pageIndex, pageSize);
        }
        #endregion
    }
