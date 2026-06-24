#region Page Info
//**********************************************************************************************
// File Name             : VerifyOrder.aspx.cs
// Description           : This page is used to submit verify report 
// Created by            :  Subhashree Chinaray
// Created on            :  29/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Globalization;
using CommonService;
using System.ServiceModel;
using System.IO;
public partial class OnlneAflsnApval_VerifyOrder : System.Web.UI.Page
{
    #region MemberVariable
    AgencyRegistration objAgent = new AgencyRegistration();
    List<AgencyRegistration> list = new List<AgencyRegistration>();
    string message, MaxID, NewFileName, strRetval, strresult = string.Empty;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["AgencyId"]))
        {
            hdnAgencyId.Value = Request.QueryString["AgencyId"];
        }
    }

    protected string ValidateFileUpload()
    {
        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(FULVerificationFile.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".docx", ".doc", ".pdf"};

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

    protected string UploadFileSize()
    { //check file size up to 5 MB
        decimal size = Math.Round(((decimal)FULVerificationFile.PostedFile.ContentLength / (decimal)(1024 * 1024)), 2);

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
           
            if (txtRemarks.Text != string.Empty)
            {
                if (txtRemarks.Text[0] == '!' || txtRemarks.Text[0] == '@' || txtRemarks.Text[0] == '#' || txtRemarks.Text[0] == '$' || txtRemarks.Text[0] == '%' || txtRemarks.Text[0] == '^' || txtRemarks.Text[0] == '&' ||
                txtRemarks.Text[0] == '*' || txtRemarks.Text[0] == '(' || txtRemarks.Text[0] == ')' || txtRemarks.Text[0] == '-' || txtRemarks.Text[0] == '_' || txtRemarks.Text[0] == '+' || txtRemarks.Text[0] == '=' ||
                txtRemarks.Text[0] == '{' || txtRemarks.Text[0] == '}' || txtRemarks.Text[0] == '[' || txtRemarks.Text[0] == ']' || txtRemarks.Text[0] == '|' || txtRemarks.Text[0] == ';' || txtRemarks.Text[0] == ':' ||
                txtRemarks.Text[0] == '?' || txtRemarks.Text[0] == ',' || txtRemarks.Text[0] == '.' || txtRemarks.Text[0] == '/' || txtRemarks.Text[0] == '\\' ||
                txtRemarks.Text[0] == '~' || txtRemarks.Text[0] == '`' || txtRemarks.Text[0] == '\'' || txtRemarks.Text[0] == '\"')
                {

                    return txtRemarks.ClientID + ";Cannot allow special characters in 1st place of Remarks !";

                }

                TextBox1.Text = Server.HtmlDecode(txtRemarks.Text);
                if (CommonHelper.ValidateCKEditor_NonMandatory(TextBox1, "Description ") != "PASS")
                {

                    return txtRemarks.ClientID + ";" + CommonHelper.ValidateCKEditor_NonMandatory(TextBox1, "Remarks ");
                }



            }
           
            return "1";
        }
        catch { return FULVerificationFile.ClientID + "; Sorry ! You can not submit verification !"; }
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {

                objAgent = new AgencyRegistration();
                objAgent.Action = "VO";
                objAgent.intAgencyId = Convert.ToInt32(Request.QueryString["AgencyId"]);
                objAgent.vchVerifiedRemark = txtRemarks.Text;
                if (FULVerificationFile.HasFile)
                {

                    if (ValidateFileUpload() != "PASS")
                    {

                        FULVerificationFile.Focus();
                        ScriptManager.RegisterStartupScript(btnApprove, this.GetType(), "Myalert", "alert('" + ValidateFileUpload() + "'); ", true);
                        return;
                    }
                    else if (UploadFileSize() != "PASS")
                    {
                        FULVerificationFile.Focus();
                        ScriptManager.RegisterStartupScript(btnApprove, this.GetType(), "Myalert", "alert('" + UploadFileSize() + "'); ", true);
                        return;

                    }


                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        MaxID = proxy.GetMaxUploadId("A").ToString();
                    }
                    var FileExtension = System.IO.Path.GetExtension(FULVerificationFile.PostedFile.FileName);

                    NewFileName = MaxID + Convert.ToString(FileExtension);
                    ViewState["PicName"] = NewFileName;
                    objAgent.vchVerifiedFile = NewFileName;
                }

                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {

                    strresult = proxy.ManageAgencyRegd(objAgent);


                }
            }
            else
            {

                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
                return;
            }

            if (strresult == "1")
            {

                try
                {
                    if (!string.IsNullOrEmpty(NewFileName))
                    {
                        FULVerificationFile.SaveAs(Server.MapPath("~/Files/AgencyRegd/" + ViewState["PicName"].ToString()));
                    }
                   
                }
                catch (FaultException ex)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);

                }
                // FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TourPackage/" + ViewState["PicName"].ToString()));
                
            }


            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));





            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');top.hidePageModal({reload:true});", true);


        }

        catch (Exception ex) { throw ex; }
        finally { objAgent = null; }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "top.hidePageModal({reload:true});", true);

    }
}