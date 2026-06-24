using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SchemeMonitor;
using System.Globalization;
using System.ServiceModel;

public partial class Scheme_RptMonthWiseProStatusRpt : System.Web.UI.Page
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
       ApplyPaging();
       if (!IsPostBack)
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
           GetYear();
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
    
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        pageIndex = uclPager.CurrentClickedIndex;
        FillGridview(pageIndex, pageSize);
    }


   
    protected void FillGridview(int pageIndex, int PageSize)
    {
        Report enRpt = new Report();
        List<Report> lstRpt = new List<Report>();
        try
        {
            enRpt.Action = "V";
            enRpt.Year = Convert.ToInt32(ddYear.SelectedValue);
            enRpt.Month = Convert.ToInt32(ddMonth.SelectedValue);
            if (ddSize.SelectedValue != "10")
            {
                enRpt.PageSize = Convert.ToInt32(ddSize.SelectedValue);
            }
            else
            {
                enRpt.PageSize = 10;

            }
            enRpt.PageNo = pageIndex;
            using (SchemeMonitorBLLClient prxySM = new SchemeMonitorBLLClient())
            {
                lstRpt = prxySM.ViewReport(enRpt);
            }
            gvRpt.DataSource = lstRpt;
            gvRpt.DataBind();

            if (gvRpt.Rows.Count > 0)
            {
               
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstRpt[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstRpt[0].TotalCount));

            }
            else
            {
               
                divPagingShow.Visible = false;
                divPaging.Visible = false;
            }

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enRpt = null;
            lstRpt = null;
        }
    }
    private void GetYear()
    {
        try
        {
            ddYear.Items.Clear();
            ddYear.Items.Add(new ListItem("-- All --", "0"));
            for (int intYear = 2000; intYear < 2050; intYear++)
            {
                ddYear.Items.Add(intYear.ToString());
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
        }
    }
    #endregion
   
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

    protected void ddYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Convert.ToInt32(ddYear.SelectedValue) > 0)
        {
            ddMonth.Enabled = true;
        }
        else
        {
            ddMonth.SelectedValue = "0";
            ddMonth.Enabled = false;
        }
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    protected void gvRpt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}