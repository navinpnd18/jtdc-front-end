using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;
using System.IO;
using CommonService;

public partial class Tender_DocumentLibrary : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = null;
    List<Tender> objList = null;
    private int Id = 0;
    string retVal = "";
    private string NewDirectory;
    private string tablemaxid;
    #endregion

    #region Member Functions
    private string MakeDirectory()
    {
        try
        {
            string strFilePath = string.Empty;
            NewDirectory = Server.MapPath("~/TenderProcess/TenderFiles/");
            // Check if directory exists
            if (!System.IO.Directory.Exists(NewDirectory))
            {
                // Create the directory.
                System.IO.Directory.CreateDirectory(NewDirectory);
            }

            if (FupFile.HasFile)
            {
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    retVal = proxy.GetMaxUploadId("A").ToString();
                }
                //retVal = "129";
                tablemaxid = retVal + Path.GetExtension(FupFile.FileName);
                strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                }
                FupFile.PostedFile.SaveAs(strFilePath);
                //ObjProperty.WBWMApproval = strlPageName;
            }
            else
            {
                retVal = "";
            }

        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('" + ex.Message + "')</script>");
        }
        return retVal;
    }
    private void addMoreBOQ()
    {
        objTender = new Tender();
        if (ViewState["LIST"] != null)
        {
            objList = (List<Tender>)ViewState["LIST"];
            if (MakeDirectory() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                return;
            }
            objTender.UploadFile = tablemaxid;
            objTender.SeqNo = txtSeqNo.Text.Trim();
            objTender.AttachMntNm = txtAttachment.Text.Trim();
            objTender.GroupId = int.Parse(ddlFileGroup.SelectedValue);
            objTender.GroupName = ddlFileGroup.SelectedItem.Text.Trim();
            objTender.Description = txtDesc.Text.Trim();
            var PNo = objList.Where(P => P.AttachMntNm == txtAttachment.Text.Trim());
            if (PNo.Count<Tender>() > 0)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtAttachment.ClientID + "').focus();alert('Duplicate Attachment Name is not allowed !');", true);
            }
            else
            {
                objList.Add(objTender);
                ClearFields();
            }

            ViewState["LIST"] = objList;
            grdDocs.DataSource = objList;
            grdDocs.DataBind();
            if (grdDocs.Rows.Count > 0)
            { btnDiv.Visible = true; }
            else { btnDiv.Visible = false; }
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + lbtnAddMore.ClientID + "').focus();", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Property details.", true);
        }
    }
    private void ClearFields()
    {
        txtSeqNo.Text = "";
        txtAttachment.Text = "";
        txtDesc.Text = "";
    }
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Session Expired!');window.location='BidderLogin.aspx';", true);
        }
        if (!IsPostBack)
        {
            objList = new List<Tender>();
            ViewState["LIST"] = objList;
            btnDiv.Visible = false;
        }
    }
    #endregion

    #region Linkbutton Event
    protected void lbtnAddMore_Click(object sender, EventArgs e)
    {
        addMoreBOQ();
    }
    protected void lbtnDetach_Click(object sender, EventArgs e)
    {
        GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
        //DeleteBOQ(row.RowIndex);
        if (ViewState["LIST"] != null)
        {
            ClearFields();
            objList = new List<Tender>();
            try
            {
                objList = (List<Tender>)ViewState["LIST"];
                objList.RemoveAt(row.RowIndex);
                ViewState["LIST"] = objList;
                grdDocs.DataSource = objList;
                grdDocs.DataBind();
                if (grdDocs.Rows.Count > 0)
                { btnDiv.Visible = true; }
                else { btnDiv.Visible = false; }
            }
            catch { objList = null; }
            finally { objList = null; }
        }
    }
    #endregion

    #region Button Click Event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string strRetval = "";
        objTender = new Tender();
        try
        {
            if (ViewState["LIST"] == null || ((List<Tender>)ViewState["LIST"]).Count == 0)
            {
                //txtLicenseNumber.Focus();
                strRetval = FupFile.ClientID + ";Please Select File !";
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');", true);
                outValues = null;
            }
            else
            {
                objTender.Action = "A";
                objTender.TenderList = (List<Tender>)ViewState["LIST"];
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageLibrary(objTender);
                }
                string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);
            }
        }
        catch (Exception ex)
        {
            objTender = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
        }
        finally { objTender = null; objList = null; }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Reset?');window.location.replace(window.location.href);", true);
    }
    #endregion
}