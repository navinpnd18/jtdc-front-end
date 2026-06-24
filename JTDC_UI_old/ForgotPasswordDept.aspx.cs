using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Security.Cryptography;
using ManageUserSVC;
using System.Configuration;
using esms_client;
using MailEngine;

public partial class ForgotPasswordDept : System.Web.UI.Page
{
    #region Member Variable
    ManageUserE obj = new ManageUserE();
    List<ManageUserE> lst = new List<ManageUserE>();
    public string Password, message, strRetval = string.Empty;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    bool mailFlag = true;
    bool smsFlag = true;
    #endregion
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        LoginButton.Attributes.Add("onclick", "return validation();");
        if (!IsPostBack)
        {

            txtUserID.Attributes.Add("autocomplete", "off");
            txtEmail.Attributes.Add("autocomplete", "off");

            txtUserID.Attributes.Add("readonly", "true");
            txtEmail.Attributes.Add("readonly", "true");
            //Response.Redirect("SessionTimeout.aspx");
            Session.Abandon();
            showRandomText();

        }

    }
    #endregion

    #region Button Click
    protected void Login1_Authenticate(object sender, EventArgs e)
    {
        try
        {
            if (txtRandno.Text == Convert.ToString(ViewState["strCodee"]))
            {

                obj = new ManageUserE();
                Password = GetRandomText();
                using (ManageUserBalClient proxy = new ManageUserBalClient())
                {
                    obj.Action = "MC";
                    obj.vchUserName = txtUserID.Text;
                    obj.EmailId = txtEmail.Text;
                    obj.NewPassword = GenerateHash(Password);
                    strRetval = proxy.ManageVisitor(obj);
                    string[] array = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(array[0]));
                    showRandomText();
                    if (array[0].ToString() == "17")
                    {

                        ////configure SMS
                        SMSGateway objGateway = new SMSGateway();

                        try
                        {

                            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
                            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
                            SMSGetwayTour.sendSingleSMS(array[1], "Your password has already changed. The new password is " + Password + ". Use new password to login the application .");

                        }
                        catch (Exception)
                        {
                            smsFlag = false;
                        }
                       

                        

                        /////// Configure email id

                        //Using Web Mail

                        string From = TICEmail;
                        string To = txtEmail.Text;
                        string mailbody = "Your password has already changed. The new password is " + Password + ". Use new password to login the application.";

                        try
                        {
                            CommonHelper.SendEMail(From, To, "Reset Password", null,mailbody,"","");
                            // SendEMail(TICEmail, hdnHtlManagerMail.Value, "Hotel Booking Confirmation", mailbody, "", "");
                            // mail.SendMail("Hotel Booking Confirmation", From, To, mailbody);
                        }
                        catch (Exception)
                        {
                            mailFlag = false;
                        }


                        //Using Mail Engine

                        //////CommonMail mail = new CommonMail();
                        ////try
                        ////{
                            
                        ////    // SendEMail(TICEmail, hdnHtlManagerMail.Value, "Hotel Booking Confirmation", mailbody, "", "");
                        ////    mail.SendMail("Reset Password", From, To, mailbody);
                        ////}
                        ////catch (Exception)
                        ////{
                        ////    mailFlag = false;
                        ////}

                        clearField();



                    }

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                    if (array[0].ToString() == "16")
                    {

                        txtUserID.Focus();
                        return;
                    }
                }

            }
            else
            {
                //ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('Captcha was incorrect!!! Try again');", true);
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Captcha was incorrect!!! Try again');", true);
                txtRandno.Focus();
                txtRandno.Text = string.Empty;
                
            }
            showRandomText();
        }
        catch (Exception ex)
        {
            obj = null; strRetval = null;
            throw new Exception(ex.Message);

        }
        finally { obj = null; }
        showRandomText();

    }

    #endregion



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
    #region "Generate RandomText"
    private string GetRandomText()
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
    #endregion
    #region Refresh Captcha
    protected void imgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        showRandomText();
    }

    #endregion
    #region Captcha Code
    private void showRandomText()
    {
        txtRandno.Text = "";
        string strCode = GetRandomText();
        //GetImage(strCode);
        //Response.Redirect("Captcha.aspx?id=" + strCode);
        imgCapcha.ImageUrl = "Captcha.aspx?id=" + strCode;
        ViewState["strCodee"] = strCode;
    }
    #endregion

    #region Member Function
    private void clearField()
    {
        txtEmail.Text = string.Empty;
        txtUserID.Text = string.Empty;
    }
    #endregion
}