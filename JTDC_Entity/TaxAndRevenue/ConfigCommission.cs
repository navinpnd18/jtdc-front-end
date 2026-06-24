using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class ConfigCommission : CommonProp
    {
        public int CommissionConfigId { get; set; }
        public int CommissionEntityTypeId { get; set; }
        public string CommissionEntityName { get; set; }
        public int BookingServiceTypeId { get; set; }
        public string BookingServiceTypeName { get; set; }
        public string SharingPercentage { get; set; }
        public string EffectOn { get; set; }
        public string EffectTo { get; set; }
        public List<GenerateCommissionXMLDetails> GnrtComisonXMLDtls { get; set; }
        public string CommissionConfigDetails { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal AmountToBePaid { get; set; }
        public decimal BookingAmount { get; set; }
        public decimal PreviousDueAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int CommissionEntityId { get; set; }
        public int ModeOfPymnt { get; set; }
        public string ChequeDDNo { get; set; }
        public DateTime ChequeDDDate { get; set; }
        public DateTime PymntDate { get; set; }
        public int ComisonInvocId { get; set; }
        public int ComisonInvocSts { get; set; }
    }
    public class GenerateCommissionXMLDetails
    {
        public int DetailsId { get; set; }
        public int ServiceTypId { get; set; }
        public string ServiceTypName { get; set; }
        public decimal CommissionPercentage { get; set; }
        public string CommissionSharing { get; set; }
        public DateTime EffectFromDate { get; set; }
        public string EffectFrom { get; set; }
        public decimal AgntBaseBookingAmt { get; set; }

    }
}
