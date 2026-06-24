#region Page Info
//**********************************************************************************************
// File Name             : addTIC.aspx.cs
// Description           : Add  Upload Document Details
// Created by            : Rakesh Rana
// Created on            : 02-Feb-2016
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
using DocumentManage;
using System.IO;
using CommonService;
using TIC;
using Transport;

public partial class addTIC : System.Web.UI.Page
{

    //-----------------------used for state and city bind  
    TransporterRegd objTransporterRegd = new TransporterRegd();
    List<TransporterRegd> ObjList = new List<TransporterRegd>();
    //-----------------------

    #region Member Variable
    ManageTicE objm = new ManageTicE();
    string retVal = "";
    string NewDirectory = "";
    string tablemaxid = "";
    string strresult = string.Empty;
    #endregion
    #region Member Function


    protected string ValidateFileUpload()
    {


        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(floUploadPhoto.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".jpg", ".png", ".jpeg",".gif"};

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
            return "Invalid format. Please choose jpg,png,jpeg,gif file format!!!";
        }


    }

    protected string UploadFileSize()
    { //check file size
        decimal size = Math.Round(((decimal)floUploadPhoto.PostedFile.ContentLength / (decimal)(1024 * 1024)), 2);

        if (size > 5)
        {
            return "File size exceeds 5MB";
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
            if (txtNmOfice.Text == string.Empty)
            {
                return txtNmOfice.ClientID + ";Please enter Name of the office !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtNmOfice, "Name of the Office") != "PASS")
                {
                    return txtNmOfice.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtNmOfice, "Name of the Office");
                }

            }
            //if (ddHeadOffice.SelectedValue == "0" || ddHeadOffice.SelectedValue == " ")
            //{
            //    return ddHeadOffice.ClientID + ";Please select Head of the office !";
            //}
            if (txtAddress.Text == string.Empty)
            {
                return txtAddress.ClientID + ";Please enter Address !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtAddress, "Address") != "PASS")
                {
                    return txtAddress.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtAddress, "Address");
                }

            }
            if (ddlState.SelectedValue == "0" || ddlState.SelectedValue == " ")
            {
                return ddlState.ClientID + ";Please select State !";
            }

            //if (ddlCity.SelectedValue == "0" || ddlCity.SelectedValue == " ")
            //{
            //    return ddlCity.ClientID + ";Please select City !";
            //}
            if (txtLocation.Text == string.Empty)
            {
                //return txtLocation.ClientID + ";Please enter Location !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtLocation, "Location ") != "PASS")
                {
                    return txtLocation.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtLocation, "Location ");
                }

            }
            if (txtPin.Text == string.Empty)
            {
                return txtPin.ClientID + ";Please enter Pin !";
            }
            if (txtContactPerson.Text == string.Empty)
            {
                return txtContactPerson.ClientID + ";Please enter Contact Person !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtContactPerson, "Contact Person") != "PASS")
                {
                    return txtContactPerson.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtContactPerson, "Contact Person");
                }

            }
            if (txtPhoneNo.Text == string.Empty)
            {
                return txtPhoneNo.ClientID + ";Please enter Phone Number !";
            }
            if (txtEmailId.Text == string.Empty)
            {
                return txtEmailId.ClientID + ";Please enter Email-Id !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtEmailId, "Email-Id") != "PASS")
                {
                    return txtEmailId.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtEmailId, "Email-Id");
                }

            }
            if (floUploadPhoto.HasFile)
            {
                if (ValidateFileUpload() != "PASS")
                {

                    return floUploadPhoto.ClientID + ";" + ValidateFileUpload();
                }
                if (UploadFileSize() != "PASS")
                {

                    return floUploadPhoto.ClientID + ";" + UploadFileSize();
                }

            }
            if (txtDescription.Text == string.Empty)
            {
                return txtDescription.ClientID + ";Please enter Description !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtDescription, "enter Description") != "PASS")
                {
                    return txtDescription.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescription, "enter Description");
                }

            }


            return "1";
        }
        catch { return txtNmOfice.ClientID + ";Sorry ! You can not add TIC !"; }



    }
    private void CreateManageTIC()
    {
        try
        {


            if ((strresult = ValidateAll()) == "1")
            {

                if (MakeDirectory() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                    return;
                }
                //Assign Property Values
                if (Request.QueryString["TID"] == null)
                {
                    objm.Action = "A";
                    objm.TicId = 0;

                }
                else
                {
                    objm.Action = "U";
                    objm.TicId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["TID"]));

                }

                objm.NameOffice = txtNmOfice.Text.ToString();
                objm.HeadOffice = Convert.ToString(ddHeadOffice.SelectedValue);
                objm.Address = txtAddress.Text.ToString();
                objm.State = Convert.ToInt32(ddlState.SelectedValue);
                objm.City = Convert.ToInt32(ddlCity.SelectedValue);
                //objm.Distrct = Convert.ToInt32(ddlDistrct.SelectedValue);
                objm.Location = txtLocation.Text.Trim();
                objm.Pin = txtPin.Text.ToString();
                objm.ContactPerson = txtContactPerson.Text.ToString();
                objm.PhoneNo = txtPhoneNo.Text.ToString();
                objm.EmailId = txtEmailId.Text.ToString();
                objm.ContactFrom = txtContTimeFrom.Text.ToString();
                objm.ContactTo = txtContTimeTo.Text.ToString();
                objm.UploadPhoto = tablemaxid;
                objm.Description = txtDescription.Text.ToString();
                objm.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objm.vchMobileNo=txtmbl.Text.ToString();
                using (ManageTicBalClient proxy = new ManageTicBalClient())
                {
                    retVal = proxy.AddTic(objm);
                }

                switch (retVal)
                {
                    case "1":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                        break;
                    case "2":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='viewTIC.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }


            else
            {
                string[] outValues = strresult.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }

    }


    #endregion

    #region For FileUpload
    private string MakeDirectory()
    {
        try
        {
            string strFilePath = string.Empty;
            NewDirectory = Server.MapPath("~/TIC/FileUpload/");
            // Check if directory exists
            if (!System.IO.Directory.Exists(NewDirectory))
            {
                // Create the directory.
                System.IO.Directory.CreateDirectory(NewDirectory);
            }

            if (floUploadPhoto.HasFile)
            {
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    retVal = proxy.GetMaxUploadId("A").ToString();
                }

                tablemaxid = retVal + Path.GetExtension(floUploadPhoto.FileName);
                strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                }
                floUploadPhoto.PostedFile.SaveAs(strFilePath);
                //ObjProperty.WBWMApproval = strlPageName;
            }
            else
            {
                if (lblPhotoUpld.Text != "")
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
    #endregion
    #region For Reset btn list
    private void resetbtnlist()
    {
        txtNmOfice.Text = "";
        ddHeadOffice.SelectedValue = "0";
        txtAddress.Text = "";
        ddlState.SelectedValue = "0";
        ddlCity.SelectedValue = "0";
        //ddlDistrct.SelectedValue = "0";
        txtPin.Text = "";
        txtContactPerson.Text = "";
        txtPhoneNo.Text = "";
        txtEmailId.Text = "";
        txtContTimeFrom.Text = "";
        txtContTimeTo.Text = "";
        txtDescription.Text = "";

    }
    #endregion
    public void GetData()
    {
        objm.Action = "E";
        objm.TicId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["TID"].ToString()));
        List<ManageTicE> lst = new List<ManageTicE>();
        //List<ManageDocE> list = new List<ManageDocE>();
        using (ManageTicBalClient proxy = new ManageTicBalClient())
        {
            lst = proxy.ViewTic(objm);
        }
        foreach (var item in lst)
        {
            FillState();
            txtNmOfice.Text = item.NameOffice.Trim();
            ddHeadOffice.SelectedValue = item.HeadOffices.ToString();
            txtAddress.Text = item.Address.Trim();
            ddlState.SelectedValue = item.State.ToString();
          
            ddlCity.SelectedValue = item.City.ToString();
            txtLocation.Text = item.Location.ToString();
            //ddlDistrct.SelectedValue = item.Distrct.ToString();
            txtPin.Text = item.Pin.Trim();
            txtContactPerson.Text = item.ContactPerson.Trim();
            txtPhoneNo.Text = item.PhoneNo.Trim();
            txtEmailId.Text = item.EmailId.Trim();
            txtContTimeFrom.Text = item.ContactFrom.Trim();
            txtContTimeTo.Text = item.ContactTo.Trim();
            lblPhotoUpld.Text = item.UploadPhoto.ToString();
            txtDescription.Text = item.Description.Trim();
            txtmbl.Text = item.vchMobileNo;
            //ddlCatagoryNm.SelectedValue = item.CatagoryId.ToString();
            //txtDescription.Text = item.Description.Trim();
            //lblFluphoto.Text = item.FileName.ToString();
            //txtTitle.Text = item.Title.Trim();
        }
    }
    protected void FillState()
    {

        try
        {

            objTransporterRegd.Action = "FS";
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetStateCity(objTransporterRegd);
            }
            ddlState.DataSource = ObjList;
            ddlState.DataValueField = "State";
            ddlState.DataTextField = "StateNm";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void FillCity()
    {

        try
        {
           
                objTransporterRegd.Action = "CC";
                objTransporterRegd.State = Convert.ToInt32(ddlState.SelectedValue);
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetStateCity(objTransporterRegd);
                }
                if (ObjList.Count > 0)
                {
                    ddlCity.DataSource = ObjList;
                    ddlCity.DataValueField = "City";
                    ddlCity.DataTextField = "CityNm";
                    ddlCity.DataBind();
                    ddlCity.Items.Insert(0, new ListItem("--Select--", "0"));
                }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillCity();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillState();
            if (!string.IsNullOrEmpty(Request.QueryString["TID"]))
            {
              
                GetData();
                ddlState_SelectedIndexChanged(ddlState, e);
                hdnfldSub.Value = "1";
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
            }
            txtContTimeFrom.Attributes.Add("readonly", "readonly");
            txtContTimeTo.Attributes.Add("readonly", "readonly");

        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        CreateManageTIC();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        //resetbtnlist();

        if (string.IsNullOrEmpty(Request.QueryString["TID"]))
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to reset?');window.location.replace(window.location.href);", true);

        else
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='viewTIC.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
    }
}
