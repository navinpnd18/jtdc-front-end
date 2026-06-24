using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using CommonService;
using System.IO;
using TenderProcess;

public partial class TenderProcess_AddNewAddedumDocument : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = null;
    List<Tender> objList = null;
    private int pageSize = 10;
    private int pageIndex = 1;
    private int state = 0;
    string retVal = "";
    private string NewDirectory;
    private string tablemaxid;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            fillDocumentCat();
        }
    }
    private void fillDocumentCat()
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "D";
            //objTender.TenderNo = ddlTenderNo.SelectedValue;
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.FillCommonDropdown(objTender);
            }
            if (objList.Count > 0)
            {
                //ddlDocumentType.DataSource = objList;
                //ddlDocumentType.DataTextField = "DocCategory";
                //ddlDocumentType.DataValueField = "DocCategoryId";

                ddlAddAttachCat.DataSource = objList;
                ddlAddAttachCat.DataTextField = "DocCategory";
                ddlAddAttachCat.DataValueField = "DocCategoryId";
            }
            else
                ddlAddAttachCat.DataSource = null;
            //ddlDocumentType.DataBind();
            //ddlDocumentType.Items.Insert(0, new ListItem("-Select-", "0"));

            ddlAddAttachCat.DataBind();
            ddlAddAttachCat.Items.Insert(0, new ListItem("-Select-", "0"));
        }
        catch (Exception ex)
        { }
    }
    private string MakeDirectory(FileUpload fup)
    {
        try
        {
            string strFilePath = string.Empty;
            NewDirectory = Server.MapPath("~/TenderProcess/CorrigendumFiles/");
            // Check if directory exists
            if (!System.IO.Directory.Exists(NewDirectory))
            {
                // Create the directory.
                System.IO.Directory.CreateDirectory(NewDirectory);
            }

            if (fup.HasFile)
            {
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    retVal = proxy.GetMaxUploadId("A").ToString();
                }
                //retVal = "12";
                tablemaxid = retVal + Path.GetExtension(fup.FileName);
                strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                }
                fup.PostedFile.SaveAs(strFilePath);
                //ObjProperty.WBWMApproval = strlPageName;
            }
            else
            {
                //if (lblFluphoto.Text != "")
                //    retVal = "1";
                //else
                retVal = "";
            }

        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('" + ex.Message + "')</script>");
        }
        return retVal;
    }
    private void AddDocument()
    {
        try
        {

            if (MakeDirectory(fupAddDoc) == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                return;
            }
            ///Assign Property Values
            //if (Request.QueryString["TNID"] == null)
            //{
            objTender = new Tender();
            objTender.Action = "A";
            //objTender.UploadDocId = 0;
            ////}
            ////else
            ////{
            //    objTender.Action = "U";
            //    objTender.UploadDocId = Convert.ToInt32(Request.QueryString["TNID"]);
            ////}

            objTender.TenderNo = Convert.ToString(Request.QueryString["TId"]);
            objTender.WorkNo = Convert.ToString(Request.QueryString["WId"]);
            objTender.AttachMntCatId = Convert.ToInt16(ddlAddAttachCat.SelectedValue);
            objTender.UploadFile = tablemaxid;
            hdnAddUpFileId.Value = tablemaxid; // Required to map file status.
            objTender.SeqNo = txtAddSeqNo.Text.ToString();
            objTender.AttachMntNm = txtAddAttachName.Text.ToString();
            objTender.Description = txtAddDesc.Text.ToString();
            objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.AddUploadDocument(objTender);
            }

            switch (retVal)
            {
                case "1":
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                    //fillGrid();
                    UploadDoc();
                    break;
                //case "2":
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='ViewTndrDoc.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                //    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                    break;
            }
        }

        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }

    }
    private void UploadDoc()
    {
        try
        {
            if (MakeDirectory(fupAddUpFile) == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                return;
            }
            ///Assign Property Values
            objTender = new Tender();
            objTender.Action = "A";
            objTender.TenderId = int.Parse(Request.QueryString["WId"]);
            objTender.RefNo = txtAddUpRefNo.Text.Trim();
            objTender.Remarks = txtAddUpRemarks.Text;
            objTender.FilesName = tablemaxid;
            objTender.FileType = "A";
            objTender.FileId = hdnAddUpFileId.Value;
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());

            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.UploadCorrigenderDoc(objTender);
            }

            switch (retVal)
            {
                case "1":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');top.hidePageModal({reload:true});", true);
                    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');top.hidePageModal({reload:true});", true);
                    break;

            }
        }

        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        AddDocument();
    }
}