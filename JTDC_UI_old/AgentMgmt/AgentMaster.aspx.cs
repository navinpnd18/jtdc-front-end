#region Page Info
//**********************************************************************************************
// File Name             : AgentMaster.aspx.cs
// Description           : This page is for register agent profile
// Created by            :  Kunja Bihari Sahoo
// Created on            :  05/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TA_REGISTER_PROFILE_ADD,USP_JTDC_TA_REGISTER_PROFILE_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using TravelAgent;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using CommonService;
using System.Configuration;

    public partial class AgentProfile : System.Web.UI.Page
    {
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> lstProperty = new List<ManageProperty>();
        ManageTravelAgent objAgent = new ManageTravelAgent();
        List<ManageTravelAgent> lstAgent = new List<ManageTravelAgent>();
        TransporterRegd objTransporterRegd = new TransporterRegd();
        List<TransporterRegd> ObjList = new List<TransporterRegd>();
        string strRetval = string.Empty;
        string message = string.Empty;
        string NewFileName = "";
        char[] chararry = {'\'', '\"', '&', '%', '!', '=' };
        public string Downloadurl = string.Empty;
        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //FillState();
                //FillDistrict();
                FillBank();
                if (!string.IsNullOrEmpty(Request.QueryString["AId"]))
                {
                    GetData();
                    ButtonText();
                }
            }
            txtContratcFrom.Attributes.Add("readonly","true");
            txtContractTo.Attributes.Add("readonly","true");
        }
        #endregion

        #region Member Function
        //protected void FillState()
        //{
        //    objProperty = new ManageProperty();
        //    lstProperty = new List<ManageProperty>();
        //    try
        //    {

        //        objProperty.Action = "S";
        //        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        //        {
        //            lstProperty = proxy.ViewPropertyManage(objProperty);
        //        }
        //        ddlState.DataSource = lstProperty;
        //        ddlState.DataValueField = "StateID";
        //        ddlState.DataTextField = "State";
        //        ddlState.DataBind();
        //        ddlState.Items.Insert(0, new ListItem("--Select--", "0"));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    finally
        //    {
        //        objProperty = null;
        //        lstProperty = null;
        //    }
        //}
        //protected void FillDistrict()
        //{
        //    objProperty = new ManageProperty();
        //    lstProperty = new List<ManageProperty>();
        //    try
        //    {

        //        objProperty.Action = "D";
        //        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        //        {
        //            lstProperty = proxy.ViewPropertyManage(objProperty);
        //        }
        //        ddlDistrict.DataSource = lstProperty;
        //        ddlDistrict.DataValueField = "DistrictID";
        //        ddlDistrict.DataTextField = "District";
        //        ddlDistrict.DataBind();
        //        ddlDistrict.Items.Insert(0, new ListItem("--Select--", "0"));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    finally
        //    {
        //        objProperty = null;
        //        lstProperty = null;
        //    }
        //}
        //protected void FillLocation()
        //{
        //    objProperty = new ManageProperty();
        //    lstProperty = new List<ManageProperty>();
        //    try
        //    {

        //        objProperty.Action = "L";
        //        objProperty.LocationID = Convert.ToInt32(ddlDistrict.SelectedValue);
        //        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        //        {
        //            lstProperty = proxy.ViewPropertyManage(objProperty);
        //        }
        //        ddlLocation.DataSource = lstProperty;
        //        ddlLocation.DataValueField = "LocationID";
        //        ddlLocation.DataTextField = "LocationName";
        //        ddlLocation.DataBind();
        //        ddlLocation.Items.Insert(0, new ListItem("--Select--", "0"));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    finally
        //    {
        //        objProperty = null;
        //        lstProperty = null;
        //    }
        //}
        protected void FillBank()
        {
            objTransporterRegd = new TransporterRegd();
            ObjList = new List<TransporterRegd>();
            try
            {

                objTransporterRegd.Action = "FB";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetStateCity(objTransporterRegd);
                }
                ddlBankName.DataSource = ObjList;
                ddlBankName.DataValueField = "BankNm";
                ddlBankName.DataTextField = "BankName";
                ddlBankName.DataBind();
                ddlBankName.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objTransporterRegd = null;
                ObjList = null;
            }
        }
        private void AddAgentProfile()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            string MaxID = string.Empty;
            objAgent = new ManageTravelAgent();
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    objAgent.Action = "A";
                    objAgent.AgentID = Convert.ToInt32(Request.QueryString["AId"]);
                    objAgent.AgentName = txtAgentName.Text;
                    objAgent.Address = txtAddress.Text;
                    objAgent.ContactPerson = txtContactPerson.Text;
                    objAgent.MobileNo = txtMobileNo.Text;
                    objAgent.LandlineSTDCode = txtLandlineSTDCode.Text;
                    objAgent.LandLineNo = txtContactNo.Text;
                    objAgent.FAXSTDCode = txtFaxSTDCode.Text;
                    objAgent.FAXNo = txtFaxNo.Text;
                    objAgent.EmailID = txtEmailId.Text;
                    objAgent.RegistrationNo = txtRegistrationNo.Text;
                    objAgent.IdentityNo = txtIdentiFicationNo.Text;
                    objAgent.vchServiceTaxDocuNo = txtserviceTaxNo.Text;
                    objAgent.vchPanCardDocuNo = txtPanNo.Text;
                    objAgent.vchLabourLicDocuNo = txtLabour.Text;
                    objAgent.vchOtherDocuNo = txtOther.Text;
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    if (FluIdentityUpld.FileName!=null && FluIdentityUpld.FileName.Length>0)
                    {
                        string a = FluIdentityUpld.PostedFile.FileName;
                        var FileExtension = System.IO.Path.GetExtension(FluIdentityUpld.PostedFile.FileName);

                        NewFileName = MaxID + Convert.ToString(FileExtension);
                        ViewState["PicName"] = NewFileName;
                        objAgent.Fileupload = NewFileName;
                        FluIdentityUpld.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["PicName"].ToString()));
                    }
                  
                    else
                    {
                        ViewState["PicName"] = hdnidentity.Value;
                        objAgent.Fileupload = hdnidentity.Value; 
                    }

                    //-------------------------------Serviec tax Fileupload---------------------------------------------

                    if (fileUpService.HasFile)
                    {
                        using (CommonBLClient proxy = new CommonBLClient())
                        {
                            MaxID = proxy.GetMaxUploadId("A").ToString();
                        }
                        var FileExtension = System.IO.Path.GetExtension(fileUpService.PostedFile.FileName);

                        string NewFileName = MaxID + Convert.ToString(FileExtension);
                        ViewState["SerImg"] = NewFileName;
                        objAgent.vchServiceTaxFile = NewFileName;
                    }
                    else
                    {
                        ViewState["SerImg"] = hdnSerImg.Value;
                        objAgent.vchServiceTaxFile = hdnSerImg.Value;
                    }

                    //-------------------------------Pan Card Fileupload---------------------------------------------
                    if (fileupPanCard.HasFile)
                    {
                        using (CommonBLClient proxy = new CommonBLClient())
                        {
                            MaxID = proxy.GetMaxUploadId("A").ToString();
                        }
                        var FileExtension = System.IO.Path.GetExtension(fileupPanCard.PostedFile.FileName);

                        string NewFileName = MaxID + Convert.ToString(FileExtension);
                        ViewState["PanImg"] = NewFileName;
                        objAgent.vchPanCardFile = NewFileName;
                    }
                    else
                    {
                        ViewState["PanImg"] = hdnPanImg.Value;
                        objAgent.vchPanCardFile = hdnPanImg.Value;
                    }


                    //-------------------------------Labour License Fileupload---------------------------------------------
                    if (fileLabour.HasFile)
                    {
                        using (CommonBLClient proxy = new CommonBLClient())
                        {
                            MaxID = proxy.GetMaxUploadId("A").ToString();
                        }
                        var FileExtension = System.IO.Path.GetExtension(fileLabour.PostedFile.FileName);

                        string NewFileName = MaxID + Convert.ToString(FileExtension);
                        ViewState["LabourImg"] = NewFileName;
                        objAgent.vchLabourLicFile = NewFileName;
                    }
                    else
                    {
                        ViewState["LabourImg"] = hdnLicImg.Value;
                        objAgent.vchLabourLicFile = hdnLicImg.Value;
                    }

                    //-------------------------------Other Fileupload---------------------------------------------
                    if (fileOther.HasFile)
                    {
                        using (CommonBLClient proxy = new CommonBLClient())
                        {
                            MaxID = proxy.GetMaxUploadId("A").ToString();
                        }
                        var FileExtension = System.IO.Path.GetExtension(fileOther.PostedFile.FileName);

                        string NewFileName = MaxID + Convert.ToString(FileExtension);
                        ViewState["OthImg"] = NewFileName;
                        objAgent.vchOtherFile = NewFileName;
                    }
                    else
                    {
                        ViewState["OthImg"] = hdnOtherImg.Value;
                        objAgent.vchOtherFile = hdnOtherImg.Value;
                    }


                    objAgent.PIN = txtPIN.Text;
                    objAgent.VehicleFleetDetails = txtVehicleFleetDetails.Text;
                    objAgent.ContractFrom = txtContratcFrom.Text;
                    objAgent.ContractTo = txtContractTo.Text;
                    objAgent.ContractAgreementNo = txtContractAgreementNo.Text;
                    objAgent.AccountNo = txtAccountNo.Text;
                    objAgent.BankID = Convert.ToInt32(ddlBankName.SelectedValue);
                    objAgent.BranchName = txtBranch.Text;
                    objAgent.IFSCCode = txtIFSCCode.Text;
                    objAgent.FacilityProvidedToTourist = CKEditor1.Text.Trim();
                    objAgent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (TravelAgentBLClient proxy = new TravelAgentBLClient())
                    {
                        RetValue = proxy.AddRegisterProfile(objAgent);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    if (hdnId.Value == "0")
                    {
                        if (rtnVal[0] == "1")
                        {

                            fileUpService.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["SerImg"].ToString()));
                            fileupPanCard.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["PanImg"].ToString()));
                            fileLabour.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["LabourImg"].ToString()));
                            fileOther.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["OthImg"].ToString()));
                            // FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TourPackage/" + ViewState["PicName"].ToString()));
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AgentMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }

                        
                    }
                    else
                    {
                        if (hdnidentity.Value != ViewState["PicName"].ToString())
                        {
                            System.IO.File.Delete(Server.MapPath("~/Files/TravelAgent/" + hdnidentity.Value));
                            FluIdentityUpld.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["PicName"].ToString()));

                        }


                        if (hdnSerImg.Value != ViewState["SerImg"].ToString())
                        {
                            System.IO.File.Delete(Server.MapPath("~/Files/TravelAgent/" + hdnSerImg.Value));
                            fileUpService.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["SerImg"].ToString()));

                        }

                        if (hdnPanImg.Value != ViewState["PanImg"].ToString())
                        {
                            System.IO.File.Delete(Server.MapPath("~/Files/TravelAgent/" + hdnPanImg.Value));
                            fileupPanCard.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["PanImg"].ToString()));

                        }

                        if (hdnLicImg.Value != ViewState["LabourImg"].ToString())
                        {
                            System.IO.File.Delete(Server.MapPath("~/Files/TravelAgent/" + hdnLicImg.Value));
                            fileLabour.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["LabourImg"].ToString()));

                        }
                        if (hdnOtherImg.Value != ViewState["OthImg"].ToString())
                        {
                            System.IO.File.Delete(Server.MapPath("~/Files/TravelAgent/" + hdnOtherImg.Value));
                            fileOther.SaveAs(Server.MapPath("~/Files/TravelAgent/" + ViewState["OthImg"].ToString()));

                        }

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AgentMasterView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
                objAgent = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            //  catch { objProperty = null; strRetval = null; }
            finally { objAgent = null; }
        }
        protected string ValidateFileUpload(FileUpload ctrl)
        {


            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(ctrl.FileName);

            fileExtension = fileExtension.ToLower();

            string[] acceptedFileTypes = {  ".docx", ".doc", ".pdf" };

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
                return "Invalid format. Please choose docx,doc,pdf file format!!!";
            }


        }

        protected string UploadFileSize(FileUpload ctrl)
        { //check file size up to 15 MB
            decimal size = Math.Round(((decimal)ctrl.PostedFile.ContentLength / (decimal)(1024 * 1024)), 2);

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
                if (txtAgentName.Text == string.Empty)
                {
                    return txtAgentName.ClientID + ";Please enter Agent Name !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtAgentName, "Agent Name") != "PASS")
                    {
                        return txtAgentName.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtAgentName, "Agent Name");
                    }

                }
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
                if (txtMobileNo.Text == string.Empty)
                {
                    return txtMobileNo.ClientID + ";Please enter Mobile No. !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtMobileNo, "Mobile No.") != "PASS")
                    {
                        return txtMobileNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtMobileNo, "Mobile No.");
                    }

                }
                if (txtEmailId.Text == string.Empty)
                {
                    return txtEmailId.ClientID + ";Please enter Email Id !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtEmailId, "Email Id") != "PASS")
                    {
                        return txtEmailId.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtEmailId, "Email Id");
                    }

                }
                if (txtRegistrationNo.Text == string.Empty)
                {
                    return txtRegistrationNo.ClientID + ";Please enter Registration No. !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtRegistrationNo, "Registration No.") != "PASS")
                    {
                        return txtRegistrationNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRegistrationNo, "Registration No.");
                    }

                }
                if (txtIdentiFicationNo.Text == string.Empty)
                {
                    return txtIdentiFicationNo.ClientID + ";Please Enter Identity No. !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtIdentiFicationNo, "Identity No.") != "PASS")
                    {
                        return txtIdentiFicationNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtIdentiFicationNo, "Identity No.");
                    }

                }
                if (hdnidentity.Value == "0")
                {
                    if (!FluIdentityUpld.HasFile)
                    {
                        FluIdentityUpld.Focus();
                        return strRetval = "Please Upload Document";

                    }
                }
                if (FluIdentityUpld.HasFile)
                {
                    if (ValidateFileUpload(FluIdentityUpld) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + ValidateFileUpload(FluIdentityUpld);
                    }
                    if (UploadFileSize(FluIdentityUpld) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + UploadFileSize(FluIdentityUpld);
                    }

                }
               
                if (txtserviceTaxNo.Text == string.Empty)
                {
                    return txtserviceTaxNo.ClientID + ";Please Enter Service Tax No. !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtserviceTaxNo, "Service Tax No.") != "PASS")
                    {
                        return txtserviceTaxNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtserviceTaxNo, "Service Tax No.");
                    }

                }
                if (hdnSerImg.Value == "0")
                {
                    if (!fileUpService.HasFile)
                    {
                        fileUpService.Focus();
                        return strRetval = "Please Upload ServiceTax Document";

                    }
                }
                if (fileUpService.HasFile)
                {
                    if (ValidateFileUpload(fileUpService) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + ValidateFileUpload(fileUpService);
                    }
                    if (UploadFileSize(fileUpService) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + UploadFileSize(fileUpService);
                    }

                }
                if (txtPanNo.Text == string.Empty)
                {
                    return txtPanNo.ClientID + ";Please Enter Pan Card No. !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtPanNo, "Pan Card No.") != "PASS")
                    {
                        return txtPanNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtPanNo, "Pan Card No.");
                    }

                }
                if (hdnPanImg.Value == "0")
                {
                    if (!fileupPanCard.HasFile)
                    {
                        fileupPanCard.Focus();
                        return strRetval = "Please Upload Pan Card Document";

                    }
                }
                if (fileupPanCard.HasFile)
                {
                    if (ValidateFileUpload(fileupPanCard) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + ValidateFileUpload(fileupPanCard);
                    }
                    if (UploadFileSize(fileupPanCard) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + UploadFileSize(fileupPanCard);
                    }

                }
                if (txtLabour.Text == string.Empty)
                {
                    return txtLabour.ClientID + ";Please Enter Labour License No. !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtLabour, "Labour License No.") != "PASS")
                    {
                        return txtLabour.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtLabour, "Labour License No.");
                    }

                }
                if (hdnLicImg.Value == "0")
                {
                    if (!fileLabour.HasFile)
                    {
                        fileLabour.Focus();
                        return strRetval = "Please Upload Labour License Document";

                    }
                }
                if (fileLabour.HasFile)
                {
                    if (ValidateFileUpload(fileLabour) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + ValidateFileUpload(fileLabour);
                    }
                    if (UploadFileSize(fileLabour) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + UploadFileSize(fileLabour);
                    }

                }
                if(txtOther.Text != string.Empty)
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtOther, "Other No.") != "PASS")
                    {
                        return txtOther.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtOther, "Other No.");
                    }

                }
                if (fileOther.HasFile)
                {
                    if (ValidateFileUpload(fileOther) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + ValidateFileUpload(fileOther);
                    }
                    if (UploadFileSize(fileOther) != "PASS")
                    {

                        return FluIdentityUpld.ClientID + ";" + UploadFileSize(fileOther);
                    }

                }
                //if (ddlState.SelectedValue == "0" || ddlState.SelectedValue == " ")
                //{
                //    return ddlState.ClientID + ";Please Select State !";
                //}
                //if (ddlDistrict.SelectedValue == "0" || ddlDistrict.SelectedValue == " ")
                //{
                //    return ddlDistrict.ClientID + ";Please Select District !";
                //}
                //if (ddlLocation.SelectedValue == "0" || ddlLocation.SelectedValue == " ")
                //{
                //    return ddlLocation.ClientID + ";Please Select Location !";
                //}
                if (txtPIN.Text == string.Empty)
                {
                    return txtPIN.ClientID + ";Please enter PIN !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtPIN, "PIN") != "PASS")
                    {
                        return txtPIN.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtPIN, "PIN");
                    }

                }
                if (txtVehicleFleetDetails.Text == string.Empty)
                {
                    return txtVehicleFleetDetails.ClientID + ";Please enter Details of Vehicle Fleet !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtVehicleFleetDetails, "Details of Vehicle Fleet") != "PASS")
                    {
                        return txtVehicleFleetDetails.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtVehicleFleetDetails, "Details of Vehicle Fleet");
                    }

                }
                if (txtContratcFrom.Text == string.Empty)
                {
                    return txtContratcFrom.ClientID + ";Please enter Contract From !";
                }
                if (txtContractTo.Text == string.Empty)
                {
                    return txtContractTo.ClientID + ";Please enter Contract Upto !";
                }
                if (txtContractAgreementNo.Text == string.Empty)
                {
                    return txtContractAgreementNo.ClientID + ";Please enter Contract Agreement No. !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtContractAgreementNo, "Agreement No.") != "PASS")
                    {
                        return txtContractAgreementNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtContractAgreementNo, "Agreement No.");
                    }

                }
                if (txtAccountNo.Text == string.Empty)
                {
                    return txtAccountNo.ClientID + ";Please enter Account No. !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtAccountNo, "Account No.") != "PASS")
                    {
                        return txtAccountNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtAccountNo, "Account No.");
                    }

                }
                if (ddlBankName.SelectedValue == "0" || ddlBankName.SelectedValue == " ")
                {
                    return ddlBankName.ClientID + ";Please Select Bank Name !";
                }
                if (txtBranch.Text == string.Empty)
                {
                    return txtBranch.ClientID + ";Please enter Branch Name !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtBranch, "Branch Name") != "PASS")
                    {
                        return txtBranch.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtBranch, "Branch Name");
                    }

                }
                if (txtIFSCCode.Text == string.Empty)
                {
                    return txtIFSCCode.ClientID + ";Please enter IFSC Code !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtIFSCCode, "IFSC Code") != "PASS")
                    {
                        return txtIFSCCode.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtIFSCCode, "IFSC Code");
                    }

                }
                TextBox1.Text = Server.HtmlDecode(CKEditor1.Text);
                if (CommonHelper.ValidateCKEditor(TextBox1, "Detail of Facilities provided to Tourists ") != "PASS")
                {

                    return CKEditor1.ClientID + ";" + CommonHelper.ValidateCKEditor(TextBox1, "Detail of Facilities provided to Tourists ");
                }
               

                //if (CKEditor1.Text != string.Empty)
                //{

                //    if (chararry.Any(c => CKEditor1.Text.Contains(c)))
                //    {
                //        return CKEditor1.ClientID + ";Dose not allow \",%,!,= and single quote characters in Detail of Facilities provided to Tourists !";


                //    }
                   
                //}
               
                return "1";
            }
            catch { return txtAgentName.ClientID + ";Sorry ! You can not register agent profile !"; }
        }
        protected void DownloadLnk_Identity_Click(object sender, EventArgs e)
        {

            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;
            Downloadurl = "../Download.ashx?fid=" + DownloadLnk_Identity.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;
         
            Response.Redirect(Downloadurl);

        }
        protected void DownloadLnk_ServiceTax_Click(object sender, EventArgs e)
        {

            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;

            Downloadurl = "../Download.ashx?fid=" + DownloadLnk_ServiceTax.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;
          
            Response.Redirect(Downloadurl);

        }
        protected void DownloadLnk_PanCard_Click(object sender, EventArgs e)
        {

            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;
            Downloadurl = "../Download.ashx?fid=" + DownloadLnk_PanCard.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;
        
            Response.Redirect(Downloadurl);

        }
        protected void DownloadLnk_Labour_Click(object sender, EventArgs e)
        {
            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;

            Downloadurl = "../Download.ashx?fid=" + DownloadLnk_Labour.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;
         
            Response.Redirect(Downloadurl);

        }
        protected void DownloadLnk_Other_Click(object sender, EventArgs e)
        {
            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;

            Downloadurl = "../Download.ashx?fid=" + DownloadLnk_Other.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;
         
            Response.Redirect(Downloadurl);

        }
        public void GetData()
        {
            objAgent = new ManageTravelAgent();
            lstAgent = new List<ManageTravelAgent>();
            try
            {
                objAgent.Action = "E";
                objAgent.AgentID = Convert.ToInt32(Request.QueryString["AId"]);
                using (TravelAgentBLClient proxy = new TravelAgentBLClient())
                {
                    lstAgent = proxy.ViewAgentRegisterProfile(objAgent);
                }
                if (lstAgent.Count > 0)
                {
                    foreach (var item in lstAgent)
                    {
                        hdnId.Value = item.AgentID.ToString();
                        txtAgentName.Text = item.AgentName;
                        txtAddress.Text = item.Address;
                        txtContactPerson.Text = item.ContactPerson;
                        txtMobileNo.Text = item.MobileNo;
                        txtLandlineSTDCode.Text = item.LandlineSTDCode;
                        txtContactNo.Text = item.LandLineNo;
                        txtFaxSTDCode.Text = item.FAXSTDCode;
                        txtFaxNo.Text = item.FAXNo;
                        txtEmailId.Text = item.EmailID;
                        txtRegistrationNo.Text = item.RegistrationNo;
                        txtIdentiFicationNo.Text = item.IdentityNo;
                        hdnidentity.Value = item.Fileupload;
                        txtserviceTaxNo.Text = item.vchServiceTaxDocuNo;
                        txtPanNo.Text = item.vchPanCardDocuNo;
                        txtLabour.Text = item.vchLabourLicDocuNo;
                        txtOther.Text = item.vchOtherDocuNo;

                        if (item.Fileupload != "0")
                        {
                            //anchIdentity.Visible = true;
                            //anchIdentity.InnerHtml = "Download Link";
                            //anchIdentity.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.Fileupload;

                            DownloadLnk_Identity.Visible = true;
                            DownloadLnk_Identity.CommandName = item.Fileupload;

                        }
                        else
                        {
                            DownloadLnk_Identity.Visible = false;
                        }



                        if (item.vchServiceTaxFile != "0")
                        {
                            //anchServiceTax.Visible = true;
                            //anchServiceTax.InnerHtml = "Download Link";
                            //anchServiceTax.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchServiceTaxFile;

                            DownloadLnk_ServiceTax.Visible = true;
                            DownloadLnk_ServiceTax.CommandName = item.vchServiceTaxFile;
                        }
                        else
                        {
                            DownloadLnk_ServiceTax.Visible = false;
                        }



                        if (item.vchPanCardFile != "0")
                        {
                            //anchPanCard.Visible = true;
                            //anchPanCard.InnerHtml = "Download Link";
                            //anchPanCard.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchPanCardFile;

                            DownloadLnk_PanCard.Visible = true;
                            DownloadLnk_PanCard.CommandName = item.vchPanCardFile;

                        }
                        else
                        {
                            DownloadLnk_PanCard.Visible = false;
                        }



                        if (item.vchLabourLicFile != "0")
                        {
                            //anchLabour.Visible = true;
                            //anchLabour.InnerHtml = "Download Link";
                            //anchLabour.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchLabourLicFile;

                            DownloadLnk_Labour.Visible = true;
                            DownloadLnk_Labour.CommandName = item.vchLabourLicFile;

                        }
                        else
                        {
                            DownloadLnk_Labour.Visible = false;
                        }



                        if (item.vchOtherFile != "0")
                        {
                            //anchOther.Visible = true;
                            //anchOther.InnerHtml = "Download Link";
                            //anchOther.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchOtherFile;

                            DownloadLnk_Other.Visible = true;
                            DownloadLnk_Other.CommandName = item.vchOtherFile;
                        }
                        else
                        {
                            DownloadLnk_Other.Visible = false;
                        }
                        hdnSerImg.Value = item.vchServiceTaxFile;
                        hdnPanImg.Value = item.vchPanCardFile;
                        hdnLicImg.Value = item.vchLabourLicFile;
                        hdnOtherImg.Value = item.vchOtherFile;
                        //ddlState.SelectedValue = item.StateID.ToString();
                        //ddlDistrict.SelectedValue = item.DistrictID.ToString();
                        //FillLocation();
                        //ddlLocation.SelectedValue = item.LocationID.ToString();
                        txtPIN.Text = item.PIN.ToString();
                        
                        txtVehicleFleetDetails.Text = item.VehicleFleetDetails;
                        txtContratcFrom.Text = item.ContractFrom;
                        txtContractTo.Text = item.ContractTo;
                        txtContractAgreementNo.Text = item.ContractAgreementNo;
                        txtAccountNo.Text = item.AccountNo;
                        ddlBankName.SelectedValue = item.BankID.ToString();
                        txtBranch.Text = item.BranchName;
                        txtIFSCCode.Text = item.IFSCCode;
                        CKEditor1.Text = item.FacilityProvidedToTourist;




                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objAgent = null;
                lstAgent = null;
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
            AddAgentProfile();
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='AgentMasterView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "'</script>", false);
            }
        }
        private void ClearAll()
        {
            txtAgentName.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtContactPerson.Text = string.Empty;
            txtMobileNo.Text = string.Empty;
            txtLandlineSTDCode.Text = string.Empty;
            txtContactNo.Text = string.Empty;
            txtFaxSTDCode.Text = string.Empty;
            txtFaxNo.Text = string.Empty;
            txtEmailId.Text = string.Empty;
            txtRegistrationNo.Text = string.Empty;
            txtIdentiFicationNo.Text = string.Empty;
            
            txtVehicleFleetDetails.Text = string.Empty;
            txtPIN.Text = string.Empty;
            txtContractTo.Text = string.Empty;
            txtContratcFrom.Text = string.Empty;
            txtContractAgreementNo.Text = string.Empty;
            txtAccountNo.Text = string.Empty;
            ddlBankName.SelectedValue = "0";
            txtBranch.Text = string.Empty;
            txtIFSCCode.Text = string.Empty;
            CKEditor1.Text = string.Empty;
            DownloadLnk_Identity.Visible = false;
            DownloadLnk_PanCard.Visible = false;
            DownloadLnk_Labour.Visible = false;
            DownloadLnk_Other.Visible = false;
            DownloadLnk_ServiceTax.Visible = false;
         
            txtserviceTaxNo.Text = string.Empty;
            txtPanNo.Text = string.Empty;
            txtLabour.Text = string.Empty;
            txtOther.Text = string.Empty;
        }
        //protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    FillLocation();
        //}
    }
