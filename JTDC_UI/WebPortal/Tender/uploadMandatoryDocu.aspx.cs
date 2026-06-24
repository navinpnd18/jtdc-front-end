using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;
using CommonService;
using System.IO;
using System.Web.UI.HtmlControls;

public partial class Tender_uploadMandatoryDocu : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = new Tender();
    List<Tender> listT = new List<Tender>();
    MandatoryDoc objMandatoryDoc = new MandatoryDoc();
    List<MandatoryDoc> objMList = new List<MandatoryDoc>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    private List<Tender> objList;
    private int category = 6;
    private string NewDirectory;
    private string retVal;
    private string maxid;
    private static int docId;
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "window.location.href='BidderLogin.aspx';", true);
        }
        hypTend.NavigateUrl = "viewTenderDocument.aspx?Tid=" + Request.QueryString["Tid"] + "&TName=" + Request.QueryString["TName"];
        hypBid.NavigateUrl = "BidTender.aspx?Tid=" + Request.QueryString["Tid"] + "&TName=" + Request.QueryString["TName"];
        hypMand.NavigateUrl = "#";
        if (!IsPostBack)
        {
            FillTenderNo();
            if (!string.IsNullOrEmpty(Request.QueryString["Tid"]))
            {
                ddlTenderNo.SelectedValue = Request.QueryString["TName"];
                FillWork();
                ddlWorkNo.SelectedValue = Request.QueryString["Tid"];
                ddlTenderNo.Enabled = false;
                ddlWorkNo.Enabled = false;
                FillGrid();
            }
        }
    }
    #endregion

    #region Member Function
    private void FillTenderNo()
    {
        objTender.Action = "P";
        List<Tender> lstdp = new List<Tender>();
        using (TenderBLClient proxy = new TenderBLClient())
        {
            lstdp = proxy.Fillddlst(objTender);
        }
        ddlTenderNo.DataSource = lstdp;
        ddlTenderNo.DataValueField = "TenderNo";
        ddlTenderNo.DataTextField = "TenderNo";
        ddlTenderNo.DataBind();
        ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }
    public void FillWork()
    {
        objTender.Action = "F";
        objTender.TenderNo = ddlTenderNo.SelectedValue;
        List<Tender> lstwdp = new List<Tender>();
        using (TenderBLClient proxy = new TenderBLClient())
        {
            lstwdp = proxy.FillWNddlst(objTender);
        }
        ddlWorkNo.DataSource = lstwdp;
        ddlWorkNo.DataValueField = "TenderId";
        ddlWorkNo.DataTextField = "WorkNo";
        ddlWorkNo.DataBind();
        ddlWorkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }
    protected void FillGrid()
    {
        try
        {
            objMandatoryDoc = new MandatoryDoc();
            objMandatoryDoc.Action = "B";
            objMandatoryDoc.TenId = int.Parse(ddlWorkNo.SelectedValue);
            objMandatoryDoc.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objMList = proxy.ViewMandatoryDocs(objMandatoryDoc);
            }
            if (objMList.Count > 0)
                grdDocuments.DataSource = objMList;
            else
                grdDocuments.DataSource = null;
            grdDocuments.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }
    //private string MakeDirectory()
    //{
    //    try
    //    {
    //        NewDirectory = Server.MapPath("~/Tender/Files/");
    //        // Check if directory exists
    //        if (!System.IO.Directory.Exists(NewDirectory))
    //        {
    //            // Create the directory.
    //            System.IO.Directory.CreateDirectory(NewDirectory);
    //        }


    //        if (fupDocument.HasFile)
    //        {
    //            string strFilePath = string.Empty;
    //            using (CommonBLClient proxy = new CommonBLClient())
    //            {
    //                retVal = proxy.GetMaxUploadId("A").ToString();
    //            }


    //            maxid = retVal + Path.GetExtension(fupDocument.FileName);
    //            strFilePath = NewDirectory + maxid; //Server.MapPath(strlFilePath + strlPageName);
    //            if (File.Exists(strFilePath))
    //            {
    //                File.Delete(strFilePath);
    //            }
    //            fupDocument.PostedFile.SaveAs(strFilePath);
    //            //ObjProperty.WBWMApproval = strlPageName;
    //        }
    //        else
    //        {
    //            if (lblDoc.Text != "")
    //                retVal = "1";
    //            else
    //                retVal = "";
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write("<script>alert('" + ex.Message + "')</script>");
    //    }
    //    return retVal;
    //}
    //protected void SaveDocuments(int DocId)
    //{
    //    try
    //    {
    //        if (txtTitle.Text.Replace(",","") == "")
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Title!');", true);
    //            showPopup();
    //            return;
    //        }
    //        if (MakeDirectory() == "")
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File!');", true);
    //            showPopup();
    //            return;
    //        }
    //        objMandatoryDoc = new MandatoryDoc();
    //        objMandatoryDoc.Action = "A";
    //        objMandatoryDoc.TenId = int.Parse(ddlWorkNo.SelectedValue);
    //        objMandatoryDoc.Title = txtTitle.Text.Trim();
    //        objMandatoryDoc.DocId = DocId;
    //        objMandatoryDoc.DocName = maxid;
    //        objMandatoryDoc.CreatedBy = int.Parse(Session["UserId"].ToString());
    //        //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
    //        using (TenderBLClient proxy = new TenderBLClient())
    //        {
    //            retVal = proxy.ManageMandatoryDocs(objMandatoryDoc);
    //        }
    //        switch (retVal)
    //        {
    //            case "1":
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
    //                break;
    //            case "2":
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
    //                break;
    //            default:
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
    //                showPopup();
    //                break;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
    //        showPopup();
    //    }
    //}
    //private void showPopup()
    //{
    //    if (txtTitle.Text.Contains(",")) txtTitle.Text = "";
    //    popup.Show();
    //}
    #endregion

    #region DropdownList Event
    protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillWork();
    }
    #endregion

    #region Button Click Events
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGrid();
    }
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    SaveDocuments(docId);
    //}
    //protected void btnReset_Click(object sender, EventArgs e)
    //{
    //    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to reset?');window.location.replace(window.location.href);", true);
    //    showPopup();
    //}
    protected void grdDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //System.Web.UI.HtmlControls.HtmlAnchor ancDwld = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDwld");
            //Label lblFile = (Label)e.Row.FindControl("lblFile");
            if (e.Row.Cells[2].Text.Replace("&nbsp;","") != "")
            {
                ((LinkButton)e.Row.FindControl("lnkDownLoad")).Visible = true;
                ((LinkButton)e.Row.FindControl("lnkDetach")).Visible = true;
                ((HtmlAnchor)e.Row.FindControl("Anc")).Visible = false;
                ((LinkButton)e.Row.FindControl("lnkDownLoad")).Text = ((LinkButton)e.Row.FindControl("lnkDownLoad")).Text.Replace("|", "");


                //ancDwld.Visible = true;
                ////lblFile.Visible = false;
                //ancDwld.InnerHtml = e.Row.Cells[2].Text.Replace("&nbsp;", "");
                //ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Tender/Files/" + e.Row.Cells[2].Text.Replace("&nbsp;", "");
            
            }
            else
            {
                //ancDwld.Visible = false; //lblFile.Visible = true;
                ((LinkButton)e.Row.FindControl("lnkDownLoad")).Visible = false;
                ((LinkButton)e.Row.FindControl("lnkDetach")).Visible = false;
                ((HtmlAnchor)e.Row.FindControl("Anc")).Visible = true;
            }

        }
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
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=" + file.Name );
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
    protected void lnkDetach_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewRow row=(GridViewRow)((LinkButton)sender).NamingContainer;
            objMandatoryDoc = new MandatoryDoc();
            objMandatoryDoc.Action = "D";
            objMandatoryDoc.MandatoryDocId =Convert.ToInt16(grdDocuments.DataKeys[row.RowIndex].Values[1].ToString()) ;
            objMandatoryDoc.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageMandatoryDocs(objMandatoryDoc);
            }
            switch (retVal)
            {
                case "3":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Detached Successfully!');window.location='uploadMandatoryDocu.aspx';", true);
                    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                    //showPopup();
                    break;
            }
            FillGrid();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //showPopup();
        }
    }
    #endregion
}