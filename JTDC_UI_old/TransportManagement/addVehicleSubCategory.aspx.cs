#region Page Info
//**********************************************************************************************
// File Name             : addVehicleSubCategory.aspx.cs
// Description           : This page add SubCategory
// Created by            :  Swasti Shashwati Jena
// Created on            :  07/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_TM_SubCategory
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



public partial class addVehicleSubCategory : System.Web.UI.Page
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
            this.Form.DefaultFocus = ddlVecleCategory.ClientID;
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

    public  string RemoveWhitespace(string input)
    {
        return new string(input.ToCharArray()
            .Where(c => !Char.IsWhiteSpace(c))
            .ToArray());
    }
    private void AddSubCategory()
    {

        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {
                if (Request.QueryString["CId"] == null)
                {
                    objMangeVehicle.Action = "A";
                    objMangeVehicle.SubCategoryId = 0;
                }
                else
                {
                    objMangeVehicle.Action = "U";
                    objMangeVehicle.SubCategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                }

                objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objMangeVehicle.CategoryId = Convert.ToInt32(ddlVecleCategory.SelectedValue);
                objMangeVehicle.SubCategoryName = txtSubCat.Text.Trim();
                objMangeVehicle.SubCategoryDesc = txtDesc.Text.Trim();

                if (FleUpLdVertualTour.HasFile)
                {
                    string a = FleUpLdVertualTour.PostedFile.FileName;
                    var FileExtension = System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName);

                    string NewFileName = RemoveWhitespace(txtSubCat.Text) + Convert.ToString(FileExtension);
                    ViewState["PicName"] = NewFileName;
                    objMangeVehicle.Photo = ViewState["PicName"].ToString();
                    
                }
                else
                {
                    ViewState["PicName"] = hdnImage.Value;
                    objMangeVehicle.Photo = ViewState["PicName"].ToString();
                }
               
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    strRetval = proxy.AddSubCategory(objMangeVehicle);
                }
                string[] rtnVal = new string[2];
                rtnVal = strRetval.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                //FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TransportManagement/" + ViewState["PicName"].ToString()));
                if (rtnVal[0] == "263")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                    txtSubCat.Focus();
                    return;
                }

                if (hdnId.Value == "0")
                {



                    if (rtnVal[0] == "1")
                    {

                        try
                        {

                            FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TransportManagement/" + ViewState["PicName"].ToString()));

                        }
                        catch (FaultException ex)
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);

                        }
                    }

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addVehicleSubCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "&SubCatId=" +Server.UrlDecode( Request.QueryString["SubCatId"]) + "';", true);
                }
                else
                {

                    if (hdnImage.Value != ViewState["PicName"].ToString())
                    {
                        System.IO.File.Delete(Server.MapPath("~/Files/TransportManagement/" + hdnImage.Value));

                        FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TransportManagement/" + ViewState["PicName"].ToString()));

                    }
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVehicleSubCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "&SubCatId=" +Server.UrlDecode( Request.QueryString["SubCatId"]) + "';", true);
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
    private void ClearAll()
    {
        ddlVecleCategory.SelectedValue = "0";
        txtSubCat.Text = string.Empty;
        txtDesc.Text = string.Empty;
    }
    public void GetData()
    {
        objMangeVehicle.Action = "E";
        objMangeVehicle.SubCategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetSubCategory(objMangeVehicle);
        }

        foreach (var item in list)
        {
            hdnId.Value = item.SubCategoryId.ToString();
            ddlVecleCategory.SelectedValue = item.CategoryId.ToString();
            txtSubCat.Text = item.SubCategoryName.Trim();
            txtDesc.Text = item.SubCategoryDesc.Trim();
            if (item.Photo != null)
            {
                hdnImage.Value = item.Photo.ToString();
                imgUpload.ImageUrl = "~/Files/TransportManagement/" + item.Photo.ToString();
            }
            ViewState["PicName"] = hdnImage.Value;
        }
    }
    protected string ValidateAll()
    {
        try
        {
            if (ddlVecleCategory.SelectedValue == "0")
            {
                return ddlVecleCategory.ClientID + ";Please select Category Name !";
            }
            if (txtSubCat.Text == string.Empty)
            {
                return txtSubCat.ClientID + ";Please enter Sub-Category Name !";
            }

            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtSubCat, "Sub-Category Name") != "PASS")
                {
                    return txtSubCat.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtSubCat, "Sub-Category Name");
                }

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
                  
                    return FleUpLdVertualTour.ClientID +";"+ ValidateFileUpload();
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
        catch { return ddlVecleCategory.ClientID + ";Sorry ! You can not add Sub-Category details !"; }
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
            return "Invalid format. Please choose jpg,png,jpeg file format!!!";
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
    protected void FillCategory()
    {

        try
        {

            objMangeVehicle.Action = "FC";
            objMangeVehicle.CategoryId = Convert.ToInt32(ddlVecleCategory.SelectedValue);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetCategory(objMangeVehicle);
            }
            ddlVecleCategory.DataSource = ObjCat;
            ddlVecleCategory.DataValueField = "CategoryId";
            ddlVecleCategory.DataTextField = "CategoryName";
            ddlVecleCategory.DataBind();
            ddlVecleCategory.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region Button Click event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddSubCategory();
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewVehicleSubCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "&SubCatId=" +Server.UrlDecode( Request.QueryString["SubCatId"] )+ "'</script>", false);
        }
    }
    #endregion
}
