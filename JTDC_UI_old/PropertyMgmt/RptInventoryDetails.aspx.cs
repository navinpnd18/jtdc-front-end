#region Page Info
//**********************************************************************************************
// File Name             : RptInventoryDetails.aspx
// Description           : This page view the Inventory request,Dispatch and Received report
// Created by            :  Swapan Banerjee
// Created on            :  2-May-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_INV_REPORT
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using Inventory;
using System.Collections;
using System.Diagnostics;
using System.ServiceModel;


    public partial class RptInventoryDetails : System.Web.UI.Page
    {
        List<InventoryRpt> lstInvRpt;
        int pageIndex = 1;
        int pageSize = 10;
        public string strMessage = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            txtFromdate.Attributes.Add("readonly", "readonly");
            txtToDate.Attributes.Add("readonly", "readonly");
            ApplyPaging();
            if (!IsPostBack)
            {
                TogDropDown();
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
        private void GetHotel()
        {
            InventoryRpt objInventoryRpt = new InventoryRpt();
            List<InventoryRpt> liInventoryRpt = new List<InventoryRpt>();
            objInventoryRpt.Action = "H";
            using (InventoryClient ic = new InventoryClient())
            {
                liInventoryRpt = ic.InventoryReport(objInventoryRpt);
            }
            ddHotelName.DataSource = liInventoryRpt;
            ddHotelName.DataValueField = "HotelId";
            ddHotelName.DataTextField = "HotelName";
            ddHotelName.DataBind();
            ddHotelName.Items.Insert(0, new ListItem("-- All --", "0"));
        }
        protected void FillGridview(int pageIndex, int PageSize)
        {
            InventoryRpt enInventoryRpt = new InventoryRpt();
            lstInvRpt = new List<InventoryRpt>();
            try
            {
                    enInventoryRpt.Action = "IR";

                    enInventoryRpt.HOId = Convert.ToInt32(ddUser.SelectedValue);
                    enInventoryRpt.TICId = Convert.ToInt32(ddLocation.SelectedValue);
                
                    enInventoryRpt.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                    enInventoryRpt.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                    enInventoryRpt.FromDate = txtFromdate.Text;
                    enInventoryRpt.ToDate = txtToDate.Text;
                if (ddSize.SelectedValue != "10")
                {
                    enInventoryRpt.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enInventoryRpt.PageSize = 10;

                }
                enInventoryRpt.PageNo = pageIndex;

                enInventoryRpt.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                using (InventoryClient prxyItem = new InventoryClient())
                {
                    lstInvRpt = prxyItem.InventoryReport(enInventoryRpt);
                }
                ibBack.Visible = false;
                gvInvRpt.Columns[1].Visible = true;
                gvInvRpt.Columns[2].Visible = true;
                gvInvRpt.Columns[3].Visible = true;
                gvInvRpt.Columns[4].Visible = true;
                gvInvRpt.Columns[5].Visible = true;

                gvInvRpt.Columns[6].Visible = false;
                gvInvRpt.Columns[7].Visible = false;
                gvInvRpt.Columns[8].Visible = false;
                gvInvRpt.DataSource = lstInvRpt;
                gvInvRpt.DataBind();

                if (gvInvRpt.Rows.Count > 0)
                {
                   
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;
                  
                    ViewState["TotalCount"] = lstInvRpt[0].TotalCount;
                    ViewState["index"] = pageIndex.ToString(CultureInfo.InvariantCulture);
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstInvRpt[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstInvRpt[0].TotalCount));
                    

                }
                else
                {
                   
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
                enInventoryRpt = null;
                lstInvRpt = null;
            }
        }

        protected void SumOfItems(int ReqIndentMastId)
        {
            InventoryRpt enInventoryRpt = new InventoryRpt();
            lstInvRpt = new List<InventoryRpt>();
            try
            {
                    enInventoryRpt.Action = "SI";
                    enInventoryRpt.ReqIndentMastId = ReqIndentMastId;
             
                

                enInventoryRpt.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                using (InventoryClient prxyItem = new InventoryClient())
                {
                    lstInvRpt = prxyItem.InventoryReport(enInventoryRpt);
                }


             
                gvInvRpt.DataSource = lstInvRpt;
                gvInvRpt.DataBind();

               

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enInventoryRpt = null;
                lstInvRpt = null;
            }
        }
        /// <summary>
        /// Dropdown visible and invisible
        /// </summary>
        private void TogDropDown()
        {
            if (ddUser.SelectedValue == "0" || ddUser.SelectedIndex == 1)
            {

                divLocation.Visible = false;
                divHotel.Visible = false;


            }
            else if (ddUser.SelectedIndex == 2)
            {


                divLocation.Visible = true;
                ddLocation.Items.Clear();
                ddLocation.Items.Insert(0, new ListItem("-- All --", "0"));
                divHotel.Visible = false;
                lblLocation.Text = "TIC";

                GetTIC();
            }
            else if (ddUser.SelectedIndex == 3)
            {


                divLocation.Visible = true;
                divHotel.Visible = true;
                lblLocation.Text = "Location";
                ddHotelName.Items.Clear();
                ddLocation.Items.Clear();
                ddHotelName.Items.Insert(0, new ListItem("-- All --", "0"));
                ddLocation.Items.Insert(0, new ListItem("-- All --", "0"));
                GetLocAndHotel();
            }
        }

        /// <summary>
        /// Location and Hotel details
        /// </summary>
        private void GetLocAndHotel()
        {
            Inventory.InventoryRpt enObjInventoryRpt = new Inventory.InventoryRpt();
            List<Inventory.InventoryRpt> lstInventoryRpt = new List<Inventory.InventoryRpt>();
            try
            {

                enObjInventoryRpt.Action = "LH";
                enObjInventoryRpt.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                enObjInventoryRpt.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                //enObjInventoryRpt.CreatedBy = 12;
                enObjInventoryRpt.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstInventoryRpt = proxyItem.InventoryReport(enObjInventoryRpt);
                }

                if (lstInventoryRpt.Count > 0)
                {
                    if (lstInventoryRpt[0].LocationId > 0)
                    {


                        ddLocation.Items.Clear();
                        ddLocation.DataSource = lstInventoryRpt;
                        ddLocation.DataTextField = "LocationName";
                        ddLocation.DataValueField = "LocationID";
                        ddLocation.DataBind();
                        ddLocation.Items.Insert(0, new ListItem("-- All --", "0"));


                    }
                    if (lstInventoryRpt[0].HotelId > 0)
                    {
                        ddHotelName.Items.Clear();
                        ddHotelName.DataSource = lstInventoryRpt;
                        ddHotelName.DataTextField = "HotelName";
                        ddHotelName.DataValueField = "HotelId";
                        ddHotelName.DataBind();
                        ddHotelName.Items.Insert(0, new ListItem("-- All --", "0"));
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjInventoryRpt = null;
                lstInventoryRpt = null;
            }
        }
        /// <summary>
        /// Tic Details
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GetTIC()
        {
            Inventory.InventoryRpt enObjInventoryRpt = new Inventory.InventoryRpt();
            List<Inventory.InventoryRpt> lstReqIndent = new List<Inventory.InventoryRpt>();
            try
            {

                enObjInventoryRpt.Action = "TI";

                enObjInventoryRpt.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                //enObjReqIndent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstReqIndent = proxyItem.InventoryReport(enObjInventoryRpt);
                }

                if (lstReqIndent.Count > 0)
                {
                    if (lstReqIndent[0].TICId > 0)
                    {


                        ddLocation.Items.Clear();
                        ddLocation.DataSource = lstReqIndent;
                        ddLocation.DataTextField = "OfcName";
                        ddLocation.DataValueField = "TICId";
                        ddLocation.DataBind();
                        ddLocation.Items.Insert(0, new ListItem("-- All --", "0"));


                    }
                    if (lstReqIndent[0].HotelId > 0)
                    {
                        ddHotelName.Items.Clear();
                        ddHotelName.DataSource = lstReqIndent;
                        ddHotelName.DataTextField = "HotelName";
                        ddHotelName.DataValueField = "HotelId";
                        ddHotelName.DataBind();
                        ddHotelName.Items.Insert(0, new ListItem("-- All --", "0"));
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjInventoryRpt = null;
                lstReqIndent = null;
            }
        }

        protected void GetReqDetails(int intReqIndMastId)
        {
            InventoryRpt enIr = null;
            List<InventoryRpt> liIr = null;
            try
            {
                enIr = new InventoryRpt();
                enIr.Action = "RD";
                enIr.ReqIndentMastId = intReqIndMastId;
                using (InventoryClient prxyIC = new InventoryClient())
                {
                    liIr=prxyIC.InventoryReport(enIr);
                }
                gvDetails.DataSource = liIr;
                gvDetails.DataBind();
                gvDetails.Columns[5].Visible = false;
                gvDetails.Columns[6].Visible = false;
                gvDetails.Columns[7].Visible = false;
            }
            catch (Exception ex) 
            {
                
                throw ex;
            }
            finally 
            { 
                enIr = null;
                liIr = null;
            }
        }
        protected void GetDispDetails(int intReqIndMastId)
        {
            InventoryRpt enIr = null;
            List<InventoryRpt> liIr = null;
            try
            {
                enIr = new InventoryRpt();
                enIr.Action = "DI";
                enIr.ReqIndentMastId = intReqIndMastId;
                using (InventoryClient prxyIC = new InventoryClient())
                {
                    liIr = prxyIC.InventoryReport(enIr);
                }
                gvDetails.Columns[7].Visible = true;
                gvDetails.DataSource = liIr;
                gvDetails.DataBind();
                gvDetails.Columns[5].Visible = false;
                gvDetails.Columns[6].Visible = false;
               
                gvDetails.Columns[7].HeaderText = "Dispatch Date";
            }
            catch (Exception ex) 
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "", "alert('"+ex.StackTrace+"')", true);
            }
            finally
            {
                enIr = null;
                liIr = null;
            }
        }
        protected void GetRcvDetails(int intReqIndMastId)
        {
            InventoryRpt enIr = null;
            List<InventoryRpt> liIr = null;
            try
            {
                enIr = new InventoryRpt();
                enIr.Action = "RC";
                enIr.ReqIndentMastId = intReqIndMastId;
                using (InventoryClient prxyIC = new InventoryClient())
                {
                    liIr = prxyIC.InventoryReport(enIr);
                }
                gvDetails.Columns[7].Visible = true;
                gvDetails.Columns[5].Visible = true;
                gvDetails.Columns[6].Visible = true;
                gvDetails.Columns[7].HeaderText = "Received Date";
                gvDetails.DataSource = liIr;
                gvDetails.DataBind();
                

                
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "", "alert('" + ex.StackTrace + "')", true);
            }
            finally
            {
                enIr = null;
                liIr = null;
            }
        }
        #endregion
        protected void btnShow_Click(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        protected void ddLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddUser.SelectedIndex == 3)
            {
                ddHotelName.Items.Clear();

                ddHotelName.Items.Insert(0, new ListItem("-- All --", "0"));
                GetLocAndHotel();
            }
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
        }
        protected void ddUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            TogDropDown();
            txtFromdate.Text = "";
            txtToDate.Text = "";
            pageIndex = Convert.ToInt32(hdnCurrentIndex.Value);

            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
            
        }
        protected void ddsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void gvInvRpt_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
            
            
        }

        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            pageIndex = uclPager.CurrentClickedIndex;
             ViewState["index"] = pageIndex;
            FillGridview(pageIndex, pageSize);
        }

        protected void lbReqNo_Click(object sender, EventArgs e)
        {

           
            try
            {

                GridViewRow gr = ((LinkButton)sender).NamingContainer as GridViewRow;
                int intMstIndentNo = Convert.ToInt32(((HiddenField)gr.FindControl("hdnReqIndentMastId")).Value);

                SumOfItems(intMstIndentNo);
                ViewState["RN"] = ((LinkButton)sender).Text;
                ViewState["RD"] = gr.Cells[5].Text;
               
                ibBack.Visible = true;
                divPaging.Visible = false;
                divPagingShow.Visible = false;
                gvInvRpt.Columns[1].Visible = false;
                gvInvRpt.Columns[2].Visible = false;
                gvInvRpt.Columns[3].Visible = false;
                gvInvRpt.Columns[4].Visible = false;
                gvInvRpt.Columns[5].Visible = false;
                gvInvRpt.Columns[6].Visible = true;
                gvInvRpt.Columns[7].Visible = true;
                gvInvRpt.Columns[8].Visible = true;
            }
            catch (Exception ex)
            {
                
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error!');", true);
                
            }
        }

        protected void lbReqDts_Click(object sender, EventArgs e)
        {

           
            try
            {
                GridViewRow gr = ((LinkButton)sender).NamingContainer as GridViewRow;
                int intMstIndentNo = Convert.ToInt32(((HiddenField)gr.FindControl("hdnReqIndentMastId")).Value);
                GetReqDetails(intMstIndentNo);
                lblHeader.Text = "Request Details";
                lblReqNo.Text = "Request No:- " + ViewState["RN"].ToString();
                lblReqDate.Text = "Request Date:- " + ViewState["RD"].ToString();
                pageSize = Convert.ToInt32(ddSize.SelectedValue);
                //uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, Convert.ToInt32(ViewState["index"].ToString()));
                //ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "", "$('#myModal').modal('show');", true);
            }
            catch (Exception ex)
            {
                
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error!');", true);
                
            }
        }
        protected void lbDispDtls_Click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow gr = ((LinkButton)sender).NamingContainer as GridViewRow;
                int intMstIndentNo = Convert.ToInt32(((HiddenField)gr.FindControl("hdnReqIndentMastId")).Value);
                GetDispDetails(intMstIndentNo);
                lblHeader.Text = "Dispatched Details";
                lblReqNo.Text = "Request No:- " + ViewState["RN"].ToString();
                lblReqDate.Text = "Request Date:- " + ViewState["RD"].ToString();
                pageSize = Convert.ToInt32(ddSize.SelectedValue);
                //uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, Convert.ToInt32(ViewState["PageIndex"].ToString()));
                //ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "", "$('#myModal').modal('show');", true);
            }
            catch (Exception ex)
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error!');", true);

            }
        }
        protected void lbRcvDtls_Click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow gr = ((LinkButton)sender).NamingContainer as GridViewRow;
                int intMstIndentNo = Convert.ToInt32(((HiddenField)gr.FindControl("hdnReqIndentMastId")).Value);
                GetRcvDetails(intMstIndentNo);
                lblHeader.Text = "Received Details";
                lblReqNo.Text = "Request No:- " + ViewState["RN"].ToString();
                lblReqDate.Text = "Request Date:- " + ViewState["RD"].ToString();
                pageSize = Convert.ToInt32(ddSize.SelectedValue);
                //uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, Convert.ToInt32(ViewState["PageIndex"].ToString()));
                //ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "", "$('#myModal').modal('show');", true);
            }
            catch (Exception ex)
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error!');", true);

            }
        }
        protected void ibBack_Click(object sender, ImageClickEventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            pageIndex =Convert.ToInt32( ViewState["index"].ToString());
            FillGridview(pageIndex, pageSize);
        }
}
