using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.Affiliation
{
   public class AgentAffiliationE:CommonProp
    {
         public int PropertyID { get; set; } //TRANSPORTER ID
        public int intEntityTypeId { get; set; }
        public int intAgentID{get;set;}
        public string vchAgentName { get; set; }
        public string vchAddress { get; set; }
        public string vchContactPerson { get; set; }
        public string vchMobileNo { get; set; }
        public string vchLandLineSTDCode { get; set; }
        public string vchLandLineNumber { get; set; }
        public string vchFaxSTDCode { get; set; }
        public string vchFaxNumber { get; set; }
        public string vchEmailID { get; set; }
        public string vchRegistrationNo { get; set; }
        public string vchContractFrom{get;set;}
        public string vchContractTo{get;set;}
        
        public int    StateID { get; set; }
        public string StateNm { get; set; }

        public int intLocationID { get; set; }
        public string LocationNm { get; set; }

        public int intDistrictID { get; set; }
          public string vchintDistrict { get; set; }

        public string vchPIN { get; set; }
        public string vchVehicleFleetDetails { get; set; }
       
        public string vchContractAgreementNo { get; set; }
        public string vchAccountNo { get; set; }

       public int intBankID{get;set;}
       public string BankName{get;set;}
        public string vchBranchName{get;set;}
       public string vchIFSC{get;set;}

      
        public string vchFacilityProvidedToTourist { get; set; }
       //public int intBlockStatus{get;set;}
       public string vchBlockRemarks { get; set; }
       // public string dtmBlockEffectiveFrom { get; set; }
        public string vchUnBlockRemarks { get; set; }
       // public string dtmUnBlockEffectiveFrom { get; set; }
        public int intAgentTypeId { get; set; }

        public string vchapplicationNo { get; set; }
       public bool bitstatus { get; set; }
       public int intaffilId { get; set; }
       public string vchactiontakenby { get; set; }
       public string vchactiontobetakenby { get; set; }
       public int intactiontakenby { get; set; }
       public int intactiontobetakenby { get; set; }
       public string dtmapproveddt { get; set; }
       public string dtmcontractendeddt { get; set; }
       public string dtmcontractstarteddt { get; set; }
       public int intdesigid { get; set; }
       public int intlevelid { get; set; }
       public int intNoofApproval { get; set; }
       public string vchRemark { get; set; }
       public decimal amount { get; set; }
       public int vchPaymentSts { get; set; }
       public int vchApprovests { get; set; }
       public int intAfflSts { get; set; }
       public int intBlockSts { get; set; }
       public string vchBlockRemrk { get; set; }
       public string vchUnblockRmrk { get; set; }
       public string vchEffectiveDt { get; set; }
       public string vchBlockEffectiveDt { get; set; }
       public int User { get; set; }
       public int intCountryId { get; set; }
       public string vchCity { get; set; }
       public string CreatedOnn { get; set; }
       public string vchServiceTaxDocuNo { get; set; }
       public string vchServiceTaxFile { get; set; }
       public string vchPanCardDocuNo { get; set; }
       public string vchPanCardFile { get; set; }
       public string vchLabourLicDocuNo { get; set; }
       public string vchLabourLicFile { get; set; }
       public string vchOtherDocuNo { get; set; }
       public string vchOtherFile { get; set; }
       public string vchTMessage { get; set; }
       public string vchTDt { get; set; }
       public string vchBref { get; set; }
       public string vchCAFNo { get; set; }
       public string Approvests { get; set; }
       public string PaymentSts { get; set; }
       public string dtmPaymentdt { get; set; }
       public string vchOfceAddressProofFile { get; set; }
       public string vchRegUnderDeptTourismNo { get; set; }
       public string vchRegUnderDeptTourismFile { get; set; }
       public string vchRegUnderShpEstabNo { get; set; }
       public string vchRegUnderShpEstabFile { get; set; }
       public string vchDeptTourStateNm { get; set; }
       public bool bitUnderDeptTourism { get; set; }
       public int intRegUnderDeptTourismStateId { get; set; }
       public string vchAadharNo { get; set; }
       public int intGstinStateId { get; set; }
       public string vchStateCode { get; set; }
       public string vchGSTINNo { get; set; }
       public string vchGSTINst { get; set; }
       public string vchBankReferenceNo { get; set; }
       public string vchTxnReferenceNo { get; set; }
       public string vchStatusReason { get; set; }
       public string vchTxnDate { get; set; }
       public int intVerifySts { get; set; }
       public int intGenerateCertiSts { get; set; }
       public int intSignedCertiSts { get; set; }
       public string vchSignedCertiNm { get; set; }
       public string vchGSTINFileNm { get; set; }
       public int intCancelSts { get; set; }
       public string vchcancelremark { get; set; }
       public int intCityID { get; set; }
       public int intEditPermission { get; set; }
       public string vchChequeDDNo { get; set; }
       public decimal numAmount { get; set; }
   }

  
 
    
}
