using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SchemeMonitor;
using System.Globalization;
using System.ServiceModel;

public partial class SchemeMonitoring_ViewStatus : System.Web.UI.Page
{
   
    int pageIndex = 1;
    int pageSize = 10;
    public string strMessage = string.Empty;
    public string Downloadurl = string.Empty;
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
            GetDistrict();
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
    /// <summary>
    /// Get District
    /// </summary>
    private void GetDistrict()
    {
        List<SchemeE> liDis = null;
        SchemeE enDis = null;
        try
        {
            enDis = new SchemeE();
            enDis.Action = "D";

            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liDis = proxySM.ViewScheme(enDis);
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
    /// <summary>
    /// Get Location
    /// </summary>
    private void GetLocation()
    {
        List<SchemeE> liLoc = null;
        SchemeE enLoc = null;
        try
        {
            enLoc = new SchemeE();
            enLoc.Action = "L";
            enLoc.DistrictID = Convert.ToInt32(ddDistrict.SelectedValue);
            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liLoc = proxySM.ViewScheme(enLoc);
            }
            ddLocation.DataSource = liLoc;
            ddLocation.DataTextField = "Location";
            ddLocation.DataValueField = "LocationID";
            ddLocation.DataBind();
            ddLocation.Items.Insert(0, new ListItem("-- All --", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error in GetLocation Name')", true);
        }
        finally
        {
            liLoc = null;
            enLoc = null;
        }
    }
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        pageIndex = uclPager.CurrentClickedIndex;
        ViewState["index"] = pageIndex;
        
        FillGridview(pageIndex, pageSize);
    }


    protected void GetSchemeName()
    {
        List<SchemeE> liSN = null;
        SchemeE enSN = null;
        try
        {
            enSN = new SchemeE();
            enSN.Action = "SN";
            enSN.DistrictID = Convert.ToInt32(ddDistrict.SelectedValue);
            enSN.LocationID = Convert.ToInt32(ddLocation.SelectedValue);
            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liSN = proxySM.ViewScheme(enSN);
            }
            ddSchemeName.DataSource = liSN;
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
            liSN = null;
            enSN = null;
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        Status enSM = new Status();
        List<Status> lstSM = new List<Status>();
        try
        {
            enSM.Action = "V";
            enSM.LocationID = Convert.ToInt32(ddLocation.SelectedValue);
            enSM.DistrictID = Convert.ToInt32(ddDistrict.SelectedValue);
            enSM.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);
            if (ddSize.SelectedValue != "10")
            {
                enSM.PageSize = Convert.ToInt32(ddSize.SelectedValue);
            }
            else
            {
                enSM.PageSize = 10;

            }
            enSM.PageNo = pageIndex;
            using (SchemeMonitorBLLClient prxyTaxRev = new SchemeMonitorBLLClient())
            {
                lstSM = prxyTaxRev.ViewStatus(enSM);
            }
            gvSchemeDetails.DataSource = lstSM;
            gvSchemeDetails.DataBind();

            if (gvSchemeDetails.Rows.Count > 0)
            {
                btnDelete.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                ViewState["TotalCount"] = lstSM[0].TotalCount;
                ViewState["index"] = pageIndex.ToString(CultureInfo.InvariantCulture);
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstSM[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstSM[0].TotalCount));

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
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error in FillGridview')", true);
            // throw new Exception(ex.Message);
        }
        finally
        {
            enSM = null;
            lstSM = null;
        }
    }
    #endregion

    protected void ddsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    
     protected void Edit_Click(object sender, EventArgs e)
    {
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

        string url = "AddStatus.aspx?SID=" + Server.UrlEncode(Edit.CommandName.ToString()) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddSize.SelectedValue);
        Response.Redirect(url);

    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string strDltSM = string.Empty;
        Status enSM = new Status();
        string strRetval = string.Empty;
        string strErrorMsg = string.Empty;
        int intOut = 0;
        try
        {
            for (int rowNo = 0; rowNo < gvSchemeDetails.Rows.Count; rowNo++)
            {
                CheckBox gvChkBox = (CheckBox)gvSchemeDetails.Rows[rowNo].FindControl("chkSelectSingle");
                if (gvChkBox.Checked)
                {
                    strDltSM += gvSchemeDetails.DataKeys[rowNo].Value.ToString() + ",";
                }
            }
            if (!string.IsNullOrEmpty(strDltSM))
            {
                strDltSM = strDltSM.Trim(',');
                enSM.StatusIds = strDltSM;
                enSM.Action = "D";
                enSM.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (SchemeMonitorBLLClient dltObjProxy = new SchemeMonitorBLLClient())
                {
                    strRetval = dltObjProxy.AddStatus(enSM);
                }
                if (int.TryParse(strRetval, out intOut))
                {
                    strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                }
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
            enSM = null;
            strDltSM = null;
            strRetval = null;
            strErrorMsg = null;
        }
    }
    protected void btnViewDetails_Click(object sender, EventArgs e)
    {
        GridViewRow gr = (GridViewRow)((LinkButton)sender).NamingContainer;
        lblConstructorName.Text = ((HiddenField)gr.FindControl("hdnContractorName")).Value;
        lblAddress.Text = ((HiddenField)gr.FindControl("hdnConstructorAddress")).Value;
        lblLicense.Text = ((HiddenField)gr.FindControl("hdnLicenseNo")).Value;
        lblMobileNo.Text = ((HiddenField)gr.FindControl("hdnMobileNo")).Value;
        lblPhoneNo.Text = ((HiddenField)gr.FindControl("hdnPhoneNo")).Value;
        ScriptManager.RegisterStartupScript(this, typeof(Page), "", "$('#myModal').modal('show');", true);
        pageIndex = uclPager.CurrentClickedIndex;
        FillGridview(pageIndex, pageSize);

    }
    protected void ddLocation_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetSchemeName();
       // pageIndex = uclPager.CurrentClickedIndex;
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, pageIndex);
        ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
    }
    protected void ddDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetLocation();
        ddSchemeName.Items.Clear();
        ddSchemeName.Items.Insert(0, new ListItem("-- All --", "0"));
        //pageIndex = uclPager.CurrentClickedIndex;
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        uclPager.AddPageLinks(Convert.ToInt32((int)ViewState["TotalCount"]), pageSize, pageIndex);
        ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(Convert.ToInt32((int)ViewState["TotalCount"])));
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
       
        pageSize = Convert.ToInt32(ddSize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }

    protected void DownloadLnkBL_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnkBL");
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=SchemeMonitor&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnkUCDetail_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnkUCDetail");
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=ManageDoc/UploadedFiles&TIC=1&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnkBillDetail_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnkBillDetail");
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=ManageDoc/UploadedFiles&TIC=1&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnkMBDetail_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnkMBDetail");
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=SchemeMonitor&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnkDPR_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnkDPR");
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=SchemeMonitor&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);

    }
    protected void gvSchemeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            GridViewRow gr = e.Row;

            ((Image)gr.FindControl("imgProgress")).ImageUrl = "../Files/SchemeMonitor/" + ((HiddenField)gr.FindControl("hdnImage")).Value;

            LinkButton ancDRPDetail = (LinkButton)e.Row.FindControl("DownloadLnkDPR");
            LinkButton ancMBDetail = (LinkButton)e.Row.FindControl("DownloadLnkMBDetail");
            LinkButton ancBillDetail = (LinkButton)e.Row.FindControl("DownloadLnkBillDetail");
            LinkButton ancUCDetail = (LinkButton)e.Row.FindControl("DownloadLnkUCDetail");
            LinkButton ancBL = (LinkButton)e.Row.FindControl("DownloadLnkBL");
            //System.Web.UI.HtmlControls.HtmlAnchor ancDRPDetail = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDRPDetail");
            //System.Web.UI.HtmlControls.HtmlAnchor ancMBDetail = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancMBDetail");
            //System.Web.UI.HtmlControls.HtmlAnchor ancBillDetail = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancBillDetail");
            //System.Web.UI.HtmlControls.HtmlAnchor ancUCDetail = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancUCDetail");
            //System.Web.UI.HtmlControls.HtmlAnchor ancBL = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancBL");


            if (ancDRPDetail.CommandName != "")
            {

                ancDRPDetail.Visible = true;
            }
            else
            {
                ancDRPDetail.Visible = false;
            }



            if (ancMBDetail.CommandName != "")
            {

                ancMBDetail.Visible = true;
            }
            else
            {
                ancMBDetail.Visible = false;
            }



            if (ancBillDetail.CommandName != "")
            {

                ancBillDetail.Visible = true;
            }
            else
            {
                ancBillDetail.Visible = false;
            }



            if (ancUCDetail.CommandName != "")
            {

                ancUCDetail.Visible = true;
            }
            else
            {
                ancUCDetail.Visible = false;
            }



            if (ancBL.CommandName != "")
            {

                ancBL.Visible = true;
            }
            else
            {
                ancBL.Visible = false;
            }

            if (e.Row.Cells[7].Text == "1")
            {
                e.Row.Cells[7].Text = "Jan";
            }
            else if (e.Row.Cells[7].Text == "2")
            {
                e.Row.Cells[7].Text = "Feb";
            }
            else if (e.Row.Cells[7].Text == "3")
            {
                e.Row.Cells[7].Text = "Mar";
            }
            else if (e.Row.Cells[7].Text == "4")
            {
                e.Row.Cells[7].Text = "Apr";
            }
            else if (e.Row.Cells[7].Text == "5")
            {
                e.Row.Cells[7].Text = "May";
            }
            else if (e.Row.Cells[7].Text == "6")
            {
                e.Row.Cells[7].Text = "Jun";
            }
            else if (e.Row.Cells[7].Text == "7")
            {
                e.Row.Cells[7].Text = "Jul";
            }
            else if (e.Row.Cells[7].Text == "8")
            {
                e.Row.Cells[7].Text = "Aug";
            }
            else if (e.Row.Cells[7].Text == "9")
            {
                e.Row.Cells[7].Text = "Sep";
            }
            else if (e.Row.Cells[7].Text == "10")
            {
                e.Row.Cells[7].Text = "Oct";
            }
            else if (e.Row.Cells[7].Text == "11")
            {
                e.Row.Cells[7].Text = "Nov";
            }
            else if (e.Row.Cells[7].Text == "12")
            {
                e.Row.Cells[7].Text = "Dec";
            }
            
        }
    }


   
}