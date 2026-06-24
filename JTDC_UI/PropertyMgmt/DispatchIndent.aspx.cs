#region Page Info
//**********************************************************************************************
// File Name             : DispatchIndent.aspx
// Description           : This page dispatch the request indent
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_INV_DISP_INDENT_VIEW,USP_JTDC_INV_DISP_INDENT_AED
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using System.Globalization;

using Inventory;



    public partial class DispatchIndent : System.Web.UI.Page
    {
        int pageIndex = 1;
        int pageSize = 10;
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyPaging();
            if (!IsPostBack)
            {

                txtDispatchDate.Attributes.Add("readonly", "readonly");
                GetReqNo();

                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }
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
        
        //private void GetReqNo()
        //{
        //    List<DispIndent> lstDispIndent = new List<DispIndent>();
        //    DispIndent objDispIndent = new DispIndent();
        //    try
        //    {
        //        objDispIndent.Action = "RI";
        //        using (InventoryClient proxyDispIndent = new InventoryClient())
        //        {
        //           lstDispIndent= proxyDispIndent.ViewDispIndent(objDispIndent);
        //        }
        //        ddRequestNo.DataSource = lstDispIndent;
        //        ddRequestNo.DataTextField = "ReqIndentNo";
        //        ddRequestNo.DataValueField = "ReqIndentMastId";
        //        ddRequestNo.DataBind();
               
        //        ddRequestNo.Items.Insert(0, new ListItem("-- Select --", "0"));

        //    }
        //    catch (FaultException ex)
        //    {
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    finally 
        //    { 
        //        lstDispIndent=null;
        //        objDispIndent = null;
        //    }
        //}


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
                ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
                divHotel.Visible = false;
                lblLocation.Text = "TIC";

                GetTIC();
                divReqIndent.Visible = false;
            }
            else if (ddUser.SelectedIndex == 3)
            {


                divLocation.Visible = true;
                divHotel.Visible = true;
                lblLocation.Text = "Location";
                ddHotelName.Items.Clear();
                ddLocation.Items.Clear();
                ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
                GetLocAndHotel();
                divReqIndent.Visible = false;
            }
        }
        private void GetHotel()
        {
            Inventory.ItemStock objItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> liItemStock = new List<Inventory.ItemStock>();
            objItemStock.Action = "H";
            using (InventoryClient ic = new InventoryClient())
            {
                liItemStock = ic.ViewItemStock(objItemStock);
            }
            ddHotelName.DataSource = liItemStock;
            ddHotelName.DataValueField = "HotelId";
            ddHotelName.DataTextField = "HotelName";
            ddHotelName.DataBind();
            ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
        }
        /// <summary>
        /// Location and Hotel details
        /// </summary>
        private void GetLocAndHotel()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> lstItemStock = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "LH";
                enObjItemStock.LocationId = Convert.ToInt32(ddLocation.SelectedValue);
                enObjItemStock.HotelId = Convert.ToInt32(ddHotelName.SelectedValue);
                //enObjItemStock.CreatedBy = 12;
                enObjItemStock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstItemStock = proxyItem.ViewItemStock(enObjItemStock);
                }

                if (lstItemStock.Count > 0)
                {
                    if (lstItemStock[0].LocationId > 0)
                    {


                        ddLocation.Items.Clear();
                        ddLocation.DataSource = lstItemStock;
                        ddLocation.DataTextField = "LocationName";
                        ddLocation.DataValueField = "LocationID";
                        ddLocation.DataBind();
                        ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));


                    }
                    if (lstItemStock[0].HotelId > 0)
                    {
                        ddHotelName.Items.Clear();
                        ddHotelName.DataSource = lstItemStock;
                        ddHotelName.DataTextField = "HotelName";
                        ddHotelName.DataValueField = "HotelId";
                        ddHotelName.DataBind();
                        ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemStock = null;
                lstItemStock = null;
            }
        }
        /// <summary>
        /// Tic Details
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GetTIC()
        {
            Inventory.ItemStock enObjItemStock = new Inventory.ItemStock();
            List<Inventory.ItemStock> lstReqIndent = new List<Inventory.ItemStock>();
            try
            {

                enObjItemStock.Action = "TI";

                enObjItemStock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                //enObjReqIndent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (InventoryClient proxyItem = new InventoryClient())
                {
                    lstReqIndent = proxyItem.ViewItemStock(enObjItemStock);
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
                        ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));


                    }
                    if (lstReqIndent[0].HotelId > 0)
                    {
                        ddHotelName.Items.Clear();
                        ddHotelName.DataSource = lstReqIndent;
                        ddHotelName.DataTextField = "HotelName";
                        ddHotelName.DataValueField = "HotelId";
                        ddHotelName.DataBind();
                        ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enObjItemStock = null;
                lstReqIndent = null;
            }
        }

        private void GetReqNo()
        {
            List<RecvIndent> lstDispIndent = new List<RecvIndent>();
            RecvIndent objRecvIndent = new RecvIndent();
            try
            {
                objRecvIndent.Action = "RI";
                objRecvIndent.HOId = Convert.ToInt32(ddUser.SelectedValue);
                if (ddUser.SelectedIndex == 1)
                {
                    objRecvIndent.Id = Convert.ToInt32(ddUser.SelectedValue);
                }
                else if (ddUser.SelectedIndex == 2)
                {
                    objRecvIndent.Id = Convert.ToInt32(ddLocation.SelectedValue);

                }
                else if (ddUser.SelectedIndex == 3)
                {
                    objRecvIndent.Id = Convert.ToInt32(ddHotelName.SelectedValue);
                }

                using (InventoryClient proxyDispIndent = new InventoryClient())
                {
                    lstDispIndent = proxyDispIndent.ViewRecvIndent(objRecvIndent);
                }
                ddRequestNo.DataSource = lstDispIndent;
                ddRequestNo.DataTextField = "ReqIndentNo";
                ddRequestNo.DataValueField = "ReqIndentMastId";
                ddRequestNo.DataBind();

                ddRequestNo.Items.Insert(0, new ListItem("-- Select --", "0"));

            }
            catch (FaultException ex)
            {
            }
            catch (Exception ex)
            {

            }
            finally
            {
                lstDispIndent = null;
                objRecvIndent = null;
            }
        }

        protected void FillGridview(int pageIndex, int PageSize)
        {
            DispIndent enDispIndent = new DispIndent();
            List<DispIndent> lstDispIndent = new List<DispIndent>();
            try
            {
                enDispIndent.Action = "RE";
                enDispIndent.ReqIndentMastId = Convert.ToInt32(ddRequestNo.SelectedValue);
                if (ddSize.SelectedValue != "10")
                {
                    enDispIndent.PageSize = Convert.ToInt32(ddSize.SelectedValue);
                }
                else
                {
                    enDispIndent.PageSize = 10;

                }
                enDispIndent.PageNo = pageIndex;
                using (InventoryClient prxyDispIndent = new InventoryClient())
                {
                    lstDispIndent = prxyDispIndent.ViewDispIndent(enDispIndent);
                }
                gvDispIndent.DataSource = lstDispIndent;
                gvDispIndent.DataBind();

                if (gvDispIndent.Rows.Count > 0)
                {
                    
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;
                    btnReset.Visible = true;
                    btnSubmit.Visible = true;
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    ViewState["TotalCount"] = lstDispIndent[0].TotalCount;
                    ViewState["index"] = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstDispIndent[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstDispIndent[0].TotalCount));

                }
                else
                {

                    btnReset.Visible = false;
                    btnSubmit.Visible = false;
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "alert('There is an Error');", true);
            }
            finally
            {
                enDispIndent = null;
                lstDispIndent = null;
            }
        }

        private string ValidateGridView()
        {

            try
            {
                if (txtDispatchDate.Text == string.Empty)
                {
                    return txtDispatchDate.ClientID + ";Please enter Dispatch date !";
                }
                foreach (GridViewRow gr in gvDispIndent.Rows)
                {

                    if (((CheckBox)gr.FindControl("chkSelectSingle")).Checked && ((((TextBox)gr.FindControl("txtNoOfItemsDisp")).Text) == string.Empty || (((TextBox)gr.FindControl("txtNoOfItemsDisp")).Text) == "0" || (Convert.ToInt32(((HiddenField)gr.FindControl("hdnNoOfItems")).Value) - Convert.ToInt32(((HiddenField)gr.FindControl("hdnNoOfItemsDisp")).Value)) < Convert.ToInt32(((TextBox)gr.FindControl("txtNoOfItemsDisp")).Text)))
                    {
                        pageIndex = Convert.ToInt32(hdnCurrentIndex.Value);

                        pageSize = Convert.ToInt32(ddSize.SelectedValue);
                        uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, pageIndex);
                        ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
                        return ((TextBox)gr.FindControl("txtNoOfItemsDisp")).ClientID + ";Please enter valid No of Item dispatch !";

                      
                    }



                }
            }
            catch (Exception ex) { }
            return "1";
        }
        public string ValidateDispVal()
        {
            try
            {
                for (int intRow = 0; intRow < gvDispIndent.Rows.Count; intRow++)
                {
                    if ((Convert.ToInt32(((HiddenField)gvDispIndent.Rows[intRow].FindControl("hdnNoOfItems")).Value) - Convert.ToInt32(((HiddenField)gvDispIndent.Rows[intRow].FindControl("hdnNoOfItemsDisp")).Value)) < Convert.ToInt32(((TextBox)gvDispIndent.Rows[intRow].FindControl("txtNoOfItemsDisp")).Text))
                    {
                        return ((TextBox)gvDispIndent.Rows[intRow].FindControl("txtNoOfItemsDisp")).ClientID + "No Of Items dispatch cannot be greater then No of Items Requested";
                    }
                }
            }
            catch (Exception ex) { }
            return "1";
        }
        private void AddDispIndent()
        {
            DispIndent enDispIndent = new DispIndent();
            DispIndent xml = null;
            List<DispIndent> lstDispIndent = new List<DispIndent>();
            int intOutParam = 0;
            string strMsg = string.Empty;
            try
            {

                if ((strMsg = ValidateGridView()) == "1")
                {
                    foreach (GridViewRow gr in gvDispIndent.Rows)
                    {

                        if (((CheckBox)gr.FindControl("chkSelectSingle")).Checked)
                        {
                            xml = new DispIndent();
                            xml.ReqIndentId = Convert.ToInt32(((HiddenField)gr.FindControl("hdnReqIndentId")).Value);
                            xml.NoOfItemsDisp = Convert.ToInt32(((TextBox)gr.FindControl("txtNoOfItemsDisp")).Text);
                            lstDispIndent.Add(xml);
                        }
                    }
                    enDispIndent.Action = "A";
                    enDispIndent.DateOfDispatch = txtDispatchDate.Text;
                    enDispIndent.DISP_INDENT_XML = lstDispIndent;
                    using (InventoryClient prxyIc = new InventoryClient())
                    {
                        strMsg = prxyIc.AddDispIndent(enDispIndent);
                    }
                    if (int.TryParse(strMsg, out intOutParam))
                    {
                        strMsg = CommonHelper.GetEnumDescription((CommonMessages)intOutParam);
                    }
                    pageIndex = Convert.ToInt32(hdnCurrentIndex.Value);

                    pageSize = Convert.ToInt32(ddSize.SelectedValue);
                    uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg + "');window.location='DispatchIndent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", strMsg.Split(';')[0]+".focus();alert('" + strMsg.Split(';')[1] + "');", true);
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                enDispIndent = null;
                lstDispIndent = null;
                xml = null;
            }
        }


        #endregion


        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageIndex = uclPager.CurrentClickedIndex;
            FillGridview(pageIndex, pageSize);
        }

        protected void ddsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            ViewState["index"] = pageIndex;
            FillGridview(pageIndex, pageSize);
        }


        protected void btnShow_Click(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddDispIndent();

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='DispatchIndent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }

        protected void gvDispIndent_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && ( Convert.ToInt32(((HiddenField)e.Row.FindControl("hdnNoOfItems")).Value)) <=Convert.ToInt32(((HiddenField)e.Row.FindControl("hdnNoOfItemsDisp")).Value))
            {
                ((TextBox)e.Row.FindControl("txtNoOfItemsDisp")).Enabled = false;
                ((CheckBox)e.Row.FindControl("chkSelectSingle")).Enabled = false;
                
            }
            else if(e.Row.RowType == DataControlRowType.DataRow)
            {
                ((TextBox)e.Row.FindControl("txtNoOfItemsDisp")).Enabled = true;
                ((CheckBox)e.Row.FindControl("chkSelectSingle")).Enabled = true;
            }

        }
        protected void ddUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            TogDropDown();
            if (ddUser.SelectedIndex == 1)
            {
                GetReqNo();
                divReqIndent.Visible = true;
            }
            else
            {
                ddRequestNo.Items.Clear();
                ddRequestNo.Items.Insert(0, new ListItem("-- Select --", "0"));
                divReqIndent.Visible = false;
            }
           
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        protected void ddLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
            if (ddUser.SelectedIndex == 2 && ddLocation.SelectedIndex > 0)
            {
                divReqIndent.Visible = true;
                GetReqNo();
            }
            else if (ddUser.SelectedIndex == 3)
            {
                ddHotelName.Items.Clear();
                ddHotelName.Items.Insert(0, new ListItem("-- Select --", "0"));
                GetLocAndHotel();
                ddRequestNo.Items.Clear();
                ddRequestNo.Items.Insert(0, new ListItem("-- Select --", "0"));
                divReqIndent.Visible = false;
            }
            else
            {
                divReqIndent.Visible = false;
            }
           

            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddUser.SelectedIndex == 3 && ddHotelName.SelectedIndex > 0)
            {

                divReqIndent.Visible = true;
                GetReqNo();

            }
            else
            {
                ddRequestNo.Items.Clear();

                ddRequestNo.Items.Insert(0, new ListItem("-- Select --", "0"));
                divReqIndent.Visible = false;
            }
           
            pageSize = Convert.ToInt32(ddSize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
}
