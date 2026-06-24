using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SchemeMonitor;
using System.ServiceModel;
using CommonService;
using System.Globalization;

public partial class Scheme_ViewSchemeAllotment : System.Web.UI.Page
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


            GetSchemeName();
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

    protected void FillGridview(int pageIndex, int PageSize)
    {
        SchemeAllotment objSA = new SchemeAllotment();
        IList<SchemeAllotment> listSA = new List<SchemeAllotment>();
        try
        {

            objSA.Action = "V";
            objSA.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);

           
            if (ddSize.SelectedValue != "10")
            {
                objSA.PageSize = Convert.ToInt32(ddSize.SelectedValue);
            }
            else
            {
                objSA.PageSize = 10;

            }
            objSA.PageNo = pageIndex;
            using (SchemeMonitorBLLClient proxy = new SchemeMonitorBLLClient())
            {
                listSA = proxy.ViewSchemeAllotment(objSA);
            }
            gvSchmAllot.DataSource = listSA;
            gvSchmAllot.DataBind();

            if (gvSchmAllot.Rows.Count > 0)
            {
                
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(listSA[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(listSA[0].TotalCount));

            }
            else
            {
               
                divPaging.Visible = false;
                divPagingShow.Visible = false;
            }

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Fault Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            listSA = null;
            objSA = null;
        }
    }

    /// <summary>
    /// Get scheme Name
    /// </summary>
    protected void GetSchemeName()
    {
        IList<SchemeAllotment> liSA = null;
        SchemeAllotment enSA = null;
        try
        {
            enSA = new SchemeAllotment();
            enSA.Action = "SN";

            using (SchemeMonitorBLLClient proxySA = new SchemeMonitorBLLClient())
            {
                liSA = proxySA.ViewSchemeAllotment(enSA);
            }
            ddSchemeName.DataSource = liSA;
            ddSchemeName.DataTextField = "SchmName";
            ddSchemeName.DataValueField = "SchmMastId";
            ddSchemeName.DataBind();
            ddSchemeName.Items.Insert(0, new ListItem("-- All --", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error in Getscheme Name')", true);
            // throw new Exception(ex.Message);
        }
        finally
        {
            liSA = null;
            enSA = null;
        }
    }
    
    #endregion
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


    protected void gvSchmAllot_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}