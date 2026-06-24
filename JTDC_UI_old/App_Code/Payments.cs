using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Payments
/// </summary>
public class Payments
{
    public string consumerCode { get; set; }
    public int PaymentId { get; set; }
    public int consumerId { get; set; }
    public int serviceId { get; set; }
    public decimal txnAmount { get; set; }
    public string currency { get; set; }
    public string txnDate { get; set; }
    public string merchantID { get; set; }
    public string additionalInfo1 { get; set; }
    public string additionalInfo2 { get; set; }
    public string additionalInfo3 { get; set; }
    public string additionalInfo4 { get; set; }
    public string additionalInfo5 { get; set; }
    public string paymentGatewayID { get; set; }
    public string userMobileNumber { get; set; }
    public string userEMailID { get; set; }
    public string responseUrl { get; set; }
    public string payStatus { get; set; }
    public string cause { get; set; }
    public string transactionNo { get; set; }
    public string referenceNo { get; set; }
}