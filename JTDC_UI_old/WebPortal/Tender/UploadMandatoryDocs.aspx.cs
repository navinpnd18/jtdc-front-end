using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;
using CommonService;
using System.IO;

public partial class Tender_UploadMandatoryDocs : System.Web.UI.Page
{
    MandatoryDoc objMandatoryDoc = new MandatoryDoc();
    List<MandatoryDoc> objMList = new List<MandatoryDoc>();
    private string NewDirectory;
    private string retVal;
    private string maxid;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        { }
    }
    private string MakeDirectory()
    {
        try
        {
            NewDirectory = Server.MapPath("~/Tender/Files/");
            // Check if directory exists
            if (!System.IO.Directory.Exists(NewDirectory))
            {
                // Create the directory.
                System.IO.Directory.CreateDirectory(NewDirectory);
            }


            if (fupDocument.HasFile)
            {
                string strFilePath = string.Empty;
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    retVal = proxy.GetMaxUploadId("A").ToString();
                }


                maxid = retVal + Path.GetExtension(fupDocument.FileName);
                strFilePath = NewDirectory + maxid; //Server.MapPath(strlFilePath + strlPageName);
                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                }
                fupDocument.PostedFile.SaveAs(strFilePath);
                //ObjProperty.WBWMApproval = strlPageName;
            }
            else
            {
                if (lblDoc.Text != "")
                    retVal = "1";
                else
                    retVal = "";
            }

        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('" + ex.Message + "')</script>");
        }
        return retVal;
    }
    //protected void SaveDocuments()
    //{
    //    try
    //    {
    //        if (MakeDirectory() == "")
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
    //            return;
    //        }
    //        objMandatoryDoc = new MandatoryDoc();
    //        objMandatoryDoc.Action = "A";
    //        objMandatoryDoc.TenId = int.Parse(Request.QueryString["TId"]);
    //        objMandatoryDoc.Title = txtTitle.Text.Trim();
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
    //                break;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
    //    }
    //}
    protected void SaveDocuments(int DocId)
    {
        try
        {
            if (txtTitle.Text.Replace(",", "") == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Title!');", true);
                //showPopup();
                return;
            }
            if (MakeDirectory() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File!');", true);
                //showPopup();
                return;
            }
            objMandatoryDoc = new MandatoryDoc();
            objMandatoryDoc.Action = "A";
            objMandatoryDoc.TenId = 0; //Convert.ToInt32(Request.QueryString["DId"]); 
            objMandatoryDoc.Title = txtTitle.Text.Trim();
            objMandatoryDoc.DocId = DocId;
            objMandatoryDoc.DocName = maxid;
            objMandatoryDoc.CreatedBy = int.Parse(Session["UserId"].ToString());
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageMandatoryDocs(objMandatoryDoc);
            }
            switch (retVal)
            {
                case "1":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='uploadMandatoryDocu.aspx';", true);
                    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                    //showPopup();
                    break;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //showPopup();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //SaveDocuments();
        SaveDocuments(Convert.ToInt32(Request.QueryString["DId"]));
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to reset?');", true);

    }

   
}