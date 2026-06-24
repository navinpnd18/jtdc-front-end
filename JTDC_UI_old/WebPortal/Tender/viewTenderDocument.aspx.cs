#region Page Info
//**********************************************************************************************
// File Name             : viewTenderDocument.aspx.cs
// Description           : To View Tender Details
// Created by            : Bindeswari Sahoo
// Created on            : 16-Mar-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_TEN_MANAGETENDER
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;
using System.IO;
using System.Web;


public partial class Tender_viewTenderDocument : System.Web.UI.Page
{
    #region Member Variables
    Tender objt = new Tender();
    List<Tender> listT = new List<Tender>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion

    #region Member Function
    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }
    private void FillDDTenderNo()
    {
        try
        {
            // To fill Tender.
            objt.Action = "P";
            List<Tender> lstdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstdp = proxy.Fillddlst(objt);
            }
            ddlTenderNo.DataSource = lstdp;
            ddlTenderNo.DataValueField = "TenderNo";
            ddlTenderNo.DataTextField = "TenderNo";
            ddlTenderNo.DataBind();
            ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }

    }
    //private void FillDDworkNo()
    //{
    //    try
    //    {
    //        // To fill work against Tender.
    //        objt.Action = "F"; objt.TenderNo = ddlTenderNo.SelectedValue;
    //        List<Tender> lstwdp = new List<Tender>();
    //        using (TenderBLClient proxy = new TenderBLClient())
    //        {
    //            lstwdp = proxy.FillWNddlst(objt);
    //        }
    //        ddworkNo.DataSource = lstwdp;
    //        ddworkNo.DataValueField = "TenderId";
    //        ddworkNo.DataTextField = "WorkNo";
    //        ddworkNo.DataBind();
    //        ddworkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
    //    }
    //}
    protected void FillGridview()
    {
        try
        {
            // To Fill Tender Notifications
            objt.Action = "T";
            objt.PageNo = pageIndex;
            objt.TenderNo = ddlTenderNo.SelectedValue;
            //objt.WorkNo = ddworkNo.SelectedValue;
            using (TenderBLClient proxy = new TenderBLClient())
            {
                listT = proxy.ViewTndrDoc(objt);
            }
            if (listT.Count > 0)
                grdTndrDoc.DataSource = listT;
            else
                grdTndrDoc.DataSource = null;
            grdTndrDoc.DataBind();

            // To Fill Tender Documents
            objt = new Tender();
            listT = new List<Tender>();
            objt.Action = "C";
            objt.PageNo = pageIndex;
            objt.TenderNo = ddlTenderNo.SelectedValue;
            //objt.WorkNo = ddworkNo.SelectedValue;
            using (TenderBLClient proxy = new TenderBLClient())
            {
                listT = proxy.ViewTndrDoc(objt);
            }
            if (listT.Count > 0)
                grdTendDocs.DataSource = listT;
            else
                grdTendDocs.DataSource = null;
            grdTendDocs.DataBind();

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
        finally
        {
            objt = null;
            listT = null;
        }

    }
   
    #endregion

    #region page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            // on sesion expiry
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Session Expired!');window.location='BidderLogin.aspx';", true);
        }
        hypTend.NavigateUrl = "#";
        hypBid.NavigateUrl = "BidTender.aspx?Tid=" + Request.QueryString["Tid"] + "&TName=" + Request.QueryString["TName"];
        hypMand.NavigateUrl = "uploadMandatoryDocu.aspx?Tid=" + Request.QueryString["Tid"] + "&TName=" + Request.QueryString["TName"];
         //ApplyPaging();
        if (!Page.IsPostBack)
        {

            FillDDTenderNo();
            if (!string.IsNullOrEmpty(Request.QueryString["Tid"]))
            {
                ddlTenderNo.SelectedValue = Request.QueryString["TName"];
                //FillDDworkNo();
                //ddworkNo.SelectedValue = Request.QueryString["Tid"];
                ddlTenderNo.Enabled = false;
                //ddworkNo.Enabled = false;
                //btnShow.Visible = false;
                FillGridview();
            }
            else
            {
                ddlTenderNo.Enabled = true;
                //ddworkNo.Enabled = true;
                //btnShow.Visible = true;
            }
            
           
        }
    }
    #endregion

    #region Linkbutton Event
    /// <summary>
    /// TO handle page index click event 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        //pageIndex = uclPager.CurrentClickedIndex;
        FillGridview();
    }
    #endregion

    #region Dropdown List Event
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        // To fill Gridview by no. of records.
        //pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview();
    }
    protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            // To fill Tender.
            Tender objt = new Tender();
            objt.Action = "F";
            objt.TenderNo = ddlTenderNo.SelectedItem.Text.Trim();
            //FillDDworkNo();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                listT = proxy.FillWNddlst(objt);
            }
            //ddworkNo.DataSource = listT;
            //ddworkNo.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('"+ex.Message+"');", true);
        }
    }
    #endregion

    #region Gridview Event
    //protected void grdTndrDoc_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    if (e.CommandName == "download")
    //    {
    //        string url = Server.MapPath("~/Tender/Files/" + e.CommandArgument.ToString());
    //        System.IO.FileInfo file = new System.IO.FileInfo(url);
    //        if (file.Exists)
    //        {
    //            // To download document.
    //            //Response.Clear();
    //            //Response.AppendHeader("Content-Disposition:", "attachment; filename=" + file.Name);
    //            //Response.AppendHeader("Content-Length", file.Length.ToString());
    //            //Response.ContentType = "application/octet-stream";
    //            //Response.TransmitFile(file.FullName);
    //            //Response.End();
    //            StringWriter sw = new StringWriter();
    //            HtmlTextWriter hw = new HtmlTextWriter(sw);
    //            HttpContext.Current.Response.Clear();
    //            HttpContext.Current.Response.Buffer = true;
    //            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=" + file.Name);
    //            HttpContext.Current.Response.Charset = "";
    //            HttpContext.Current.Response.ContentType = "application/vnd.ms-word";
    //            HttpContext.Current.Response.TransmitFile(file.FullName);
    //            //frm.RenderControl(hw);
    //            HttpContext.Current.Response.Output.Write(file.FullName);
    //            HttpContext.Current.Response.Flush();
    //            HttpContext.Current.Response.End();
    //        }
    //        else
    //        {
    //            Response.Write("NO FILE PRESENT");
    //        }
    //    }
    //}
    #endregion

    #region Button Click Event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        // To fill Gridview on show button click.
        FillGridview();
    }
    protected void lnkDownLoad_Click(object sender, EventArgs e)
    {
        GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
        string url = Server.MapPath("~/Tender/Files/") + row.Cells[2].Text.Trim();
        System.IO.FileInfo file = new System.IO.FileInfo(url);
        if (file.Exists)
        {
            //Response.Clear();
            //Response.AppendHeader("Content-Disposition:", "attachment; filename=" + file.Name);
            //Response.AppendHeader("Content-Length", file.Length.ToString());
            //Response.ContentType = "application/octet-stream";
            //Response.TransmitFile(file.FullName);
            //Response.End();
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=" + file.Name);
            HttpContext.Current.Response.Charset = "";
            HttpContext.Current.Response.ContentType = "application/vnd.ms-word";
            HttpContext.Current.Response.TransmitFile(file.FullName);
            //frm.RenderControl(hw);
            HttpContext.Current.Response.Output.Write(file.FullName);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('No File Present!');", true);
            return;
        }
    }
    protected void lnkDownLoad1_Click(object sender, EventArgs e)
    {
        GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
        string url = Server.MapPath("~/Tender/Files/") + row.Cells[2].Text.Trim();
        System.IO.FileInfo file = new System.IO.FileInfo(url);
        if (file.Exists)
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=" + file.Name);
            HttpContext.Current.Response.Charset = "";
            HttpContext.Current.Response.ContentType = "application/vnd.ms-word";
            HttpContext.Current.Response.TransmitFile(file.FullName);
            //frm.RenderControl(hw);
            HttpContext.Current.Response.Output.Write(file.FullName);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('No File Present!');", true);
            return;
        }
    }
    #endregion

}
