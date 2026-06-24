#region Page Info
//**********************************************************************************************
// File Name             : ViewShopOwner.aspx.cs
// Description           : View Shop owner details
// Created by            : Gaytri Prasad Das
// Created on            : 09-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//
// Procedures Used       : USP_JTDC_PRO_SHOPPINGCOMPLEX_MANAGE_SHOP
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class ViewShopOwner : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        ShoppingComplex objShopComplx = new ShoppingComplex();
        List<ShoppingComplex> objLst = new List<ShoppingComplex>();
        List<GenerateShopXMLDetails> objShopDtls = new List<GenerateShopXMLDetails>();
        GenerateShopXMLDetails objShop = new GenerateShopXMLDetails();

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
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //if (CommonHelper.GetPostBackControlId(this, "btnShow"))
                //{

                //    if (grdOwnerDtls.Rows.Count > 0)
                //    {
                //        uclPager.AddPageLinks(tableDataCount, pageSize, pageIndex);
                //    }
                //}
                //else
                //{
                    this.Form.DefaultButton = this.btnShow.UniqueID.ToString();
                    ApplyPaging();
                //}

                if (!Page.IsPostBack)
                {
                    this.Form.DefaultFocus = this.ddlShoppingComplx.ClientID.ToString();

                    FillDropDown();
                    if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                    {
                        pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                    }
                    if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                    {
                        pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                        ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
                    }
                    if (Request.QueryString["OwnerShipGrpId"] != null)
                    {
                        if (ddlShoppingComplx.Items.FindByValue(Request.QueryString["ddlSCmplxVal"].ToString()) == null)
                        {
                            ddlShoppingComplx.SelectedValue = "0";
                        }
                        else
                        {
                            ddlShoppingComplx.Items.FindByValue(Request.QueryString["ddlSCmplxVal"].ToString()).Selected = true;
                        }
                        lblShowText.Visible = false;
                        FillGridview(pageIndex, pageSize);
                    }
                    else
                    {
                        lblShowText.Text = "Please Select A Shopping Complex And Then Click On Show Button To View Owner Details";
                        divViewShopDtls.Visible = false;
                        lblheading.Text = "";
                    }

                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('" + ex.Message.ToString() + "');", true);
            }
        }
        #endregion
        #region "Fill DropDown List"
        protected void FillDropDown()
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = 3;
                CommonHelper.PopulateList("P", ddlShoppingComplx, objFillLst);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFillLst = null;
            }
        }
        #endregion
        protected void FillGridview(int pageIndex, int PageSize)
        {
            try
            {
                objShopComplx.Action = "OV";
                objShopComplx.ShoppingComplexId = Convert.ToInt32(ddlShoppingComplx.SelectedValue);
                if (ddlsize.SelectedValue != "10")
                {
                    objShopComplx.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    objShopComplx.PageSize = 10;
                }
                objShopComplx.PageNo = pageIndex;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopDtls(objShopComplx);
                }
                grdOwnerDtls.DataSource = objLst;
                grdOwnerDtls.DataBind();

                if (grdOwnerDtls.Rows.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(objLst[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objLst[0].TotalCount));
                    ViewState["PAGE.SIZE"] = objLst[0].TotalCount;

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
                objShopComplx = null;
                objLst = null;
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
        #region "Page Size DropDown selected index changed"
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
        #endregion
        #region "Show button click event"
        protected void btnShow_Click(object sender, EventArgs e)
        {
            lblShowText.Visible = false;
            ddlsize.ClearSelection();
            ddlsize.SelectedValue = "10";
            divViewShopDtls.Visible = true;
            lblheading.Text = "Shop Owner details of the Shopping Complex <strong>" + ddlShoppingComplx.SelectedItem.Text + "</strong>";
            FillGridview(1, pageSize);
        }
        #endregion
        #region "Delete button click event"
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {

                objShopComplx.Action = "OD";
                objShopComplx.ShopIds = CommonHelper.SerializeToXMLString(ConvertToList());
                objShopComplx.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                if (objShopDtls.Count != 0)
                {
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngShop(objShopComplx);
                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    ddlsize.ClearSelection();
                    ddlsize.SelectedValue = "10";
                    FillGridview(1, pageSize);
                }
                else
                {
                    //If No Check Box is selected
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse("9"));
                }
                ScriptManager.RegisterStartupScript(btnDelete, this.GetType(), "Myalert", "alert('" + message + "');", true);
                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objShopComplx = null;
            }
        }
        #endregion
        #region "Convert To List function"
        private List<GenerateShopXMLDetails> ConvertToList()
        {
            foreach (GridViewRow rw in grdOwnerDtls.Rows)
            {
                CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
                if (chkSelectSingle.Checked == true)
                {
                    objShop = new GenerateShopXMLDetails();
                    objShop.DetailsId = Convert.ToInt32(grdOwnerDtls.DataKeys[rw.RowIndex].Values[0].ToString());
                    objShopDtls.Add(objShop);
                }

            }
            return objShopDtls;
        }
        #endregion
        #region "GridView Row DataBound"
        protected void grdOwnerDtls_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }
        #endregion
        #region "Gridview Row Command event"
        protected void grdOwnerDtls_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edt")
            {
                Response.Redirect("AddShopOwner.aspx?OwnerShipGrpId=" +Server.UrlEncode( e.CommandArgument.ToString() )+ "&ddlSCmplxVal=" + Server.UrlEncode(ddlShoppingComplx.SelectedValue) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value.ToString()) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&btn=" +Server.UrlEncode( Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "");
            }
        }
        #endregion
        
    }
