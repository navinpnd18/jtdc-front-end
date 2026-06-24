#region Page Info
//**********************************************************************************************
// File Name             : addVehicleDetails.aspx.cs
// Description           : This page add Vehicle Details
// Created by            :  Swasti Shashwati Jena
// Created on            :  19/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleDtails
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.IO;

using CommonService;


    public partial class addVehicleDetails : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        string message = string.Empty;
        string strRetval = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = ddlCategory.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                FillCategory();
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    ButtonText();
                }
            }
        }
        #endregion
        #region Member Function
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
        private void ClearAll()
        {
            ddlCategory.SelectedValue = "0";
            ddlSubCat.SelectedValue = "0";
            txtModel.Text = string.Empty;
            ddlVehiclType.SelectedValue = "0";
            txtAccmo.Text = string.Empty;
            ddlFuleType.SelectedValue = "0";
            txtDesc.Text = string.Empty;

        }
        protected void FillCategory()
        {

            try
            {

                objMangeVehicle.Action = "FC";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjCat = proxy.GetCategory(objMangeVehicle);
                }
                ddlCategory.DataSource = ObjCat;
                ddlCategory.DataValueField = "CategoryId";
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected string ValidateFileUpload()
        {


            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(FleUpLdVertualTour.FileName);

            fileExtension = fileExtension.ToLower();

            string[] acceptedFileTypes = { ".jpg", ".png", ".jpeg" };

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
                return "Invalid format. Please choose jpg,jpeg,png file format!!!";
            }


        }

        protected string UploadFileSize()
        { //check file size
            if (FleUpLdVertualTour.FileContent.Length > 15728640)
            {
                return "File size exceeds 15MB";
            }
            else
            {
                return "PASS";
            }
        }
        protected string ValidateAll()
        {
            try
            {
                if (ddlCategory.SelectedValue == "0")
                {
                    return ddlCategory.ClientID + ";Please select Category Name !";
                }
                if (ddlSubCat.SelectedValue == "0")
                {
                    return ddlSubCat.ClientID + ";Please select Sub-Category Name !";
                }
                if (txtModel.Text == string.Empty)
                {
                    return txtModel.ClientID + ";Please enter Model Name !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtModel, "Model Name") != "PASS")
                    {
                        return txtModel.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtModel, "Model Name");
                    }

                }
                if (ddlVehiclType.SelectedValue == "0")
                {
                    return ddlVehiclType.ClientID + ";Please select Vehicle Type !";
                }
                if (txtAccmo.Text == string.Empty)
                {
                    return txtAccmo.ClientID + ";Please enter Seating Capacity !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtAccmo, "Seating Capacity") != "PASS")
                    {
                        return txtAccmo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtAccmo, "Seating Capacity");
                    }

                }
               
                if (ddlFuleType.SelectedValue == "0")
                {
                    return ddlFuleType.ClientID + ";Please select Fule Type !";
                }

                if (hdnImage.Value == "0")
                {
                    if (!FleUpLdVertualTour.HasFile)
                    {
                        return FleUpLdVertualTour.ClientID + ";Please Upload a File !";
                    }
                }
                if (FleUpLdVertualTour.HasFile)
                {
                    if (ValidateFileUpload() != "PASS")
                    {

                        return FleUpLdVertualTour.ClientID + ";" + ValidateFileUpload();
                    }
                    if (UploadFileSize() != "PASS")
                    {

                        return FleUpLdVertualTour.ClientID + ";" + UploadFileSize();
                    }

                }
                if (txtDesc.Text == string.Empty)
                {
                    return txtDesc.ClientID + ";Please enter Description !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtDesc, "Description") != "PASS")
                    {
                        return txtDesc.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDesc, "Description");
                    }

                }


                return "1";
            }
            catch { return ddlCategory.ClientID + ";Sorry ! You can not add Vehicle details !"; }
        }
        protected void FillSubCategory()
        {

            try
            {

                objMangeVehicle.Action = "FS";
                objMangeVehicle.CategoryId = Convert.ToInt32(ddlCategory.SelectedValue);
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjCat = proxy.GetSubCategory(objMangeVehicle);
                }
                ddlSubCat.DataSource = ObjCat;
                ddlSubCat.DataValueField = "SubCategoryId";
                ddlSubCat.DataTextField = "SubCategoryName";
                ddlSubCat.DataBind();
                ddlSubCat.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private void AddVehicleDtails()
        {
            string MaxID = string.Empty;
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (Request.QueryString["CId"] == null)
                    {
                        objMangeVehicle.Action = "A";
                        objMangeVehicle.VehicleDtlId = 0;
                    }
                    else
                    {
                        objMangeVehicle.Action = "U";
                        objMangeVehicle.VehicleDtlId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                    }

                    objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objMangeVehicle.CategoryId = Convert.ToInt32(ddlCategory.SelectedValue);
                    objMangeVehicle.SubCategoryId = Convert.ToInt32(ddlSubCat.SelectedValue);
                    objMangeVehicle.ModelNo = txtModel.Text.Trim();
                    objMangeVehicle.VehicleType = Convert.ToInt32(ddlVehiclType.SelectedValue);
                    objMangeVehicle.NoOfSeats = txtAccmo.Text;
                    objMangeVehicle.FuleType =Convert.ToInt32(ddlFuleType.SelectedValue);
                    objMangeVehicle.DESC = txtDesc.Text;
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    if (FleUpLdVertualTour.HasFile)
                    {
                        string a = FleUpLdVertualTour.PostedFile.FileName;
                        var FileExtension = System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName);

                        string NewFileName = MaxID + Convert.ToString(FileExtension);
                        ViewState["PicName"] = NewFileName;
                       
                    }
                    objMangeVehicle.Photo = ViewState["PicName"].ToString();
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.AddVehicleDetails(objMangeVehicle);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TransportManagement/" + ViewState["PicName"].ToString()));
                    if (hdnId.Value == "0")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addVehicleDetails.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "&SubCatId=" +Server.UrlDecode( Request.QueryString["SubCatId"]) + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewVehicleDetails.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "&SubCatId=" +Server.UrlDecode( Request.QueryString["SubCatId"]) + "';", true);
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

            catch { objMangeVehicle = null; strRetval = null; }
            finally { objMangeVehicle = null; }
        }
        public void GetData()   
        {
            objMangeVehicle.Action = "V";
            objMangeVehicle.VehicleDtlId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["CId"].ToString()));
            objMangeVehicle.PageNo = 0;
            objMangeVehicle.PageSize = 0;
            List<ManageVehicle> list = new List<ManageVehicle>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetVehicleDetails(objMangeVehicle);
            }

            foreach (var item in list)
            {
                hdnId.Value = item.VehicleDtlId.ToString();
                ddlCategory.SelectedValue = item.CategoryId.ToString();
                FillSubCategory();
                ddlSubCat.SelectedValue = item.SubCategoryId.ToString();
                txtModel.Text = item.ModelNo;
                ddlVehiclType.SelectedValue = item.VehicleType.ToString();
                txtAccmo.Text = item.NoOfSeats;
                ddlFuleType.SelectedValue = item.FuleType.ToString();
                txtDesc.Text = item.DESC;
                if (item.Photo != null)
                {
                    hdnImage.Value = item.Photo.ToString();
                    imgUpload.ImageUrl = "~/Files/TransportManagement/" + item.Photo.ToString();
                }
                ViewState["PicName"] = hdnImage.Value;
            }
        }
        #endregion

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillSubCategory();
        }
        #region Button Click event
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddVehicleDtails();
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='viewVehicleDetails.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "&SubCatId=" +Server.UrlDecode( Request.QueryString["SubCatId"]) + "'</script>", false);
            }
        }
        #endregion
    }
