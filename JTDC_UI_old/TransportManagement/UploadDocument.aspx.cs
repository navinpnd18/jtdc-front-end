#region Page Info
//**********************************************************************************************
// File Name             : UploadDocument.aspx.cs
// Description           : This page add Category
// Created by            :  Swasti Shashwati Jena
// Created on            :  29/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_TM_Category
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;





    public partial class UploadDocument : System.Web.UI.Page
    {
        TransporterRegd objTransporterRegd = new TransporterRegd();
        List<TransporterRegd> lst = new List<TransporterRegd>();
        string message = string.Empty;
        string strRetval = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
           
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = ddlTransport.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                FillTransport();
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    ButtonText();
                }
            }
        }
        #endregion
        #region Member Function
        protected void FillTransport()
        {
            objTransporterRegd = new TransporterRegd();
            lst = new List<TransporterRegd>();
            try
            {
                objTransporterRegd.Action = "FT";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    lst = proxy.GetStateCity(objTransporterRegd);
                }
                ddlTransport.DataSource = lst;
                ddlTransport.DataValueField = "TransporterId";
                ddlTransport.DataTextField = "TransporterName";
                ddlTransport.DataBind();
                ddlTransport.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objTransporterRegd = null;
                lst = null;
            }
        }
        private void Add()
        {
            objTransporterRegd = new TransporterRegd();
            lst = new List<TransporterRegd>();
            string MaxID = string.Empty;
            try
            {

                 if ((strRetval = ValidateAll()) == "1")
                {
                objTransporterRegd.Action = "A";
                objTransporterRegd.DocId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                objTransporterRegd.TransporterId = Convert.ToInt32(ddlTransport.SelectedValue);
                objTransporterRegd.DocumentType = Convert.ToInt32(ddlDocumentType.SelectedValue);
                objTransporterRegd.DocumentTypeNm = ddlDocumentType.SelectedItem.Text;
                objTransporterRegd.DocNo = txtDocNo.Text;
                objTransporterRegd.Description = txtDesc.Text;
                objTransporterRegd.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    MaxID = proxy.GetMaxUploadId("A").ToString();
                }

                if (FleUpLdVertualTour.HasFile)
                {
                    var FileExtension = System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName);

                    string NewFileName = MaxID + Convert.ToString(FileExtension);
                    ViewState["PicName"] = NewFileName;
                    objTransporterRegd.vchFileNm = NewFileName;
                }
                objTransporterRegd.vchFileNm = ViewState["PicName"].ToString();
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.AddDocument(objTransporterRegd);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                     FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TransportManagement/" + ViewState["PicName"].ToString()));
                    if (hdnId.Value == "0")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='UploadDocument.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&TransId=" + Request.QueryString["TransId"] + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='UploadDocumentView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&TransId=" + Request.QueryString["TransId"] + "';", true);
                    }
                    //else
                    //{
                    //    string[] outValues = strRetval.Split(';');

                    //    outValues = null;
                    //}
                }
                 else
                 {
                     strRetval = ValidateAll();
                     ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                 }
            }

            catch { objTransporterRegd = null; strRetval = null; }
            finally { objTransporterRegd = null; }
        }
        private void ClearAll()
        {
            ddlTransport.SelectedValue = "0";
            ddlDocumentType.SelectedValue = "0";
            txtDocNo.Text = string.Empty;
            txtDesc.Text = string.Empty;
        }
        public void GetData()
        {
            objTransporterRegd = new TransporterRegd();
            lst = new List<TransporterRegd>();
            objTransporterRegd.Action = "V";
            objTransporterRegd.DocId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                lst = proxy.GetTransporterDocument(objTransporterRegd);
            }

            foreach (var item in lst)
            {
                hdnId.Value = item.DocId.ToString();
                ddlTransport.SelectedValue = item.TransporterId.ToString();
                ddlDocumentType.SelectedValue = item.DocumentType.ToString();
                txtDocNo.Text = item.DocNo;
                txtDesc.Text = item.Description;
                if (item.vchFileNm != null)
                {
                    
                    
                    hdnImage.Value = item.vchFileNm.ToString();
                    //FleUpLdVertualTour.GetRouteUrl = "~/Files/TransportManagement/" + item.vchFileNm.ToString();
                    lblFileNm.Visible = true;
                    lblFileNm.Text = hdnImage.Value;
                }
                ViewState["PicName"] = hdnImage.Value;
                
            }
        }
       
        private void ButtonText()
        {
            if (hdnId.Value == "0")
            {
                btnSubmit.Text = "Submit";
                btnReset.Text = "Reset";
            }
            else
            {
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
            }
        }
        #endregion
        protected string ValidateAll()
        {
            try
            {
                strRetval = CommonHelper.Validatedropdown(ddlTransport, "Transporter Name  ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }

                strRetval = CommonHelper.Validatedropdown(ddlDocumentType, "Document Type  ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtDocNo, "Document No ",10);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }

                if (hdnImage.Value == "")
                {
                    if (!FleUpLdVertualTour.HasFile)
                    {
                        FleUpLdVertualTour.Focus();
                        return strRetval = "Please Upload a File";

                    }
                }
                if (FleUpLdVertualTour.HasFile)
                {
                    if (ValidateFileUpload() != "PASS")
                    {
                        FleUpLdVertualTour.Focus();
                        return ValidateFileUpload();
                    }
                    if (UploadFileSize() != "PASS")
                    {
                        FleUpLdVertualTour.Focus();
                        return UploadFileSize();
                    }

                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtDesc, "Description ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }



                return "1";
            }
            catch { return ddlTransport.ClientID + ";Sorry ! You can not Upload Document !"; }
        }

        protected string ValidateFileUpload()
        {
           
           
            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(FleUpLdVertualTour.FileName);

            fileExtension = fileExtension.ToLower();

            string[] acceptedFileTypes = { ".pdf", ".doc", ".docx"};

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
                return "Invalid format. Please choose pdf,doc,docx file format!!!";
            }


        }

        protected string UploadFileSize()
        { //check file size
            if (FleUpLdVertualTour.PostedFile.ContentLength > 15728640)
            {
                return "File size exceeds 15MB";
            }
            else
            {
                return "PASS";
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                try
                {
                    ClearAll();                  
                    ButtonText();
                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='UploadDocumentView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&TransId=" + Request.QueryString["TransId"] + "'</script>", false);
            }
        }
    }
