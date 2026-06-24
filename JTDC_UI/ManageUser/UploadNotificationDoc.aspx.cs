#region Page Info
//**********************************************************************************************
// File Name             : UploadNotificationDoc.aspx.cs
// Description           : Uploading Documents against Notification category 
// Created by            : Gaytri Prasad Das
// Created on            : 25-May-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_MANAGE_NOTIFIC_CATEGORY
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using ManageUserSVC;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Configuration;

public partial class ManageUser_UploadNotificationDoc : System.Web.UI.Page
{
    #region "Declaration"
    string strMsg = string.Empty;
    string message = string.Empty;
    string UplodDocSize = ConfigurationManager.AppSettings["UplodDocSize"];
    string[] strMaxSize = null;
    string[] strUploadFileName = null;
    string strNewFileName = string.Empty;
    string strActulFilename = string.Empty;
    public string Downloadurl = string.Empty;
    #endregion
    #region "PageLoad Event"
    protected void Page_Load(object sender, EventArgs e)
    {
        txtIssueDate.Attributes.Add("readonly", "readonly");
        hdnMaxFileSize.Value = UplodDocSize;
        strMaxSize = UplodDocSize.Split('~');
        lblUpldFileMsg.Text = "(Upload document file in .pdf/.jpeg/.doc/docx/.xls/.xlsx format only. Maximum file size is " + strMaxSize[1] + ")";
        if (!Page.IsPostBack)
        {
            FillDropDown();
            if (Request.QueryString["DocId"] != null)
            {
                GetNotFicUplodDtlsById(Convert.ToInt32(Server.UrlDecode(Request.QueryString["DocId"].ToString())));
                this.btnSubmit.Text = "Update";
                this.btnReset.Text = "Cancel";
            }
            else
            {
                this.btnSubmit.Text = "Submit";
                this.btnReset.Text = "Reset";
            }
        }
    }
    #endregion
    #region "Fill DropDown List"
    protected void FillDropDown()
    {
        try
        {
            CommonHelper.PopulateList("NC", ddlCatgory);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Submit Button Click Event"
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Notification objNotfic = new Notification();
        string strMaxId = string.Empty;
        try
        {
            if (Request.QueryString["DocId"] != null)
            {
                objNotfic.Action = "UU";
                objNotfic.UploadDocId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["DocId"].ToString()));
            }
            else
            {
                objNotfic.Action = "UA";
                objNotfic.UploadDocId = 0;
            }
            objNotfic.CategoryId = Convert.ToInt32(ddlCatgory.SelectedValue);
            objNotfic.DocType = 3;//Convert.ToInt32(rdbAplCblFor.SelectedValue);
            if (flUpld.HasFile)
            {

                if (ValidateFileUpload() != "PASS")
                {

                    flUpld.Focus();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + ValidateFileUpload() + "'); ", true);
                    return;
                }
                else if (UploadFileSize() != "PASS")
                {
                    flUpld.Focus();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + UploadFileSize() + "'); ", true);
                    return;

                }





