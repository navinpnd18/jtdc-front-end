#region Page Info
//**********************************************************************************************
// File Name             : AddStatus.aspx
// Description           : This page Add Status 
// Created by            :  Swapan Banerjee
// Created on            :  25-May-2016
// Modification History  :
//                           <CR no.>                      <Date>25-June-2016             <Modified by>Swapan Banerjee                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_SM_STATUS_ADD,USP_JTDC_SM_STATUS_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SchemeMonitor;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Configuration;

public partial class SchemeMonitoring_AddStatus : System.Web.UI.Page
{
    string UpldHotlPhotDimnson = ConfigurationManager.AppSettings["UpldHotlPhotDimnson"];
    string[] strDimensonVal = null;
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        strDimensonVal = UpldHotlPhotDimnson.Split('*');
        if (!IsPostBack)
        {
            
            GetState();
            GetLocation();
            divMProgressDetrails.Visible = false;
            divSchemeDetails.Visible = false;
            ddLocation.Focus();
            Page.Form.DefaultButton = btnSubmit.UniqueID;
            if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
            {
                GetData();
                ButtonText();
            }
        }
        //fileUploadImg
    }
    #endregion
    #region Member Function
    private void GetState()
    {
        List<SchemeE> liState = null;
        SchemeE enState = null;
        try
        {
            enState = new SchemeE();
            enState.Action = "S";
            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liState = proxySM.ViewScheme(enState);
            }
            ddState.DataSource = liState;
            ddState.DataTextField = "State";
            ddState.DataValueField = "StateID";
            ddState.DataBind();
            ddState.Items.Insert(0, new ListItem("-- Select --", "0"));
            ddState.SelectedValue = "34";
            ddState.Enabled = false;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error')", true);

        }
        finally
        {
            enState = null;
            liState = null;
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
   
    private void GetLocation()
    {
        List<Status> liLoc = null;
        Status enLoc = null;
        try
        {
            enLoc = new Status();
            enLoc.Action = "L";
        
            using (SchemeMonitorBLLClient proxySM = new SchemeMonitorBLLClient())
            {
                liLoc = proxySM.ViewStatus(enLoc);
            }
            ddLocation.DataSource = liLoc;
            ddLocation.DataTextField = "Location";
            ddLocation.DataValueField = "LocationID";
            ddLocation.DataBind();
            ddLocation.Items.Insert(0, new ListItem("-- Select --", "0"));
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            liLoc = null;
            enLoc = null;
        }
    }
    /// <summary>
    /// Get year from sanction year to sanction year+10
    /// </summary>
    private void GetYear()
    {
        Status enSM = new Status();
        List<Status> liSM = new List<Status>();
        try
        {

            enSM.Action = "Y";
            enSM.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);
            enSM.PageNo = 1;
            enSM.PageSize = 10;
            
            using (SchemeMonitorBLLClient proxyItem = new SchemeMonitorBLLClient())
            {
                liSM = proxyItem.ViewStatus(enSM);

            }
            ddYear.Items.Clear();
            
            for (int year = Convert.ToInt32(liSM[0].Year); year <= Convert.ToInt32(liSM[0].Year) + 10; year++)
            {
                ddYear.Items.Add(year.ToString());
            }
            ddYear.Items.Insert(0, new ListItem("-- Select --", "0"));
          
         
            

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enSM = null;
            liSM = null;
        }
    }
    /// <summary>
    /// Get scheme name for dropdown
    /// </summary>
    private void GetScheme()
    {
        Status enSM = new Status();
        List<Status> liSM = new List<Status>();
        try
        {

            enSM.Action = "SN";
            enSM.LocationID = Convert.ToInt32(ddLocation.SelectedValue);
            enSM.StateID = Convert.ToInt32(ddLocation.SelectedValue);
            enSM.PageNo = 1;
            enSM.PageSize = 10;

            using (SchemeMonitorBLLClient proxyItem = new SchemeMonitorBLLClient())
            {
                liSM = proxyItem.ViewStatus(enSM);

            }
            ddSchemeName.DataSource = liSM;
            ddSchemeName.DataTextField = "SchmName";
            ddSchemeName.DataValueField = "SchmMastId";

            ddSchemeName.DataBind();
            ddSchemeName.Items.Insert(0, new ListItem("-- Select --", "0"));

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enSM = null;
            liSM = null;
        }
    }
    /// <summary>
    /// Get scheme detail for selected scheme
    /// </summary>
    private void GetSchemeDetails()
    {
        Status enSM = new Status();
        List<Status> liSM = new List<Status>();
        try
        {

            enSM.Action = "SD";
            enSM.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);
            enSM.PageNo = 1;
            enSM.PageSize = 10;

            using (SchemeMonitorBLLClient proxyItem = new SchemeMonitorBLLClient())
            {
                liSM = proxyItem.ViewStatus(enSM);

            }
            if (liSM.Count > 0)
            {
                divSchemeDetails.Visible = true;
                gvSchemeDetails.DataSource = liSM;
                gvSchemeDetails.DataBind();

            }
            else
            {
                divSchemeDetails.Visible =false;
            }

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enSM = null;
            liSM = null;
        }
    }
   
    /// <summary>
    /// Get Monthly Progress Top 3
    /// </summary>
    private void GetProgressDetails()
    {
        Status enSM = new Status();
        List<Status> liSM = new List<Status>();
        try
        {

            enSM.Action = "MP";
            enSM.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);
            enSM.PageNo = 1;
            enSM.PageSize = 10;

            using (SchemeMonitorBLLClient proxyItem = new SchemeMonitorBLLClient())
            {
                liSM = proxyItem.ViewStatus(enSM);

            }
            if (liSM.Count > 0)
            {
                divMProgressDetrails.Visible = true;
                gvMProgDetails.DataSource = liSM;
                gvMProgDetails.DataBind();

            }
            else
            {
                divMProgressDetrails.Visible = false;
            }

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enSM = null;
            liSM = null;
        }
    }
    /// <summary>
    /// Vaalidate all controls before submit
    /// </summary>
    /// <returns></returns>
    private string ValidateControls()
    {
        if (ddState.SelectedValue == "0" || ddState.SelectedIndex == 0)
        {
            return ddState.ClientID + ";Please select State";
        }
        if (ddLocation.SelectedValue == "0" || ddLocation.SelectedIndex == 0)
        {
            return ddLocation.ClientID + ";Please select Location";
        }
        if (ddSchemeName.SelectedValue == "0" || ddSchemeName.SelectedIndex ==0)
        {
            return ddSchemeName.ClientID+";Please select Scheme Name";
        }
        if (ddYear.SelectedValue == "0")
        {
            return ddYear.ClientID+";Please select Year";
        }
        if (ddMonth.SelectedValue == "0")
        {
            return ddMonth.ClientID + ";Please select Month";
        }
        if (txtFinancialProg.Text.Trim() == string.Empty)
        {
            return txtFinancialProg.ClientID + ";Please enter Financial progress";
        }
        else
        {
            if (CommonHelper.ValidateTextbox_First_Char(txtFinancialProg, "Financial Progress ") != "PASS")
            {
                return txtFinancialProg.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtFinancialProg, "Financial Progress ");
            }

        }
        //if (ddPhysicalProg.SelectedValue == "0")
        //{
        //    return ddPhysicalProg.ClientID + ";Please select Physical progress";
        //}
        if (txtPhyProg.Text.Trim() == string.Empty)
        {
            return txtPhyProg.ClientID + ";Please enter Physical Progress";
        }
        if (fuDprDetails.HasFile)
        {
            if (ValidateFileUploadDocumentDetail(fuDprDetails) != "PASS")
            {

                return fuDprDetails.ClientID + ";" + ValidateFileUploadDocumentDetail(fuDprDetails);
            }
            if (UploadFileSize(fuDprDetails) != "PASS")
            {

                return fuDprDetails.ClientID + ";" + UploadFileSize(fuDprDetails);
            }

        }
        if (fuMBDetail.HasFile)
        {
            if (ValidateFileUploadDocumentDetail(fuMBDetail) != "PASS")
            {

                return fuMBDetail.ClientID + ";" + ValidateFileUploadDocumentDetail(fuMBDetail);
            }
            if (UploadFileSize(fuMBDetail) != "PASS")
            {

                return fuMBDetail.ClientID + ";" + UploadFileSize(fuMBDetail);
            }

        }
        if (fuBillDetail.HasFile)
        {
            if (ValidateFileUploadDocumentDetail(fuBillDetail) != "PASS")
            {

                return fuBillDetail.ClientID + ";" + ValidateFileUploadDocumentDetail(fuBillDetail);
            }
            if (UploadFileSize(fuBillDetail) != "PASS")
            {

                return fuBillDetail.ClientID + ";" + UploadFileSize(fuBillDetail);
            }

        }
        if (fuUC.HasFile)
        {
            if (ValidateFileUploadCertificate(fuUC) != "PASS")
            {

                return fuUC.ClientID + ";" + ValidateFileUploadCertificate(fuUC);
            }
            if (UploadFileSize(fuUC) != "PASS")
            {

                return fuUC.ClientID + ";" + UploadFileSize(fuUC);
            }

        }
        if (fuBL.HasFile)
        {
            if (ValidateFileUploadCertificate(fuBL) != "PASS")
            {

                return fuBL.ClientID + ";" + ValidateFileUploadCertificate(fuBL);
            }
            if (UploadFileSize(fuBL) != "PASS")
            {

                return fuBL.ClientID + ";" + UploadFileSize(fuBL);
            }

        }
        if (fileUploadImg.HasFile)
        {
            if (ValidateFileUploadImg(fileUploadImg) != "PASS")
            {

                return fileUploadImg.ClientID + ";" + ValidateFileUploadCertificate(fileUploadImg);
            }
            if (UploadFileSize(fileUploadImg) != "PASS")
            {

                return fileUploadImg.ClientID + ";" + UploadFileSize(fileUploadImg);
            }

        }
        if (txtRemarks.Text.Trim() == string.Empty)
        {
            return txtRemarks.ClientID + ";Please enter Remarks";
        }
        else
        {
            if (CommonHelper.ValidateTextbox_First_Char(txtRemarks, "Remarks ") != "PASS")
            {
                return txtRemarks.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRemarks, "Remarks ");
            }

        }
       

        return "1";
    }

    protected string ValidateFileUploadDocumentDetail(FileUpload ctrl)
    {


        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(ctrl.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".docx", ".doc", ".pdf",".xlsx",".xls" };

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
            return "Invalid format. Please choose docx,doc,pdf,xlsx,xls file format!!!";
        }


    }
    protected string ValidateFileUploadImg(FileUpload ctrl)
    {


        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(ctrl.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".jpg", ".jpeg", ".png", ".gif"};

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
            return "Invalid format. Please choose jpg,jpeg,png,gif file format!!!";
        }


    }
    protected string ValidateFileUploadCertificate(FileUpload ctrl)
    {


        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(ctrl.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".doc", ".docx", ".pdf" };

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
    /// <summary>
    /// Add status 
    /// </summary>
    private void AddStatus()
    {
        Status enSM = new Status();
    
        int intOut = 0;
        string strMsg=string.Empty;
        string MaxID = string.Empty;
        try
        {

            //enSM.Action = "V";
            //enSM.SchmMastId = Convert.ToInt32(Request.QueryString["SId"]);

            if ((strMsg = ValidateControls()) == "1")
            {
                enSM.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);
                enSM.Year = Convert.ToInt32(ddYear.SelectedValue);
                enSM.Month = Convert.ToInt32(ddMonth.SelectedValue);
                enSM.FinancialProgress = Convert.ToDecimal(txtFinancialProg.Text.Trim());
               // enSM.PhysicalProgress = Convert.ToInt32(ddPhysicalProg.SelectedValue);
                enSM.PhyProg = txtPhyProg.Text.Trim();
                enSM.Remarks = txtRemarks.Text.Trim();
                if (fileUploadImg.HasFile)
                {
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    string a = fileUploadImg.PostedFile.FileName;
                    var FileExtension = System.IO.Path.GetExtension(fileUploadImg.PostedFile.FileName);

                    string NewFileName = MaxID + Convert.ToString(FileExtension);
                    ViewState["PicName"] = NewFileName;
                    enSM.Image = NewFileName;
                }
                else
                {
                    ViewState["PicName"] = hdnImage.Value;

                    enSM.Image = hdnImage.Value;
                }

                //---------------------
                if (fuBillDetail.HasFile)
                {
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    string a = fileUploadImg.PostedFile.FileName;
                    var FileExtension = System.IO.Path.GetExtension(fuBillDetail.PostedFile.FileName);

                    string NewFileName = MaxID + Convert.ToString(FileExtension);
                    hdnBillDetail.Value = NewFileName;
                    enSM.BillDetail= NewFileName;
                }
                else
                {
                   // ViewState["PicName"] = hdnImage.Value;
                    enSM.BillDetail = hdnBillDetail.Value;
                }


                if (fuDprDetails.HasFile)
                {
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    string a = fuDprDetails.PostedFile.FileName;
                    var FileExtension = System.IO.Path.GetExtension(fuDprDetails.PostedFile.FileName);

                    string NewFileName = MaxID + Convert.ToString(FileExtension);
                    hdnDrpDetail.Value = NewFileName;
                    enSM.DRPDetail = NewFileName;
                }
                else
                {
                    
                    enSM.DRPDetail = hdnDrpDetail.Value;
                }


                if (fuMBDetail.HasFile)
                {
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    string a = fuMBDetail.PostedFile.FileName;
                    var FileExtension = System.IO.Path.GetExtension(fuMBDetail.PostedFile.FileName);

                    string NewFileName = MaxID + Convert.ToString(FileExtension);

                    hdnMBDetail.Value = NewFileName;
                    enSM.MBDetail = NewFileName;
                }
                else
                {

                    enSM.MBDetail = hdnMBDetail.Value;
                }


                if (fuUC.HasFile)
                {
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    string a = fuUC.PostedFile.FileName;
                    var FileExtension = System.IO.Path.GetExtension(fuUC.PostedFile.FileName);

                    string NewFileName = MaxID + Convert.ToString(FileExtension);

                    hdnUC.Value = NewFileName;
                    enSM.UCDetail= NewFileName;
                }
                else
                {
                  
                    enSM.UCDetail = hdnUC.Value;
                }
                if (fuBL.HasFile)
                {
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    string a = fuBL.PostedFile.FileName;
                    var FileExtension = System.IO.Path.GetExtension(fuBL.PostedFile.FileName);

                    string NewFileName = MaxID + Convert.ToString(FileExtension);
                    hdnBL.Value = NewFileName;
                    enSM.BlackList = NewFileName;
                }
                else
                {
                    
                    enSM.BlackList = hdnBL.Value;
                }
                enSM.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                if (hdnId.Value == "0")
                {
                    enSM.Action = "A";
                    using (SchemeMonitorBLLClient proxyItem = new SchemeMonitorBLLClient())
                    {
                        strMsg = proxyItem.AddStatus(enSM);

                    }
                    
                  
                    if(strMsg=="1" || strMsg=="2")
                    {
                          //The below commented code was the previous existing code
                         //FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/PropertyManagement/" + ViewState["PicName"].ToString()));
                         //Below code is added by Gayatri Prasad Das for Upload crop image in the folder, while uploading Photo 
                        ImageCrop(fileUploadImg, Server.MapPath("~/Files/SchemeMonitor/"), ViewState["PicName"].ToString(), System.IO.Path.GetExtension(fileUploadImg.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnBillDetail.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnBillDetail.Value);
                        }
                        fuBillDetail.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnBillDetail.Value);
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnDrpDetail.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnDrpDetail.Value);
                        }
                        fuDprDetails.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnDrpDetail.Value);
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnMBDetail.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnMBDetail.Value);
                        }
                        fuMBDetail.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnMBDetail.Value);
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnUC.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnUC.Value);
                        }
                        fuUC.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnUC.Value);
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnBL.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnBL.Value);
                        }
                        fuUC.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnBL.Value);
                    }
                    if (int.TryParse(strMsg, out intOut))
                    {
                        strMsg = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    }
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg + "');window.location='AddStatus.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                else
                {
                    enSM.Action = "U";
                    enSM.StatusId = Convert.ToInt32(hdnId.Value);
                    using (SchemeMonitorBLLClient proxyItem = new SchemeMonitorBLLClient())
                    {
                        strMsg = proxyItem.AddStatus(enSM);

                    }
                   
                    System.IO.File.Delete(Server.MapPath("~/Files/SchemeMonitor/" + hdnImage.Value));
                    ImageCrop(fileUploadImg, Server.MapPath("~/Files/SchemeMonitor/"), ViewState["PicName"].ToString(), System.IO.Path.GetExtension(fileUploadImg.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));
                    if (strMsg == "1" || strMsg == "2")
                    {
                        //The below commented code was the previous existing code
                        //FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/PropertyManagement/" + ViewState["PicName"].ToString()));
                        //Below code is added by Gayatri Prasad Das for Upload crop image in the folder, while uploading Photo 
                        ImageCrop(fileUploadImg, Server.MapPath("~/Files/SchemeMonitor/"), ViewState["PicName"].ToString(), System.IO.Path.GetExtension(fileUploadImg.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnBillDetail.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnBillDetail.Value);
                        }
                        fuBillDetail.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnBillDetail.Value);
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnDrpDetail.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnDrpDetail.Value);
                        }
                        fuDprDetails.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnDrpDetail.Value);
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnMBDetail.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnMBDetail.Value);
                        }
                        fuMBDetail.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnMBDetail.Value);
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnUC.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnUC.Value);
                        }
                        fuUC.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnUC.Value);
                        if (File.Exists(Server.MapPath("~/Files/SchemeMonitor/") + hdnBL.Value))
                        {
                            File.Delete(Server.MapPath("~/Files/SchemeMonitor/") + hdnBL.Value);
                        }
                        if (hdnBL.Value != "")
                        {
                            fuBL.SaveAs(Server.MapPath("~/Files/SchemeMonitor/") + hdnBL.Value);
                        }
                    }
                    if (int.TryParse(strMsg, out intOut))
                    {
                        strMsg = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    }
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMsg + "');window.location='ViewStatus.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", strMsg.Split(';')[0]+".focus();alert('" + strMsg.Split(';')[1] + "');", true);
            }
            

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enSM = null;
            
        
            strMsg=null;
        }

    }
    private void GetData()
    {
        Status enSM = new Status();
        List<Status> liSM = new List<Status>();
        try
        {

            enSM.Action = "V";
            //enSM.SchmMastId = Convert.ToInt32(Request.QueryString["SId"]);
            enSM.StatusId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["SId"]));
            enSM.PageNo = 1;
            enSM.PageSize = 10;

            using (SchemeMonitorBLLClient proxyItem = new SchemeMonitorBLLClient())
            {
                liSM = proxyItem.ViewStatus(enSM);

            }
            if (liSM.Count > 0)
            {



                //GetState();
                //ddLocation.SelectedValue = "34";
                //GetLocation();
                ddLocation.SelectedValue = liSM[0].LocationID.ToString();
                GetScheme();
                ddSchemeName.SelectedValue = liSM[0].SchmMastId.ToString();
                GetYear();
                ddYear.SelectedValue = liSM[0].Year.ToString();
                ddMonth.SelectedValue = liSM[0].Month.ToString();
                GetSchemeDetails();
                GetProgressDetails();
                hdnImage.Value = liSM[0].Image.ToString();
                hdnBillDetail.Value = liSM[0].BillDetail.ToString();
                hdnDrpDetail.Value = liSM[0].DRPDetail.ToString();
                hdnUC.Value = liSM[0].UCDetail.ToString();
                hdnMBDetail.Value = liSM[0].MBDetail.ToString();
                hdnBL.Value = liSM[0].BlackList.ToString();
                hdnId.Value = liSM[0].StatusId.ToString();
                txtFinancialProg.Text = liSM[0].FinancialProgress.ToString();
                txtReEnterFP.Text = liSM[0].FinancialProgress.ToString();
                //ddPhysicalProg.SelectedValue = liSM[0].PhysicalProgress.ToString();
                txtPhyProg.Text = liSM[0].PhyProg.ToString();
                txtRemarks.Text = liSM[0].Remarks.ToString();
                imgUpload.ImageUrl = @"../Files/SchemeMonitor/" + liSM[0].Image.ToString();
               
              



            }

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            enSM = null;
            liSM = null;
        }
    }
    #endregion
    #region "Crop Image"
    /// <summary>
    /// Crop Image as per required size ==============================
    /// </summary>
    /// <param name="fup_photo">Provide file upload control name</param>
    /// <param name="File_Name">Provide Name without extension</param>
    /// <returns>File name</returns>
    private void ImageCrop(FileUpload fup_photo, string FilePath, string File_Name = null, string File_extenson = null, int max_width = 200, int max_Height = 180)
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
   

    protected void ddLocation_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetScheme();
    }
    protected void ddSchemeName_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetYear();
        GetSchemeDetails();
        GetProgressDetails();
    }
   
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddStatus();
    }
    protected void gvMProgDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[1].Text == "1")
            {
                e.Row.Cells[1].Text = "Jan";
            }
            else if (e.Row.Cells[1].Text == "2")
            {
                e.Row.Cells[1].Text = "Feb";
            }
            else if (e.Row.Cells[1].Text == "3")
            {
                e.Row.Cells[1].Text = "Mar";
            }
            else if (e.Row.Cells[1].Text == "4")
            {
                e.Row.Cells[1].Text = "Apr";
            }
            else if (e.Row.Cells[1].Text == "5")
            {
                e.Row.Cells[1].Text = "May";
            }
            else if (e.Row.Cells[1].Text == "6")
            {
                e.Row.Cells[1].Text = "Jun";
            }
            else if (e.Row.Cells[1].Text == "7")
            {
                e.Row.Cells[1].Text = "Jul";
            }
            else if (e.Row.Cells[1].Text == "8")
            {
                e.Row.Cells[1].Text = "Aug";
            }
            else if (e.Row.Cells[1].Text == "9")
            {
                e.Row.Cells[1].Text = "Sep";
            }
            else if (e.Row.Cells[1].Text == "10")
            {
                e.Row.Cells[1].Text = "Oct";
            }
            else if (e.Row.Cells[1].Text == "11")
            {
                e.Row.Cells[1].Text = "Nov";
            }
            else if (e.Row.Cells[1].Text == "12")
            {
                e.Row.Cells[1].Text = "Dec";
            }
            
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (hdnId.Value == "0")
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='AddStatus.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='ViewStatus.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
    }
}