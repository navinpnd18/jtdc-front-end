using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class Payments:CommonProp
    {
        public string consumerCode { get; set; }
        public int consumerId { get; set; }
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
        public int serviceId { get; set; }
        public string responseUrl { get; set; }
        public int payStatus { get; set; }
        public string cause { get; set; }
        public string authStatus { get; set; }
        public string authStatusMsg { get; set; }

    }
    public class Refund : CommonProp
    {
        public string BookingRefNo { get; set; }
        public string TxnReferenceNo { get; set; }
        public string BankReferenceNo { get; set; }
        public string Amount { get; set; }
        public string currency { get; set; }
        public string BankName { get; set; }
        public string TxnType { get; set; }
        public string TxnDate { get; set; }
        public int ServiceId { get; set; }
        public string BookingIds { get; set; }

    }
}
