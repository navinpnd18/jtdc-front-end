#region Page Info
//**********************************************************************************************
// File Name             : viewConfigCommission.aspx.cs
// Description           : View Configure Commission details
// Created by            : Gaytri Prasad Das
// Created on            : 22-Mar-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_TR_MANAGE_COMMISSION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using TaxRevenue;


public partial class viewConfigCommission : System.Web.UI.Page
{
    #region "Declaration"
    string strMsg = string.Empty;
    List<GenerateCommissionXMLDetails> objGnrtConfigXMLDtls = new List<GenerateCommissionXMLDetails>();
    GenerateCommissionXMLDetails objGnrtConfigXML = new GenerateCommissionXMLDetails();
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
            if (CommonHelper.GetPostBackControlId(this, "ddAuthorityType"))
            {

                if (grdConfigComison.Rows.Count > 0)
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
                if (Request.QueryString["ddlAgntTyp"] != null)
                {
                    if (ddAuthorityType.Items.FindByValue(Request.QueryString["ddlAgntTyp"].ToString()) == null)
                    {
                        ddAuthorityType.SelectedValue = "0";
                    }
                    else
                    {
                        ddAuthorityType.Items.FindByValue(Request.QueryString["ddlAgntTyp"].ToString()).Selected = true;
                    }
                    FillGridview(pageIndex, pageSize);
                }
                else
                {
                    lblShowText.Text = "Please Select a Authority Type to View Commission/Share Details ";
                    divViewSrvcDtls.Visible = false;
                }

            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('" + ex.Message.ToString() + "');", true);
        }
    }
    #endregion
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
    #region "Fill DropDown List"
    protected void FillDropDown()
    {
        try
        {
            CommonHelper.PopulateList("CE", ddAuthorityType);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Authority Type DropDown Selected Index Changed Event"
    protected void ddAuthorityType_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            if (ddAuthorityType.SelectedValue == "0")
            {
                lblShowText.Visible = true;
                divViewSrvcDtls.Visible = false;
                grdConfigComison.DataSource = null;
                grdConfigComison.DataBind();
            }
            else
            {
                lblShowText.Visible = false;
                divViewSrvcDtls.Visible = true;
                ddlsize.ClearSelection();
                ddlsize.SelectedValue = "10";
                FillGridview(1, pageSize);
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Fill Service Information Details"
    protected void FillGridview(int pageIndex, int PageSize)
    {
        List<ConfigCommission> objLst = new List<ConfigCommission>();
        ConfigCommission objConfigComs = new ConfigCommission();
        try
        {
            lblShowText.Visible = false;
            objConfigComs.Action = "V";
            objConfigComs.CommissionEntityTypeId = Convert.ToInt32(ddAuthorityType.SelectedValue);
            if (ddlsize.SelectedValue != "10")
            {
                objConfigComs.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objConfigComs.PageSize = 10;
            }
            objConfigComs.PageNo = pageIndex;
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                objLst = proxy.ViewConfigCommission(objConfigComs);
            }
            grdConfigComison.DataSource = objLst;
            grdConfigComison.DataBind();
            if (grdConfigComison.Rows.Count > 0)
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
            objLst = null;
            objConfigComs = null;
        }

    }
    #endregion
    //#region "Gridview Row Command event"
    //protected void grdConfigComison_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    if (e.CommandName == "Edt")
    //    {
    //        Response.Redirect("configCommission.aspx?ComsnConfigId=" + e.CommandArgument.ToString() + "&ddlAgntTyp=" + ddAuthorityType.SelectedValue + "&PgIndx=" + hdnCurrentIndex.Value.ToString() + "&PgSize=" + ddlsize.SelectedValue + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "");
    //    }
    //}
    //#endregion
    #region "Delete button click event"
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        ConfigCommission objConfigComs = new ConfigCommission();
        try
        {

            objConfigComs.Action = "D";
            objConfigComs.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objConfigComs.CommissionConfigDetails = CommonHelper.SerializeToXMLString(ConvertToList());
            if (objGnrtConfigXMLDtls.Count != 0)
            {
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    strMsg = proxy.MngConfigCommission(objConfigComs);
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
            objConfigComs = null;
        }
    }
    #endregion
    #region "Convert To List function"
    private List<GenerateCommissionXMLDetails> ConvertToList()
    {
        foreach (GridViewRow rw in grdConfigComison.Rows)
        {
            CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
            if (chkSelectSingle.Checked)
            {
                objGnrtConfigXML = new GenerateCommissionXMLDetails();
                objGnrtConfigXML.DetailsId = Convert.ToInt32(grdConfigComison.DataKeys[rw.RowIndex].Values[0].ToString());
                objGnrtConfigXMLDtls.Add(objGnrtConfigXML);
            }

        }
        return objGnrtConfigXMLDtls;
    }
    #endregion

    protected void Action_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("lbtnEdit");

        string url = "configCommission.aspx?ComsnConfigId=" + Server.UrlEncode(Edit.CommandArgument) + "&ddlAgntTyp=" + Server.UrlEncode(ddAuthorityType.SelectedValue) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
}
