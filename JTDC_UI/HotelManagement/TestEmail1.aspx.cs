using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.IO;
using System.Text;
using System.Net.Mime;
using System.Configuration;

public partial class HotelManagement_TestEmail1 : System.Web.UI.Page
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
 Response.Redirect("~/WebPortal/OnlineBooking/HotelBooking/HotelPrintReceipt.aspx?PaymentId=482&BrefNo=012017000451&AuthStatus=0300");
//CommonHelper.SendEMail("", Textbox2.Text, "Test",null, Textbox1.Text, "","","");
           // objMailMessage.From = new MailAddress(MailUserName);
            //objMailMessage.To.Add(new MailAddress(Textbox2.Text));
            //if (strCC != "")
            //{
            //    objMailMessage.CC.Add(new MailAddress(strCC));
            //}
            //objMailMessage.Subject = "Test mail";
            //objMailMessage.Body = Textbox1.Text;
            //objMailMessage.IsBodyHtml = true;

            //objSmtpClient.Host = MailHost;

            //objSMTPUserInfo.UserName = MailUserName;
            //objSMTPUserInfo.Password = MailPassword;
            //objSmtpClient.Credentials = objSMTPUserInfo;
            //objSmtpClient.Port = Convert.ToInt32(MailPort);

            //objSmtpClient.EnableSsl = true;
            ///ServicePointManager.ServerCertificateValidationCallback = RemoteServerCertificateValidationCallback;
            //objSmtpClient.Send(objMailMessage);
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

    public static bool RemoteServerCertificateValidationCallback(Object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
    {
        if (sslPolicyErrors == SslPolicyErrors.None)
            return true;

        // if got an cert auth error
        if (sslPolicyErrors != SslPolicyErrors.RemoteCertificateNameMismatch) return false;
        const string sertFileName = @"C:\WEBROOT\MailCertificate\mailcer.cer";

        // check if cert file exists
        if (File.Exists(sertFileName))
        {
            var actualCertificate = X509Certificate.CreateFromCertFile(sertFileName);
            return certificate.Equals(actualCertificate);
        }

        // export and check if cert not exists
        using (var file = File.Create(sertFileName))
        {
            var cert = certificate.Export(X509ContentType.Cert);
            file.Write(cert, 0, cert.Length);
        }
        var createdCertificate = X509Certificate.CreateFromCertFile(sertFileName);
        return certificate.Equals(createdCertificate);
    }
//    public class EmailSender
//{
//    private readonly SmtpClient _smtpServer;
//    private readonly MailAddress _fromAddress;

//    public EmailSender()
//    {
//        ServicePointManager.ServerCertificateValidationCallback = RemoteServerCertificateValidationCallback;
//        _smtpServer = new SmtpClient();
//    }

//    public EmailSender(string smtpHost, int smtpPort, bool enableSsl, string userName, string password, string fromEmail, string fromName) : this()
//    {
//        _smtpServer.Host = smtpHost;
//        _smtpServer.Port = smtpPort;
//        _smtpServer.UseDefaultCredentials = false;
//        _smtpServer.EnableSsl = enableSsl;
//        _smtpServer.Credentials = new NetworkCredential(userName, password);

//        _fromAddress = new MailAddress(fromEmail, fromName);
//    }

//    public bool Send(string address, string mailSubject, string htmlMessageBody, string fileName = null)
//    {
//        return Send(new List<MailAddress> { new MailAddress(address) }, mailSubject, htmlMessageBody, fileName);
//    }

//    public bool Send(List<MailAddress> addressList, string mailSubject, string htmlMessageBody,
//        string fileName = null)
//    {
//        var mailMessage = new MailMessage();
//        try
//        {
//            if (_fromAddress != null)
//                mailMessage.From = _fromAddress;

//            foreach (var addr in addressList)
//                mailMessage.To.Add(addr);

//            mailMessage.SubjectEncoding = Encoding.UTF8;
//            mailMessage.Subject = mailSubject;

//            mailMessage.Body = htmlMessageBody;
//            mailMessage.BodyEncoding = Encoding.UTF8;
//            mailMessage.IsBodyHtml = true;

//            if ((fileName != null) && (System.IO.File.Exists(fileName)))
//            {
//                var attach = new Attachment(fileName, MediaTypeNames.Application.Octet);
//                attach.ContentDisposition.CreationDate = System.IO.File.GetCreationTime(fileName);
//                attach.ContentDisposition.ModificationDate = System.IO.File.GetLastWriteTime(fileName);
//                attach.ContentDisposition.ReadDate = System.IO.File.GetLastAccessTime(fileName);
//                mailMessage.Attachments.Add(attach);
//            }
//            _smtpServer.Send(mailMessage);
//        }
//        catch (Exception e)
//        {
//            // TODO lor error
//            return false;
//        }
//        return true;
//    }

        
       
//}
}