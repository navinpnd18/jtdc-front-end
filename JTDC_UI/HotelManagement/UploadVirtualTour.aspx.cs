#region Page Info
//**********************************************************************************************
// File Name             : ManageJTDCProperties.aspx.cs
// Description           : This page is for manage properties
// Created by            :  Kunja Bihari Sahoo
// Created on            :  18/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                              1                         12-May-2016       Gayatri Prasad Das               Code modification for Upload crop image in the folder, while uploading Photo
//                              2                         16-May-2016       Gayatri Prasad Das               Code modification for Renaming Hotel Name to Unit Name and a new DropDown control Unit Type
//                                                                                                           for filtering Unit as per the Unit Type.
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_MANAGE_ADD,USP_JTDC_PROPERTY_MANAGE_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Configuration;




    public partial class UploadVirtualTour : System.Web.UI.Page
    {
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> lstProperty = new List<ManageProperty>();
        HotelTariffConfig objConfig = new HotelTariffConfig();
        List<HotelTariffConfig> lstConfig = new List<HotelTariffConfig>();
        UploadDocument objDocument = new UploadDocument();
        List<UploadDocument> lstDocument = new List<UploadDocument>();
        string strRetval = string.Empty;
        string message = string.Empty;
        //Below variables are added By Gayatri Prasad Das
        string UpldHotlPhotDimnson = ConfigurationManager.AppSettings["UpldHotlPhotDimnson"];
        string[] strDimensonVal = null;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            //System.Threading.Thread.Sleep(1000);
            strDimensonVal = UpldHotlPhotDimnson.Split('*');
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = rbtnUnitType.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                divRoomType.Visible = false;
                FillPropertyType();
                //FillProperty();
                if (!string.IsNullOrEmpty(Request.QueryString["DId"]))
                {
                    GetData();
                    ButtonText();
                }
            }

        }
        #endregion

        #region Member Function
        protected void FillProperty()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {
                //CommonHelper.PopulateList("P", ddlHotelNm);

                objProperty.Action = "PTP";
                objProperty.PropertyTypeID = Convert.ToInt32(ddlUnitType.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                ddlHotelNm.DataSource = lstProperty;
                ddlHotelNm.DataValueField = "PropertyID";
                ddlHotelNm.DataTextField = "UnitName";
                ddlHotelNm.DataBind();
                ddlHotelNm.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
        }
        protected void FillRoomType()
        {
            objConfig = new HotelTariffConfig();
            lstConfig = new List<HotelTariffConfig>();
            try
            {

                objConfig.Action = "RT";
                objConfig.PropertyID = Convert.ToInt32(ddlHotelNm.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstConfig = proxy.ViewHotelTariffConfig(objConfig);
                }
                ddlRoomType.DataSource = lstConfig;
                ddlRoomType.DataValueField = "HotelRoomConfigID";
                ddlRoomType.DataTextField = "HotelRoomConfigType";
                ddlRoomType.DataBind();
                ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objConfig = null;
                lstConfig = null;
            }
        }
        string[] allowedFileTypes;
        string MSG=string.Empty;
        protected string ValidateAll()
        {
            try
            {
                if (rbtnType.SelectedValue == string.Empty)
                {
                    return rbtnType.ClientID + ";Please Select Type !";
                }
                if (ddlHotelNm.SelectedValue == "0" || ddlHotelNm.SelectedValue == " ")
                {
                    return ddlHotelNm.ClientID + ";Please Select Hotel Name !";
                }
                if (rbtnType.SelectedValue == "2")
                {
                    if (ddlDocumentType.SelectedValue == "0" || ddlDocumentType.SelectedValue == " ")
                    {
                        return ddlHotelNm.ClientID + ";Please Select Document Type !";
                    }
                }
            //if (!FleUpLdVertualTour.HasFile)
            //{
            //    return FleUpLdVertualTour.ClientID + ";Please Upload a File !";
            //}

            if (rbtnType.SelectedValue == "1")
            {
                allowedFileTypes = new string[] { ".jpg", ".jpeg", ".png" };
                MSG = "Invalid format. Please choose jpg,jpeg,png file format!!!";
            }
            else if (rbtnType.SelectedValue == "2")
            {
                allowedFileTypes = new string[] { ".doc", ".docx", ".pdf" };
                MSG = "Invalid format. Please choose doc,docx,pdf file format!!!";
            }
            else if (rbtnType.SelectedValue == "3")
            {
                allowedFileTypes = new string[] { ".webm", ".mkv", ".flv", ".mp4" };
                MSG = "Invalid format. Please choose webm,mkv,flv,mp4 file format!!!";
            }
            else if (rbtnType.SelectedValue == "4")
            {
                allowedFileTypes = new string[] { ".webm", ".mkv", ".flv", ".mp4" };
                MSG = "Invalid format. Please choose webm,mkv,flv,mp4 file format!!!";
                 if (rbPlayVideoFrom.SelectedValue == "2")
                {
                    if (String.IsNullOrEmpty(txtURL.Text.Trim()))
                    {
                        return txtURL.ClientID + ";Please enter URL !";
                    }
                }
            }



                if (FleUpLdVertualTour.HasFile)
                {
                    if (ValidateFileUpload(FleUpLdVertualTour, MSG, allowedFileTypes) != "PASS")
                    {

                        return FleUpLdVertualTour.ClientID + ";" + ValidateFileUpload(FleUpLdVertualTour, MSG, allowedFileTypes);
                    }
                    if (UploadFileSize(FleUpLdVertualTour) != "PASS")
                    {

                        return FleUpLdVertualTour.ClientID + ";" + UploadFileSize(FleUpLdVertualTour);
                    }

                }
               

                if (txtDescp.Text == string.Empty)
                {
                    return txtDescp.ClientID + ";Please enter Description !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtDescp, "Description") != "PASS")
                    {
                        return txtDescp.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescp, "Description");
                    }

                }
                return "1";
            }
            catch { return ddlHotelNm.ClientID + ";Sorry ! You can not add Property document details !"; }
        }

        
        protected string ValidateFileUpload(FileUpload ctrl,string Msg,string[] acceptedFileTypes)
        {


            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(ctrl.FileName);
            //string[] acceptedFileTypes=new string[10];
            fileExtension = fileExtension.ToLower();


            //if(Type==1)
            //{
            //acceptedFileTypes =new string[] { ".jpg", ".jpeg", ".png" };
            //}
            //else if(Type==2)

            //{
            //   acceptedFileTypes =new string[] { ".docx", ".doc", ".pdf" };
            //}
           

            //else  if (Type==4)
            //{
            //    acceptedFileTypes =new string[] { ".webm", ".mkv", ".flv", ".mp4" };
            //}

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
                //return "Invalid format. Please choose docx,doc,pdf file format!!!";
                return Msg;
            }


        }

        protected string UploadFileSize(FileUpload ctrl)
        { //check file size up to 15 MB
            decimal size = Math.Round(((decimal)ctrl.PostedFile.ContentLength / (decimal)(1024 * 1024)), 2);

            if (size > 200)
            {
                return "File size exceeds 5MB";
            }
            else
            {
                return "PASS";
            }
        }
        private void AddDocumentDetails()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            string MaxID = string.Empty;
            objDocument = new UploadDocument();
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {

                    objDocument.Action = "A";
                    objDocument.HotelDocumentID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["DId"]));
                    objDocument.UnitTypeID = Convert.ToInt32(rbtnUnitType.SelectedValue);
                    objDocument.TypeID = Convert.ToInt32(rbtnType.SelectedValue);
                    objDocument.PropertyTypeID = Convert.ToInt32(ddlUnitType.SelectedValue);
                    objDocument.PropertyID = Convert.ToInt32(ddlHotelNm.SelectedValue);
                    objDocument.RoomTypeID = Convert.ToInt32(ddlRoomType.SelectedValue);
                    //objDocument.IsSelf = rbPlayVideoFrom.SelectedValue == "1" ? true : false;
                    //objDocument.URL = txtURL.Text.Trim();
                if (rbtnType.SelectedValue == "2")
                    {
                        objDocument.DocumentTypeID = Convert.ToInt32(ddlDocumentType.SelectedValue);
                        objDocument.DocumentType = ddlDocumentType.SelectedItem.Text;
                    }
                    else
                    { 
                     objDocument.DocumentTypeID =0;
                     objDocument.DocumentType = "";
                    }
                    if (rbtnType.SelectedValue == "1" || rbtnType.SelectedValue == "4")
                    {
                        if (chkDefault.Checked == true)
                        {
                            objDocument.DefaultID = 1;
                        }
                        else
                        {
                            objDocument.DefaultID = 0;
                        }
                    }
                    else
                    {
                        objDocument.DefaultID = 0;
                    }
                    //using (CommonBLClient proxy = new CommonBLClient())
                    //{
                    //    MaxID = proxy.GetMaxUploadId("A").ToString();
                    //}

                    if (FleUpLdVertualTour.HasFile)
                    {
                        using (CommonBLClient proxy = new CommonBLClient())
                        {
                            MaxID = proxy.GetMaxUploadId("A").ToString();
                        } 
                        string a = FleUpLdVertualTour.PostedFile.FileName;
                        var FileExtension = System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName);

                        string NewFileName = MaxID + Convert.ToString(FileExtension);
                        ViewState["PicName"] = NewFileName;
                        objDocument.DocumentName = NewFileName;
                    }
                    else
                    {
                        ViewState["PicName"] = hdnImage.Value;
                        objDocument.DocumentName = hdnImage.Value;
                    }
                    objDocument.Description = txtDescp.Text;
                    objDocument.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        RetValue = proxy.ManagePropertyDocument(objDocument);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    if (hdnId.Value == "0")
                    {
                        if (rtnVal[0] == "1")
                        {
                                try
                                {
                                    //The below commented code was the previous existing code
                                    //FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/PropertyManagement/" + ViewState["PicName"].ToString()));
                                    //Below code is added by Gayatri Prasad Das for Upload crop image in the folder, while uploading Photo 
                                   if (objDocument.TypeID == 1)
                                   {
                                       ImageCrop(FleUpLdVertualTour, Server.MapPath("~/Files/PropertyManagement/"), ViewState["PicName"].ToString(), System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));
                                   }
                                   else
                                   {
                                       FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/PropertyManagement/" + ViewState["PicName"].ToString()));
                                   }
                                }
                                catch { }
                        }
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='UploadVirtualTour.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }
                    else
                    {
                        if (hdnImage.Value != ViewState["PicName"].ToString())
                        {
                            System.IO.File.Delete(Server.MapPath("~/Files/PropertyManagement/"+hdnImage.Value));
                            //The below commented code was the previous existing code
                            //FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/PropertyManagement/" + ViewState["PicName"].ToString()));
                            //Below code is added by Gayatri Prasad Das for Upload crop image in the folder, while uploading Photo 
                            if (objDocument.TypeID == 1)
                            {
                                ImageCrop(FleUpLdVertualTour, Server.MapPath("~/Files/PropertyManagement/"), ViewState["PicName"].ToString(), System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));
                            }
                            else
                            {
                                FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/PropertyManagement/" + ViewState["PicName"].ToString()));
                            }
                            
                        }
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='UploadVirtualTourView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }

                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
            }

            catch (FaultException ex)
            {
                objProperty = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            //  catch { objProperty = null; strRetval = null; }
            finally { objProperty = null; }
        }
        public void GetData()
        {
            objDocument = new UploadDocument();
            lstDocument = new List<UploadDocument>();
            try
            {
                objDocument.Action = "E";
                objDocument.HotelDocumentID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["DId"]));
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstDocument = proxy.ViewPropertyDocument(objDocument);
                }
                if (lstDocument.Count > 0)
                {
                    foreach (var item in lstDocument)
                    {
                        hdnId.Value = item.HotelDocumentID.ToString();
                        rbtnUnitType.SelectedValue = item.UnitTypeID.ToString();
                        rbtnUnitType_SelectedIndexChanged(rbtnUnitType, null);
                        rbtnType.SelectedValue = item.TypeID.ToString();
                        ddlUnitType.ClearSelection();
                        if (ddlUnitType.Items.FindByValue(item.PropertyTypeID.ToString()) == null)
                        {
                            ddlUnitType.SelectedValue = "0";
                        }
                        else
                        {
                            ddlUnitType.SelectedValue = item.PropertyTypeID.ToString();
                        }
                        ddlHotelNm.ClearSelection();
                        ddlUnitType_SelectedIndexChanged(ddlUnitType, null);
                        if (ddlHotelNm.Items.FindByValue(item.PropertyID.ToString()) == null)
                        {
                            ddlHotelNm.SelectedValue = "0";
                        }
                        else
                        {
                            ddlHotelNm.SelectedValue = item.PropertyID.ToString();
                        }
                        ddlHotelNm_SelectedIndexChanged(ddlHotelNm, null);
                        ddlRoomType.SelectedValue = item.RoomTypeID.ToString();
                        if (item.TypeID == 2)
                        {
                            dvDocType.Visible = true;
                            ddlDocumentType.SelectedValue = item.DocumentTypeID.ToString();
                        }
                        else
                        {
                            dvDocType.Visible = false;
                        }
                        //Default option will be available only for Photo or Video Upload case
                        if (item.TypeID == 1 || item.TypeID == 4)
                        {
                            dvDefault.Visible = true;
                            if (item.DefaultID == 1)
                            {
                                //dvDefault.Visible = true;
                                chkDefault.Checked = true;
                            }
                            else
                            {
                                //dvDefault.Visible = false;
                                chkDefault.Checked = false;
                            }

                        }
                        else
                        {
                            dvDefault.Visible = false;
                        }
                        if (item.DocumentName != "")
                        {
                            if (item.TypeID == 1)
                            {
                                dvPreview.Visible = true;
                                //dvDefault.Visible = true;
                            }
                            else
                            {
                                dvPreview.Visible = false;
                                //dvDefault.Visible = false;
                            }
                            hdnImage.Value = item.DocumentName.ToString();
                            imgUpload.ImageUrl = "~/Files/PropertyManagement/" + item.DocumentName.ToString();
                        }
                        txtDescp.Text = item.Description.ToString();

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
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

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddDocumentDetails();
        }
        #region "Crop Image"
        /// <summary>
        /// Crop Image as per required size ==============================
        /// </summary>
        /// <param name="fup_photo">Provide file upload control name</param>
        /// <param name="File_Name">Provide Name without extension</param>
        /// <returns>File name</returns>
        private void ImageCrop(FileUpload fup_photo, string FilePath, string File_Name = null,string File_extenson = null, int max_width = 200, int max_Height = 180)
        {
            string strImageName = "";
            try
            {
                if (!string.IsNullOrEmpty(fup_photo.PostedFile.FileName))
                {
                    //if (File_Name == null)
                    //{
                    //    HttpPostedFile FileName = fup_photo.PostedFile;
                    //    Int64 nFileLen = FileName.ContentLength;
                    //    if ((nFileLen > 0))
                    //    {
                    //        Random generator = new Random();
                    //        int randomValue = 0;
                    //        randomValue = generator.Next(10000, 99999);
                    //        strImageName = fup_photo.FileName;
                    //        string[] strImageArr = strImageName.Split('.');
                    //        strImageName = strImageArr[0];
                    //        if (strImageName.Contains(" "))
                    //        {
                    //            strImageName = strImageName.Replace(" ", "_");
                    //        }
                    //        strImageName = randomValue.ToString() + "_" + strImageName;
                    //    }
                    //}
                    //else
                    //{
                        strImageName = File_Name;
                    //}
                    System.Drawing.Image imageToBeResized = System.Drawing.Image.FromStream(fup_photo.PostedFile.InputStream);
                    int imageHeight = imageToBeResized.Height;
                    int imageWidth = imageToBeResized.Width;
                    int maxHeight = max_Height;
                    int maxWidth = max_width;
                    imageHeight = (imageHeight * maxWidth) / imageWidth;
                    imageWidth = maxWidth;

                    if (imageHeight > maxHeight)
                    {
                        imageWidth = (imageWidth * maxHeight) / imageHeight;
                        imageHeight = maxHeight;
                    }

                    var path = FilePath;
                    var directory = new DirectoryInfo(path);

                    if (directory.Exists == false)
                    {
                        directory.Create();
                    }
                    var file = Path.Combine(path, FilePath + "\\" + strImageName);
                    if (File.Exists(file))
                    {
                        File.Delete(file);
                    }

                    Bitmap bitmap = new Bitmap(imageToBeResized, imageWidth, imageHeight);
                    //switch case
                    switch (File_extenson.ToLower())
                    {
                        // If upload file extension is "png"
                        case ".png":
                            bitmap.Save(file, System.Drawing.Imaging.ImageFormat.Png);
                            break;
                        //For default case
                        default:
                            bitmap.Save(file, System.Drawing.Imaging.ImageFormat.Jpeg);
                            break;
                    }

                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString()); 
            }
        }
        #endregion
        #region "Fill Unit Type DropDown List"
        protected void FillPropertyType()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {

                objProperty.Action = "PT";
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                ddlUnitType.DataSource = lstProperty;
                ddlUnitType.DataValueField = "PropertyTypeID";
                ddlUnitType.DataTextField = "PropertyTypeName";
                ddlUnitType.DataBind();
                ddlUnitType.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
        }
        #endregion
        #region "Unit Type DropDown Selected Index Changed Event"
        protected void ddlUnitType_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillProperty();
            ShowHideCntrls();

        }
        #endregion
        #region "ShowHide Controls"
        protected void ShowHideCntrls()
        {
            if (rbtnType.SelectedValue == "2")
            {
                dvDocType.Visible = true;
            }
            else
            {
                ddlDocumentType.ClearSelection();
                ddlDocumentType.SelectedValue = "0";
                dvDocType.Visible = false;
            }
            //Default option will be available only for Photo or Video Upload case
            if (rbtnType.SelectedValue == "1" || rbtnType.SelectedValue == "4")
            {
                chkDefault.Checked = false;
                dvDefault.Visible = true;
            }
            else
            {
                chkDefault.Checked = false;
                dvDefault.Visible = false;
            }
        }
        #endregion
        #region "Radio Button Selected Index Changed Event"
        protected void rbtnType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowHideCntrls();
        }
        #endregion
        protected void rbtnUnitType_SelectedIndexChanged(object sender, EventArgs e)
        {
            dvDocType.Visible = false;
            if (rbtnUnitType.SelectedValue == "2")
            {
                divRoomType.Visible = true;
                rbtnType.SelectedValue = "1";
                rbtnType.Enabled = false;
            }
            else
            {
                divRoomType.Visible = false;
                rbtnType.Enabled = true;
            }
        }
        protected void ddlHotelNm_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillRoomType();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='UploadVirtualTour.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='UploadVirtualTourView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
}
