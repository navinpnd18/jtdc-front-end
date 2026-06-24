using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class TransporterRegd : CommonProp
    {
        public int TransporterId { get; set; }
        public string TransporterName { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string Mobile { get; set; }
        public string STDPhone { get; set; }
        public string Phone { get; set; }
        public string STDF { get; set; }
        public string Fax { get; set; }
        public string EmailId { get; set; }
        public string AggrementNo { get; set; }
        public string ContractFrom { get; set; }
        public string ContractTo { get; set; }
        public int State { get; set; }
        public string StateNm { get; set; }
        public int City { get; set; }
        public string CityNm { get; set; }
        public int Pin { get; set; }

        public string Description { get; set; }
        public int OperationStatus { get; set; }
        public string AccountNo { get; set; }
        public int BankNm { get; set; }
        public string BankName { get; set; }
        public string BranchNm { get; set; }
        public string IFSC { get; set; }
        public int IfCertified { get; set; }
        public int DocId { get; set; }
        public int DocumentType { get; set; }
        public string DocumentTypeNm { get; set; }
        public string DocNo { get; set; }
        public List<TransporterRegd> XML { get; set; }
        public int CertificateId { get; set; }
        public string CertificateType { get; set; }
        public string vchFileNm { get; set; }
        public string AddValue { get; set; }
        public string RegdNo { get; set; }
        public int User { get; set; }
        public int EntityId { get; set; }



    }
}

