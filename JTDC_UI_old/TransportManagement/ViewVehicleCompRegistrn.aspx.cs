#region Page Info
//**********************************************************************************************
// File Name             : ViewVehicleCompRegistrn.aspx.cs
// Description           : This page View Transporter
// Created by            :  Swasti Shashwati Jena
// Created on            :  22/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_TransporterRegd
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.IO;



public partial class ViewVehicleCompRegistrn : System.Web.UI.Page
{
    TransporterRegd objTransporterRegd = new TransporterRegd();
    List<TransporterRegd> ObjList = new List<TransporterRegd>();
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
    public string Result = string.Empty;
    string message = string.Empty;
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

            //if (!string.IsNullOrEmpty(Request.QueryString["RdoVal"]))
            //{
            //    if (Request.QueryString["RdoVal"] == "1")
            //    {
            //        radioGPF.Checked = true;
            //        hdnChk.Value = "1";
            //    }

            //}
            //if (!string.IsNullOrEmpty(Request.QueryString["RdoVal"]))
            //{
            //    if (Request.QueryString["RdoVal"] == "2")
            //    {
            //        radioCPS.Checked = true;
            //        hdnChk.Value = "2";

            //    }

            //}


            FillTransporter();

            //if (!string.IsNullOrEmpty(Request.QueryString["TransId"]))
            //{
            //    ddlTransporter.SelectedValue = Request.QueryString["TransId"];

            //}

            FillGridview(pageIndex, pageSize);

        }
    }
    #endregion
    #region Member Function
    protected void FillTransporter()
    {

        try
        {
            if (radioGPF.Checked == true)
            {
                objTransporterRegd.Action = "FA";

            }
            else
            {
                objTransporterRegd.Action = "FI";

            }


            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetStateCity(objTransporterRegd);
            }
            ddlTransporter.DataSource = ObjList;
            ddlTransporter.DataValueField = "TransporterId";
            ddlTransporter.DataTextField = "TransporterName";
            ddlTransporter.DataBind();
            ddlTransporter.Items.Insert(0, new ListItem("--All--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    protected void FillGridview(int pageIndex, int PageSize)
    {

        //if (!string.IsNullOrEmpty(Request.QueryString["TransId"]))
        //{

        //    if (!(Request.QueryString["TransId"] == ddlTransporter.SelectedValue))
        //    {

        //        objTransporterRegd.TransporterId = Convert.ToInt32(ddlTransporter.SelectedValue);

        //    }

        //    else
        //    {
        //        objTransporterRegd.TransporterId = Convert.ToInt32(Request.QueryString["TransId"]);
        //    }


        //}

        //else
        //{

        //    objTransporterRegd.TransporterId = Convert.ToInt32(ddlTransporter.SelectedValue);

        //}

        //if (!string.IsNullOrEmpty(Request.QueryString["RdoVal"]))
        //{

        //    if (!(Request.QueryString["RdoVal"] == hdnChk.Value))
        //    {

        //        objMangeVehicle.SubCategoryId = Convert.ToInt32(ddlSubCat.SelectedValue);

        //    }

        //    else
        //    {
        //        objMangeVehicle.SubCategoryId = Convert.ToInt32(Request.QueryString["SubCatId"]);
        //    }


        //}

        //else
        //{

        //    objMangeVehicle.SubCategoryId = Convert.ToInt32(ddlSubCat.SelectedValue);

        //}











        if (radioGPF.Checked == true)
        {
            objTransporterRegd.Action = "VA";
            hdnChk.Value = "1";
        }
        else
        {
            objTransporterRegd.Action = "VI";
            hdnChk.Value = "2";
        }
        objTransporterRegd.TransporterId = Convert.ToInt32(ddlTransporter.SelectedValue);
        objTransporterRegd.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        objTransporterRegd.PageNo = pageIndex;
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjList = proxy.GetAllTransporter(objTransporterRegd);
        }
        grdTransport.DataSource = ObjList;
        grdTransport.DataBind();

        if (grdTransport.Rows.Count > 0)
        {
            btnDelete.Visible = true;
            divPagingShow.Visible = true;
            divPaging.Visible = true;

            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
            uclPager.AddPageLinks(Convert.ToInt32(ObjList[0].TotalCount), pageSize, pageIndex);
            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjList[0].TotalCount));

        }
        else
        {
            btnDelete.Visible = false;
            divPagingShow.Visible = false;
            divPaging.Visible = false;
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
    #endregion
    #region Buuton Click event
    protected void btnShow_Click(object sender, EventArgs e)
    {

        FillGridview(pageIndex, pageSize);

    }

    protected void Edit_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string url = "VhcleCmpRegistsn.aspx?CId=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&RdoVal=" + hdnChk.Value + "&TransId=" + ddlTransporter.SelectedValue;
        Response.Redirect(url);

    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string List = string.Empty;
        for (int x = 0; x <= grdTransport.Rows.Count - 1; x++)
        {
            CheckBox chk = (CheckBox)grdTransport.Rows[x].FindControl("chkSelectSingle");
            if (chk.Checked == true)
            {
                List = grdTransport.DataKeys[grdTransport.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
            }
        }
        if (!string.IsNullOrEmpty(List))
        {
            List = List.Trim(',');
            objTransporterRegd.Action = "D";
            objTransporterRegd.TransporterName = List;
            objTransporterRegd.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                Result = proxy.AddTransportRegd(objTransporterRegd);
            }
            string[] rtnVal = new string[2];
            rtnVal = Result.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVehicleCompRegistrn.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        }
        FillGridview(pageIndex, pageSize);
    }
    #endregion
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    protected void radioGPF_CheckedChanged(object sender, EventArgs e)
    {
        FillTransporter();
        FillGridview(pageIndex, pageSize);
    }
    protected void radioCPS_CheckedChanged(object sender, EventArgs e)
    {
        FillTransporter();
        FillGridview(pageIndex, pageSize);
    }
}
