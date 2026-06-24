#region Page Info
//**********************************************************************************************
// File Name             : entryTourPackage.aspx.cs
// Description           : This page Tour Package
// Created by            :  Swasti Shashwati Jena
// Created on            :  11/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                            1                            17 March 2016       Subhashree Chinaray             changes on add ,update testing functionality,added location,
//                                                                                                             remove document section created new one.
//                            2                            10 May 2016         Subhashree Chinaray              added   sq no in accomodation,Changes on coupl package.
                                                                                                                                      
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_TourPackage
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using CommonService;
using System.Drawing;
using System.Configuration;

    public partial class entryTourPackage : System.Web.UI.Page
    {
        TourPackage objTourPkg = new TourPackage();
        ManageVehicle objMangeVehicle = new ManageVehicle();
        IList<TourPackage> listItem = new List<TourPackage>();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        List<Accomodation> listAcc = null;
        List<Itinerary> listIti= null;
        List<Vehicle> listVeh = null;
        List<SiteSeeing> listSite = null;
        Accomodation objacc = null;
        Itinerary objIti = null;
        Vehicle objVeh = null;
        SiteSeeing objSite = null;
        string message = string.Empty;
        string strRetval = string.Empty;
        static int rowIndex = -1;
        char[] chararry = { '<', '>', '\'', '\"', '&', '%', '!', '=' };
        char[] ck = { '&', '%', '!' };
        string UpldHotlPhotDimnson = ConfigurationManager.AppSettings["UpldHotlPhotDimnson"];
        string[] strDimensonVal = null;
        string MaxID = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Form.DefaultButton = btnSubmit.UniqueID;
            System.Threading.Thread.Sleep(1000);
            strDimensonVal = UpldHotlPhotDimnson.Split('*');
            if (!Page.IsPostBack)
            {
                FillCategory();
                //FillLocation();
                FillHotel();
                //FillRoomType();
                SetInitialRow();
                SetInitialRowItinerary();
                SetInitialRowPrice();
             
                SetInitialRowSite();
                txtValidFrom.Attributes.Add("readonly", "");
                txtValidTO.Attributes.Add("readonly", "");
                //txtArvTime.Attributes.Add("readonly", "");
                //txtDepTime.Attributes.Add("readonly", "");
                txtArvTime.Text = string.Empty;
                //if (rdolstExtraPerson.SelectedValue == "1")
                //{
                //    divExtraPrice.Visible = true;
                //}
                //else
                //{
                //    divExtraPrice.Visible = false;
                //}
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    FillGridviewAccom();
         
                    FillGridviewItenry();
                    FillGridviewPrice();
                    FillGridviewSite();
                    ButtonText();
                }
              
            }

          
          
        }
        #endregion

        #region Member Function
        protected void FillCategory()
        {
            
            try
            {

                objMangeVehicle.Action = "FC";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjCat = proxy.GetCategory(objMangeVehicle);
                }
                ddlVehiclCat.DataSource = ObjCat;
                ddlVehiclCat.DataValueField = "CategoryId";
                ddlVehiclCat.DataTextField = "CategoryName";
                ddlVehiclCat.DataBind();
                ddlVehiclCat.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        //protected void FillLocation()
        //{

        //    try
        //    {

        //        objTourPkg.Action = "FL";
        //        using (TourManagementBALClient proxy = new TourManagementBALClient())
        //        {
        //            listItem = proxy.GetTourPackage(objTourPkg);
        //        }
        //        ddlLocation.DataSource = listItem;
        //        ddlLocation.DataValueField = "LocationId";
        //        ddlLocation.DataTextField = "LocationNm";
        //        ddlLocation.DataBind();
        //        ddlLocation.Items.Insert(0, new ListItem("--Select--", "0"));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}
        protected void FillHotel()
        {

            try
            {

                objTourPkg.Action = "FH";
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    listItem = proxy.GetTourPackage(objTourPkg);
                }
                ddlHotelName.DataSource = listItem;
                ddlHotelName.DataValueField = "HotelId";
                ddlHotelName.DataTextField = "HotelNm";
                ddlHotelName.DataBind();
                ddlHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected void FillRoomType()
        {

            try
            {

                objTourPkg.Action = "FR";
                objTourPkg.HotelId =Convert.ToInt32( ddlHotelName.SelectedValue);
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    listItem = proxy.GetTourPackage(objTourPkg);
                }
                ddlRoomType.DataSource = listItem;
                ddlRoomType.DataValueField = "RoomType";
                ddlRoomType.DataTextField = "RoomTypeS";
              
                ddlRoomType.DataBind();
                ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected string ValidatePassenger()
        {
            try
            {
                if (txtsqno.Text ==string.Empty)
                {
                    return txtsqno.ClientID + ";Please enter sequence no !";
                }
                
                if (ddlHotelName.SelectedValue == "0" || ddlHotelName.SelectedValue == " ")
                {
                    return ddlHotelName.ClientID + ";Please select Hotel Name !";
                }
                if (ddlRoomType.SelectedValue == "0" || ddlRoomType.SelectedValue == " ")
                {
                    return ddlRoomType.ClientID + ";Please select Room Type !";
                }
                if (txtNoNights.Text == string.Empty)
                {
                    return txtNoNights.ClientID + ";Please enter No. of Night !";
                }
                if (txtNoNights.Text == "0")
                {
                    return txtNoNights.ClientID + ";Please enter valid No.of Night !";
                }
               
                return "1";
            }
            catch { return txtPackageNm.ClientID + ";Sorry ! You can not add Accommodation details !"; }
        }
        protected string ValidateAll()
        {
            try
            {
                if (txtPackageNm.Text == string.Empty)
                {
                    return txtPackageNm.ClientID + ";Please enter Package Name !";
                }

                else
                {
                 
                    if (txtPackageNm.Text[0] == '!' || txtPackageNm.Text[0] == '@' || txtPackageNm.Text[0] == '#' || txtPackageNm.Text[0] == '$' || txtPackageNm.Text[0] == '%' || txtPackageNm.Text[0] == '^' || txtPackageNm.Text[0] == '&' ||
                     txtPackageNm.Text[0] == '*' || txtPackageNm.Text[0] == '(' || txtPackageNm.Text[0] == ')' || txtPackageNm.Text[0] == '-' || txtPackageNm.Text[0] == '_' || txtPackageNm.Text[0] == '+' || txtPackageNm.Text[0] == '=' ||
                     txtPackageNm.Text[0] == '{' || txtPackageNm.Text[0] == '}' || txtPackageNm.Text[0] == '[' || txtPackageNm.Text[0] == ']' || txtPackageNm.Text[0] == '|' || txtPackageNm.Text[0] == ';' || txtPackageNm.Text[0] == ':' ||
                     txtPackageNm.Text[0] == '<' || txtPackageNm.Text[0] == '>' || txtPackageNm.Text[0] == '?' || txtPackageNm.Text[0] == ',' || txtPackageNm.Text[0] == '.' || txtPackageNm.Text[0] == '/' || txtPackageNm.Text[0] == '\\' ||
                     txtPackageNm.Text[0] == '~' || txtPackageNm.Text[0] == '`' || txtPackageNm.Text[0] == '\'' || txtPackageNm.Text[0] == '\"')
                    {

                        return txtPackageNm.ClientID + ";Cannot allow special characters in 1st place of Package Name !";

                    }
                    if (chararry.Any(c => txtPackageNm.Text.Contains(c)))
                    {
                        return txtPackageNm.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Enter Package Name !";


                    }

                }
                if (txtValidFrom.Text == string.Empty)
                {
                    return txtValidFrom.ClientID + ";Please enter Valid From !";
                }
                if (txtValidTO.Text == string.Empty)
                {
                    return txtValidTO.ClientID + ";Please enter Valid To !";
                }
                if (txtContactDtls.Text == string.Empty)
                {
                    return txtContactDtls.ClientID + ";Please enter Contact Details !";
                }
                else
                {
                    if (txtContactDtls.Text[0] == '!' || txtContactDtls.Text[0] == '@' || txtContactDtls.Text[0] == '#' || txtContactDtls.Text[0] == '$' || txtContactDtls.Text[0] == '%' || txtContactDtls.Text[0] == '^' || txtContactDtls.Text[0] == '&' ||
                     txtContactDtls.Text[0] == '*' || txtContactDtls.Text[0] == '(' || txtContactDtls.Text[0] == ')' || txtContactDtls.Text[0] == '-' || txtContactDtls.Text[0] == '_' || txtContactDtls.Text[0] == '+' || txtContactDtls.Text[0] == '=' ||
                     txtContactDtls.Text[0] == '{' || txtContactDtls.Text[0] == '}' || txtContactDtls.Text[0] == '[' || txtContactDtls.Text[0] == ']' || txtContactDtls.Text[0] == '|' || txtContactDtls.Text[0] == ';' || txtContactDtls.Text[0] == ':' ||
                     txtContactDtls.Text[0] == '<' || txtContactDtls.Text[0] == '>' || txtContactDtls.Text[0] == '?' || txtContactDtls.Text[0] == ',' || txtContactDtls.Text[0] == '.' || txtContactDtls.Text[0] == '/' || txtContactDtls.Text[0] == '\\' ||
                     txtContactDtls.Text[0] == '~' || txtContactDtls.Text[0] == '`' || txtContactDtls.Text[0] == '\'' || txtContactDtls.Text[0] == '\"')
                    {

                        return txtContactDtls.ClientID + ";Cannot allow special characters in 1st place of Contact Details !";

                    }
                    if (chararry.Any(c => txtContactDtls.Text.Contains(c)))
                    {
                        return txtContactDtls.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Enter Contact Details !";


                    }

                }
                //if (ddlDiscountFor.SelectedValue == "0" || ddlDiscountFor.SelectedValue == " ")
                //{
                //    return ddlDiscountFor.ClientID + ";Please enter Discount For !";
                //}



                //if (txtDiscountIn.Text == string.Empty)
                //{
                //    return txtDiscountIn.ClientID + ";Please enter Discount in !";
                //}
                //if (rbtnNo.Checked)
                //{
                //    if (CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoOfpeople, "No of Adult/Child", 1) != "PASS")
                //    {
                //        return ";" + (CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoOfpeople, "No of Adult/Child", 1));
                //    }
                //    if (Convert.ToInt32(txtnoOfpeople.Text) > 2)
                //    {

                //        return txtnoOfpeople.ClientID + "; More than 2 Adult can not be added !";
                //    }
                //    if (CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoofchild, "No of Adult/Child", 1) != "PASS")
                //    {
                //        return ";" + (CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoofchild, "No of Adult/Child", 1));
                //    }
                   
                    
                //    if (Convert.ToInt32(txtnoofchild.Text) > 2)
                //    {
                        
                //        return txtnoofchild .ClientID+ "; More than 2 Child can not be added !";
                //    }

                //}

                //if (rdolstExtraPerson.SelectedValue == "1")
                //{
                //    if(txtextraPrice.Text=="" || txtextraPrice.Text=="0.00")
                //    {
                //        return txtextraPrice.ClientID + "; Please enter Extra Price !";
                //    }
                //}
                if (txtInclusions.Text == string.Empty)
                {
                    return txtInclusions.ClientID + ";Please enter Inclusions !";
                }
                //else
                //{
                //    if (txtInclusions.Text[0] == '!' || txtInclusions.Text[0] == '@' || txtInclusions.Text[0] == '#' || txtInclusions.Text[0] == '$' || txtInclusions.Text[0] == '%' || txtInclusions.Text[0] == '^' || txtInclusions.Text[0] == '&' ||
                //     txtInclusions.Text[0] == '*' || txtInclusions.Text[0] == '(' || txtInclusions.Text[0] == ')' || txtInclusions.Text[0] == '-' || txtInclusions.Text[0] == '_' || txtInclusions.Text[0] == '+' || txtInclusions.Text[0] == '=' ||
                //     txtInclusions.Text[0] == '{' || txtInclusions.Text[0] == '}' || txtInclusions.Text[0] == '[' || txtInclusions.Text[0] == ']' || txtInclusions.Text[0] == '|' || txtInclusions.Text[0] == ';' || txtInclusions.Text[0] == ':' ||
                //     txtInclusions.Text[0] == '<' || txtInclusions.Text[0] == '>' || txtInclusions.Text[0] == '?' || txtInclusions.Text[0] == ',' || txtInclusions.Text[0] == '.' || txtInclusions.Text[0] == '/' || txtInclusions.Text[0] == '\\' ||
                //     txtInclusions.Text[0] == '~' || txtInclusions.Text[0] == '`' || txtInclusions.Text[0] == '\'' || txtInclusions.Text[0] == '\"')
                //    {

                //        return txtInclusions.ClientID + ";Cannot allow special characters in 1st place of Inclusions !";

                //    }
                //    if (chararry.Any(c => txtInclusions.Text.Contains(c)))
                //    {
                //        return txtInclusions.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Enter Inclusions !";


                //    }

                //}
                if (txtExclusions.Text == string.Empty)
                {
                    return txtExclusions.ClientID + ";Please enter Exclusions !";
                }
                //else
                //{

                //    if (txtExclusions.Text[0] == '!' || txtExclusions.Text[0] == '@' || txtExclusions.Text[0] == '#' || txtExclusions.Text[0] == '$' || txtExclusions.Text[0] == '%' || txtExclusions.Text[0] == '^' || txtExclusions.Text[0] == '&' ||
                //     txtExclusions.Text[0] == '*' || txtExclusions.Text[0] == '(' || txtExclusions.Text[0] == ')' || txtExclusions.Text[0] == '-' || txtExclusions.Text[0] == '_' || txtExclusions.Text[0] == '+' || txtExclusions.Text[0] == '=' ||
                //     txtExclusions.Text[0] == '{' || txtExclusions.Text[0] == '}' || txtExclusions.Text[0] == '[' || txtExclusions.Text[0] == ']' || txtExclusions.Text[0] == '|' || txtExclusions.Text[0] == ';' || txtExclusions.Text[0] == ':' ||
                //     txtExclusions.Text[0] == '<' || txtExclusions.Text[0] == '>' || txtExclusions.Text[0] == '?' || txtExclusions.Text[0] == ',' || txtExclusions.Text[0] == '.' || txtExclusions.Text[0] == '/' || txtExclusions.Text[0] == '\\' ||
                //     txtExclusions.Text[0] == '~' || txtExclusions.Text[0] == '`' || txtExclusions.Text[0] == '\'' || txtExclusions.Text[0] == '\"')
                //    {

                //        return txtExclusions.ClientID + ";Cannot allow special characters in 1st place of Exclusions !";

                //    }
                //    if (chararry.Any(c => txtExclusions.Text.Contains(c)))
                //    {
                //        return txtExclusions.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Enter Exclusions !";


                //    }

                //}
                if (CKEditorDescription.Text != string.Empty)
                {
                    if (CKEditorDescription.Text[0] == '!' || CKEditorDescription.Text[0] == '@' || CKEditorDescription.Text[0] == '#' || CKEditorDescription.Text[0] == '$' || CKEditorDescription.Text[0] == '%' || CKEditorDescription.Text[0] == '^' || CKEditorDescription.Text[0] == '&' ||
                    CKEditorDescription.Text[0] == '*' || CKEditorDescription.Text[0] == '(' || CKEditorDescription.Text[0] == ')' || CKEditorDescription.Text[0] == '-' || CKEditorDescription.Text[0] == '_' || CKEditorDescription.Text[0] == '+' || CKEditorDescription.Text[0] == '=' ||
                    CKEditorDescription.Text[0] == '{' || CKEditorDescription.Text[0] == '}' || CKEditorDescription.Text[0] == '[' || CKEditorDescription.Text[0] == ']' || CKEditorDescription.Text[0] == '|' || CKEditorDescription.Text[0] == ';' || CKEditorDescription.Text[0] == ':' ||
                    CKEditorDescription.Text[0] == '?' || CKEditorDescription.Text[0] == ',' || CKEditorDescription.Text[0] == '.' || CKEditorDescription.Text[0] == '/' || CKEditorDescription.Text[0] == '\\' ||
                    CKEditorDescription.Text[0] == '~' || CKEditorDescription.Text[0] == '`' || CKEditorDescription.Text[0] == '\'' || CKEditorDescription.Text[0] == '\"')
                    {

                        return CKEditorDescription.ClientID + ";Cannot allow special characters in 1st place of Description !";

                    }
                   
                }
                if (CKEditorDescription.Text != string.Empty)
                {

                    TextBox1.Text = Server.HtmlDecode(CKEditorDescription.Text);
                    if (CommonHelper.ValidateCKEditor_NonMandatory(TextBox1, "Description ") != "PASS")
                    {

                        return CKEditorDescription.ClientID + ";" + CommonHelper.ValidateCKEditor_NonMandatory(TextBox1, "Description ");
                    }

                }
                
                return "1";
            }
            catch { return txtPackageNm.ClientID + "; Sorry ! You can not add Package details !"; }
        }
        protected void ClearAll()
        {
            try
            {
                txtPackageNm.Text = string.Empty;
                txtValidFrom.Text = string.Empty;
                txtValidTO.Text = string.Empty;
                txtContactDtls.Text = string.Empty;
                txtInclusions.Text = string.Empty;
                txtExclusions.Text = string.Empty;
                CKEditorDescription.Text = string.Empty;
                txtmob.Text = string.Empty;
                txtfoodprice.Text = string.Empty;
                txtRecreprice.Text = string.Empty;
                txtFoodDesc.Text = string.Empty;
                txtRecreDesc.Text = string.Empty;
                
            }
            catch { }
            finally { }

        }
        protected void ClearAccommodation()
        {
            try
        {
            txtsqno.Text = string.Empty;
            ddlHotelName.SelectedValue = "0";
            ddlRoomType.SelectedValue = "0";
            txtNoNights.Text = string.Empty;
            txtNoDays.Text = string.Empty;
            hdnAcc1.Value = "0";
            txtroomPrice.Text = string.Empty;
            txtExtPaxPrice.Text = string.Empty;
            txtDesc.Text = string.Empty;
            hdnAccImgNm.Value = string.Empty;
            hdnAccImgNmPath.Value = string.Empty;

        }
            catch { }
            finally { }

        }
        private void SetInitialRow()
        {
            
            listAcc = new List<Accomodation>();
            try
            {
                ViewState["CurrentList"] = listAcc;
                grvAccomm.DataSource = listAcc;
                grvAccomm.DataBind();
                if (grvAccomm.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddmore.Text = "Add More";
                    grvAccomm.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddmore.Text = "Add";
                    grvAccomm.Focus();
                }




            }
            catch { }
            finally { listAcc = null; }
        }

        private void ImageCrop(FileUpload fup_photo, string FilePath, string File_Name = null, string File_extenson = null, int max_width = 200, int max_Height = 180)
        {
            string strImageName = "";
            try
            {
                if (!string.IsNullOrEmpty(fup_photo.PostedFile.FileName))
                {

                    strImageName = File_Name;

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


        private void AddAccommodation()
        {
            List<Accomodation> listAcc = new List<Accomodation>();
            objacc = new Accomodation();
            try
            {
                if ((strRetval = ValidatePassenger()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        listAcc = (List<Accomodation>)ViewState["CurrentList"];
                        objacc.intAccomodationId =Convert.ToInt32(hdnAcc1.Value);
                        objacc.intTourPackageId =Convert.ToInt32(hdnId.Value);
                        objacc.intHotelName =Convert.ToInt32(ddlHotelName.SelectedValue);
                        objacc.vchUnitName = ddlHotelName.SelectedItem.Text;
                        objacc.intRoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
                        objacc.vchRoomType = ddlRoomType.SelectedItem.Text;
                        objacc.intNoOfNight = Convert.ToInt32(txtNoNights.Text);
                        objacc.intNoOfDays = Convert.ToInt32(txtNoDays.Text);
                        objacc.intSqNo = Convert.ToInt32(txtsqno.Text);
                        objacc.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objacc.SlNo = listAcc.Count + 1;
                        if (txtroomPrice.Text != "")
                        {
                            objacc.dcmRoomPrice = Convert.ToDecimal(txtroomPrice.Text);
                        }
                        if (txtExtPaxPrice.Text != "")
                        {
                            objacc.dcmExtPaxPrice = Convert.ToDecimal(txtExtPaxPrice.Text);
                        }
                        objacc.vardescrip = txtDesc.Text;

                        if (fupAccom.HasFile)
                        {
                            using (CommonBLClient proxy = new CommonBLClient())
                            {
                                MaxID = proxy.GetMaxUploadId("A").ToString();
                            }
                            var FileExtension = System.IO.Path.GetExtension(fupAccom.PostedFile.FileName);

                            string NewFileName = MaxID + Convert.ToString(FileExtension);
                            ViewState["PicAccName"] = NewFileName;
                            objacc.varAccImageNm = NewFileName;
                            objacc.varAccImagePath = "~/Files/TourPackage/" + NewFileName;
                            //~/Files/TourPackage/20008.jpg.jpg
                            //image crop and save in folder
                            ImageCrop(fupAccom, Server.MapPath("~/Files/TourPackage/"), ViewState["PicAccName"].ToString(), System.IO.Path.GetExtension(fupAccom.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));
                            
                        }
                        else
                        {
                           objacc.varAccImageNm = hdnAccImgNm.Value;
                           objacc.varAccImagePath = hdnAccImgNmPath.Value;
                        }





                        if (btnAddmore.Text == "Add More" || btnAddmore.Text == "Add")
                        {
                            //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                            //if (listItem.Any(c=>c.intSqNo==Convert.ToInt32( txtsqno.Text) && c.HotelName==Convert.ToInt32(ddlHotelName.SelectedValue) && c.NoOfNight==Convert.ToInt32(txtNoNights.Text) && c.NoOfDays==Convert.ToInt32(txtNoDays.Text)))
                            //{
                            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');", true);
                            //}
                            if (listAcc.Any(c => c.intHotelName == Convert.ToInt32(ddlHotelName.SelectedValue)))
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');", true);
                                return;
                            }

                            else
                            {
                                listAcc.Add(objacc);
                                ClearAccommodation();
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listAcc = (List<Accomodation>)ViewState["CurrentList"];




                                    if (hdnAcc1.Value == "0")
                                    {

                                        if (listAcc.Any(c => c.intHotelName == Convert.ToInt32(ddlHotelName.SelectedValue) && c.SlNo != rowIndex))
                                        {
                                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');", true);
                                            return;
                                        }



                                        else
                                        {
                                            listAcc.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                            objacc.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                            listAcc.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objacc);
                                            //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                            ClearAccommodation();
                                            btnAddmore.Text = "Add More";
                                        }


                                    }


                                    else
                                    {


                                        if (listAcc.Any(c => c.intHotelName == Convert.ToInt32(ddlHotelName.SelectedValue)  && c.intAccomodationId != Convert.ToInt32(hdnAcc1.Value)))
                                        {
                                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');$('#" + ddlHotelName.ClientID + "').scrollView();", true);
                                            return;
                                        }



                                        else
                                        {
                                            listAcc.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                            objacc.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                            listAcc.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objacc);
                                            //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                            ClearAccommodation();
                                            btnAddmore.Text = "Add More";
                                        }


                                    }




                                //if (listItem.Any(c => c.intSqNo == Convert.ToInt32(txtsqno.Text) && c.HotelName == Convert.ToInt32(ddlHotelName.SelectedValue) && c.NoOfNight == Convert.ToInt32(txtNoNights.Text) && c.NoOfDays == Convert.ToInt32(txtNoDays.Text)))
                                //{
                                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Details is not allowed !');", true);
                                //}
                                //else
                                //{
                                //    listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                //    listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objTourPkg);
                                //    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                //    ClearAccommodation();
                                //    btnAddmore.Text = "Add More";
                                //}
                            }
                        }
                        ViewState["CurrentList"] = listAcc;
                        grvAccomm.DataSource = listAcc;
                        grvAccomm.DataBind();
                        rowIndex = -1;
                        if (grvAccomm.Rows.Count > 0 && btnAddmore.Text != "Update")
                        {
                            //btnSubmit.Enabled = true;
                            btnAddmore.Text = "Add More";
                            grvAccomm.Focus();
                        }
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", " document.getElementById("mainContent_ancAddMore").focus();", true);
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Accommodation details.", true);
                    }
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "');", true);
                    outValues = null;
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
                }
            }
            catch { listAcc = null; objacc = null; }
            finally { listAcc = null; objacc = null; }
        }

        protected string ValidateItinerary()
        {
            try
            {
                if (txtDay.Text == string.Empty)
                {
                    return txtDay.ClientID + ";Please enter Day !";
                }
                //if (txtOrigin.Text == string.Empty)
                //{
                //    return txtOrigin.ClientID + ";Please enter Origin !";
                //}
                //else
                //{


                //    if (txtOrigin.Text[0] == '!' || txtOrigin.Text[0] == '@' || txtOrigin.Text[0] == '#' || txtOrigin.Text[0] == '$' || txtOrigin.Text[0] == '%' || txtOrigin.Text[0] == '^' || txtOrigin.Text[0] == '&' ||
                //      txtOrigin.Text[0] == '*' || txtOrigin.Text[0] == '(' || txtOrigin.Text[0] == ')' || txtOrigin.Text[0] == '-' || txtOrigin.Text[0] == '_' || txtOrigin.Text[0] == '+' || txtOrigin.Text[0] == '=' ||
                //      txtOrigin.Text[0] == '{' || txtOrigin.Text[0] == '}' || txtOrigin.Text[0] == '[' || txtOrigin.Text[0] == ']' || txtOrigin.Text[0] == '|' || txtOrigin.Text[0] == ';' || txtOrigin.Text[0] == ':' ||
                //      txtOrigin.Text[0] == '<' || txtOrigin.Text[0] == '>' || txtOrigin.Text[0] == '?' || txtOrigin.Text[0] == ',' || txtOrigin.Text[0] == '.' || txtOrigin.Text[0] == '/' || txtOrigin.Text[0] == '\\' ||
                //      txtOrigin.Text[0] == '~' || txtOrigin.Text[0] == '`' || txtOrigin.Text[0] == '\'' || txtOrigin.Text[0] == '\"')
                //    {

                //        return txtOrigin.ClientID + ";Cannot allow special characters in 1st place of Origin !";

                //    }
                //    if (chararry.Any(c => txtOrigin.Text.Contains(c)))
                //    {
                //        return txtOrigin.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Origin !";


                //    }

                //}
                //if (txtDepTime.Text == string.Empty)
                //{
                //    return txtDepTime.ClientID + ";Please select Departure Time !";
                //}
                //if (txtDestination.Text == string.Empty)
                //{
                //    return txtDestination.ClientID + ";Please enter Destination !";
                //}
                //else
                //{
                //    if (txtDestination.Text[0] == '!' || txtDestination.Text[0] == '@' || txtDestination.Text[0] == '#' || txtDestination.Text[0] == '$' || txtDestination.Text[0] == '%' || txtDestination.Text[0] == '^' || txtDestination.Text[0] == '&' ||
                //       txtDestination.Text[0] == '*' || txtDestination.Text[0] == '(' || txtDestination.Text[0] == ')' || txtDestination.Text[0] == '-' || txtDestination.Text[0] == '_' || txtDestination.Text[0] == '+' || txtDestination.Text[0] == '=' ||
                //       txtDestination.Text[0] == '{' || txtDestination.Text[0] == '}' || txtDestination.Text[0] == '[' || txtDestination.Text[0] == ']' || txtDestination.Text[0] == '|' || txtDestination.Text[0] == ';' || txtDestination.Text[0] == ':' ||
                //       txtDestination.Text[0] == '<' || txtDestination.Text[0] == '>' || txtDestination.Text[0] == '?' || txtDestination.Text[0] == ',' || txtDestination.Text[0] == '.' || txtDestination.Text[0] == '/' || txtDestination.Text[0] == '\\' ||
                //       txtDestination.Text[0] == '~' || txtDestination.Text[0] == '`' || txtDestination.Text[0] == '\'' || txtDestination.Text[0] == '\"')
                //    {

                //        return txtDestination.ClientID + ";Cannot allow special characters in 1st place of Destination !";

                //    }
                //    if (chararry.Any(c => txtDestination.Text.Contains(c)))
                //    {
                //        return txtDestination.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Destination !";


                //    }

                //}
                //if (txtArvTime.Text == string.Empty)
                //{
                //    return txtArvTime.ClientID + ";Please select Arrival Time !";
                //}

                //if (txtDepTime.Text != string.Empty && txtArvTime.Text != string.Empty)
                //{
                //    if (txtDepTime.Text == txtArvTime.Text)
                //    {
                //        txtArvTime.Focus();
                //        return strRetval = "Departure Time can not be same with Return Arrival Time ";

                //    }

                //}


                if (txtParticulars.Text == string.Empty)
                {
                    return txtParticulars.ClientID + ";Please enter Itinerary Detail !";
                }
                //else
                //{
                //    if (txtParticulars.Text[0] == '!' || txtParticulars.Text[0] == '@' || txtParticulars.Text[0] == '#' || txtParticulars.Text[0] == '$' || txtParticulars.Text[0] == '%' || txtParticulars.Text[0] == '^' || txtParticulars.Text[0] == '&' ||
                //        txtParticulars.Text[0] == '*' || txtParticulars.Text[0] == '(' || txtParticulars.Text[0] == ')' || txtParticulars.Text[0] == '-' || txtParticulars.Text[0] == '_' || txtParticulars.Text[0] == '+' || txtParticulars.Text[0] == '=' ||
                //        txtParticulars.Text[0] == '{' || txtParticulars.Text[0] == '}' || txtParticulars.Text[0] == '[' || txtParticulars.Text[0] == ']' || txtParticulars.Text[0] == '|' || txtParticulars.Text[0] == ';' || txtParticulars.Text[0] == ':' ||
                //        txtParticulars.Text[0] == '<' || txtParticulars.Text[0] == '>' || txtParticulars.Text[0] == '?' || txtParticulars.Text[0] == ',' || txtParticulars.Text[0] == '.' || txtParticulars.Text[0] == '/' || txtParticulars.Text[0] == '\\' ||
                //        txtParticulars.Text[0] == '~' || txtParticulars.Text[0] == '`' || txtParticulars.Text[0] == '\'' || txtParticulars.Text[0] == '\"')
                //    {

                //        return txtParticulars.ClientID + ";Cannot allow special characters in 1st place of Particulars !";

                //    }
                //    if (chararry.Any(c => txtParticulars.Text.Contains(c)))
                //    {
                //        return txtParticulars.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Particulars !";


                //    }

                //}
                return "1";
            }
            catch { return txtDay.ClientID + ";Sorry ! You can not add Itinerary details !"; }
        }
        protected void ClearItinerary()
        {
            try
            {
                txtDay.Text = string.Empty;
                txtOrigin.Text = string.Empty;
                txtDepTime.Text = string.Empty;
                txtDestination.Text = string.Empty;
                txtArvTime.Text = string.Empty;
                txtParticulars.Text = string.Empty;
                hdnItineImg.Value = string.Empty;
                hdnItineImgPath.Value = string.Empty;

            }
            catch { }
            finally { }

        }
        private void SetInitialRowItinerary()
        {
            listIti= new List<Itinerary>();
            try
            {
                ViewState["CurrentListItinerary"] = listIti;
                grvItinerary.DataSource = listIti;
                grvItinerary.DataBind();
                if (grvItinerary.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddmoreIT.Text = "Add More";
                    grvItinerary.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddmoreIT.Text = "Add";
                    grvItinerary.Focus();
                }



            }
            catch { }
            finally { listIti = null; }
        }
        private void AddItinerary()
        {
            List<Itinerary> listIti = new List<Itinerary>();
            objIti = new Itinerary();
            try
            {
                if ((strRetval = ValidateItinerary()) == "1")
                {
                    if (ViewState["CurrentListItinerary"] != null)
                    {
                        listIti = (List<Itinerary>)ViewState["CurrentListItinerary"];
                        objIti.intItineraryId = Convert.ToInt32(hdnItr1.Value);
                        objIti.intTourPackageId = Convert.ToInt32(hdnId.Value);
                        objIti.intDay = Convert.ToInt32(txtDay.Text);
                        objIti.vchOrigin = txtOrigin.Text;
                        objIti.vchDeparture = txtDepTime.Text;
                        objIti.vchDestination = txtDestination.Text;
                        objIti.vchArrival = txtArvTime.Text;
                        objIti.vchParticulars = txtParticulars.Text.Trim();
                        objIti.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objIti.SlNo = listIti.Count + 1;

                        if (fupItinerary.HasFile)
                        {
                            using (CommonBLClient proxy = new CommonBLClient())
                            {
                                MaxID = proxy.GetMaxUploadId("A").ToString();
                            }
                            var FileExtension = System.IO.Path.GetExtension(fupItinerary.PostedFile.FileName);

                            string NewFileName = MaxID + Convert.ToString(FileExtension);
                            ViewState["PicItiName"] = NewFileName;
                            objIti.varItineImageNm = NewFileName;
                            objIti.varItiImagePath = "~/Files/TourPackage/" + NewFileName;
                            //~/Files/TourPackage/20008.jpg.jpg
                            //image crop and save in folder
                            ImageCrop(fupItinerary, Server.MapPath("~/Files/TourPackage/"), ViewState["PicItiName"].ToString(), System.IO.Path.GetExtension(fupItinerary.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));

                        }
                        else
                        {
                            objIti.varItineImageNm = hdnItineImg.Value;
                            objIti.varItiImagePath = hdnItineImgPath.Value;
                        }


                        if (btnAddmoreIT.Text=="Add More" || btnAddmoreIT.Text == "Add")
                        {
                        //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                        if (txtDay.Text == " ")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtDay.ClientID + "').focus();alert('Duplicate Itinerary Detail is not allowed !');", true);
                        }
                        else
                        {



                            //if (listIti.Any(c =>  c.vchOrigin == txtOrigin.Text && c.vchDestination == txtDestination.Text ))
                            //{
                            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtDay.ClientID + "').focus();alert('Duplicate Itinerary Detail is not allowed !');$('#" + txtDay.ClientID + "').scrollView();", true);
                            //    return;
                            //}
                            //else
                            //{

                                listIti.Add(objIti);
                                ClearItinerary();

                            //}
                        }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listIti = (List<Itinerary>)ViewState["CurrentListItinerary"];
                               
                                if (hdnIterationId.Value == "0")
                                {

                                    //if (listIti.Any(c => c.vchOrigin == txtOrigin.Text && c.vchDestination == txtDestination.Text && c.SlNo != rowIndex))
                                    //{
                                    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtDay.ClientID + "').focus();alert('Duplicate Itinerary Detail is not allowed !');$('#" + txtDay.ClientID + "').scrollView();", true);
                                    //    return;
                                    //}



                                    //else
                                    //{
                                        listIti.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objIti.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listIti.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objIti);
                                        //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                        ClearItinerary();
                                        btnAddmoreIT.Text = "Add More";
                                    //}


                                }


                                else
                                {


                                    //if (listIti.Any(c => c.vchOrigin == txtOrigin.Text && c.vchDestination == txtDestination.Text && c.intItineraryId != Convert.ToInt32(hdnIterationId.Value)))
                                    //{
                                    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtDay.ClientID + "').focus();alert('Duplicate Itinerary Detail is not allowed !');$('#" + txtDay.ClientID + "').scrollView();", true);
                                    //    return;
                                    //}



                                    //else
                                    //{
                                        listIti.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objIti.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listIti.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objIti);
                                        //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                        ClearItinerary();
                                        btnAddmoreIT.Text = "Add More";
                                    //}


                                }




                            }
                        }
                        ViewState["CurrentListItinerary"] = listIti;
                        grvItinerary.DataSource = listIti;
                        grvItinerary.DataBind();
                      
                        rowIndex = -1;

                        if (grvItinerary.Rows.Count > 0 && btnAddmoreIT.Text != "Update")
                        {
                            //btnSubmit.Enabled = true;
                            btnAddmoreIT.Text = "Add More";
                            grvItinerary.Focus();
                        }
                        
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add  details.", true);
                    }
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
                }
            }
            catch { listIti = null; objIti = null; }
            finally { listIti = null; objIti = null; }
        }

      
    

        protected string ValidatePrice()
        {
            try
            {
                if (ddlVehiclCat.SelectedValue == "0")
                {
                    return ddlVehiclCat.ClientID + ";Please select Category !";
                }
                if (txtPrice.Text == string.Empty)
                {
                    return txtPrice.ClientID + ";Please enter Price !";
                }
                else
                {
                    if (txtPrice.Text[0] == '!' || txtPrice.Text[0] == '@' || txtPrice.Text[0] == '#' || txtPrice.Text[0] == '$' || txtPrice.Text[0] == '%' || txtPrice.Text[0] == '^' || txtPrice.Text[0] == '&' ||
                    txtPrice.Text[0] == '*' || txtPrice.Text[0] == '(' || txtPrice.Text[0] == ')' || txtPrice.Text[0] == '-' || txtPrice.Text[0] == '_' || txtPrice.Text[0] == '+' || txtPrice.Text[0] == '=' ||
                    txtPrice.Text[0] == '{' || txtPrice.Text[0] == '}' || txtPrice.Text[0] == '[' || txtPrice.Text[0] == ']' || txtPrice.Text[0] == '|' || txtPrice.Text[0] == ';' || txtPrice.Text[0] == ':' ||
                    txtPrice.Text[0] == '<' || txtPrice.Text[0] == '>' || txtPrice.Text[0] == '?' || txtPrice.Text[0] == ',' || txtPrice.Text[0] == '.' || txtPrice.Text[0] == '/' || txtPrice.Text[0] == '\\' ||
                    txtPrice.Text[0] == '~' || txtPrice.Text[0] == '`' || txtPrice.Text[0] == '\'' || txtPrice.Text[0] == '\"')
                    {

                        return txtPrice.ClientID + ";Cannot allow special characters in 1st place of Price !";

                    }
                    if (chararry.Any(c => txtPrice.Text.Contains(c)))
                    {
                        return txtPrice.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Price !";


                    }
                }
                return "1";
            }
            catch { return ddlVehiclCat.ClientID + ";Sorry ! You can not add Vehicle Price details !"; }
        }
        protected void ClearPrice()
        {
            try
            {
                ddlVehiclCat.SelectedValue = "0";
                txtPrice.Text = string.Empty;
                txtSeatNo.Text = string.Empty;
                txtTotSeat.Text = string.Empty;
                txtbusName.Text = string.Empty;
            }
            catch { }
            finally { }

        }
        private void SetInitialRowPrice()
        {
            listVeh = new List<Vehicle>();
            try
            {
                ViewState["CurrentListPrice"] = listVeh;
                grdVehicle.DataSource = listVeh;
                grdVehicle.DataBind();
                if (grdVehicle.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddMoreVehicle.Text = "Add More";
                    grdVehicle.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddMoreVehicle.Text = "Add";
                    grdVehicle.Focus();
                }




            }
            catch { }
            finally { listVeh = null; }
        }
        private void AddPrice()
        {
            List<Vehicle> listveh = new List<Vehicle>();
            objVeh = new Vehicle();
            try
            {
                if ((strRetval = ValidatePrice()) == "1")
                {
                    if (ViewState["CurrentListPrice"] != null)
                    {
                        listveh = (List<Vehicle>)ViewState["CurrentListPrice"];
                        objVeh.intPriceId = Convert.ToInt32(hdnPrice1.Value);
                        objVeh.intTourPackageId = Convert.ToInt32(hdnId.Value);
                        objVeh.intCategory = Convert.ToInt32(ddlVehiclCat.SelectedValue);
                        objVeh.vchCategoryName   = ddlVehiclCat.SelectedItem.Text;
                        objVeh.vchPrice = txtPrice.Text;
                        objVeh.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objVeh.SlNo = listveh.Count + 1;
                        if (txtTotSeat.Text != "")
                        {
                            objVeh.intSeatNo = Convert.ToInt32(txtTotSeat.Text);
                        }
                        if(txtSeatNo.Text!="")
                        {
                            objVeh.intBackSeatNo = Convert.ToInt32(txtSeatNo.Text);
                        }
                        objVeh.vchBusName = txtbusName.Text;
                        if (btnAddMoreVehicle.Text == "Add More" || btnAddMoreVehicle.Text == "Add")
                        {
                            if (ddlVehiclCat.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                            }
                            else
                            {
                               
                              

                                if (listveh.Any(c=>c.intCategory==Convert.ToInt32( ddlVehiclCat.SelectedValue) && c.vchBusName==txtbusName.Text))
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                                }
                                else
                                {
                                    listveh.Add(objVeh);
                                    ClearPrice();
                                }
                                
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listveh = (List<Vehicle>)ViewState["CurrentListPrice"];
                              
                                if (hdnPriceId.Value == "0")
                                {
                                   
                                    

                                    if (listveh.Any(c => c.intCategory == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.vchBusName==txtbusName.Text && c.SlNo != rowIndex))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                                        return;
                                    }



                                    else
                                    {
                                        listveh.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objVeh.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listveh.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objVeh);
                                       
                                        ClearPrice();
                                        btnAddMoreVehicle.Text = "Add More";
                                    }


                                }



                                else
                                {

                                    var LncNumber = listveh.Where((LncNumb, index) => LncNumb.intCategory == Convert.ToInt32(ddlVehiclCat.SelectedValue) && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));

                                    if (listveh.Any(c => c.intCategory == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.vchBusName == txtbusName.Text && c.intPriceId != Convert.ToInt32(hdnPriceId.Value)))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                                    }



                                    else
                                    {
                                        listveh.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objVeh.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listveh.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objVeh);
                                        //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                        ClearPrice();
                                        btnAddMoreVehicle.Text = "Add More";
                                    }



                                }

                            }
                        }
                        ViewState["CurrentListPrice"] = listveh;
                        grdVehicle.DataSource = listveh;
                        grdVehicle.DataBind();
                        rowIndex = -1;
                        if (grdVehicle.Rows.Count > 0 && btnAddMoreVehicle.Text != "Update")
                        {
                            //btnSubmit.Enabled = true;
                            btnAddMoreVehicle.Text = "Add More";
                            grdVehicle.Focus();
                        }
                        //else
                        //{
                        //    // btnSubmit.Enabled = false;
                        //    btnAddMoreVehicle.Text = "Add";
                        //    grdVehicle.Focus();
                        //}
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Vehicle Price details.", true);
                    }
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
                }
            }
            catch { listveh = null; objVeh = null; }
            finally { listveh = null; objVeh = null; }
        }

        protected string ValidateSite()
        {
            try
            {
                if (txtloc.Text == "")
                {
                    return txtloc.ClientID + ";Please enter Location !";
                }
                else
                {


                    if (txtloc.Text[0] == '!' || txtloc.Text[0] == '@' || txtloc.Text[0] == '#' || txtloc.Text[0] == '$' || txtloc.Text[0] == '%' || txtloc.Text[0] == '^' || txtloc.Text[0] == '&' ||
                    txtloc.Text[0] == '*' || txtloc.Text[0] == '(' || txtloc.Text[0] == ')' || txtloc.Text[0] == '-' || txtloc.Text[0] == '_' || txtloc.Text[0] == '+' || txtloc.Text[0] == '=' ||
                    txtloc.Text[0] == '{' || txtloc.Text[0] == '}' || txtloc.Text[0] == '[' || txtloc.Text[0] == ']' || txtloc.Text[0] == '|' || txtloc.Text[0] == ';' || txtloc.Text[0] == ':' ||
                    txtloc.Text[0] == '<' || txtloc.Text[0] == '>' || txtloc.Text[0] == '?' || txtloc.Text[0] == ',' || txtloc.Text[0] == '.' || txtloc.Text[0] == '/' || txtloc.Text[0] == '\\' ||
                    txtloc.Text[0] == '~' || txtloc.Text[0] == '`' || txtloc.Text[0] == '\'' || txtloc.Text[0] == '\"')
                    {

                        return txtloc.ClientID + ";Cannot allow special characters in 1st place of Location !";

                    }
                    if (chararry.Any(c => txtloc.Text.Contains(c)))
                    {
                        return txtloc.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Location !";


                    }

                }
                if (txtPlace.Text == string.Empty)
                {
                    return txtPlace.ClientID + ";Please enter Destinations  !";
                }
                //else
                //{
                //    if (txtPlace.Text[0] == '!' || txtPlace.Text[0] == '@' || txtPlace.Text[0] == '#' || txtPlace.Text[0] == '$' || txtPlace.Text[0] == '%' || txtPlace.Text[0] == '^' || txtPlace.Text[0] == '&' ||
                //    txtPlace.Text[0] == '*' || txtPlace.Text[0] == '(' || txtPlace.Text[0] == ')' || txtPlace.Text[0] == '-' || txtPlace.Text[0] == '_' || txtPlace.Text[0] == '+' || txtPlace.Text[0] == '=' ||
                //    txtPlace.Text[0] == '{' || txtPlace.Text[0] == '}' || txtPlace.Text[0] == '[' || txtPlace.Text[0] == ']' || txtPlace.Text[0] == '|' || txtPlace.Text[0] == ';' || txtPlace.Text[0] == ':' ||
                //    txtPlace.Text[0] == '<' || txtPlace.Text[0] == '>' || txtPlace.Text[0] == '?' || txtPlace.Text[0] == ',' || txtPlace.Text[0] == '.' || txtPlace.Text[0] == '/' || txtPlace.Text[0] == '\\' ||
                //    txtPlace.Text[0] == '~' || txtPlace.Text[0] == '`' || txtPlace.Text[0] == '\'' || txtPlace.Text[0] == '\"')
                //    {

                //        return txtPlace.ClientID + ";Cannot allow special characters in 1st place of Place !";

                //    }
                //    if (chararry.Any(c => txtPlace.Text.Contains(c)))
                //    {
                //        return txtPlace.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Place !";


                //    }

                //}
                return "1";
            }
            catch { return txtloc.ClientID + ";Sorry ! You can not add Site Seen details !"; }
        }
        protected void ClearSite()
        {
            try
            {
                txtloc.Text = "";
                txtPlace.Text = string.Empty;
                hdnSiteImg.Value = string.Empty;
                hdnSiteImgPath.Value = string.Empty;
            }
            catch { }
            finally { }

        }
        private void SetInitialRowSite()
        {
            listSite = new List<SiteSeeing>();
            try
            {
                ViewState["CurrentListSite"] = listSite;
                grdSite.DataSource = listSite;
                grdSite.DataBind();


                if (grdSite.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddmoreSite.Text = "Add More";
                    grdSite.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddmoreSite.Text = "Add";
                    grdSite.Focus();
                }

            }
            catch { }
            finally { listSite = null; }
        }
        private void AddSite()
        {
            List<SiteSeeing> listSite = new List<SiteSeeing>();
            objSite = new SiteSeeing();
            try
            {
                if ((strRetval = ValidateSite()) == "1")
                {
                    if (ViewState["CurrentListSite"] != null)
                    {
                        listSite = (List<SiteSeeing>)ViewState["CurrentListSite"];
                        objSite.intSiteId = Convert.ToInt32(hdnSite1.Value);
                        objSite.intTourPackageId = Convert.ToInt32(hdnId.Value);
                       
                        objSite.vchLocation = txtloc.Text;
                        objSite.vchPlace = txtPlace.Text;
                        objSite.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objSite.SlNo = listSite.Count + 1;

                        if (fupSiteSeen.HasFile)
                        {
                            using (CommonBLClient proxy = new CommonBLClient())
                            {
                                MaxID = proxy.GetMaxUploadId("A").ToString();
                            }
                            var FileExtension = System.IO.Path.GetExtension(fupSiteSeen.PostedFile.FileName);

                            string NewFileName = MaxID + Convert.ToString(FileExtension);
                            ViewState["PicSiteName"] = NewFileName;
                            objSite.varSiteImageNM = NewFileName;
                            objSite.varSiteImagePath = "~/Files/TourPackage/" + NewFileName;
                            //~/Files/TourPackage/20008.jpg.jpg
                            //image crop and save in folder
                            ImageCrop(fupSiteSeen, Server.MapPath("~/Files/TourPackage/"), ViewState["PicSiteName"].ToString(), System.IO.Path.GetExtension(fupSiteSeen.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));

                        }
                        else
                        {
                            objSite.varSiteImageNM = hdnSiteImg.Value;
                            objSite.varSiteImagePath = hdnSiteImgPath.Value;
                        }

                        if (btnAddmoreSite.Text == "Add More" || btnAddmoreSite.Text == "Add")
                        {
                            if (listSite.Any(c => c.vchLocation == txtloc.Text && c.vchPlace == txtPlace.Text))
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtloc.ClientID + "').focus();alert('Duplicate Site seen Detail is not allowed !');$('#" + txtloc.ClientID + "').scrollView();", true);
                                return;
                            }
                            else
                            {
                                listSite.Add(objSite);
                                ClearSite();
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listSite = (List<SiteSeeing>)ViewState["CurrentListSite"];

                                //if (listItem.Any(c => c.LocationNm == txtloc.Text && c.Place == txtPlace.Text))
                                //{
                                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtloc.ClientID + "').focus();alert('Duplicate Site seen Detail is not allowed !');$('#" + txtloc.ClientID + "').scrollView();", true);
                                //}
                                //else
                                //{
                                //    listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                //    listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objTourPkg);
                                //    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                //    ClearSite();
                                //    btnAddmoreSite.Text = "Add More";

                                //}




                                if (hdnSite1.Value == "0")
                                {



                                    if (listSite.Any(c => c.vchLocation == txtloc.Text && c.vchPlace == txtPlace.Text && c.SlNo != rowIndex))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtloc.ClientID + "').focus();alert('Duplicate Site seen Detail is not allowed !');$('#" + txtloc.ClientID + "').scrollView();", true);
                                        return;
                                    }



                                    else
                                    {
                                        listSite.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objSite.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listSite.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objSite);

                                        ClearSite();
                                        btnAddmoreSite.Text = "Add More";
                                    }


                                }



                                else
                                {



                                    if (listSite.Any(c => c.vchLocation == txtloc.Text && c.vchPlace == txtPlace.Text && c.intSiteId != Convert.ToInt32(hdnSite1.Value)))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtloc.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + txtloc.ClientID + "').scrollView();", true);
                                        return;
                                    }



                                    else
                                    {
                                        listSite.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objSite.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listSite.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objSite);
                                        //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                        ClearSite();
                                        btnAddmoreSite.Text = "Add More";
                                    }



                                }




                            }
                        }
                        ViewState["CurrentListSite"] = listSite;
                        grdSite.DataSource = listSite;
                        grdSite.DataBind();
                        rowIndex = -1;
                        if (grdSite.Rows.Count > 0 && btnAddmoreSite.Text != "Update")
                        {
                            //btnSubmit.Enabled = true;
                            btnAddmoreSite.Text = "Add More";
                            grdSite.Focus();
                        }

                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Site seen details.", true);
                    }
                   
                    
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
                }
            }
            catch { listSite = null; objSite = null; }
            finally { listSite = null; objSite = null; }
        }

        private void AddPackage()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;

            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (ViewState["CurrentList"] == null || ((List<Accomodation>)ViewState["CurrentList"]).Count == 0)
                    {
                        strRetval = txtsqno.ClientID + ";Please enter Accommodation details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else if (ViewState["CurrentListItinerary"] == null || ((List<Itinerary>)ViewState["CurrentListItinerary"]).Count == 0)
                    {
                        strRetval = txtDay.ClientID + ";Please enter Itinerary details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    //else if (ViewState["CurrentListPrice"] == null || ((List<Vehicle>)ViewState["CurrentListPrice"]).Count == 0)
                    //{
                    //    strRetval = ddlVehiclCat.ClientID + ";Please enter Vehicle Price details !";
                    //    string[] outValues = strRetval.Split(';');
                    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    //    outValues = null;
                    //}
                    else if (ViewState["CurrentListSite"] == null || ((List<SiteSeeing>)ViewState["CurrentListSite"]).Count == 0)
                    {
                        strRetval = txtloc.ClientID + ";Please enter Site Seen details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else
                    {

                        objTourPkg.Action = "A";
                        objTourPkg.TourPackageId =Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                        objTourPkg.PackageName = txtPackageNm.Text;
                        objTourPkg.ValidFrom = txtValidFrom.Text;
                        objTourPkg.ValidTo = txtValidTO.Text;
                        objTourPkg.ContactDetails = txtContactDtls.Text;
                        
                        
                        //if (rbtnYes.Checked == true)
                        //{
                        //    objTourPkg.CouplePackage = 1;
                        //    objTourPkg.intNoofPpl = 2;
                        //}
                        //else
                        //{
                        //    objTourPkg.CouplePackage = 0;
                        //    objTourPkg.intNoofPpl = Convert.ToInt32(txtnoOfpeople.Text);
                        //    objTourPkg.intNoofChild = Convert.ToInt32(txtnoofchild.Text);
                        //}
                       // objTourPkg.FileId =Convert.ToInt32( rdolstExtraPerson.SelectedValue);
                       // objTourPkg.numbaseAmt =txtextraPrice.Text==""?0: Convert.ToDecimal(txtextraPrice.Text);
                        objTourPkg.ShowinWeb = Convert.ToInt32(rbtnShowInWebsite.SelectedValue);
                        if (rbtnShowInWebsite.SelectedValue == "0")
                        {
                            objTourPkg.BookingAvailable = Convert.ToInt32(rbtnBookingAvailable.SelectedValue);
                        }
                        else
                        {
                            objTourPkg.BookingAvailable = 1;
                        }
                        objTourPkg.Inclusions = txtInclusions.Text;
                        objTourPkg.Exclusions = txtExclusions.Text;
                        objTourPkg.Descp = CKEditorDescription.Text.Trim();
                        //objTourPkg.PackageAccomodation = (List<TourPackage>)ViewState["CurrentList"];
                        objTourPkg.Accomodation = (List<Accomodation>)ViewState["CurrentList"];
                        //objTourPkg.PackageAccomodationStr = objTourPkg.PackageAccomodation == null ? "" : objTourPkg.PackageAccomodation.SerializeToXMLString();
                        //objTourPkg.PackageFile = (List<TourPackage>)ViewState["CurrentListFile"];
                        //objTourPkg.PackageItinerary = (List<TourPackage>)ViewState["CurrentListItinerary"];
                        objTourPkg.Itinerary = (List<Itinerary>)ViewState["CurrentListItinerary"];
                        objTourPkg.Vehicle = (List<Vehicle>)ViewState["CurrentListPrice"];
                        //objTourPkg.PackagePrice = (List<TourPackage>)ViewState["CurrentListPrice"];
                        //objTourPkg.PackageSiteSeen = (List<TourPackage>)ViewState["CurrentListSite"];
                        objTourPkg.SiteSeeing = (List<SiteSeeing>)ViewState["CurrentListSite"];
                        objTourPkg.vchMobile = txtmob.Text;
                        objTourPkg.Location = txtPkgdesc.Text;
                        if (txtfoodprice.Text != "")
                        {
                            objTourPkg.numFoodCharge = Convert.ToDecimal(txtfoodprice.Text);
                        }
                        if (txtRecreprice.Text != "")
                        {
                            objTourPkg.numRecreation = Convert.ToDecimal(txtRecreprice.Text);
                        }
                        objTourPkg.varFoodDesc = txtFoodDesc.Text;
                        objTourPkg.varRecreation = txtRecreDesc.Text;
                        using (TourManagementBALClient proxy = new TourManagementBALClient())
                        {
                            RetValue =proxy.AddTourPackage(objTourPkg);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = RetValue.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                        if (rtnVal[0] == "4")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Package Name is exists. Enter another name.');", true);
                            txtPackageNm.Focus();
                            return;
                        }

                        ClearAll();
                        ClearAccommodation();
                        ClearItinerary();
                      
                        SetInitialRow();
                        SetInitialRowItinerary();

                        if (hdnId.Value == "0" )
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='entryTourPackage.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "';", true);
                        }
                        else if(rtnVal[0] == "157")

                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);

                            GetData();
                            FillGridviewAccom();

                            FillGridviewItenry();
                            FillGridviewPrice();
                            FillGridviewSite();
                            ButtonText();
                            txtValidTO.Focus();

                        }

                        
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='updateTourPackage.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PkgNm=" + Request.QueryString["PkgNm"] + "';", true);
                        } 
                        //string[] rtnVal = new string[2];
                        //rtnVal = RetValue.Split('/');
                        //if (rtnVal[0] == "1")
                        //{
                        //    if (ViewState["PicNameAlias"] != null)
                        //    {
                        //        try
                        //        {
                        //            File.Move(Server.MapPath("~/TouristPlace/Images/") + ViewState["PicNameAlias"].ToString(),
                        //                      Server.MapPath("~/TouristPlace/Images/") + rtnVal[1] + "_" + ViewState["PicName"].ToString());

                        //            ViewState["PicNameAlias"] = null;
                        //            ViewState["PicName"] = null;
                        //        }
                        //        catch { }
                        //    }
                        //}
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
                objTourPkg = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch { objTourPkg = null; strRetval = null; }
            finally { objTourPkg = null;  }
        }
        public void GetData()
        {
            objTourPkg.Action = "V";
            objTourPkg.TourPackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetTourPackage(objTourPkg);
            }
            if (listItem.Count > 0)
            {
                foreach (var item in listItem)
                {
                    hdnId.Value = item.TourPackageId.ToString();
                    txtPackageNm.Text = item.PackageName;
                    txtValidFrom.Text = item.ValidFrom;
                    txtValidTO.Text = item.ValidTo;
                    txtContactDtls.Text = item.ContactDetails;
                    //if (item.CouplePackage == 1)
                    //{
                    //    rbtnYes.Checked = true;
                    //    lblnoOf.Visible = false;
                    //    txtnoOfpeople.Visible = false;
                    //    txtnoofchild.Visible = false;
                    //    divNoofPpl.Visible = false;
                    //    divNoofPpl.Focus();
                        
                    //}
                    //else
                    //{
                    //    rbtnNo.Checked = true;
                    //    lblnoOf.Visible = true;
                    //    txtnoOfpeople.Visible = true;
                    //    txtnoofchild.Visible = true;
                    //    txtnoOfpeople.Text = string.Empty;
                    //    divNoofPpl.Visible = true;
                    //    divNoofPpl.Focus();
                    //    txtnoOfpeople.Text = item.intNoofPpl.ToString();
                    //    txtnoofchild.Text = item.intNoofChild.ToString();
            
                    //}
                    //if (item.FileId == 1)
                    //{
                    //    rdolstExtraPerson.SelectedValue = "1";
                    //    divExtraPrice.Visible = true;
                    //    txtextraPrice.Text =item.numbaseAmt.ToString();
                    //}
                    rbtnShowInWebsite.SelectedValue = item.ShowinWeb.ToString();
                    if (rbtnShowInWebsite.SelectedValue == "0")
                    {
                        divBookingAvailable.Visible = true;
                        rbtnBookingAvailable.Visible = true;
                        spanBookingAvailable.Visible = true;
                        rbtnBookingAvailable.SelectedValue = item.BookingAvailable.ToString();
                    }
                    else
                    {
                        divBookingAvailable.Visible = false;
                        rbtnBookingAvailable.Visible = false;
                        spanBookingAvailable.Visible = false;
                    }
                    txtInclusions.Text = item.Inclusions;
                    txtExclusions.Text = item.Exclusions;
                    CKEditorDescription.Text = item.Descp;

                    txtmob.Text = item.vchMob;
                    txtfoodprice.Text = item.numFoodCharge.ToString();
                    txtRecreprice.Text = item.numRecreation.ToString();
                    txtFoodDesc.Text = item.varFoodDesc;
                    txtRecreDesc.Text = item.varRecreation;
                    txtPkgdesc.Text = item.Location;
                   
                }
            }
            
        }
        protected void FillGridviewAccom()
        {
            objTourPkg.Action = "VA";
            objTourPkg.TourPackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listAcc  = proxy.GetAccomodation(objTourPkg);
            }
            grvAccomm.DataSource = listAcc;
            grvAccomm.DataBind();
            ViewState["CurrentList"] = listAcc;

            if (grvAccomm.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddmore.Text = "Add More";
                grvAccomm.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddmore.Text = "Add";
                grvAccomm.Focus();
            }


        }
        protected void FillGridviewPrice()
        {

            objTourPkg.Action = "VP";
            objTourPkg.TourPackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listVeh = proxy.GetVehicle(objTourPkg);
            }
            grdVehicle.DataSource = listVeh;
            grdVehicle.DataBind();
            ViewState["CurrentListPrice"] = listVeh;

            if (grdVehicle.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddMoreVehicle.Text = "Add More";
                grdVehicle.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddMoreVehicle.Text = "Add";
                grdVehicle.Focus();
            }
        }
        Itinerary objiti = new Itinerary();
        protected void FillGridviewItenry()
        {
            objTourPkg.Action = "VI";
            objTourPkg.TourPackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listIti = proxy.GetItinerary(objTourPkg);
            }
            grvItinerary.DataSource = listIti;
            grvItinerary.DataBind();

         
            for (int i = 0;i<listIti.Count() ; i++)
            {
                Itinerary item = listIti[i];
                listIti[i].vchParticulars=HttpUtility.HtmlDecode(item.vchParticulars).ToString();
            }

            ViewState["CurrentListItinerary"] = listIti;


            if (grvItinerary.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddmoreIT.Text = "Add More";
                grvItinerary.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddmoreIT.Text = "Add";
                grvItinerary.Focus();
            }
        }
        protected void FillGridviewSite()
        {
            objTourPkg.Action = "VS";
            objTourPkg.TourPackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listSite = proxy.GetSiteSeeing(objTourPkg);
            }
            grdSite.DataSource = listSite;
            grdSite.DataBind();

            for (int i = 0; i < listSite.Count(); i++)
            {
                SiteSeeing item = listSite[i];
                listSite[i].vchPlace = HttpUtility.HtmlDecode(item.vchPlace).ToString();
            }


            ViewState["CurrentListSite"] = listSite;
            if (grdSite.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddmoreSite.Text = "Add More";
                grdSite.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddmoreSite.Text = "Add";
                grdSite.Focus();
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

        #region Gridview Events
        protected void grvAccomm_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            listAcc = new List<Accomodation>();
            try
            {
                 //ClearAccommodation();
                if (ViewState["CurrentList"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                     // listItem = (List<TourPackage>)ViewState["CurrentList"];
                    txtsqno.Text = grvAccomm.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
                    ddlHotelName.SelectedValue = ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnH"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnH"))).Value.ToString();
                    ddlHotelName_SelectedIndexChanged(new object { }, new EventArgs { });
                    txtNoNights.Text = grvAccomm.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                    txtNoDays.Text = grvAccomm.Rows[e.RowIndex].Cells[5].Text.Trim().ToString();
                    hdnAcc1.Value = ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
                    ddlRoomType.SelectedValue = ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnR"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnR"))).Value.ToString();
                    txtroomPrice.Text = grvAccomm.Rows[e.RowIndex].Cells[6].Text.Trim().ToString();
                    txtExtPaxPrice.Text = grvAccomm.Rows[e.RowIndex].Cells[7].Text.Trim().ToString();
                    hdnAccImgNm.Value = ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdcAccImg"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdcAccImg"))).Value.ToString();
                    hdnAccImgNmPath.Value = ((System.Web.UI.WebControls.Image)(grvAccomm.Rows[e.RowIndex].FindControl("ImAccomimg"))).ImageUrl.ToString() == "0" ? "0" : ((System.Web.UI.WebControls.Image)(grvAccomm.Rows[e.RowIndex].FindControl("ImAccomimg"))).ImageUrl.ToString();
                    txtDesc.Text = grvAccomm.Rows[e.RowIndex].Cells[9].Text.Trim().ToString();
                    btnAddmore.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { listAcc = null; }
            finally { listAcc = null; }
        }
        protected void grvAccomm_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentList"] != null)
            {
                ClearAccommodation();
                listAcc = new List<Accomodation>();
                try
                {
                    listAcc = (List<Accomodation>)ViewState["CurrentList"];
                    listAcc.RemoveAt(e.RowIndex);
                    ViewState["CurrentList"] = listAcc;
                    grvAccomm.DataSource = listAcc;
                    grvAccomm.DataBind();
                    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";


                    if (grvAccomm.Rows.Count > 0)
                    {
                        //btnSubmit.Enabled = true;
                        btnAddmore.Text = "Add More";
                        grvAccomm.Focus();
                    }
                    else
                    {
                        // btnSubmit.Enabled = false;
                        btnAddmore.Text = "Add";
                        grvAccomm.Focus();
                    }


                }
                catch { listAcc = null; }
                finally { listAcc = null; }
            }
        }

        protected void grvItinerary_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            listIti = new List<Itinerary>();
            try
            {
                ClearItinerary();
                if (ViewState["CurrentListItinerary"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    listIti = (List<Itinerary>)ViewState["CurrentListItinerary"];
                    rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                    txtDay.Text = grvItinerary.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
                    //txtOrigin.Text = grvItinerary.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    //txtDepTime.Text = grvItinerary.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                    //txtDestination.Text = grvItinerary.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                    //txtArvTime.Text = grvItinerary.Rows[e.RowIndex].Cells[5].Text.Trim().ToString();
                    txtParticulars.Text = ((Literal)(grvItinerary.Rows[e.RowIndex].FindControl("Litparticular"))).Text.ToString();//grvItinerary.Rows[e.RowIndex].Cells[6].Text.Trim().ToString();
                    hdnItineImg.Value = ((HiddenField)grvItinerary.Rows[e.RowIndex].FindControl("hdnItineImg")).Value;
                    hdnItineImgPath.Value = ((System.Web.UI.WebControls.Image)grvItinerary.Rows[e.RowIndex].FindControl("ImItineimg")).ImageUrl;
                    hdnIterationId.Value = ((HiddenField)(grvItinerary.Rows[e.RowIndex].FindControl("hdnItr"))).Value;
                   
                    btnAddmoreIT.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { listIti = null; }
            finally { listIti = null; }
        }
        protected void grvItinerary_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentListItinerary"] != null)
            {
                ClearItinerary();
                listIti = new List<Itinerary>();
                try
                {
                    listIti = (List<Itinerary>)ViewState["CurrentListItinerary"];
                    listIti.RemoveAt(e.RowIndex);
                    ViewState["CurrentListItinerary"] = listIti;
                    grvItinerary.DataSource = listIti;
                    grvItinerary.DataBind();
                    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                    if (grvItinerary.Rows.Count > 0)
                    {
                        //btnSubmit.Enabled = true;
                        btnAddmoreIT.Text = "Add More";
                        grvItinerary.Focus();
                    }
                    else
                    {
                        // btnSubmit.Enabled = false;
                        btnAddmoreIT.Text = "Add";
                        grvItinerary.Focus();
                    }

                }
                catch { listIti = null; }
                finally { listIti = null; }
            }
        }

      
       

        protected void grdVehicle_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            listVeh = new List<Vehicle>();
            try
            {
                //ClearPrice();
                if (ViewState["CurrentListPrice"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                    listVeh = (List<Vehicle>)ViewState["CurrentListPrice"];
                    ddlVehiclCat.SelectedValue = ((HiddenField)(grdVehicle.Rows[e.RowIndex].FindControl("hdnV"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdVehicle.Rows[e.RowIndex].FindControl("hdnV"))).Value.ToString();
                    txtPrice.Text = grdVehicle.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                   
                    hdnPriceId.Value =((HiddenField) grdVehicle.Rows[e.RowIndex].FindControl("hdnPrice")).Value;
                    txtTotSeat.Text = grdVehicle.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                    if (ddlVehiclCat.SelectedValue == "38" || ddlVehiclCat.SelectedItem.Text.Contains("Bus"))
                    {
                        thSeatNo.Visible = true;
                        trSeatNo.Visible = true;
                        thbus.Visible = true;
                        Tdbusname.Visible = true;
                        txtSeatNo.Text = grdVehicle.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                        txtbusName.Text = grdVehicle.Rows[e.RowIndex].Cells[5].Text.Trim().ToString();
                        
                    }
                    else
                    {
                        thSeatNo.Visible = false;
                        trSeatNo.Visible = false;
                        thbus.Visible = false;
                        Tdbusname.Visible = false;
                    }

                    btnAddMoreVehicle.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { listVeh = null; }
            finally { listVeh = null; }
        }
        protected void grdVehicle_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentListPrice"] != null)
            {
                ClearPrice();
                listVeh = new List<Vehicle>();
                try
                {
                    listVeh = (List<Vehicle>)ViewState["CurrentListPrice"];
                    listVeh.RemoveAt(e.RowIndex);
                    ViewState["CurrentListPrice"] = listVeh;
                    grdVehicle.DataSource = listVeh;
                    grdVehicle.DataBind();

                    if (grdVehicle.Rows.Count > 0)
                    {
                        //btnSubmit.Enabled = true;
                        btnAddMoreVehicle.Text = "Add More";
                        grdVehicle.Focus();
                    }
                    else
                    {
                        // btnSubmit.Enabled = false;
                        btnAddMoreVehicle.Text = "Add";
                        grdVehicle.Focus();
                    }
                    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                }
                catch { listVeh = null; }
                finally { listVeh = null; }
            }
        }

        protected void grdSite_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                if (ViewState["CurrentListSite"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                    listSite = (List<SiteSeeing>)ViewState["CurrentListSite"];
                    txtloc.Text = grdSite.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
                    hdnSite1.Value = ((HiddenField)(grdSite.Rows[e.RowIndex].FindControl("hdnSite"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdSite.Rows[e.RowIndex].FindControl("hdnSite"))).Value.ToString();
                    //txtPlace.Text = grdSite.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    txtPlace.Text = ((Literal)(grdSite.Rows[e.RowIndex].FindControl("litPlace"))).Text.ToString();
                    hdnSiteImg.Value = ((HiddenField)(grdSite.Rows[e.RowIndex].FindControl("hdnSiteImg"))).Value.ToString();
                    hdnSiteImgPath.Value = ((System.Web.UI.WebControls.Image)(grdSite.Rows[e.RowIndex].FindControl("imSiteimg"))).ImageUrl.ToString();
                    btnAddmoreSite.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { listSite = null; }
            finally { listSite = null; }
        }
        protected void grdSite_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentListSite"] != null)
            {
                ClearSite();
                listSite = new List<SiteSeeing>();
                try
                {
                    listSite = (List<SiteSeeing>)ViewState["CurrentListSite"];
                    string completePath = Server.MapPath("~/Files/TourPackage/") + listSite[e.RowIndex].varSiteImageNM;
                    if (System.IO.File.Exists(completePath))
                    {

                        System.IO.File.Delete(completePath);

                    }
                    listSite.RemoveAt(e.RowIndex);
                    ViewState["CurrentListSite"] = listSite;
                    grdSite.DataSource = listSite;
                    grdSite.DataBind();
                    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";


                    if (grdSite.Rows.Count > 0)
                    {
                        //btnSubmit.Enabled = true;
                        btnAddmoreSite.Text = "Add More";
                        grdSite.Focus();
                    }
                    else
                    {
                        // btnSubmit.Enabled = false;
                        btnAddmoreSite.Text = "Add";
                        grdSite.Focus();
                    }
                }
                catch { listSite = null; }
                finally { listSite = null; }
            }
        }
        #endregion

        #region Button click
        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            try
            {
                AddAccommodation();
               
                
            }
            catch { }
            finally { }
        }

        protected void btnAddmoreIT_Click(object sender, EventArgs e)
        {
            try
            {
                AddItinerary();
                
            }
            catch { }
            finally { }
        }

       
        protected void btnAddMoreVehicle_Click(object sender, EventArgs e)
        {
            try
            {
                AddPrice();

            }
            catch { }
            finally { }
        }
        protected void btnAddmoreSite_Click(object sender, EventArgs e)
        {
            try
            {
                AddSite();
               
            }
            catch { }
            finally { }
        }
        public void SetInputFocus()
        {
            DropDownList tbox = this.FindControl("ddlHotelName") as DropDownList;
            if (tbox != null)
            {
                ScriptManager.GetCurrent(this.Page).SetFocus(tbox);
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddPackage();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            
            if (hdnId.Value == "0")
            {
                try
                {
                    ClearAll();
                    ClearAccommodation();
                    ClearItinerary();
                   
                    SetInitialRow();
                    SetInitialRowItinerary();
                   
                    SetInitialRowPrice();
                    SetInitialRowSite();
                    ButtonText(); 

                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='updateTourPackage.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PkgNm=" + Request.QueryString["PkgNm"] + "'</script>", false);
            }
        }
        #endregion



        protected void ddlHotelName_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillRoomType();
        }
        protected void txtNoNights_TextChanged(object sender, EventArgs e)
        {
            if (txtNoNights.Text == "0")
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('No.Of Night shouldnot be " + txtNoNights.Text + "');", true);
                txtNoNights.Focus();
                return ;
               
            }
        }
        //protected void rbtnNo_CheckedChanged(object sender, EventArgs e)
        //{

        //    lblnoOf.Visible = true;
        //    txtnoOfpeople.Visible = true;
        //    txtnoOfpeople.Text   = string.Empty;
        //    txtnoofchild.Visible = true;
        //    txtnoofchild.Text = string.Empty;
        //    divNoofPpl.Visible = true;
        //    divNoofPpl.Focus();
            
        //}
        //protected void rbtnYes_CheckedChanged(object sender, EventArgs e)
        //{
        //    lblnoOf.Visible = false;
        //    txtnoOfpeople.Visible = false;
        //    txtnoOfpeople.Text = "2";
        //    divNoofPpl.Visible = false;
        //    divNoofPpl.Focus();
        //}

       
        protected void btnVehicleAMcncle_Click1(object sender, EventArgs e)
        {
            ddlVehiclCat.SelectedValue = "0";
            txtPrice.Text = string.Empty;
            txtTotSeat.Text = string.Empty;
            txtSeatNo.Text = string.Empty;
            txtbusName.Text = string.Empty;
            if (grdVehicle.Rows.Count > 0)
            {
                btnAddMoreVehicle.Text = "Add More";
            }
            else
            {

                btnAddMoreVehicle.Text = "Add";

            }

           


        }
        protected void btnITAMcncle_Click(object sender, EventArgs e)
        {
            txtDay.Text = string.Empty;
            txtOrigin.Text = string.Empty;
            txtDepTime.Text = string.Empty;
            txtDestination.Text = string.Empty;
            txtArvTime.Text = string.Empty;
            txtParticulars.Text = string.Empty;
            hdnItineImg.Value=string.Empty;
            hdnItineImgPath.Value=string.Empty;
           
            if (grvItinerary.Rows.Count > 0)
            {
                btnAddmoreIT.Text = "Add More";
            }
            else
            {

                btnAddmoreIT.Text = "Add";

            }


           
        }
        
        protected void btnAccomoAddmoreCncle_Click(object sender, EventArgs e)
        {
            txtsqno.Text = string.Empty;
            ddlHotelName.SelectedValue = "0";
            ddlRoomType.SelectedValue = "0";
            txtNoNights.Text = string.Empty;
            txtNoDays.Text = string.Empty;
            txtroomPrice.Text = string.Empty;
            txtExtPaxPrice.Text = string.Empty;
            txtDesc.Text = string.Empty;
            hdnAccImgNm.Value=string.Empty;
            hdnAccImgNmPath.Value=string.Empty;

            if (grvAccomm.Rows.Count > 0)
            {
                btnAddmore.Text = "Add More";
            }
            else
            {

                btnAddmore.Text = "Add";

            }
         
        }
        protected void btnSiteAddMoreCncl_Click(object sender, EventArgs e)
        {
            txtloc.Text = string.Empty;
            txtPlace.Text = string.Empty;
            hdnSiteImg.Value=string.Empty;
            hdnSiteImgPath.Value=string.Empty;
            if (grdSite.Rows.Count > 0)
            {
                btnAddmoreSite.Text = "Add More";
            }
            else
            {

                btnAddmoreSite.Text = "Add";

            }
        }
        protected void rbtnShowInWebsite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbtnShowInWebsite.SelectedValue == "0")
            {
                divBookingAvailable.Visible = true;
                rbtnBookingAvailable.Visible = true;
                spanBookingAvailable.Visible = true;
            }
            else
            {
                divBookingAvailable.Visible = false;
                rbtnBookingAvailable.Visible = false;
                spanBookingAvailable.Visible = false;
            }
        }
        protected void rdolstExtraPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (rdolstExtraPerson.SelectedValue == "1")
            //{
            //    divExtraPrice.Visible = true;
            //}
            //else
            //{
            //    divExtraPrice.Visible = false;
            //}
        }
        protected void ddlVehiclCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlVehiclCat.SelectedValue == "38" || ddlVehiclCat.SelectedItem.Text.Contains("Bus"))
            {
                trSeatNo.Visible = true;
                thSeatNo.Visible = true;
                thbus.Visible = true;
                Tdbusname.Visible = true;

            }
            else
            {
                trSeatNo.Visible = false;
                thSeatNo.Visible = false;
                thbus.Visible = false;
                Tdbusname.Visible = false;
                txtSeatNo.Text = string.Empty;
                txtbusName.Text = string.Empty;
            }

        }

        protected void grvItinerary_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)

            {
                System.Web.UI.HtmlControls.HtmlContainerControl dvparticular = (System.Web.UI.HtmlControls.HtmlContainerControl)e.Row.FindControl("dvparticular");
                Literal Litparticular = (Literal)e.Row.FindControl("Litparticular");
                dvparticular.InnerHtml = HttpUtility.HtmlDecode(Litparticular.Text).ToString();
            }
        }
        protected void grdSite_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //System.Web.UI.HtmlControls.HtmlContainerControl dvPlace = (System.Web.UI.HtmlControls.HtmlContainerControl)e.Row.FindControl("dvPlace");
                Literal litPlace = (Literal)e.Row.FindControl("litPlace");
                litPlace.Text = HttpUtility.HtmlDecode(litPlace.Text).ToString();
               // dvPlace.InnerHtml = HttpUtility.HtmlDecode(litPlace.Text).ToString();
            }
        }
}
