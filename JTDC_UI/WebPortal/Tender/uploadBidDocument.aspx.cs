using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

public partial class Tender_uploadBidDocument : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = new Tender();
    List<Tender> listT = new List<Tender>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    private List<Tender> objList;
    private int category = 6;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillTenderNo();
            if (!string.IsNullOrEmpty(Request.QueryString["TenId"]))
            {
                FillWork();
                ddlWork.SelectedValue = Request.QueryString["TenId"];
                ddlTenderNo.Enabled = false;
                ddlWork.Enabled = false;
               
            }
            FillGrid();
        }
    }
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
        ddlWork.DataSource = lstwdp;
        ddlWork.DataValueField = "TenderId";
        ddlWork.DataTextField = "WorkNo";
        ddlWork.DataBind();
        ddlWork.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }
    protected void FillGrid()
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "V";
            objTender.WorkNo = ddlWork.SelectedValue;
            objTender.AttachMntCatId = category;
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewTndrDoc(objTender);
            }
            grdDocs.DataSource = objList;
            grdDocs.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }
    #endregion

    #region Dropdownlist Event
    protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillWork();
    }
    #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGrid();
    }
    protected void lbtnDownload_Click(object sender, EventArgs e)
    {
        GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
        string url = "/JTDC_UI/TenderProcess/TFileUpload/" + row.Cells[2].Text.Trim();
        System.IO.FileInfo file = new System.IO.FileInfo(url);
        if (file.Exists)
        {
            Response.Clear();
            Response.AppendHeader("Content-Disposition:", "attachment; filename=" + file.Name);
            Response.AppendHeader("Content-Length", file.Length.ToString());
            Response.ContentType = "application/octet-stream";
            Response.TransmitFile(file.FullName);
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('No File Present!');", true);
            return;
        }
    }
}