                using (CommonBLClient proxy = new CommonBLClient())
                {
                    strMaxId = proxy.GetMaxUploadId("A").ToString();
                }
                var FileExtension = System.IO.Path.GetExtension(flUpld.PostedFile.FileName);
                strNewFileName = strMaxId + Convert.ToString(FileExtension);
                strActulFilename = System.IO.Path.GetFileName(flUpld.PostedFile.FileName);
                objNotfic.ActualUpldFileName = strActulFilename;
                objNotfic.UploadFileName = strNewFileName;
            }
            else
            {
                objNotfic.ActualUpldFileName = "";
                objNotfic.UploadFileName = "";
            }
            objNotfic.IssueDate = txtIssueDate.Text.Trim() == "" ? Convert.ToDateTime("01-Jan-1900") : Convert.ToDateTime(txtIssueDate.Text.Trim());
            objNotfic.LetterNo = txtLetterNo.Text.Trim();
            objNotfic.Description = txtDescrp.Text.Trim();
            objNotfic.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                strMsg = proxy.MngNotficCatgory(objNotfic);
            }
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
            if (strMsg == "1")
            {
                if (flUpld.HasFile)
                {
                    if ((!System.IO.Directory.Exists(Server.MapPath("~\\Files\\DashBoardNotifDoc\\"))))
                    {
                        System.IO.Directory.CreateDirectory(Server.MapPath("~\\Files\\DashBoardNotifDoc\\"));
                    }
                    flUpld.SaveAs(Server.MapPath("~/Files/DashBoardNotifDoc/" + strNewFileName));
                }

                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='UploadNotificationDoc.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
            }
            else if (strMsg == "2")
            {
                if (flUpld.HasFile)
                {
                    if ((!System.IO.Directory.Exists(Server.MapPath("~\\Files\\DashBoardNotifDoc\\"))))
                    {
                        System.IO.Directory.CreateDirectory(Server.MapPath("~\\Files\\DashBoardNotifDoc\\"));
                    }
                    if ((Request.QueryString["DocId"] != null) && (hdnPrevUpldFile.Value != ""))
                    {
                        if (File.Exists(Server.MapPath("~/Files/DashBoardNotifDoc/" + hdnPrevUpldFile.Value.ToString())))
                        {
                            System.IO.File.Delete(Server.MapPath("~/Files/DashBoardNotifDoc/" + hdnPrevUpldFile.Value.ToString()));
                        }
                    }
                    flUpld.SaveAs(Server.MapPath("~/Files/DashBoardNotifDoc/" + strNewFileName));
                }
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewNotificationDoc.aspx?DocId=" + Server.UrlDecode(Request.QueryString["DocId"].ToString()) + "&ddlCatVal=" + Server.UrlDecode(Request.QueryString["ddlCatVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
            }
            else
            {
                if (Request.QueryString["DocId"] != null)
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewNotificationDoc.aspx?DocId=" + Server.UrlDecode(Request.QueryString["DocId"].ToString()) + "&ddlCatVal=" + Server.UrlDecode(Request.QueryString["ddlCatVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='UploadNotificationDoc.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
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
            objNotfic = null;
        }
    }
    #endregion

    #region MemberFunction
    protected string ValidateFileUpload()
    {
        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(flUpld.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".docx", ".doc", ".pdf", ".jpeg", ".xls", ".xlsx" };

        bool acceptFile = false;

        //should we accept the file?
        for (int i = 0; i <= (acceptedFileTypes.Count() - 1); i++)
        {
            if (fileExtension == acceptedFileTypes[i])
            {
                //accept the file, yay!
                acceptFile = true;
                break;
            }
        }

        if (acceptFile)
        {
            return "PASS";
        }
        else
        {
            return "Invalid format. Please choose docx,doc,pdf,jpeg,xls,xlsx file format!!!";
        }


    }

    protected string UploadFileSize()
    { //check file size up to 2 MB
        decimal size = Math.Round(((decimal)flUpld.PostedFile.ContentLength / (decimal)(1024 * 1024)), 2);

        if (size > 2)
        {
            return "File size exceeds 2MB";
        }
        else
        {
            return "PASS";
        }
    }
    #endregion
    #region "Reset Button Click Event"
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["DocId"] != null)
        {
            Response.Redirect("ViewNotificationDoc.aspx?DocId=" + Server.UrlDecode(Request.QueryString["DocId"].ToString()) + "&ddlCatVal=" + Server.UrlDecode(Request.QueryString["ddlCatVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
        else
        {
            Response.Redirect("UploadNotificationDoc.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
    }
    #endregion
    #region "Get Notification Category Details"
    private void GetNotFicUplodDtlsById(int intDtlsId)
    {
        Notification objNotfic = new Notification();
        List<Notification> objLst = new List<Notification>();
        try
        {
            objNotfic.Action = "UP";
            objNotfic.UploadDocId = intDtlsId;
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objLst = proxy.ViewNotficCatgoryDtls(objNotfic);
            }
            if (objLst.Count != 0)
            {
                if (ddlCatgory.Items.FindByValue(objLst[0].CategoryId.ToString()) == null)
                {
                    ddlCatgory.SelectedValue = "0";
                }
                else
                {
                    ddlCatgory.Items.FindByValue(objLst[0].CategoryId.ToString()).Selected = true;
                }
                //rdbAplCblFor.ClearSelection();
                //if (rdbAplCblFor.Items.FindByValue(objLst[0].DocType.ToString()) == null)
                //{
                //    rdbAplCblFor.SelectedValue = "3";
                //}
                //else
                //{
                //    rdbAplCblFor.Items.FindByValue(objLst[0].DocType.ToString()).Selected = true;
                //}
                strUploadFileName = objLst[0].ActualUpldFileName.Split('~');
                hdnPrevUpldFile.Value = strUploadFileName[1];
                //hrpUpldFile.Text = "View File";
                //hrpUpldFile.NavigateUrl = "~/Files/DashBoardNotifDoc/" + hdnPrevUpldFile.Value.ToString();
                if (hdnPrevUpldFile.Value == "")
                {
                    DownloadLnk.Visible = false;
                }
                else
                {
                    DownloadLnk.Visible = true;
                }
                txtIssueDate.Text = objLst[0].Issue;
                txtLetterNo.Text = objLst[0].LetterNo;
                txtDescrp.Text = objLst[0].Description;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objNotfic = null;
            objLst = null;
        }

    }

    protected void Download_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        DownloadLnk.Text = "Download Link";
        Downloadurl = "../Download.ashx?fid=" + hdnPrevUpldFile.Value + "&fnm=DashBoardNotifDoc&GUIDSTR=" + GUIDSTR;
        Response.Redirect(Downloadurl);

    }
    #endregion

}