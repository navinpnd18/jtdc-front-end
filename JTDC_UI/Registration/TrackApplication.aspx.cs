using Newtonsoft.Json;
using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Registration_TrackApplication : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnMakePayment_Click(object sender, EventArgs e)
    {
        try
        {
            string strRTNDMFurl = ConfigurationManager.AppSettings["ReturnURL"];//<add key="strRDMFPMS" 
            //Session["BookingRefNo"] = (msg.Split('-'))[0];
            //Session["BookingID"] = (msg.Split('-'))[1];
            //Session["PaymentID"] = (msg.Split('-'))[2];
            //Server.Transfer("PaymentGateway.aspx");
            RegService loRegService = new RegService();
            dynamic lsResult=JsonConvert.DeserializeObject(loRegService.TrackApplication(Request.Form["AppNo"]));
            Random loRandom = new Random();
            int lsCustomerId = loRandom.Next(765432, 876543);
            //string strMerchantId = "XNSJHTURSM"; // Given by BillDesk 
            //string strCheckSumKey = "JUjycAsB6PYk"; // Given by BillDesk
            //string strSecurityID = "xnsjhtursm"; //  Given by BillDesk
            string strCustomerID = lsCustomerId.ToString();//BookingID
            string strTXNAmt = lsResult[0].dcApprovedAmt;// Request.Form["h4ApprovedAmt"];
            string strAdditionalInfo1 = lsResult[0].inRegId; // BookingRefNo Unique Code
            string strAdditionalInfo2 = lsResult[0].stName; // BookingRefNo Unique Code

            string strAdditionalInfo3 = lsResult[0].stMobileNo;
            string strAdditionalInfo4 = lsResult[0].stEmail;

            string strAdditionalInfo5 = lsResult[0].stTableName;


            string strData = "";
            string strMerchantId = ConfigurationManager.AppSettings["MerchantId"];// "XNSJHTURSM"; // Given by BillDesk 
            string strCheckSumKey = ConfigurationManager.AppSettings["CheckSumKey"];// "JUjycAsB6PYk"; // Given by BillDesk
            string strSecurityID = ConfigurationManager.AppSettings["SecurityID"]; // "xnsjhtursm"; //  Given by BillDesk

            strData = strMerchantId +
                                      "|" + strCustomerID +
                                      "|NA" +
                                      "|" + strTXNAmt +
                                      "|NA" +
                                      "|NA" +
                                      "|NA" +
                                      "|INR" +
                                      "|NA" +
                                      "|R" +
                                      "|" + strSecurityID +
                                      "|NA" +
                                      "|NA" +
                                      "|F" +
                                      "|" + strAdditionalInfo1 +
                                      "|" + strAdditionalInfo2 +
                                      "|" + strAdditionalInfo3 +
                                      "|" + strAdditionalInfo4 +
                                      "|" + strAdditionalInfo5 +
                                      "|NA" +
                                      "|NA" +
                                      "|" + strRTNDMFurl.Trim();
            //System.IO.File.WriteAllText(Server.MapPath(".") + "Payment Request" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strData);
            SHASample dataprg = new SHASample();
            String hash = String.Empty;
            hash = dataprg.GetHMACSHA256(strData, strCheckSumKey);
            hash = hash.ToUpper();

            //strData = strData.Replace(strCheckSumKey, hash);

            strData = strData + "|" + hash;
            HttpContext _context = HttpContext.Current;
            this.Context.Items["msg"] = strData;
            //System.IO.File.WriteAllText(Server.MapPath(".") + "Refund Request_1" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strData);
            //Server.Transfer("../JTDC_UI/HotelManagement/ApprovedCancelBooking.aspx?linkm=G4&linkn=81&btn=129&tab=227&ranNum=9715D04413F296EAF3C30C47CEC3DAA6", true);

            NameValueCollection ldata = new NameValueCollection();
            string strmsg = strData;
            ldata.Add("msg", strmsg);

            RedirectAndPOST(this.Page, ConfigurationManager.AppSettings["URL"], ldata);

            //RedirectAndPOST(this.Page, "http://192.168.5.124/JTDC_UI/Webportal/Payment/PaymentResponse.aspx", ldata);

            //Server.Transfer("~/WebPortal/Payment/MakePayment.aspx?msg=" + strData);
            //lbl.Text = msg.Value.ToString();

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "<script>alert('An error has occurred. Please try later.');document.location.href='../Registration/TrackApplication.aspx';</script>", false);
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


    public static void RedirectAndPOST(Page page, string destinationUrl, NameValueCollection data)
    {

        //Prepare the Posting form
        string strForm = PreparePOSTForm(destinationUrl, data);
        //Add a literal control the specified page holding 
        //the Post Form, this is to submit the Posting form with the request.
        page.Controls.Add(new LiteralControl(strForm));
    }
    private static String PreparePOSTForm(string url, NameValueCollection data)
    {
        //Set a name for the form
        string formID = "PostForm";
        //Build the form using the specified data to be posted.
        StringBuilder strForm = new StringBuilder();
        strForm.Append("<form id=\"" + formID + "\" name=\"" +
                       formID + "\" action=\"" + url +
                       "\" method=\"POST\" >");//target=\"TheWindow\"

        foreach (string key in data)
        {
            strForm.Append("<input type=\"hidden\" name=\"" + key +
                           "\" value=\"" + data[key] + "\">");
        }

        strForm.Append("</form>");
        //Build the JavaScript which will do the Posting operation.
        StringBuilder strScript = new StringBuilder();
        strScript.Append("<script language='javascript'>");
        //strScript.Append("javascript:void window.open('','TheWindow','menubar= 1,scrollbars=1,width=600,height=400');");
        strScript.Append("var v" + formID + " = document." +
                         formID + ";");
        strScript.Append("v" + formID + ".submit();");
        strScript.Append("</script>");
        //Return the form and the script concatenated.
        //(The order is important, Form then JavaScript)
        return strForm.ToString() + strScript.ToString();
    }
    public void PostDataToRefund(string destinationUrl, NameValueCollection data)
    {
        try
        {
            string strResult = "";
            using (WebClient client = new WebClient())
            {
                byte[] responseBytes = client.UploadValues(destinationUrl, data);
                strResult = System.Text.Encoding.ASCII.GetString(responseBytes);
            }
            //System.IO.File.WriteAllText(Server.MapPath(".") + "Refund Response" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strResult);
            Server.Transfer("PaymentResponse.aspx?msg=" + strResult + "&TType=" + Request.QueryString["TType"].ToString(), true);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {

        }
    }
}