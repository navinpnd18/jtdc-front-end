#region Page Info
//**********************************************************************************************
// File Name             : viewMiscellaniousRevenue.aspx
// Description           : This page view miscellanious revenue
// Created by            :  Swapan Banerjee
// Created on            :  
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TR_MISC_REV_AED,USP_JTDC_TR_MISC_REV_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using TaxRevenue;

using System.ServiceModel;


public partial class viewMiscellaniousRevenue : System.Web.UI.Page
{

    int pageIndex = 1;
    int pageSize = 10;
    public string strMessage = string.Empty;
    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }
 
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            //FillHotel();
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            FillDDRevHead();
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

    private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
    {

        litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
        litTotalRecord.Text = totalRecords.ToString();
        int last = (((pageNumber - 1) * pageSize) + pageSize);
        litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
        hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
    }

    protected void FillGridview(int pageIndex, int PageSize)
    {
        List<MiscRev> lstMiscRev = new List<MiscRev>();
        MiscRev enMiscRev = new MiscRev();

        try
        {
            enMiscRev.Action = "V";
            if (ddRevenueHead.SelectedIndex > 0)
            {
                enMiscRev.Revenue = ddRevenueHead.Text;
            }
            else
            {
                enMiscRev.Revenue = "";
            }
            enMiscRev.MiscRevId = Convert.ToInt32(ddRevenueHead.SelectedValue);
            if (ddSize.SelectedValue != "10")
            {
                enMiscRev.PageSize = Convert.ToInt32(ddSize.SelectedValue);
            }
            else
            {
                enMiscRev.PageSize = 10;

            }
            enMiscRev.PageNo = pageIndex;
            using (TaxRevenueClient prxyMiscRev = new TaxRevenueClient())
            {
                lstMiscRev = prxyMiscRev.ViewMiscRev(enMiscRev);
            }
            gvMiscRev.DataSource = lstMiscRev;
            gvMiscRev.DataBind();

            if (gvMiscRev.Rows.Count > 0)
            {
                btnDelete.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstMiscRev[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstMiscRev[0].TotalCount));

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
            enMiscRev = null;
            lstMiscRev = null;
        }
    }

    /// <summary>
    /// Fetching data on Revenue Head dropdown
    /// </summary>

    protected void FillDDRevHead()
    {
        List<MiscRev> lstMiscRev = new List<MiscRev>();
        MiscRev enMiscRev = new MiscRev();

        try
        {
            enMiscRev.Action = "VD";

            //enManageRev.PageNo = 1;
            //enManageRev.PageSize =10 ;

            using (TaxRevenueClient prxyMiscRev = new TaxRevenueClient())
            {
                lstMiscRev = prxyMiscRev.ViewMiscRev(enMiscRev);
            }
            ddRevenueHead.DataSource = lstMiscRev;
            ddRevenueHead.DataTextField = "Revenue";
            ddRevenueHead.DataValueField = "MiscRevId";
            ddRevenueHead.DataBind();
            ddRevenueHead.Items.Insert(0, new ListItem("--Select--", "0"));


        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            enMiscRev = null;
            lstMiscRev = null;
        }
    }
    #endregion
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string strMisRev = string.Empty;
        MiscRev enObjMisRev = new MiscRev();
        string strRetval = string.Empty;
        string strErrorMsg = string.Empty;
        try
        {
            for (int rowNo = 0; rowNo < gvMiscRev.Rows.Count; rowNo++)
            {
                CheckBox gvChkBox = (CheckBox)gvMiscRev.Rows[rowNo].FindControl("chkSelectSingle");
                if (gvChkBox.Checked)
                {
                    strMisRev += strMisRev + gvMiscRev.DataKeys[rowNo].Value.ToString() + ",";
                }
            }
            if (!string.IsNullOrEmpty(strMisRev))
            {
                strMisRev = strMisRev.Trim(',');
                enObjMisRev.MiscRevIds = strMisRev;
                enObjMisRev.Action = "D";
                enObjMisRev.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                TaxRevenueClient dltObjProxy = new TaxRevenueClient();
                strRetval = dltObjProxy.AddMiscRev(enObjMisRev);
                strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');", true);
                FillGridview(pageIndex, pageSize);
            }
        }
        catch (FaultException ex)
        {


            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {

            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        finally
        {
            enObjMisRev = null;
            strMisRev = null;
            strRetval = null;
            strErrorMsg = null;
        }
    }
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        pageIndex = uclPager.CurrentClickedIndex;
        FillGridview(pageIndex, pageSize);
    }
    protected void ddsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    
      protected void Action_Click(object sender, EventArgs e)
        {
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

            string url = "addMiscellaniousRevenue.aspx?MId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddSize.SelectedValue);
            Response.Redirect(url);

        }

    protected void gvMiscRev_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();



        }
    }
}
