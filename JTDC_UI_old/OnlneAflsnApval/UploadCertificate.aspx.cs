#region Page Info
//**********************************************************************************************
// File Name             : UploadCertificate.aspx
// Description           : This page is used to upload signed certificate
// Created by            :  Subhashree Chinaray
// Created on            :  16/08/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **************************************************************************************************************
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
using System.Text;
using System.Security.Cryptography;
using esms_client;
using System.Configuration;
public partial class OnlneAflsnApval_UploadCertificate : System.Web.UI.Page
{
    #region MemberVariable
    AgentAffiliationE objAgent = new AgentAffiliationE();
    AgentAffiliationE objAgnt = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string message, MaxID, NewFileName, strRetval,strrUseresult, strresult = string.Empty;
    string username = string.Empty;
    string pwd = string.Empty;
    string MDEmail = ConfigurationManager.AppSettings["MDEmail"];
    bool smsFlag = true;
    bool mailFlag = true;
    string[] strresultArray;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["AffId"]))
        {
            hdnaffilid.Value = Request.QueryString["AffId"];
            GetData();
        }
    }
    protected string ValidateFileUpload()
    {
        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(FULVerificationFile.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".pdf",".jpg",".jpeg",".gif",".png" };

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
            return "Invalid format. Please choose pdf, jpg, jpeg, gif, png file format!!!";
        }


    }

    protected string UploadFileSize()
    { //check file size up to 2 MB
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

            if (txtActionInfo.Text != string.Empty)
            {
                if (txtActionInfo.Text[0] == '!' || txtActionInfo.Text[0] == '@' || txtActionInfo.Text[0] == '#' || txtActionInfo.Text[0] == '$' || txtActionInfo.Text[0] == '%' || txtActionInfo.Text[0] == '^' || txtActionInfo.Text[0] == '&' ||
                txtActionInfo.Text[0] == '*' || txtActionInfo.Text[0] == '(' || txtActionInfo.Text[0] == ')' || txtActionInfo.Text[0] == '-' || txtActionInfo.Text[0] == '_' || txtActionInfo.Text[0] == '+' || txtActionInfo.Text[0] == '=' ||
                txtActionInfo.Text[0] == '{' || txtActionInfo.Text[0] == '}' || txtActionInfo.Text[0] == '[' || txtActionInfo.Text[0] == ']' || txtActionInfo.Text[0] == '|' || txtActionInfo.Text[0] == ';' || txtActionInfo.Text[0] == ':' ||
                txtActionInfo.Text[0] == '?' || txtActionInfo.Text[0] == ',' || txtActionInfo.Text[0] == '.' || txtActionInfo.Text[0] == '/' || txtActionInfo.Text[0] == '\\' ||
                txtActionInfo.Text[0] == '~' || txtActionInfo.Text[0] == '`' || txtActionInfo.Text[0] == '\'' || txtActionInfo.Text[0] == '\"')
                {

                    return txtActionInfo.ClientID + ";Cannot allow special characters in 1st place of Remarks !";

                }

            }

            return "1";
        }
        catch { return FULVerificationFile.ClientID + "; Sorry ! You can not Upload Certificate !"; }
    }

    protected void GetData()
    {
        objAgent = new AgentAffiliationE();
        objAgent.Action = "GD";
        objAgent.intaffilId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["AffId"]));

        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgentAffiliation(objAgent);
        }
        foreach (var item in list)
        {

            //txtContractStrted.Text = item.dtmcontractstarteddt;
            //txtContractEnded.Text = item.dtmcontractendeddt;
            hdnAgentMob.Value = item.vchMobileNo;
            hdnAgentEmail.Value = item.vchEmailID;
            hdnAgentApplNo.Value = item.vchapplicationNo;
            hdnAgentName.Value = item.vchAgentName;
            hdnAgentAddrss.Value = item.vchAddress;
            hdnAgentId.Value = item.intAgentID.ToString();

        }
    }
    private string GetRandomUserNmText()
    {
        StringBuilder randomText = new StringBuilder();
        string alphabets = "abcdefghijklmnopqrstuvwxyz";
        Random r = new Random();
        for (int j = 0; j <= 5; j++)
        {
            randomText.Append(alphabets[r.Next(alphabets.Length)]);
        }
        return randomText.ToString();
    }
    private string GetRandomPwdText()
    {
        StringBuilder randomText = new StringBuilder();
        string alphabets = "abcdefghijklmnopqrstuvwxyz123456789";
        Random r = new Random();
        for (int j = 0; j <= 5; j++)
        {
            randomText.Append(alphabets[r.Next(alphabets.Length)]);
        }
        return randomText.ToString();
    }

    #region "Generate HashCode"
    private string GenerateHash(string SourceText)
    {
        UTF8Encoding Ue = new UTF8Encoding();
        string pwdString = null;
        MD5CryptoServiceProvider Md5 = new MD5CryptoServiceProvider();
        byte[] ByteHash = Md5.ComputeHash(Ue.GetBytes(SourceText));
        pwdString = BitConverter.ToString(ByteHash);
        pwdString = pwdString.Replace("-", null);
        return pwdString;
    }
    #endregion
    //Generate random UserName and Pwd and check duplicate UserName
    public string GenerateUser()
    {
        username = GetRandomUserNmText();

        pwd = GetRandomPwdText();

        objAgnt = new AgentAffiliationE();
        objAgnt.Action = "GU";
        objAgnt.vchContactPerson = username;
        objAgnt.vchAccountNo = GenerateHash(pwd); ;
        objAgnt.vchAgentName = hdnAgentName.Value;
        objAgnt.vchMobileNo = hdnAgentMob.Value;
        objAgnt.vchEmailID = hdnAgentEmail.Value;
        objAgnt.vchAddress = hdnAgentAddrss.Value;
        objAgnt.PropertyID = Convert.ToInt32(hdnAgentId.Value);//Agent ID
        objAgnt.vchAadharNo = pwd;
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {

            strrUseresult = proxy.ManageAgentAffiliation(objAgnt);

        }
        return strrUseresult;
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {
            if ((strRetval = ValidateAll()) == "1")
             {

                objAgent = new AgentAffiliationE();
                objAgent.Action = "UPC";
                objAgent.intaffilId = Convert.ToInt32(hdnaffilid.Value);
                objAgent.vchRemark = txtActionInfo.Text;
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
                    objAgent.vchSignedCertiNm = NewFileName;
                }

                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {

                    strresult = proxy.ManageAgentAffiliation(objAgent);
                    strresultArray = strresult.Split(',');

                }
            }
            else
            {

                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
                return;
            }
            btnApprove.Enabled = false;
            btnCancel.Enabled = false;
            if (strresultArray[0] == "1")
            {

                try
                {
                    if (!string.IsNullOrEmpty(NewFileName))
                    {
                        FULVerificationFile.SaveAs(Server.MapPath("~/Files/Affiliation/" + ViewState["PicName"].ToString()));
                    }

                }
                catch (FaultException ex)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);

                }
                // FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TourPackage/" + ViewState["PicName"].ToString()));

            }

            btnApprove.Enabled = false;
            btnCancel.Enabled = false;
            //****************************************************User creation**************************************************
            ////strRetval = GenerateUser();
            ////if (strRetval != "1")
            ////{
            ////    GenerateUser();
            ////}

           
            do
            {
                strRetval = GenerateUser();
            }
            while (strRetval != "1");
           
            //****************************************************User creation**************************************************


            if (strresultArray[1] == "0")
            {


                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                try
                {
                    ConfigureSMSForAgentAffiliation();
                }
                catch (Exception)
                {
                    smsFlag = false;
                }

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                ///----------------------------------------------------------------------------Send Mail----------------------------------------------------------------------------
                //===========================================================================================================================================

                string From = MDEmail;
                string To = hdnAgentEmail.Value;
                string mailbody = "Dear applicant, your payment has been approved successfully. Please download your certificate using your Acknowledgement No <b>" + hdnAgentApplNo.Value + "</b> in \"Track Status\". User Name: <b>" + username + "</b> & Password: <b>" + pwd + "</b> for online booking of JTDCL services. Thank You";
                //"Congratulation! Your affiliation number <b>" + hdnAgentApplNo.Value + "</b> has been authorized successfully, now you are authorized Booking Sales Agent for the period of <b>" + txtContractStrted.Text + "</b> to <b>" + txtContractEnded.Text + "</b> . You can use our online services for tourist as per JTDC terms and condition.</b> UserName is <b>" + username + "</b> Password is  <b>" + pwd + "<b>";
                // 
                //PopulateBody(lblAck.Text);

                ////CommonMail mail = new CommonMail();
                try
                {
                    CommonHelper.SendEMail(From, To, "Sales Agent Affiliation Confirmation", null, mailbody, From, "");
                    //mail.SendMail("Agent Affiliation Confirmation", From, To, mailbody);
                }
                catch (Exception)
                {
                    mailFlag = false;
                }
                //===========================================================================================================================================


            }

            else // renewal record
            {
                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                try
                {
                    ConfigureSMSForAgentAffiliationRenewal();
                }
                catch (Exception)
                {
                    smsFlag = false;
                }

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------


                ///----------------------------------------------------------------------------Send Mail----------------------------------------------------------------------------
                //===========================================================================================================================================

                string From = MDEmail;
                string To = hdnAgentEmail.Value;
                string mailbody = "Dear applicant, your payment has been approved successfully. Please download your certificate using your Acknowledgement No <b>" + hdnAgentApplNo.Value + "</b> in \"Track Status\".  Thank You";
                //"Congratulation! Your affiliation number <b>" + hdnAgentApplNo.Value + "</b> has been authorized successfully, now you are authorized Booking Sales Agent for the period of <b>" + txtContractStrted.Text + "</b> to <b>" + txtContractEnded.Text + "</b> . You can use our online services for tourist as per JTDC terms and condition.</b> UserName is <b>" + username + "</b> Password is  <b>" + pwd + "<b>";
                // 
                //PopulateBody(lblAck.Text);

                ////CommonMail mail = new CommonMail();
                try
                {
                    CommonHelper.SendEMail(From, To, "Sales Agent Affiliation Confirmation", null, mailbody, From, "");
                    //mail.SendMail("Agent Affiliation Confirmation", From, To, mailbody);
                }
                catch (Exception)
                {
                    mailFlag = false;
                }
                //===========================================================================================================================================




            }



            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresultArray[0]));

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');top.hidePageModal({reload:true});", true);


        }

        catch (Exception ex) { throw ex; }
        finally { objAgent = null; }
    }

    protected void ConfigureSMSForAgentAffiliation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);

            //Message To Affiliated User<b>
            SMSGetwayTour.sendSingleSMS(hdnAgentMob.Value, " Your certificate has been generated. Please download your certificate using Acknowledgement No in \"Track Status\" link. UserName: " + username + " & Password: " + pwd + ". Thank You");
            //(hdnAgentMob.Value, " Sales Agent Affiliation bearing Application No " + hdnAgentApplNo.Value + " whose Contract Start Date is " + txtContractStrted.Text + " and Contract End Date is " + txtContractEnded.Text + " UserName is " + username + " Password is  " + pwd + "");
            //
            // Message To MD JTDC
            // SMSGetwayTour.sendSingleSMS(MDJTDCMobileNo, " Agent Affiliation bearing Application No " + hdnAgentApplNo.Value + " whose Contract Start Date is " + txtContractStrted.Text + " and Contract End Date is " + txtContractEnded.Text);

        }
        catch (Exception ex)
        {
            throw ex;
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }





    protected void ConfigureSMSForAgentAffiliationRenewal()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);

            //Message To Affiliated User<b>
            SMSGetwayTour.sendSingleSMS(hdnAgentMob.Value, " Your certificate has been generated. Please download your certificate using Acknowledgement No in \"Track Status\" link.Thank You");
            //(hdnAgentMob.Value, " Sales Agent Affiliation bearing Application No " + hdnAgentApplNo.Value + " whose Contract Start Date is " + txtContractStrted.Text + " and Contract End Date is " + txtContractEnded.Text + " UserName is " + username + " Password is  " + pwd + "");
            //
            // Message To MD JTDC
            // SMSGetwayTour.sendSingleSMS(MDJTDCMobileNo, " Agent Affiliation bearing Application No " + hdnAgentApplNo.Value + " whose Contract Start Date is " + txtContractStrted.Text + " and Contract End Date is " + txtContractEnded.Text);

        }
        catch (Exception ex)
        {
            throw ex;
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }







    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "top.hidePageModal({reload:true});", true);

    }
}