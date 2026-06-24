using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.Affiliation
{
   public class TransportAffiliationE:CommonProp
    {
         //-------------------------Transporter Entity------------------------------
        public int PropertyID { get; set; } //TRANSPORTER ID
        public int intEntityTypeId { get; set; }
        public int intTransporterType{get;set;}
        public string vchApplicationNo { get; set; }
        public string vchTransporterName { get; set; }
        public string vchContactPerson { get; set; }
        public string vchMob { get; set; }
        public string vchSTDPho { get; set; }
        public string vchPhone { get; set; }
        public string vchSTDF { get; set; }
        public string vchFax { get; set; }
        public string vchEmailId { get; set; }
        public string vchAggrementNo { get; set; }
        public string vchContractFrom{get;set;}
        public string vchContractTo{get;set;}

        public int    StateID { get; set; }
        public string StateNm { get; set; }

        public int intCity { get; set; }
        public string CityNm { get; set; }

       

        public int intPin { get; set; }
        public string vchAddress { get; set; }
        public string vchDescp{get;set;}
       public int intOperationStatus{get;set;}
        public string vchRegdNo { get; set; }
        public string vchAccountNo { get; set; }

       public int intBankId{get;set;}
       public string BankName{get;set;}
        public string vchBranchNm{get;set;}
       public string vchIFSC{get;set;}

       public int intIfCertified{get;set;}
        public string vchServiceTaxDocNo { get; set; }
       public string vchServiceTaxDocNm{get;set;}
       public string vchPanCardDocNo { get; set; }
        public string vchPanCardDocNm { get; set; }
        public string vchLabourDocNo { get; set; }
        public string vchLabourDocNm { get; set; }
        public string vchAdditionalDocNo { get; set; }
        public string vchAdditionalDocNm { get; set; }
        
        public int intApprovalSts { get; set; }
        public int intPaymentSts { get; set; }
        public int intBlockSts { get; set; }
        public string vchBlockRemrk { get; set; }
        public string vchUnblockRmrk { get; set; }
        public string vchEffectiveDt { get; set; }
        public string vchPIN { get; set; }



       //-------------------------Vehicle Entity------------------------------

        //public int    intTransporterId { get; set; }
        //public string PropertyTypeName { get; set; }
        
       public int intCategoryId{get;set;}
       public string vchCategory{get;set;}
       public int intSubCategoryId{get;set;}
        public string vchSubCategory{get;set;}
       public string vchModel{get;set;}
       public int intVehicleType{get;set;}
       public string vchVehicleType { get; set; }
       public string vchVehicleNo{get;set;}
       public string vchNoOfSeats{get;set;}
       public int intFuleType{get;set;}
       public string vchFuleType { get; set; }
       public int intVehicleDtlId { get; set; }
       public string vchPhoto { get; set; }
      // public string vchDescp { get; set; }


        //-------------------------Document Entity------------------------------
      // public int intTransportId { get;set;}
       public int intDocumentType { get; set; }     //1-registration no.,2-pan no .....
       public string vchDocumentType { get; set; }  //Registration
       public string vchDocumentNo { get; set; }
       public string vchDocNm { get; set; }
       public string vchDocuDescription { get; set; }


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


       public List<Vehicle> listVehicel{get;set;} 
     
       public List<Document> listDocumnt { get; set; }
     
      
       public string vchPropertyName { get; set; }
       public int intCountryId { get; set; }
       public string vchCity { get; set; }
       public string vchCAFNo { get; set; }
       public string CreatedOnn { get; set; }
       public string Approvests { get; set; }
       public string PaymentSts { get; set; }
       public string dtmPaymentdt { get; set; }
   }

       

        public class Category
        {
            public int intCategoryId { get; set; }
            public string vchCategory { get; set; }
        }
       
        public class SubCategory
        {

            public int intSubCategoryId { get; set; }
            public string vchSubCategory { get; set; }


        }


     public class City
        {
            public int intCity { get; set; }
            public string CityNm { get; set; }
        }

     //public class Document
     //{

        
     //    public int intDocumentType { get; set; }     //1-registration no.,2-pan no .....
     //    public string vchDocumentType { get; set; }  //Registration
     //    public string vchDocumentNo { get; set; }
     //    public string vchDocNm { get; set; }
     //    public string vchDescription { get; set; }

     //}

     public class Vehicle
     {

         // public int intTransporterId { get; set; } 
         public int intCategoryId { get; set; }
         public string vchCategory { get; set; }
         public int intSubCategoryId { get; set; }
         public string vchSubCategory { get; set; }
         public string vchModel { get; set; }
         public int intVehicleType { get; set; }
         public string vchVehicleNo { get; set; }
         public string vchNoOfSeats { get; set; }
         public int intFuleType { get; set; }
         public string vchPhoto{get;set;}
         public string vchDescp{get;set;}
         public string intUploadSts { get; set; }
     }
 
    }

