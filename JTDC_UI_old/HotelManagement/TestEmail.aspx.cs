using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using System.Web.Mail;
using System.Net.Mail;
using System.Configuration;
using System.Security.Cryptography.X509Certificates;

public partial class MSME_TestEmail : System.Web.UI.Page
{

    string MailUserName = ConfigurationManager.AppSettings["MailServerUserName"];
    string MailPassword = ConfigurationManager.AppSettings["MailServerPassword"];
    string MailPort = ConfigurationManager.AppSettings["MailPort"];
    string MailHost = ConfigurationManager.AppSettings["ServerName"];
    string certPath = @"E:\JTDC Document\SMS Gateway Certificate\Mail.cer";
    protected void Page_Load(object sender, EventArgs e)
    {
       
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        MailMessage objMailMessage = new MailMessage();
        System.Net.NetworkCredential objSMTPUserInfo = new System.Net.NetworkCredential();
        System.Net.Mail.SmtpClient objSmtpClient = new SmtpClient();
        try
        {
            objMailMessage.From = new MailAddress(MailUserName);
            objMailMessage.To.Add(new MailAddress(Textbox2.Text));
            //if (strCC != "")
            //{
            //    objMailMessage.CC.Add(new MailAddress(strCC));
            //}
            objMailMessage.Subject = "Test mail";
            objMailMessage.Body = Textbox1.Text;
            objMailMessage.IsBodyHtml = true;

            objSmtpClient.Host = MailHost;

            objSMTPUserInfo.UserName = MailUserName;
            objSMTPUserInfo.Password =MailPassword;
            objSmtpClient.Credentials = objSMTPUserInfo;
            objSmtpClient.Port =Convert.ToInt32( MailPort);

            objSmtpClient.EnableSsl = true;
            objSmtpClient.ClientCertificates.Add(X509Certificate.CreateFromCertFile(certPath));
            objSmtpClient.Send(objMailMessage);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objMailMessage = null;
            objSMTPUserInfo = null;
            objSmtpClient = null;
        }
    }
}