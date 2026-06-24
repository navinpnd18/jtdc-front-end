#region Page Info
//**********************************************************************************************
// File Name             : AddTenderDocument.aspx.cs
// Description           : Add  Upload Document Details
// Created by            : Bindeswari Sahoo
// Created on            : 01-Feb-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_UPLDDOC
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using CommonService;
using TenderProcess;

public partial class TenderProcess_AddTenderDocument : System.Web.UI.Page
{
    #region Member Variables
    // Variable Declaration
    Tender objt = new Tender();
    List<Tender> listT = new List<Tender>();
    string retVal = "";
    string NewDirectory = "";
    string tablemaxid = "";
    #endregion

    #region Member Function
    public void FillTNDropDown()
    {
        try
        {
            // Fill All Tenders in dropdown
            objt = new Tender();
            objt.Action = "S";
            listT = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                listT = proxy.Fillddlst(objt);
            }
            ddlTenderNo.DataSource = listT;
            ddlTenderNo.DataValueField = "TenderNo";
            ddlTenderNo.DataTextField = "TenderNo";
            ddlTenderNo.DataBind();
            ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
        }
        //catch (FaultException<CustomFault> ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //}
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
    public void FillDocuments()
    {
        try
        {
            // To fill Document Category.
            objt = new Tender();
            objt.Action = "R";
            listT = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                listT = proxy.Fillddlst(objt);
            }
            ddAtchMntCatG.DataSource = listT;
            ddAtchMntCatG.DataValueField = "DocCategoryId";
            ddAtchMntCatG.DataTextField = "DocCategory";
            ddAtchMntCatG.DataBind();
            ddAtchMntCatG.Items.Insert(0, new ListItem("--SELECT--", "0"));
        }
        //catch (FaultException<CustomFault> ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //}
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
    public void FillWNDropDown(string strTndNo)
    {
        try
        {
            // To fill work no against Tender.
            objt = new Tender();
            ddlWorkNo.Items.Clear();
            objt.Action = "F";
            objt.TenderNo = strTndNo;
            List<Tender> lstwdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstwdp = proxy.FillWNddlst(objt);
            }
            ddlWorkNo.DataSource = lstwdp;
            ddlWorkNo.DataValueField = "TenderId";
            ddlWorkNo.DataTextField = "WorkNo";
            ddlWorkNo.DataBind();
            ddlWorkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
        }
        //catch (FaultException<CustomFault> ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //}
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
    public void GetData()
    {
        try
        {
            // To Edit Uploaded Documents.
            objt = new Tender();
            objt.Action = "E";
            objt.UploadDocId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["TNID"].ToString()));
            List<Tender> list = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                list = proxy.ViewTndrDoc(objt);
            }

            foreach (var item in list)
            {
                ddlTenderNo.SelectedIndex = ddlTenderNo.Items.IndexOf(ddlTenderNo.Items.FindByText(item.TenderNo.ToString()));
                FillWNDropDown(ddlTenderNo.SelectedValue);
                ddlWorkNo.SelectedIndex = ddlWorkNo.Items.IndexOf(ddlWorkNo.Items.FindByText(item.WorkNo.ToString()));
                ddAtchMntCatG.SelectedValue = item.AttachMntCatId.ToString();
                lblFluphoto.Text = item.UploadFile.ToString();
                txtSeqNo.Text = item.SeqNo.Trim();
                txtAtchmentNm.Text = item.AttachMntNm.Trim();
                txtDescription.Text = item.Description.Trim();
            }
        }
        //catch (FaultException<CustomFault> ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //}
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
    private void CreateUploadDoc()
    {
        try
        {
            // Upload Photos
            if (ddAtchMntCatG.SelectedValue!="5" && MakeDirectory() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                return;
            }
            ///Assign Property Values
            if (Request.QueryString["TNID"] == null)
            {
                objt.Action = "A";
                objt.UploadDocId = 0;
            }
            else
            {
                objt.Action = "U";
                objt.UploadDocId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["TNID"]));
            }

            objt.TenderNo = Convert.ToString(ddlTenderNo.SelectedValue);
            objt.WorkNo = Convert.ToString(ddlWorkNo.SelectedValue);
            objt.AttachMntCatId = Convert.ToInt16(ddAtchMntCatG.SelectedValue);
            if (ddAtchMntCatG.SelectedValue != "5")
                objt.UploadFile = tablemaxid;
            else
                objt.UploadFile = "";
            objt.SeqNo = txtSeqNo.Text.ToString();
            objt.AttachMntNm = txtAtchmentNm.Text.ToString();
            if (ddAtchMntCatG.SelectedValue == "4")
                objt.NoofStage = int.Parse(ddlOpenStage.SelectedValue);
            else
                objt.NoofStage = 0;
            objt.Description = txtDescription.Text.ToString();
            objt.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.AddUploadDocument(objt);
            }
            // Display messages.
            switch (retVal)
            {
                case "1":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                    break;
                case "2":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='ViewTndrDoc.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                    break;
            }
        }

        //catch (FaultException<CustomFault> ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //}
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
        finally
        {
            objt = null;
        }

    }
    private string MakeDirectory()
    {
        try
        {
            string strFilePath = string.Empty;
            NewDirectory = Server.MapPath("~/TenderProcess/TFileUpload/");
            // Check if directory exists
            if (!System.IO.Directory.Exists(NewDirectory))
            {
                // Create the directory.
                System.IO.Directory.CreateDirectory(NewDirectory);
            }

            if (FileUpload1.HasFile)
            {
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    retVal = proxy.GetMaxUploadId("A").ToString();
                }

                tablemaxid = retVal + Path.GetExtension(FileUpload1.FileName);
                strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                }
                FileUpload1.PostedFile.SaveAs(strFilePath);
                //ObjProperty.WBWMApproval = strlPageName;
            }
            else
            {
                if (lblFluphoto.Text != "")
                    retVal = "1";
                else
                    retVal = "";
            }

        }
        //catch (FaultException<CustomFault> ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //}
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }

        return retVal;
    }
    #endregion

    #region Page load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            // Fill Document categories and Tender List.
            FillDocuments();
            FillTNDropDown();
            // Edit Uploaded Document.
            if (!string.IsNullOrEmpty(Request.QueryString["TNID"]))
            {
                GetData();
                hdnfldSubmit.Value = "1";
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
            }

        }

    }
    #endregion

    #region Dropdown List Event
    protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Fill Work No. Against Tender.
        FillWNDropDown(ddlTenderNo.SelectedValue);
    }
    #endregion

    #region Button Click Event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        // Save uploaded document details.
        CreateUploadDoc();
    }
    //#region For Reset btn list
    //private void Resetbtnlist()
    //{
    //    ddlTenderNo.SelectedValue = "0";
    //    ddlWorkNo.SelectedValue = "0";
    //    ddAtchMntCatG.SelectedValue = "0";
    //    txtSeqNo.Text = "";
    //    txtAtchmentNm.Text = "";
    //    txtDescription.Text = "";

    //}
    //#endregion
    protected void btnReset_Click(object sender, EventArgs e)
    {
        // To reset/cancel.
        if (string.IsNullOrEmpty(Request.QueryString["TNID"]))
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to reset?');window.location.replace(window.location.href);", true);

        else
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='ViewTndrDoc.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
    }
    #endregion

   
}