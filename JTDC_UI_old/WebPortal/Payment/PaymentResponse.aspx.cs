using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Security.Cryptography;
using proxyHotelBooking;
using System.Configuration;

public partial class PaymentResponse : System.Web.UI.Page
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

    protected void Page_Load(object sender, EventArgs e)
    {
        
        //try
        //{
        if (Request.QueryString["TType"] == "R")
        {
            strMSG = Request.QueryString["msg"];
        }
        else
        {
            strMSG = Request.Form["msg"].ToString();
        }
            //Response.Write((Request.Form["msg"] == null ? "invalid data" : Request.Form["msg"].ToString()));
            //txtRtnMsg.Text = strMSG;
            //txtRtnMsg.Text = "XNSJHMINES|456|FCIT4311504904|350959-053117|1.00|CIT|451456|03|NA|DIRECT|NA|NA|NA|23-02-2016 16:50:58|0300|NA|071856016801|Rungta Mines Ltd. Jajanga|Joda|7|NA|TTD2041324|14785232302201600002|NA|Success|15A30EF5A9A223504DC887D60FF01C028B9E1F0956A9A58EC63B5DC96C067560";
            //string strMSG = "XNSJHMINES|456|FCIT4311504904|350959-053117|1.00|CIT|451456|03|NA|DIRECT|NA|NA|NA|23-02-2016 16:50:58|0300|NA|071856016801|Rungta Mines Ltd. Jajanga|Joda|7|NA|TTD2041324|14785232302201600002|NA|Success|15A30EF5A9A223504DC887D60FF01C028B9E1F0956A9A58EC63B5DC96C067560";
        //System.IO.File.WriteAllText(Server.MapPath(".") + "Payment Response" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strMSG);
            if (!string.IsNullOrEmpty(strMSG))
            {
            //System.IO.File.WriteAllText(Server.MapPath(".") + "Payment Response" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strMSG);
            string strCheckSumKey = ConfigurationManager.AppSettings["CheckSumKey"];
                strTxnReferenceNo = strMSG.ToString();
                string[] strValue = strTxnReferenceNo.Split('|');
                //string strMessage1 = strMessage.Replace(strValue[25], strCheckSumKey);
                //Validate the response value
               
               
                SHASample dataprg = new SHASample();
                String hash = String.Empty;
                String hash1 = String.Empty;
               

                    if (strValue[0] == "0410")
                    {
                        //System.IO.File.WriteAllText(Server.MapPath(".") + "Refund Response" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strMSG);
                        string strMessage3 = strValue[13].ToString();
                        string strMessage4 = strTxnReferenceNo.Substring(0, (((strTxnReferenceNo.Length) - (strMessage3.Length)) - 1));
                        hash1 = dataprg.GetHMACSHA256(strMessage4, strCheckSumKey);
                        if (hash1.ToUpper() == strMessage3.ToUpper())
                        {
                            objPay = new PaymentDetails();
                            objPay.Action = "R";
                            objPay.TxnType = strValue[0]; // Request Type
                            objPay.merchantID = strValue[1]; // MerchantID
                            objPay.TxnReferenceNo = strValue[2]; //PayGov’s Payment Gateway Transaction Reference Number
                            objPay.TxnDate = strValue[3]; //Transaction Date in YYYYMMDD format  
                            objPay.consumerId = strValue[4];//BookingID Merchant’s Unique Txn Reference Number/ Order Number of the original transaction
                            objPay.txnAmount = Convert.ToDecimal(strValue[5]); // Original TxnAmount
                            objPay.SettlementType = strValue[6]; //Refund Amount
                            objPay.ItemCode = strValue[7];// RefDateTime
                            objPay.AuthStatus = strValue[8];// RefStatus : 0699 – Cancellation,0799 – Refund
                            objPay.SecurityType = strValue[9]; //PayGov’s Payment Gateway Refund ID
                            objPay.ErrorStatus = strValue[10]; //Error code in case of error
                            objPay.ErrorDescription = strValue[11]; //Error reason in case of error
                            objPay.SecurityID = strValue[12]; //ProcessStatus : Y – Process success N – Error in process
                            objPay.SecurityPassword = strValue[13]; // Checksum Value

                            using (proxy = new HotelBooking_BLLClient())
                            {
                                msg = proxy.UpdatePaymentDetails(objPay);
                            }
                            string[] rtnVal = new string[2];
                            rtnVal = msg.Split(',');
                            if (rtnVal[0] == "1")
                            {
                                Server.Transfer("~/WebPortal/Payment/ConfirmRefund.aspx?Amt=" + strValue[5] + "&RAmt=" + strValue[6] + "&TranDate=" + strValue[3] + "&TranNo=" + strValue[2] + "&BRefNo=" + rtnVal[2] + "&RefundId=" + strValue[9] + "&ProcessStatus=" + strValue[12]);
                                //Server.Transfer("~/WebPortal/Payment/CancelSMSMail.aspx?Amt=" + strValue[5] + "&RAmt=" + strValue[6] + "&TranDate=" + strValue[3] + "&TranNo=" + strValue[2] + "&BRefNo=" + rtnVal[2] + "&RefundId=" + strValue[9] + "&ProcessStatus=" + strValue[12]);
                            }
                        }
                        else
                        {
                            lbl.Text = "Data Has been Tampered";
                        }
                    }
                    else
                    {
                        string strMessage2 = strValue[25].ToString();
                        string strMessage1 = strTxnReferenceNo.Substring(0, (((strTxnReferenceNo.Length) - (strMessage2.Length)) - 1));
                        hash = dataprg.GetHMACSHA256(strMessage1, strCheckSumKey);
                        if (hash.ToUpper() == strMessage2.ToUpper())
                        {
                            objPay = new PaymentDetails();
                            objPay.Action = "A";
                            objPay.merchantID = strValue[0];
                            objPay.consumerId = strValue[1];//BookingID
                            objPay.TxnReferenceNo = strValue[2];
                            objPay.BankReferenceNo = strValue[3];
                            objPay.txnAmount = Convert.ToDecimal(strValue[4]);
                            objPay.BankID = strValue[5];
                            objPay.BankMerchantID = strValue[6];
                            objPay.TxnType = strValue[7];
                            objPay.currency = strValue[8];
                            objPay.ItemCode = strValue[9];
                            objPay.SecurityType = strValue[10];
                            objPay.SecurityID = strValue[11];
                            objPay.SecurityPassword = strValue[12];
                            objPay.TxnDate = strValue[13].Split('-')[1]+"-"+ strValue[13].Split('-')[0] + "-" + strValue[13].Split('-')[2]; //dd-mm-yyyy     
                            objPay.AuthStatus = strValue[14];
                            objPay.SettlementType = strValue[15];
                            objPay.additionalInfo1 = strValue[16]; // BookingRefNo Unique Code
                            objPay.additionalInfo2 = strValue[17];// PaymentID
                            objPay.additionalInfo3 = strValue[18];//Service ID
                            objPay.additionalInfo4 = strValue[19];
                            objPay.additionalInfo5 = strValue[20];
                            objPay.AdditionalInfo6 = strValue[21];
                            objPay.AdditionalInfo7 = strValue[22];
                            objPay.ErrorStatus = strValue[23];
                            objPay.ErrorDescription = strValue[24];
                            if (objPay.AuthStatus == "0300")
                            {
                                objPay.strStatus = "Success";

                            }
                            else if (objPay.AuthStatus == "0399")
                            {
                                //Failed
                                objPay.strStatus = "Failed";
                                //Ex- Invalid Authentication at Bank
                            }
                            else if (objPay.AuthStatus == "NA")
                            {
                                objPay.strStatus = "Failed";
                                //Ex- Invalid Input in the Request Message
                            }
                            else if (objPay.AuthStatus == "0002")
                            {
                                objPay.strStatus = "Failed";
                                //Ex- BillDesk is waiting for Response from Bank
                            }
                            else if (objPay.AuthStatus == "0001")
                            {
                                objPay.strStatus = "Failed";
                                //Ex- Error at BillDesk
                            }
                            using (proxy = new HotelBooking_BLLClient())
                            {
                                msg = proxy.UpdatePaymentDetails(objPay);
                            }
                            if (msg == "1")
                            {
                                if (objPay.additionalInfo3 == "1")
                                {
                                    if (objPay.AuthStatus == "0300")
                                    {
                                       // Server.Transfer("~/WebPortal/OnlineBooking/HotelBooking/HotelPrintReceipt.aspx?PaymentId=" + strValue[17] + "&BrefNo=" + strValue[16] + "&AuthStatus=" + strValue[14]);
                                        Response.Redirect("~/WebPortal/OnlineBooking/HotelBooking/HotelPrintReceipt.aspx?PaymentId=" + strValue[17] + "&BrefNo=" + strValue[16] + "&AuthStatus=" + strValue[14]);
                                    }
                                    else if (objPay.AuthStatus == "0002")
                                    {
                                        Response.Redirect("~/WebPortal/Payment/InprogressTransaction.aspx");
                                    }
                                    else
                                    {
                                        Response.Redirect("~/WebPortal/Payment/FailedTransaction.aspx");
                                    }
                                }
                                else if (objPay.additionalInfo3 == "4")
                                {
                                    if (objPay.AuthStatus == "0300")
                                    {
                                        //Server.Transfer("~/WebPortal/OnlineBooking/TourPackageBooking/ConfirmationTourPackageBooking.aspx?BookingID=" + strValue[1]);
                                        Response.Redirect("~/WebPortal/OnlineBooking/TourPackageBooking/ConfirmationTourPackageBooking.aspx?BookingID=" + strValue[1]);
                                    }
                                    else if (objPay.AuthStatus == "0002")
                                    {
                                        Response.Redirect("~/WebPortal/Payment/InprogressTransaction.aspx");
                                    }
                                    else
                                    {
                                        Response.Redirect("~/WebPortal/Payment/FailedTransaction.aspx");
                                    }
                                }
                                else if (objPay.additionalInfo3 == "2")
                                {
                                    //Server.Transfer("~/WebPortal/OnlineBooking/VehicleBooking/ConfirmationBooking.aspx?TBookingID=" + strValue[1] + "&MBookingID=" + strValue[17] + "&UserType=" + strValue[19]);
                                    Response.Redirect("~/WebPortal/OnlineBooking/VehicleBooking/ConfirmationBooking.aspx?TBookingID=" + strValue[1] + "&MBookingID=" + strValue[17] + "&UserType=" + strValue[19]);
                                }
                                else if (objPay.additionalInfo3 == "9")
                                {
                                    //Server.Transfer("~/WebPortal/OnlineBooking/LocalSiteSeeing/ConfirmationLocalSiteBooking.aspx?BookingID=" + strValue[1]);
                                    Response.Redirect("~/WebPortal/OnlineBooking/LocalSiteSeeing/ConfirmationLocalSiteBooking.aspx?BookingID=" + strValue[1]);
                                }
                                else if (objPay.additionalInfo3 == "5")
                                {
                                    Server.Transfer("~/WebPortal/Payment/ConfirmAffilation.aspx?AppNo=" + strValue[16] + "&Amt=" + strValue[4] + "&TranNo=" + strValue[2] + "&BankRefNo=" + strValue[3] + "&AuthStatus=" + strValue[14] + "&TxnDate=" + strValue[13] + "&ServiceID=" + strValue[18]);
                                }
                                else if (objPay.additionalInfo3 == "6")
                                {
                                    Server.Transfer("~/WebPortal/Payment/ConfirmAffilation.aspx?AppNo=" + strValue[16] + "&Amt=" + strValue[4] + "&TranNo=" + strValue[2] + "&BankRefNo=" + strValue[3] + "&AuthStatus=" + strValue[14] + "&TxnDate=" + strValue[13] + "&ServiceID=" + strValue[18]);
                                }
                                else if (objPay.additionalInfo3 == "7")
                                {
                                    Server.Transfer("~/WebPortal/Payment/ConfirmAffilation.aspx?AppNo=" + strValue[16] + "&Amt=" + strValue[4] + "&TranNo=" + strValue[2] + "&BankRefNo=" + strValue[3] + "&AuthStatus=" + strValue[14] + "&TxnDate=" + strValue[13] + "&ServiceID=" + strValue[18]);
                                }
                                else if (objPay.additionalInfo3 == "8")
                                {
                                    Server.Transfer("~/WebPortal/Payment/ConfirmAffilation.aspx?AppNo=" + strValue[16] + "&Amt=" + strValue[4] + "&TranNo=" + strValue[2] + "&BankRefNo=" + strValue[3] + "&AuthStatus=" + strValue[14] + "&TxnDate=" + strValue[13] + "&ServiceID=" + strValue[18]);
                                }
                                else
                                {
                                    Server.Transfer("~/WebPortal/Payment/ErrorPayment.aspx");
                                }
                            }
                        }
                        else
                        {
                            lbl.Text = "Data Has been Tampered";
                        }
                    }
            }
        //}
        //catch (Exception ex)
        //{

        //    lbl.Text = ex.Message.ToString();

        //}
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