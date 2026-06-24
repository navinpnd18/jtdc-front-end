using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SchemeMonitor;
using System.Globalization;
using System.ServiceModel;

public partial class Scheme_RptFinantialProgressReport : System.Web.UI.Page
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
            GetDistrict();
            FillGridview(pageIndex, pageSize);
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
            enRpt.Action = "FR";
            enRpt.Year = Convert.ToInt32(ddYear.SelectedValue);
            enRpt.Month = Convert.ToInt32(ddMonth.SelectedValue);
            enRpt.DistrictID = Convert.ToInt32(ddDistrict.SelectedValue);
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
    /// <summary>
    /// Get District
    /// </summary>
    private void GetDistrict()
    {
        List<Report> liDis = null;
        Report enDis = null;
        try
        {
            enDis = new Report();
            enDis.Action = "D";

            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liDis = proxySM.ViewReport(enDis);
            }
            ddDistrict.DataSource = liDis;
            ddDistrict.DataTextField = "District";
            ddDistrict.DataValueField = "DistrictID";
            ddDistrict.DataBind();
            ddDistrict.Items.Insert(0, new ListItem("-- All --", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error')", true);

        }
        finally
        {
            liDis = null;
            enDis = null;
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
    protected void lbScheme_Click(object sender, EventArgs e)
    {
        List<Report> liRpt = null;
        Report enObjRpt = null;
        GridViewRow rowSelect = null;
        try
        {
            enObjRpt = new Report();
            rowSelect=(GridViewRow)((LinkButton)sender).NamingContainer;
            enObjRpt.Action = "MP";
            enObjRpt.SchmMastId = int.Parse((rowSelect.FindControl("hdnSchmMastId") as HiddenField).Value);
            enObjRpt.Year = int.Parse(ddYear.SelectedValue);
            enObjRpt.Month = int.Parse(ddMonth.SelectedValue);
            enObjRpt.DistrictID = int.Parse(ddDistrict.SelectedValue);
            using (SchemeMonitorBLLClient prxySM = new SchemeMonitorBLLClient())
            {
                liRpt = prxySM.ViewReport(enObjRpt);
            }
            gvMProgDetails.DataSource = liRpt;
            gvMProgDetails.DataBind();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "", "$('#myModal').modal('show');", true);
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
            enObjRpt = null;
            liRpt = null;
            rowSelect = null;
        }

        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    protected void gvMProgDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[3].Text == "1")
            {
                e.Row.Cells[3].Text = "Jan";
            }
            else if (e.Row.Cells[3].Text == "2")
            {
                e.Row.Cells[3].Text = "Feb";
            }
            else if (e.Row.Cells[3].Text == "3")
            {
                e.Row.Cells[3].Text = "Mar";
            }
            else if (e.Row.Cells[3].Text == "4")
            {
                e.Row.Cells[3].Text = "Apr";
            }
            else if (e.Row.Cells[3].Text == "5")
            {
                e.Row.Cells[3].Text = "May";
            }
            else if (e.Row.Cells[3].Text == "6")
            {
                e.Row.Cells[3].Text = "Jun";
            }
            else if (e.Row.Cells[3].Text == "7")
            {
                e.Row.Cells[3].Text = "Jul";
            }
            else if (e.Row.Cells[3].Text == "8")
            {
                e.Row.Cells[3].Text = "Aug";
            }
            else if (e.Row.Cells[3].Text == "9")
            {
                e.Row.Cells[3].Text = "Sep";
            }
            else if (e.Row.Cells[3].Text == "10")
            {
                e.Row.Cells[3].Text = "Oct";
            }
            else if (e.Row.Cells[3].Text == "11")
            {
                e.Row.Cells[3].Text = "Nov";
            }
            else if (e.Row.Cells[3].Text == "12")
            {
                e.Row.Cells[3].Text = "Dec";
            }
        }
    }

    protected void gvRpt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}