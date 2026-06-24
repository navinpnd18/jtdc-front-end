using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Configuration;
using System.Net.Configuration;

using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net;
public partial class Email : System.Web.UI.Page
{
    static string activationcode;
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Random random = new Random();
        activationcode = random.Next(1001, 9999).ToString();
        string mycon = "Data Source=.;Initial Catalog=Techaltum;Integrated Security=True";
        string query = "insert into emaildetail(username,emailaddress,Status,activationcode)values('" + TextBox1.Text + "','" + TextBox2.Text + "','unverified','" + activationcode + "')";
        //string mycon = "Server=10.92.195.25;uid=jtdc;pwd=jtdc@6789;database=JTDC;Timeout=100000000;Pooling=false;";
        SqlConnection con = new SqlConnection(mycon);
        con.Open();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = query;
        cmd.Connection = con;
        cmd.ExecuteNonQuery();
        sendcode();
        Response.Redirect("ActivateEmail.aspx?emailadd=" + TextBox2.Text);
        SendEmail(sender, e);




    }

    protected void SendEmail(object sender, EventArgs e)
    {
        string sSubject = "Welcome to encodedna.com";       // THE SUBJECT LINE.

        // THE BODY OF THE E-MAIL.
        string sBody = "Body of the e-mail.";

        // YOU CAN DESIGN THE BODY SECTION OF YOUR MAIL BY ADDING A LITTLE MARKUP.
        // FOR EXAMPLE: 
        // sBody = "<div style=border:solid 3px #CCC; width:680px;> WRITE YOU BODY HERE... </div"

        // ADD "FROM" AND "TO" ADDRESS, ALONG WITH THE SUJECT AND BODY.
        System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage(
            "webmaster@yourwebsite.com", "jtdc-helpdesk@jharkhandmail.gov.in", sSubject, sBody);

        // SET "True" IF THE BODY OF THE MAIL IS IN HTML FORMAT.
        mail.IsBodyHtml = true;

        // THE "SmtpClient() CLASS" AND ITS PROPERTIES.
        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();  //relay.nic.in  //smpt.gmail.com
        client.Host = "relay.nic.in";   //relay.nic.in SOME SMTP SERVER. FOR EXAMPLE smpt.gmail.com user id ,smtp server, port
        client.Port = 25;// 587;         relay.nic.in  port no 25  
        client.UseDefaultCredentials = false;
        client.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.PickupDirectoryFromIis;

        client.Send(mail);
    }

    private void sendcode()
    {

        try
        {
            MailMessage msg = new MailMessage();
            SmtpClient client = new SmtpClient();
            System.Net.NetworkCredential basicCredential = new System.Net.NetworkCredential("jtdc-helpdesk@jharkhandmail.gov.in", "Jtdc#876");

            client.UseDefaultCredentials = false;
            client.Credentials = basicCredential;
            client.EnableSsl = true;
            client.Host = "relay.nic.in";   //"smtp.gmail.com";
            client.Port = 25;    //587;
            //smtp.UseDefaultCredentials = false;
            //smtp.Credentials = new System.Net.NetworkCredential("", "");
            // smtp.EnableSsl = true;

            MailAddress fromAddress = new MailAddress("jtdc-helpdesk@jharkhandmail.gov.in");
            msg.From = fromAddress;

            msg.Subject = "Activation code to verify email address";
            msg.Body = "Dear" + TextBox1.Text + ",Your activation code is" + activationcode + "\n\n\n thanks & regards jtdc";
            string toaddress = TextBox2.Text;
            msg.To.Add(toaddress);

            client.Send(msg);
        }
        catch (Exception e)
        {
            SaveFile(Server.MapPath("/JTDC_UI/MailError/" + DateTime.Now.ToString("DDMMYYYYhhmmss") + ".txt"), e.Message + "/////" + e.Data);

           // SaveFile(Server.MapPath("~/MailError/" + DateTime.Now.ToString("DDMMYYYYhhmmss") + ".txt"), e.Message + "/////" + e.Data);
            //HttpContext.Current.Response.Write(e.Message);C:\WEBROOT\JTDC_UI      /ErrorLogFile/  /Webportal/Tender/
        }
    }
    public  void SaveFile(string path, string Contents)
    {
        FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        try
        {
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine(Contents);
                 
            }
        }
        catch {  }
        finally { fs.Close(); }
    }

}