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

public partial class TenderProcess_AddedumModifyDocument : System.Web.UI.Page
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
    private string tablemaxid1;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {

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
    private string MakeDirectory1(FileUpload fup)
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
                tablemaxid1 = retVal + Path.GetExtension(fup.FileName);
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
            if (MakeDirectory1(fupAddUpFile) == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                return;
            }

            objTender = new Tender();
            objTender.Action = "AR";

            objTender.UploadDocId = Convert.ToInt32(Request.QueryString["UId"]);
            objTender.TenderId = Convert.ToInt32(Request.QueryString["WId"]);
            objTender.TenderNo = txtAddUpRefNo.Text;
            objTender.UploadFile = tablemaxid;
            hdnAddUpFileId.Value = tablemaxid; // Required to map file status.
            objTender.AttachMntNm = tablemaxid1;
            objTender.Description = txtAddUpRemarks.Text;
            objTender.SeqNo = "A";
            objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.AddUploadDocument(objTender);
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