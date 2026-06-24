using System;
using System.Text;
using System.Net;
using System.IO;
using System.Web;
using System.Configuration;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;


/// <summary>
/// Summary description for SMSGetwayTour
/// </summary>
/// 

namespace esms_client
{
    public class SMSGetwayTour
    {
        public SMSGetwayTour()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        //string s = System.Configuration.ConfigurationManager.AppSettings["SMSUserName"];
        static String username = "uidjharsms-tourism";//
        static String password = "toism#$@123";//System.Configuration.ConfigurationManager.AppSettings["SMSPassword"];//
        static String senderid = "JHTOUR";//System.Configuration.ConfigurationManager.AppSettings["SMSSenderid"];
        static String SMSURL = "https://msdgweb.mgov.gov.in/esms/sendsmsrequest";//System.Configuration.ConfigurationManager.AppSettings["SMSURL"];
        static String secureKey = "dc827d06-70ff-416d-824b-d027a35d3e2b";
        //static String message = "message";
        //static String mobileNo = "9856XXXXX";
        //static String mobileNos = "9856XXXXX, 9856XXXXX ";
        //static String scheduledTime = "20110819 13:26:00";
        static HttpWebRequest request;
        static Stream dataStream;
        public static void Main()
        {
            
        }

        // Method for sending single SMS.
        public static void sendSingleSMS(String mobileNo, String message)
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            request = (HttpWebRequest)WebRequest.Create(SMSURL);
            request.ProtocolVersion = HttpVersion.Version10;
            request.KeepAlive = false;
            request.ServicePoint.ConnectionLimit = 1;
            ((HttpWebRequest)request).UserAgent = "Mozilla/4.0 (compatible; MSIE 5.0; Windows 98; DigExt)";
            request.Method = "POST";
            System.Net.ServicePointManager.CertificatePolicy = new MyPolicy();
            Algorithm objAlgo = new Algorithm();
            String encryptedPassword = objAlgo.encryptedPasswod(password);
            String NewsecureKey = objAlgo.hashGenerator(username.Trim(), senderid.Trim(), message.Trim(), secureKey.Trim());
            String smsservicetype = "singlemsg"; //For single message.
            String query = "username=" + HttpUtility.UrlEncode(username.Trim()) +
                            "&password=" + HttpUtility.UrlEncode(encryptedPassword) +
                            "&smsservicetype=" + HttpUtility.UrlEncode(smsservicetype) +
                            "&content=" + HttpUtility.UrlEncode(message.Trim()) +
                            "&mobileno=" + HttpUtility.UrlEncode(mobileNo) +
                            "&senderid=" + HttpUtility.UrlEncode(senderid.Trim()) +
                            "&key=" + HttpUtility.UrlEncode(NewsecureKey.Trim());
            byte[] byteArray = Encoding.ASCII.GetBytes(query);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;
            dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            WebResponse response = request.GetResponse();
            String Status = ((HttpWebResponse)response).StatusDescription;
            dataStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            string responseFromServer = reader.ReadToEnd();
            reader.Close();
            dataStream.Close();
            response.Close();
        }

        // method for sending bulk SMS
        public static void sendBulkSMS(String mobileNos, String message)
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            request = (HttpWebRequest)WebRequest.Create(SMSURL);
            request.ProtocolVersion = HttpVersion.Version10;
            request.KeepAlive = false;
            request.ServicePoint.ConnectionLimit = 1;
            ((HttpWebRequest)request).UserAgent = "Mozilla/4.0 (compatible; MSIE 5.0; Windows 98; DigExt)";
            request.Method = "POST";
            System.Net.ServicePointManager.CertificatePolicy = new MyPolicy();
            Algorithm objAlgo = new Algorithm();
            String encryptedPassword = objAlgo.encryptedPasswod(password);
            String NewsecureKey = objAlgo.hashGenerator(username.Trim(), senderid.Trim(), message.Trim(), secureKey.Trim());
            String smsservicetype = "bulkmsg"; // for bulk msg
            String query = "username=" + HttpUtility.UrlEncode(username.Trim()) +
            "&password=" + HttpUtility.UrlEncode(encryptedPassword) +
            "&smsservicetype=" + HttpUtility.UrlEncode(smsservicetype) +
            "&content=" + HttpUtility.UrlEncode(message.Trim()) +
            "&bulkmobno=" + HttpUtility.UrlEncode(mobileNos) +
            "&senderid=" + HttpUtility.UrlEncode(senderid.Trim()) +
            "&key=" + HttpUtility.UrlEncode(NewsecureKey.Trim());
            byte[] byteArray = Encoding.ASCII.GetBytes(query);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;
            dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            WebResponse response = request.GetResponse();
            String Status = ((HttpWebResponse)response).StatusDescription;
            dataStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            string responseFromServer = reader.ReadToEnd();
            reader.Close();
            dataStream.Close();
            response.Close();
        }

    }
    class MyPolicy : ICertificatePolicy
    {

        public bool CheckValidationResult(ServicePoint srvPoint, X509Certificate certificate, WebRequest request, int certificateProblem)
        {

            return true;

        }

    }
    public class Algorithm
    {
        /// <summary>

        /// Method to get Encrypted the password

        /// </summary>

        /// <param name="password"> password as String"



        public String encryptedPasswod(String password)
        {



            byte[] encPwd = Encoding.UTF8.GetBytes(password);

            //static byte[] pwd = new byte[encPwd.Length];

            HashAlgorithm sha1 = HashAlgorithm.Create("SHA1");

            byte[] pp = sha1.ComputeHash(encPwd);

            // static string result = System.Text.Encoding.UTF8.GetString(pp);

            StringBuilder sb = new StringBuilder();

            foreach (byte b in pp)
            {



                sb.Append(b.ToString("x2"));

            }

            return sb.ToString();



        }



        /// <summary>

        /// Method to Generate hash code 

        /// </summary>

        /// <param name="secure_key">your last generated Secure_key



        public String hashGenerator(String Username, String sender_id, String message, String secure_key)
        {



            StringBuilder sb = new StringBuilder();

            sb.Append(Username).Append(sender_id).Append(message).Append(secure_key);

            byte[] genkey = Encoding.UTF8.GetBytes(sb.ToString());

            //static byte[] pwd = new byte[encPwd.Length];

            HashAlgorithm sha1 = HashAlgorithm.Create("SHA512");

            byte[] sec_key = sha1.ComputeHash(genkey);



            StringBuilder sb1 = new StringBuilder();

            for (int i = 0; i < sec_key.Length; i++)
            {

                sb1.Append(sec_key[i].ToString("x2"));

            }

            return sb1.ToString();

        }



    }
}