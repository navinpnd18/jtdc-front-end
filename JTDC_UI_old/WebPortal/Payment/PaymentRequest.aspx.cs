using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;


public partial class Payment_PaymentRequest : System.Web.UI.Page
{
    List<Payments> objList = new List<Payments>();
    string strRTNDMFurl = ConfigurationManager.AppSettings["strRDMFPMS"];//<add key="strRDMFPMS" value="http://192.168.5.124/JTDC_UI/Webportal/Payment/PaymentResponse.aspx"/>

    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetDetails();
        }
    }
    public void GetDetails()
    {
        if (!string.IsNullOrEmpty(Request.QueryString["TType"]))
        {
            lblCCode.Text = Request.QueryString["ServiceType"].ToString();
            lblTxnAmount.Text = Request.QueryString["TXNAmt"].ToString();
            if (Request.QueryString["TType"] == "R")
            {
                trRefeNo.Visible = true;
                trRefund.Visible = true;
                lblPaymentDetails.Text = "Refund Payment";
                lblRefundAmount.Text = Request.QueryString["RAmount"].ToString();
                lblRefNo.Text = Request.QueryString["BRefNo"].ToString();
            }
            else
            {
                lblPaymentDetails.Text = "Confirm Payment";
                trRefeNo.Visible = false;
                trRefund.Visible = false;
            }

            if (!string.IsNullOrEmpty(Request.QueryString["Mode"]))
            {
                if (Request.QueryString["Mode"]=="3")
                {
                    divFirst.Attributes.Add("Class", "paymet-details setWidth");
                }
            }
        }
    }
    protected void btnMakePayment_Click(object sender, EventArgs e)
    {
        try
        {
                string strData = "";
                string strMerchantId = ConfigurationManager.AppSettings["MerchantId"];// "XNSJHTURSM"; // Given by BillDesk 
                string strCheckSumKey = ConfigurationManager.AppSettings["CheckSumKey"];// "JUjycAsB6PYk"; // Given by BillDesk
                string strSecurityID = ConfigurationManager.AppSettings["SecurityID"]; // "xnsjhtursm"; //  Given by BillDesk
                if (Request.QueryString["TType"] == "B")
                {
                    string strCustomerID = Request.QueryString["CustomerID"];//BookingID
                    string strTXNAmt = Request.QueryString["TXNAmt"];
                    string strAdditionalInfo1 = Request.QueryString["AdditionalInfo1"]; // BookingRefNo Unique Code
                    string strAdditionalInfo2 = Request.QueryString["AdditionalInfo2"];  // PaymentID
                    string strAdditionalInfo3 = Request.QueryString["AdditionalInfo3"]; //Service ID
                    string strAdditionalInfo4 = Request.QueryString["AdditionalInfo4"];

                    //Sending request to selected gateway.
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
                              "|NA" +
                              "|NA" +
                              "|NA" +
                              "|" + strRTNDMFurl.Trim();
                    //System.IO.File.WriteAllText(Server.MapPath(".") + "Payment Request" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strData);
                }
                else
                {
                    string RequestType = "0400"; //for Refund transaction(Static value 'R')
                    string TxnReferenceNo = Request.QueryString["TranNo"]; // Bank Transaction No.
                    string TxnDate = Request.QueryString["TranDate"]; // Bank Transaction Date
                    string CustomerID = Request.QueryString["BId"];// Booking ID
                    string TxnAmount = Request.QueryString["TXNAmt"]; // Transaction Amount
                    string RefAmount = Request.QueryString["RAmount"]; //Refund Amount
                    string RefDateTime = DateTime.Now.ToString("yyyyMMddhhmmss");
                    string MerchantRefNo = Request.QueryString["CId"]; // Cancel Booking ID
                    string Filler1 = "NA";
                    string Filler2 = "NA";//Request.QueryString["SId"];  //Service ID
                    string Filler3 = "NA"; //Request.QueryString["BRefNo"];

                    strData = RequestType +
                                "|" + strMerchantId +
                                "|" +TxnReferenceNo+
                                "|" +TxnDate +
                                "|" + CustomerID +
                                "|" +TxnAmount+
                                "|" +RefAmount+
                                "|" +RefDateTime+
                                "|" + MerchantRefNo +
                                "|" +Filler1+
                                "|" +Filler2+
                                "|" +Filler3;
                    //System.IO.File.WriteAllText(Server.MapPath(".") + "Refund Request" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strData);
                }

                SHASample dataprg = new SHASample();
                String hash = String.Empty;
                hash = dataprg.GetHMACSHA256(strData, strCheckSumKey);
                hash = hash.ToUpper();

                //strData = strData.Replace(strCheckSumKey, hash);
                
                strData = strData + "|" + hash;
                HttpContext _context = HttpContext.Current;
                this.Context.Items["msg"] = strData;
                //System.IO.File.WriteAllText(Server.MapPath(".") + "Refund Request_1" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strData);
                Server.Transfer("MakePayment.aspx?msg=" + strData + "&TType=" + Request.QueryString["TType"].ToString(), true);
                //Server.Transfer("../JTDC_UI/HotelManagement/ApprovedCancelBooking.aspx?linkm=G4&linkn=81&btn=129&tab=227&ranNum=9715D04413F296EAF3C30C47CEC3DAA6", true);

            }
               
        
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "<script>alert('An error has occurred. Please try later.');document.location.href='Default.aspx';</script>", false);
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
}
