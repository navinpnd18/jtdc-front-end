using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using CommonService;
using System.ServiceModel;
using System.Configuration;
using System.IO;
using System.Drawing;



public partial class UploadPhotoVideo : System.Web.UI.Page
{
    TourPackage objtour = new TourPackage();
    List<TourPackage> lst = new List<TourPackage>();
    string message = string.Empty;
    string strRetval = string.Empty;
    string UpldHotlPhotDimnson = ConfigurationManager.AppSettings["UpldHotlPhotDimnson"];
    string[] strDimensonVal = null;
    char[] chararry = { '<', '>', '\'', '\"', '&', '%', '!', '=' };

    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        
        //this.Page.Form.DefaultButton = this.btnSubmit.UniqueID;
        System.Threading.Thread.Sleep(1000);

        this.Form.DefaultButton = btnSubmit.UniqueID;
        this.Page.Form.DefaultFocus = ddltourtype.ClientID;
        strDimensonVal = UpldHotlPhotDimnson.Split('*');
        if (!Page.IsPostBack)
        {

            string s = Request.QueryString["PgIndx"];
            //FillTour();
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                hdnCID.Value =Server.UrlDecode( Request.QueryString["CId"]);
                GetData();
                ButtonText();
            }
            else
            {
                hdnCID.Value = "0";
            }
        }
    }
    #endregion
    #region Member Function
    protected void FillTour()
    {
        objtour = new TourPackage();
        lst = new List<TourPackage>();
        try
        {
            objtour.Action = "FPP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lst = proxy.GetTourPackage(objtour);
            }
            ddlTourPackage.DataSource = lst;
            ddlTourPackage.DataValueField = "TourPackageId";
            ddlTourPackage.DataTextField = "PackageName";
            ddlTourPackage.DataBind();
            ddlTourPackage.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objtour = null;
            lst = null;
        }
    }
    private void Add()
    {

        objtour = new TourPackage();
        lst = new List<TourPackage>();
        string MaxID = string.Empty;
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {


                if (hdnCID.Value != "0")
                {

                    objtour.Action = "UPV";
                    objtour.FileId = Convert.ToInt32(hdnCID.Value);

                }
                else
                {
                    objtour.Action = "APV";
                }

                objtour.TourPackageId = Convert.ToInt32(ddlTourPackage.SelectedValue);
                objtour.TypeI = Convert.ToInt32(ddlDocumentType.SelectedValue);
                objtour.TypeS = ddlDocumentType.SelectedItem.Text;
                objtour.vchTitle = txtDesc.Text;
                if (chkdefalt.Checked)
                {
                    objtour.intDefault = 1;
                }
                else
                {
                    objtour.intDefault = 0;

                }
                objtour.intTourLocalType = Convert.ToInt32(ddltourtype.SelectedValue);
                objtour.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());


                if (FleUpLdVertualTour.HasFile)
                {
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    var FileExtension = System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName);

                    string NewFileName = MaxID + Convert.ToString(FileExtension);
                    ViewState["PicName"] = NewFileName;
                    objtour.FFileName = NewFileName;
                }
                else
                {
                    ViewState["PicName"] = hdnImage.Value;
                    objtour.FFileName = hdnImage.Value;
                }
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    strRetval = proxy.AddTourPackage(objtour);
                }
                string[] rtnVal = new string[2];
                rtnVal = strRetval.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                // FleUpLdVertualTour.SaveAs("http://server20/Files/TourPackage/" + ViewState["PicName"].ToString());

                if (hdnId.Value == "0")
                {
                    if (rtnVal[0] == "1")
                    {

                        try
                        {

                            if (objtour.TypeI == 1)
                            {
                                ImageCrop(FleUpLdVertualTour, Server.MapPath("~/Files/TourPackage/"), ViewState["PicName"].ToString(), System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));
                            }
                            else
                            {
                                FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TourPackage/" + ViewState["PicName"].ToString()));
                            }

                        }
                        catch (FaultException ex)
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);

                        }
                        // FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TourPackage/" + ViewState["PicName"].ToString()));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='UploadPhotoVideo.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }

                }



                else
                {


                    if (hdnImage.Value != ViewState["PicName"].ToString())
                    {
                        System.IO.File.Delete(Server.MapPath("~/Files/TourPackage/" + hdnImage.Value));

                        if (objtour.TypeI == 1)
                        {
                            ImageCrop(FleUpLdVertualTour, Server.MapPath("~/Files/TourPackage/"), ViewState["PicName"].ToString(), System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));
                        }
                        else
                        {
                            FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TourPackage/" + ViewState["PicName"].ToString()));
                        }

                    }




                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewPhotoVideo.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&TourType=" + Request.QueryString["TourType"] + "&PkgNm=" + Request.QueryString["PkgNm"] + "';", true);
                }
                //else
                //{
                //    string[] outValues = strRetval.Split(';');

                //    outValues = null;
                //}
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }

        }

        catch (Exception ex) { throw ex; }
        finally { objtour = null; strRetval = null; }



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
    private void ClearAll()
    {
        ddltourtype.SelectedValue = "0";
        ddlTourPackage.SelectedValue = "0";
        ddlDocumentType.SelectedValue = "0";
        txtDesc.Text = string.Empty;
        chkdefalt.Checked = false;

    }
    public void GetData()
    {
        objtour = new TourPackage();
        lst = new List<TourPackage>();
        objtour.Action = "EV";
        objtour.intFileId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            lst = proxy.GetTourPackage(objtour);
        }

        foreach (var item in lst)
        {
            hdnId.Value = item.FileId.ToString();
            int t = item.TourPackageId;

            ddlDocumentType.SelectedValue = item.TypeI.ToString();
            ddltourtype.SelectedValue = item.intTourLocalType.ToString();
            if (ddltourtype.SelectedValue == "1")
            {
                FillTour();
            }
            else if (ddltourtype.SelectedValue == "2")
            {
                FillLocalTour();
            }
            ddlTourPackage.SelectedValue = Convert.ToString(item.TourPackageId);
            txtDesc.Text = item.vchTitle;
            if (item.intDefault == 1)
            {
                chkdefalt.Checked = true;
            }
            else
            {
                chkdefalt.Checked = false;
            }

            if (item.vchFileName != null)
            {
                hdnImage.Value = item.vchFileName.ToString();
                imgUpload.ImageUrl = "~/Files/TourPackage/" + item.vchFileName.ToString();
                //FleUpLdVertualTour.GetRouteUrl = "~/Files/TransportManagement/" + item.vchFileNm.ToString();
            }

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


    protected bool ValidateFileUpload()
    {
        
            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(FleUpLdVertualTour.FileName);

            fileExtension = fileExtension.ToLower();

            string[] acceptedFileTypes = {".jpg",".jpeg",".gif",".png"};
           
            bool acceptFile = false;

            //should we accept the file?
            for (int i = 0; i <= (acceptedFileTypes.Count()-1); i++)
            {
                if (fileExtension == acceptedFileTypes[i])
                {
                    //accept the file, yay!
                    acceptFile = true;
                    break;
                }
            }


            return acceptFile;


    }

    protected bool ValidateVideoUpload()
    {

        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(FleUpLdVertualTour.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".webm", ".mkv", ".flv", ".mp4" };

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


        return acceptFile;


    }


    protected string ValidateAll()
    {
        try
        {

            if (ddltourtype.SelectedValue == "0" || ddltourtype.SelectedItem.Text == "--Select--")
            {
                return ddltourtype.ClientID + ";Please select Tour Type !";
            }
            if (ddlTourPackage.SelectedValue == "0" || ddlTourPackage.SelectedValue == " ")
            {
                return ddlTourPackage.ClientID + ";Please select TourPackage Name !";
            }
            if (ddlDocumentType.SelectedValue == "0" || ddlDocumentType.SelectedValue == " ")
            {
                return ddlDocumentType.ClientID + ";Please select Document Type !";
            }
            if (hdnImage.Value == "")
            {
                if (!FleUpLdVertualTour.HasFile)
                {
                    return FleUpLdVertualTour.ClientID + ";Please Upload a File !";
                }
            }

            if (FleUpLdVertualTour.HasFile)
            {
                if (ddlDocumentType.SelectedValue == "1")
                {
                    if (!ValidateFileUpload())
                    {
                        return FleUpLdVertualTour.ClientID + ";Invalid format. Please choose jpg,jpeg,gif,png file format!!!";
                    }
                }
                else if (ddlDocumentType.SelectedValue == "2")
                {
                    if (!ValidateVideoUpload())
                    {
                        return FleUpLdVertualTour.ClientID + ";Invalid format. Please choose webm,mkv,flv,mp4 file format!!!";
                    }
                }
            }


            // 
            

            if (txtDesc.Text == string.Empty)
            {
                return txtDesc.ClientID + ";Please enter Description !";
            }

            else
            {
                if (txtDesc.Text[0] == '!' || txtDesc.Text[0] == '@' || txtDesc.Text[0] == '#' || txtDesc.Text[0] == '$' || txtDesc.Text[0] == '%' || txtDesc.Text[0] == '^' || txtDesc.Text[0] == '&' ||
                 txtDesc.Text[0] == '*' || txtDesc.Text[0] == '(' || txtDesc.Text[0] == ')' || txtDesc.Text[0] == '-' || txtDesc.Text[0] == '_' || txtDesc.Text[0] == '+' || txtDesc.Text[0] == '=' ||
                 txtDesc.Text[0] == '{' || txtDesc.Text[0] == '}' || txtDesc.Text[0] == '[' || txtDesc.Text[0] == ']' || txtDesc.Text[0] == '|' || txtDesc.Text[0] == ';' || txtDesc.Text[0] == ':' ||
                 txtDesc.Text[0] == '<' || txtDesc.Text[0] == '>' || txtDesc.Text[0] == '?' || txtDesc.Text[0] == ',' || txtDesc.Text[0] == '.' || txtDesc.Text[0] == '/' || txtDesc.Text[0] == '\\' ||
                 txtDesc.Text[0] == '~' || txtDesc.Text[0] == '`' || txtDesc.Text[0] == '\'' || txtDesc.Text[0] == '\"')
                {

                    return txtDesc.ClientID + ";Cannot allow special characters in 1st place of Enter Description !";

                }
                if (chararry.Any(c => txtDesc.Text.Contains(c)))
                {
                    return txtDesc.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Enter Description !";


                }

            }


            return "1";
        }
        catch { return ddltourtype.ClientID + ";Sorry ! You can not upload Document !"; }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Add();
        ClearAll();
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
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewPhotoVideo.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&TourType=" + Request.QueryString["TourType"] + "&PkgNm=" + Request.QueryString["PkgNm"] + "'</script>", false);
        }
    }
    protected void ddltourtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddltourtype.SelectedValue == "1")
        {
            FillTour();
        }
        else if (ddltourtype.SelectedValue == "2")
        {
            FillLocalTour();
        }
    }
    protected void FillLocalTour()
    {
        LocalSite objlocal = new LocalSite();
        List<LocalSite> lstlocal = new List<LocalSite>();
        try
        {
            objlocal.Action = "FP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lstlocal = proxy.GetPackage(objlocal);
            }
            ddlTourPackage.DataSource = lstlocal;
            ddlTourPackage.DataValueField = "LocalSitePackageId";
            ddlTourPackage.DataTextField = "PackageName";
            ddlTourPackage.DataBind();
            ddlTourPackage.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objtour = null;
            lst = null;
        }
    }
}
