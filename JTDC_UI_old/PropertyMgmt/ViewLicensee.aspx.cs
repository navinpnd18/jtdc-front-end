#region Page Info
//**********************************************************************************************
// File Name             : ViewLicensee.aspx.cs
// Description           :View Lessee information details
// Created by            : Gaytri Prasad Das
// Created on            :  01-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//
// Procedures Used       : USP_JTDC_PRO_LEASE_MANAGE_LICENSE 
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



    public partial class ViewLicensee : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        LeaseProperty objLeasPrpty = new LeaseProperty();
        FillList objFillLst = new FillList();
        List<LeaseProperty> objLst = new List<LeaseProperty>();
        List<GenerateXMLDetails> objGnrtXMLDtls = new List<GenerateXMLDetails>();
        GenerateXMLDetails objGnrtXML = new GenerateXMLDetails();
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
                if (CommonHelper.GetPostBackControlId(this, "btnShow"))
                {

                    if (grdLeaseLcnseDtls.Rows.Count > 0)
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
                    this.Form.DefaultFocus = this.ddlHotel.ClientID;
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
                    if (Request.QueryString["LcnsId"] != null)
                    {
                        if (ddlHotel.Items.FindByValue(Request.QueryString["ddlHVal"].ToString()) == null)
                        {
                            ddlHotel.SelectedValue = "0";
                        }
                        else
                        {
                            ddlHotel.Items.FindByValue(Request.QueryString["ddlHVal"].ToString()).Selected = true;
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
                objFillLst.FrstConditionId = 2;
                CommonHelper.PopulateList("P", ddlHotel, objFillLst);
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
                objLeasPrpty.Action = "V";
                objLeasPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
                if (ddlsize.SelectedValue != "10")
                {
                    objLeasPrpty.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    objLeasPrpty.PageSize = 10;
                }
                objLeasPrpty.PageNo = pageIndex;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewLesseeDtls(objLeasPrpty);
                }
                grdLeaseLcnseDtls.DataSource = objLst;
                grdLeaseLcnseDtls.DataBind();

                if (grdLeaseLcnseDtls.Rows.Count > 0)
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
                objLeasPrpty = null;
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
            pageIndex = uclPager.CurrentClickedIndex;
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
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

                objLeasPrpty.Action = "D";
                objLeasPrpty.LicenseIds = CommonHelper.SerializeToXMLString(ConvertToList());
                objLeasPrpty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                if (objGnrtXMLDtls.Count !=0)
                {
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngLeaseLicense(objLeasPrpty);
                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    ScriptManager.RegisterStartupScript(btnDelete, this.GetType(), "Myalert", "alert('" + message + "');", true);
                    ddlsize.ClearSelection();
                    ddlsize.SelectedValue = "10";
                    FillGridview(1, pageSize);
                }
                else //If no check box is selected
                {
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse("9"));
                    ScriptManager.RegisterStartupScript(btnDelete, this.GetType(), "Myalert", "alert('" + message + "');", true);
                }
               
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLeasPrpty = null;
            }
        }
        #endregion
        #region "Convert To List function"
        private List<GenerateXMLDetails> ConvertToList()
        {
            foreach (GridViewRow rw in grdLeaseLcnseDtls.Rows)
            {
                CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
                if (chkSelectSingle.Checked == true)
                {
                    objGnrtXML = new GenerateXMLDetails();
                    objGnrtXML.DetailsId = Convert.ToInt32(grdLeaseLcnseDtls.DataKeys[rw.RowIndex].Values[0].ToString());
                    objGnrtXMLDtls.Add(objGnrtXML);
                }

            }
            return objGnrtXMLDtls;
        }
        #endregion
        #region "GridView Row DataBound"
        protected void grdLeaseLcnseDtls_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                LinkButton lbtnEdit = (LinkButton)e.Row.FindControl("lbtnEdit");
                if (Convert.ToInt32(grdLeaseLcnseDtls.DataKeys[e.Row.RowIndex].Values[1].ToString()) == 0)
                {
                    lbtnEdit.Visible = true;
                }
                else
                {
                    lbtnEdit.Visible = false;
                }
                
            }
        }
        #endregion
        #region "Gridview Row Command event"
        protected void grdLeaseLcnseDtls_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edt")
            {
                Response.Redirect("AddLicensee.aspx?LcnsId=" +Server.UrlEncode( e.CommandArgument.ToString()) + "&ddlHVal=" +Server.UrlEncode( ddlHotel.SelectedValue )+ "&PgIndx=" +Server.UrlEncode( hdnCurrentIndex.Value.ToString()) + "&PgSize=" +Server.UrlEncode( ddlsize.SelectedValue) + "&linkm=" +Server.UrlEncode( Request.QueryString["linkm"].ToString()) + "&linkn=" +Server.UrlEncode( Request.QueryString["linkn"]) + "&btn=" +Server.UrlEncode( Request.QueryString["btn"]) + "&tab=" +Server.UrlEncode( Request.QueryString["tab"]) + "");
            }
        }
        #endregion
        
    }
