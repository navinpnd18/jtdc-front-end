using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class Bidders:Tender
    {
        public int BidderId { get; set; }
        public string BidderName { get; set; }
        public int Nationality { get; set; }
        public string National { get; set; }
        public string Currency { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public int OrgType { get; set; }
        public string OrgName { get; set; }
        public string CompanyName { get; set; }
        public string ContactPerson { get; set; }
        public string Designation { get; set; }
        public string SignCertSlno { get; set; }
        public string CertUserName { get; set; }
        public string CertOwner { get; set; }
        public string CertExpiry { get; set; }
        public string CertAuthCAIssuer { get; set; }
        public string CertClass { get; set; }
        public string CepherCertSlno { get; set; }
        public string CepherUserName { get; set; }
        public string CepherOwner { get; set; }
        public string CepherExpiry { get; set; }
        public string CepherAuthCAIssuer { get; set; }
        public string CepherClass { get; set; }
        public int Status { get; set; }
        public int TendId { get; set; }
        public int BidCategory { get; set; }
        public string AwardedeBidderIds { get; set; }
        public string RejectedBidderIds { get; set; }
        public string AwardedRemarks { get; set; }
        public string RejectedRemarks { get; set; }
        public int QuestionId { get; set; }
        public string Answer { get; set; }
    }
}
