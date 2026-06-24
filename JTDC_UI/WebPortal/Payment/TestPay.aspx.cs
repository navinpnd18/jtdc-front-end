using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using System.Security.Cryptography;
using proxyHotelBooking;

public partial class WebPortal_Payment_TestPay : System.Web.UI.Page
{
    String hash = String.Empty;
    string strMessage = string.Empty;
    string strTxnReferenceNo = string.Empty;
    string strBankReferenceNo = string.Empty;
    string strTxnAmount = string.Empty;
    string strTxnStatus = string.Empty;
    string strReqId = string.Empty;
    string fpath = string.Empty;
    string strMSG = string.Empty;
    //string strTxnDate;
    string msg = null;
    PaymentDetails objPay = new PaymentDetails();
    HotelBooking_BLLClient proxy = null;
    const string passphrase = "password";
    protected void Page_Load(object sender, EventArgs e)
    {
        string strMSG = "XNSJHTURSM|1160|HPNB4905804748|78227448|00000001.00|PNB|NA|01|INR|DIRECT|NA|NA|NA|18-11-2016 16:18:49|0300|NA|012016000161|2149|1|NA|NA|NA|NA|NA|Y|C633F804CE2E67FDF2DF7AC2695E66C4E939346EF247FCD459F4009B7C175672";
        string strCheckSumKey = "JUjycAsB6PYk";
        strTxnReferenceNo = strMSG.ToString();
        string[] strValue = strTxnReferenceNo.Split('|');
        string strMessage2 = strValue[25].ToString();
        //string strMessage1 = strMessage.Replace(strValue[25], strCheckSumKey);
        //Validate the response value
        string strMessage1 = strTxnReferenceNo.Substring(0, (((strTxnReferenceNo.Length) - (strMessage2.Length)) - 1));
        SHASample dataprg = new SHASample();
        String hash = String.Empty;
        // hash = dataprg.GetHMACSHA256(strMessage1, strCheckSumKey);

        // SHASample dataprg = new SHASample();
        // String hash = String.Empty;
        //string strData = "R|XNSJHTURSM|HPMP4905932723|20161118|1163|1.00|0.50|20161123101532|012016000164|NA|11|1039";
        //hash = dataprg.GetHMACSHA256(strData, strCheckSumKey);
        //hash = hash.ToUpper();
        //lbl.Text = hash.ToString();
        //string hashPassword = BitConverter.ToString("5F4DCC3B5AA765D61D8327DEB882CF99").Replace("-", "");
        //byte[] buf = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes("5F4DCC3B5AA765D61D8327DEB882CF99"));
        //lbl.Text= String.Join("", buf.Select(b => "abcdefghijklmonpqrstuvwxyz234567"[b & 0x1F]));
        //lbl.Text = strValue[13].Split('-')[1] + "-" + strValue[13].Split('-')[0] + "-" + strValue[13].Split('-')[2];

        //System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
        //System.Text.Decoder utf8Decode = encoder.GetDecoder();
        //byte[] todecode_byte = Convert.FromBase64String("5F4DCC3B5AA765D61D8327DEB882CF99");
        //int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        //char[] decoded_char = new char[charCount];
        //utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        //string result = new String(decoded_char);


        //lbl.Text = DecryptString("");

    }
    public static string sendToServer(string Request)
    {
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://www.billdesk.com/pgidsk/PGIRefundController");
        //HttpWebRequest class is used to Make a request to a Uniform Resource Identifier (URI).  
        request.ContentType = "application/x-www-form-urlencoded";
        // Set the ContentType property of the WebRequest. 
        request.Method = "POST";
        byte[] byteArray = Encoding.UTF8.GetBytes("Hello");
        // Set the ContentLength property of the WebRequest. 
        request.ContentLength = byteArray.Length;
        //Get the stream that holds request data by calling the GetRequestStream method. 
        Stream dataStream = request.GetRequestStream();
        // Write the data to the request stream. 
        dataStream.Write(byteArray, 0, byteArray.Length);
        // Close the Stream object. 
        dataStream.Close();
        WebResponse response = request.GetResponse();
        // Get the stream containing content returned by the server.
        //Send the request to the server by calling GetResponse. 
        dataStream = response.GetResponseStream();
        // Open the stream using a StreamReader for easy access. 
        StreamReader reader = new StreamReader(dataStream);
        // Read the content. 
        string Response = reader.ReadToEnd();
        //return the response 
        return Response;
    }
    public static string EncryptData(string Message)
    {
        byte[] Results;
        System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
        MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
        byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(passphrase));
        TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
        TDESAlgorithm.Key = TDESKey;
        TDESAlgorithm.Mode = CipherMode.ECB;
        TDESAlgorithm.Padding = PaddingMode.PKCS7;
        byte[] DataToEncrypt = UTF8.GetBytes(Message);
        try
        {
            ICryptoTransform Encryptor = TDESAlgorithm.CreateEncryptor();
            Results = Encryptor.TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);
        }
        finally
        {
            TDESAlgorithm.Clear();
            HashProvider.Clear();
        }
        return Convert.ToBase64String(Results);
    }
    public static string DecryptString(string Message)
    {
        byte[] Results;
        System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
        MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
        byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(passphrase));
        TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
        TDESAlgorithm.Key = TDESKey;
        TDESAlgorithm.Mode = CipherMode.ECB;
        TDESAlgorithm.Padding = PaddingMode.PKCS7;
        byte[] DataToDecrypt = Convert.FromBase64String(Message);
        try
        {
            ICryptoTransform Decryptor = TDESAlgorithm.CreateDecryptor();
            Results = Decryptor.TransformFinalBlock(DataToDecrypt, 0, DataToDecrypt.Length);
        }
        finally
        {
            TDESAlgorithm.Clear();
            HashProvider.Clear();
        }
        return UTF8.GetString(Results);
    }
    }
    public class SHASample
    {
        public SHASample() { }

        public string GetHMACSHA256(string text, string key)
        {
            UTF8Encoding encoder = new UTF8Encoding();

            byte[] hashValue;
            byte[] keybyt = encoder.GetBytes(key);
            byte[] message = encoder.GetBytes(text);

            HMACSHA256 hashString = new HMACSHA256(keybyt);
            string hex = "";

            hashValue = hashString.ComputeHash(message);
            foreach (byte x in hashValue)
            {
                hex += String.Format("{0:x2}", x);
            }
            return hex;
        }
    }
  

