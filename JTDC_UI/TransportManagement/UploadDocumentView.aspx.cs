#region Page Info
//**********************************************************************************************
// File Name             : viewVehicleDetails.aspx.cs
// Description           : This page View Vehicle Details
// Created by            :  Swasti Shashwati Jena
// Created on            :  19/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleDtails
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



public partial class UploadDocumentView : System.Web.UI.Page
{
    TransporterRegd objTransporterRegd = new TransporterRegd();
    List<TransporterRegd> lst = new List<TransporterRegd>();
    public string Result = string.Empty;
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
    public string Downloadurl = string.Empty;

    #region Page load event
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
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }


            FillTransport();

            if (!string.IsNullOrEmpty(Request.QueryString["TransId"]))
            {

                ddlTransport.SelectedValue = Request.QueryString["TransId"];


            }


            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion
    #region Selected Index Changed

    #endregion
    protected void FillTransport()
    {
        objTransporterRegd = new TransporterRegd();
        lst = new List<TransporterRegd>();
        try
        {
            objTransporterRegd.Action = "FT";
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                lst = proxy.GetStateCity(objTransporterRegd);
            }
            ddlTransport.DataSource = lst;
            ddlTransport.DataValueField = "TransporterId";
            ddlTransport.DataTextField = "TransporterName";
            ddlTransport.DataBind();
            ddlTransport.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objTransporterRegd = null;
            lst = null;
        }
    }


    protected void FillGridview(int pageIndex, int pageSize)
    {
        objTransporterRegd = new TransporterRegd();
        lst = new List<TransporterRegd>();
        objTransporterRegd.Action = "V";




        if (!string.IsNullOrEmpty(Request.QueryString["TransId"]))
        {

            if (!(Request.QueryString["TransId"] == ddlTransport.SelectedValue))
            {

                objTransporterRegd.TransporterId = Convert.ToInt32(ddlTransport.SelectedValue);

            }

            else
            {
                objTransporterRegd.TransporterId = Convert.ToInt32(Request.QueryString["TransId"]);
            }


        }

        else
        {

            objTransporterRegd.TransporterId = Convert.ToInt32(ddlTransport.SelectedValue);

        }


        //objTransporterRegd.TransporterId = Convert.ToInt32(ddlTransport.SelectedValue);
        if (ddlsize.SelectedValue != "10")
        {
            objTransporterRegd.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        }
        else
        {
            objTransporterRegd.PageSize = 10;
        }
        objTransporterRegd.PageNo = pageIndex;
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            lst = proxy.GetTransporterDocument(objTransporterRegd);
        }
        grdCategory.DataSource = lst;
        grdCategory.DataBind();

        if (grdCategory.Rows.Count > 0)
        {
            //btnDelete.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(lst[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lst[0].TotalCount));
        }
        else
        {
            // btnDelete.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;
        }
    }



    #region Paging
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

    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }

    #endregion
    #region Grid rowdatabound
    protected void grdCategory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            //System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
            //System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
            //HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
            //if (hdnFilePath.Value != "")
            //{
            //    divDoc.Visible = true;
            //    anchView.InnerHtml = hdnFilePath.Value;
            //    anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TransportManagement/" + hdnFilePath.Value;
            //}
            //else
            //{
            //    divDoc.Visible = false;
            //}
        }
    }
    #endregion
    #region Buuton Click event

    protected void Download_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("divDoc");
        HiddenField hdnFilePath = (HiddenField)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("hdnFilePath");
        if (hdnFilePath.Value != "")
        {
            divDoc.Visible = true;

            Downloadurl = "../Download.ashx?fid=" + hdnFilePath.Value + "&fnm=TransportManagement&GUIDSTR=" + GUIDSTR;
            Response.Redirect(Downloadurl);
            //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        }
        else
        {
            divDoc.Visible = false;
        }
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview(pageIndex, pageSize);
    }
    protected void Edit_Click(object sender, EventArgs e)
    {
       
        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "UploadDocument.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue)+"&TransId="+ddlTransport.SelectedValue;
        Response.Redirect(url);

    }
    #endregion

}
