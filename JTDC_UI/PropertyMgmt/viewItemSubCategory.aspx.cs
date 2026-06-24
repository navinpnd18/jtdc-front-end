using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using Inventory;

using System.ServiceModel;



public partial class viewItemSubCategory : System.Web.UI.Page
{

    List<ItemSubCategory> lstItemSubCat = new List<ItemSubCategory>();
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
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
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
                ddSize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }

            FillGridview(pageIndex, pageSize);
            GetItemCat();

        }
    }
    #endregion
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
    protected void GetItemCat()
    {
        ItemSubCategory enItemSubCat = new ItemSubCategory();
        lstItemSubCat = new List<ItemSubCategory>();
        try
        {
            enItemSubCat.Action = "VD";

            using (InventoryClient prxyTaxRev = new InventoryClient())
            {
                lstItemSubCat = prxyTaxRev.ViewItemSubCategory(enItemSubCat);
            }
            ddItemCategory.DataSource = lstItemSubCat;
            ddItemCategory.DataTextField = "ItemCategoryName";
            ddItemCategory.DataValueField = "ItemCategoryId";
            ddItemCategory.DataBind();
            ddItemCategory.Items.Insert(0, new ListItem("--Select--", "0"));


        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            enItemSubCat = null;
            lstItemSubCat = null;
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        ItemSubCategory enItemSubCat = new ItemSubCategory();
        lstItemSubCat = new List<ItemSubCategory>();
        try
        {
            enItemSubCat.Action = "V";
            enItemSubCat.ItemCategoryId = Convert.ToInt32(ddItemCategory.SelectedValue);
            if (ddSize.SelectedValue != "10")
            {
                enItemSubCat.PageSize = Convert.ToInt32(ddSize.SelectedValue);
            }
            else
            {
                enItemSubCat.PageSize = 10;

            }
            enItemSubCat.PageNo = pageIndex;
            using (InventoryClient prxyTaxRev = new InventoryClient())
            {
                lstItemSubCat = prxyTaxRev.ViewItemSubCategory(enItemSubCat);
            }
            gvItemSubCat.DataSource = lstItemSubCat;
            gvItemSubCat.DataBind();

            if (gvItemSubCat.Rows.Count > 0)
            {
                btnDelete.Visible = true;
                //divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstItemSubCat[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstItemSubCat[0].TotalCount));

            }
            else
            {
                btnDelete.Visible = false;
                divPaging.Visible = false;
                divPaging.Visible = false;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            enItemSubCat = null;
            lstItemSubCat = null;
        }
    }
    #endregion

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string strDltItemSubCatId = string.Empty;
        ItemSubCategory enItemSubCat = new ItemSubCategory();
        string strRetval = string.Empty;
        string strErrorMsg = string.Empty;
        try
        {
            for (int rowNo = 0; rowNo < gvItemSubCat.Rows.Count; rowNo++)
            {
                CheckBox gvChkBox = (CheckBox)gvItemSubCat.Rows[rowNo].FindControl("chkSelectSingle");
                if (gvChkBox.Checked)
                {
                    strDltItemSubCatId += gvItemSubCat.DataKeys[rowNo].Value.ToString() + ",";
                }
            }
            if (!string.IsNullOrEmpty(strDltItemSubCatId))
            {
                strDltItemSubCatId = strDltItemSubCatId.Trim(',');
                enItemSubCat.ItemSubCategoryIds = strDltItemSubCatId;
                enItemSubCat.Action = "D";
                enItemSubCat.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                InventoryClient dltObjProxy = new InventoryClient();
                strRetval = dltObjProxy.AddItemSubCategory(enItemSubCat);
                strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');", true);
                FillGridview(pageIndex, pageSize);
            }
        }
        catch (FaultException ex)
        {

            enItemSubCat = null;
            strDltItemSubCatId = null;
            strRetval = null;
            strErrorMsg = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            enItemSubCat = null;
            strDltItemSubCatId = null;
            strRetval = null;
            strErrorMsg = null;
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        finally
        {
            enItemSubCat = null;
            strDltItemSubCatId = null;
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

    protected void gvManageRevenueHead_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }

    protected void Action_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "addItemSubCategory.aspx?ISId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddSize.SelectedValue);
        Response.Redirect(url);

    }
    protected void ddItemCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void gvItemSubCat_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}
