#region Page Info
//**********************************************************************************************
// File Name             : ViewConfigShopPayment.aspx.cs
// Description           : View Payment Schedule configuration of the Shop
// Created by            : Gaytri Prasad Das
// Created on            :  15-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//
// Procedures Used       :USP_JTDC_PRO_SHOP_MANAGE_PAYMENTCONFIG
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

    public partial class ViewConfigShopPayment : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        FillList objFillLst = new FillList();
        List<GenerateShopXMLDetails> objGnrtShopXMLDtls = new List<GenerateShopXMLDetails>();
        GenerateShopXMLDetails objGnrtShopXML = new GenerateShopXMLDetails();
        ShopPaymentConfig objShopPymntPrpty = new ShopPaymentConfig();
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
                if (CommonHelper.GetPostBackControlId(this, "ddlShopingComplx"))
                {

                    if (grdPaymentConfigDtls.Rows.Count > 0)
                    {
                        uclPager.AddPageLinks(tableDataCount, Convert.ToInt32(ddlsize.SelectedValue), pageIndex);
                        
                    }
                }
                else
                {
                    ApplyPaging();
                }
                if (!Page.IsPostBack)
                {
                    this.Form.DefaultFocus = this.ddlShopingComplx.ClientID;
                    this.Form.DefaultButton = this.btnShow.UniqueID;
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
                    if (Request.QueryString["PymntConfigId"] != null)
                    {
                        ddlShopingComplx.ClearSelection();
                        if (ddlShopingComplx.Items.FindByValue(Request.QueryString["ddlScmplxVal"].ToString()) == null)
                        {
                            ddlShopingComplx.SelectedValue = "0";
                        }
                        else
                        {
                            ddlShopingComplx.Items.FindByValue(Request.QueryString["ddlScmplxVal"].ToString()).Selected = true;
                        }
                        ddlShopingComplx_SelectedIndexChanged(ddlShopingComplx, null);
                        ddlShop.ClearSelection();
                        if (ddlShop.Items.FindByValue(Request.QueryString["ddlShpVal"].ToString()) == null)
                        {
                            ddlShop.SelectedValue = "0";
                        }
                        else
                        {
                            ddlShop.Items.FindByValue(Request.QueryString["ddlShpVal"].ToString()).Selected = true;
                        }
                    }
                    FillGridview(pageIndex, pageSize);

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
            try
            {
                objFillLst.FrstConditionId = 3;
                CommonHelper.PopulateList("P", ddlShopingComplx, objFillLst);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            //finally
            //{
            //    objFillLst = null;
            //}
        }
        #endregion
        #region "Fill Shop DropDown List"
        protected void ddlShopingComplx_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                CommonHelper.PopulateList("LS", ddlShop, objFillLst);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        protected void FillGridview(int pageIndex, int PageSize)
        {
            List<ClsShopPropertyDtls> objLst = new List<ClsShopPropertyDtls>();
            try
            {
                objShopPymntPrpty.Action = "V";
                objShopPymntPrpty.ShoppingComplexId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                objShopPymntPrpty.ShopId = Convert.ToInt32(ddlShop.SelectedValue);
                if (ddlsize.SelectedValue != "10")
                {
                    objShopPymntPrpty.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    objShopPymntPrpty.PageSize = 10;
                }
                objShopPymntPrpty.PageNo = pageIndex;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopPaymentConfigDtls(objShopPymntPrpty);
                }
                if (objLst.Count != 0)
                {
                    grdPaymentConfigDtls.DataSource = objLst[0].ConfigDtls;
                    grdPaymentConfigDtls.DataBind();

                    if (grdPaymentConfigDtls.Rows.Count > 0)
                    {
                        btnDelete.Visible = true;
                        divPagingShow.Visible = true;
                        divPaging.Visible = true;

                        hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                        uclPager.AddPageLinks(Convert.ToInt32(objLst[0].ConfigDtls[0].TotalCount), pageSize, pageIndex);
                        ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objLst[0].ConfigDtls[0].TotalCount));
                        ViewState["PAGE.SIZE"] = objLst[0].ConfigDtls[0].TotalCount;

                    }
                    else
                    {
                        btnDelete.Visible = false;
                        divPagingShow.Visible = false;
                        divPaging.Visible = false;
                    }
                }
                else
                {
                    btnDelete.Visible = false;
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                    grdPaymentConfigDtls.DataSource = null;
                    grdPaymentConfigDtls.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                //objLeasPrpty = null;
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
            ddlsize.ClearSelection();
            ddlsize.SelectedValue = "10";
            FillGridview(1, pageSize);
        }
        #endregion
        #region "Delete button click event"
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {

                objShopPymntPrpty.Action = "D";
                objShopPymntPrpty.ShopIds = CommonHelper.SerializeToXMLString(ConvertToList());
                objShopPymntPrpty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                if (objGnrtShopXMLDtls.Count != 0)
                {
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngShopPaymentConfig(objShopPymntPrpty);
                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    ddlsize.ClearSelection();
                    ddlsize.SelectedValue = "10";
                    FillGridview(1, pageSize);
                }
                else
                {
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
                //objLeasPrpty = null;
            }
        }
        #endregion
        #region "Convert To List function"
        private List<GenerateShopXMLDetails> ConvertToList()
        {
            foreach (GridViewRow rw in grdPaymentConfigDtls.Rows)
            {
                CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
                if (chkSelectSingle.Checked == true)
                {
                    objGnrtShopXML = new GenerateShopXMLDetails();
                    objGnrtShopXML.DetailsId = Convert.ToInt32(grdPaymentConfigDtls.DataKeys[rw.RowIndex].Values[0].ToString());
                    objGnrtShopXMLDtls.Add(objGnrtShopXML);
                }

            }
            return objGnrtShopXMLDtls;
        }
        #endregion
        #region "GridView Row DataBound"
        protected void grdPaymentConfigDtls_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                LinkButton lbtnDraft = (LinkButton)e.Row.FindControl("lbtnDraft");
                //LinkButton lbtnDetails = (LinkButton)e.Row.FindControl("lbtnDetails");
                //lbtnDetails.Attributes.Add("onclick", "OpenPopup('ViewPaymentModePopup.aspx?ConFgDtlId=" + grdPaymentConfigDtls.DataKeys[e.Row.RowIndex].Values[0].ToString() + "')");
                if (Convert.ToInt32(grdPaymentConfigDtls.DataKeys[e.Row.RowIndex].Values[1].ToString()) == 1)
                {
                    //lbtnDetails.Attributes.Add("onclick", "OpenPopup('ViewPaymentModePopup.aspx?ConFgDtlId=" + grdPaymentConfigDtls.DataKeys[e.Row.RowIndex].Values[0].ToString() + "')");
                    lbtnDraft.Visible = true;
                }
                else
                {
                    lbtnDraft.Visible = false;
                }
                //lbtnDetails.PostBackUrl = "ViewPaymentModePopup.aspx?ConFgDtlId=" + grdPaymentConfigDtls.DataKeys[e.Row.RowIndex].Values[0].ToString() + "";
                if (Convert.ToInt32(grdPaymentConfigDtls.DataKeys[e.Row.RowIndex].Values[2]) == 1)
                {
                    e.Row.Cells[8].Text = "Active";
                }
                else if (Convert.ToInt32(grdPaymentConfigDtls.DataKeys[e.Row.RowIndex].Values[2]) == 2)
                {
                    e.Row.Cells[8].Text = "Transfered";
                }
                else
                {
                    e.Row.Cells[8].Text = "-";
                }
            }
        }
        #endregion
        #region "Gridview Row Command event"
        protected void grdPaymentConfigDtls_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Draft")
            {
                Response.Redirect("AddConfigShopPayment.aspx?PymntConfigId=" +Server.UrlEncode( e.CommandArgument.ToString()) + "&ddlScmplxVal=" + Server.UrlEncode(ddlShopingComplx.SelectedValue) + "&ddlShpVal="+ Server.UrlEncode(ddlShop.SelectedValue) +"&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value.ToString()) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"].ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "");
            }
        }
        #endregion
    }
