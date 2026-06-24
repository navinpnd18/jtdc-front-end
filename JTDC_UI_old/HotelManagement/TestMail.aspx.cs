using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using MailEngine;
using System.Security.Cryptography.X509Certificates;
using System.Net.Mail;

public partial class HotelManagement_TestMail : System.Web.UI.Page
{
    string certPath = @"<E:\JTDC Document\SMS Gateway Certificate>";
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        string From = ConfigurationManager.AppSettings["MailServerUserName"]; ;
        string To = "ratnesh.kumar08@gmail.com";
        string mailbody = "Hello";

       // PopulateBody(lblORSNo.Text, lblUnit.Text, hdnbookingDate.Value, lblCheckInDate.Text, lblCheckInTime.Text, lblCheckOutDate.Text, lblCheckOutTime.Text);

        CommonMail mail = new CommonMail();
        try
        {
            mail.SendMail("Hotel Booking Confirmation", From, To, mailbody);
            SmtpClient client = new SmtpClient();
            client.ClientCertificates.Add(X509Certificate.CreateFromCertFile(certPath));

            //CommonHelper.SendEMail(From, To, "Hotel Booking Confirmation", mailbody, hdnHtlManagerMail.Value, "");
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
}