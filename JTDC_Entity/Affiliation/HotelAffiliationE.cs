using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.Affiliation
{
   public class HotelAffiliationE:CommonProp
    {
        public int User { get; set; }
        public int intTariffConfigID { get; set; }
        public int intID { get; set; }
        public int PropertyID { get; set; } //Hotel ID
        public int intPropertyTypeID { get; set; }
        public int intEntityTypeId { get; set; }
        public string vchapplicationno { get; set; }
        public string UnitName { get; set; }
        public string ContactPerson { get; set; }
        public string MobileNo { get; set; }
        public string LandlineSTDCode { get; set; }
        public string LandLineNo { get; set; }
        public string FAXSTDCode { get; set; }
        public string FAXNo { get; set; }
        public string EmailID { get; set; }
        
        public int StateID { get; set; }
        public string StateNm { get; set; }

        public int DistrictID { get; set; }
        public string DistrictNm { get; set; }

        public int LocationID { get; set; }
        public string LocationName { get; set; }

        public string PIN { get; set; }
        public string Address { get; set; }

        public string RegistrationNo { get; set; }
        public string PANNo { get; set; }
        public string ServiceTAXNo { get; set; }
        public string LabourLicenseNo { get; set; }
        public string RegistrationNoFile { get; set; }
        public string PANNoFile { get; set; }
        public string ServiceTAXNoFile { get; set; }
        public string LabourLicenseNoFile { get; set; }
        //public int    PropertyTypeID { get; set; }
        //public string PropertyTypeName { get; set; }
        public string Photo { get; set; }
        public int intApprovalSts { get; set; }
        public int intPaymentSts { get; set; }
        public string vchSnippet { get; set; }
        public string vchLatitude { get; set; }
        public string vchLongitude { get; set; }
        public string intCheckInType { get; set; }
        public string intCheckInTime { get; set; }
        public string CheckedInTime { get; set; }
        public string CheckedOutTime { get; set; }
        public string vchPropertyInfoDetails { get; set; }
        public int intBankId { get; set; }
        public string BankName { get; set; }
        public string vchBranchName { get; set; }
        public string vchIFSCCode { get; set; }
        public string vchAcccountNo { get; set; }
        public string FacilityXML { get; set; }
        public string RoomTariffXML { get; set; }
        public string DocumentXML { get; set; }
        public string PhotoXML { get; set; }
        public int intFacilityID { get; set; }
        public string vchFacilityTitle { get; set; }
        public string vchfacilitydescription { get; set; }
        public string AddValue { get; set; }

        public int intHotelRoomID { get;set;}
        public string vchRoomType { get; set; }
        public string vchRoomTypeDesc { get; set; }
        //-------------------------M_JTDC_PRO_TAG_HOTEL_FACILITY
        //public int intHotelRoomID { get; set; }
        //public int intFacilityID { get; set; }

        //--------------------------------------T_JTDC_PRO_HOTEL_ROOM_CONFIG
       //public int intPropertyID {get;set;}
       //public int intHotelRoomID { get;set;}// RoomType ID
        public string vchNoOfPerson { get; set; }
        public int intExtraPerson { get; set; }
        public int intExtraBed { get; set; }

        //-------------------------------------M_JTDC_PRO_HOTEL_TARIFF_CONFIG
        //public int intPropertyID { get; set; }
        //public int intRoomConfigID { get; set; }// RoomTypeId
        public int vchNoOfRoomsAvailable { get; set; }
        public decimal dcmPricePerDay { get; set; }
        public decimal dcmExtraPersonRate { get; set; }
       public List<Facility> listFacility{get;set;} 
       public List<RoomType_Tariff> listRoomType_Tariff{get;set;}
       public List<Document> listDocumnt { get; set; }
       public List<Photo> listPhoto { get; set; }
      
       public string facility { get; set; }
       //------------------------------------------Document Properties
       public int intPhotoTypeID { get; set; }      //1-photo,2-file,3-video,4-vertual tour
       public int intDocumentType { get; set; }     //1-registration no.,2-pan no .....
       public string vchDocumentType { get; set; }  //Registration
       public string vchPhoto { get; set; }         //photo name
       public string vchDescription { get; set; }   //Description 

       public bool bitstatus { get; set; }
       public string vchPropertyName { get; set; }
       public int intaffilid { get; set; }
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
       public string vchPaymentSts { get; set; }
       public string vchApprovests { get; set; }
       public int intAfflSts { get; set; }
       public int Status { get; set; }
       public int FacilityDetailID { get; set; }
       public int  intBlockSts { get; set; }
       public string vchBlockRemrk { get; set; }
       public string vchUnblockRmrk { get; set; }
       public string dtBlockedEffectiveDt { get; set; }
       public string dtUnBlockedEffectiveDt { get; set; }
       public string vchEffectiveDt { get; set; }
       public int intCountryId { get; set; }
       public string vchCity { get; set; }
       public string CreatedOnn { get; set; }
       public int intlocationid { get; set; }
       public int intDefault { get; set; }
       public string vchBankName { get; set; }
       public string vchLuxuryTaxNo { get; set; }
       public string vchEPFNo { get; set; }
       public string vchESICNo { get; set; }
       public string vchOther { get; set; }
       public string vchAccountHolderName { get; set; }
       public int intIsRegistered { get; set; }
       public string CAFNo { get; set; }
       public string dtmPaymentdt { get; set; }

   }
   public class AgencyRegistration:CommonProp
   {
       public int intAgencyId { get; set; }
       public string vchAgencyRegNo { get; set; }
       public string vchAgencyName { get; set; }
       public string vchAddress { get; set; }
       public string vchDistFrmBusStand { get; set; }
       public string vchDistFromRailwayStatn { get; set; }
       public string vchDistFrmAirPort { get; set; }
       public string dtmEstablishDt { get; set; }
       public string vchDirectrNm { get; set; }
       public string vchEduQualifDirectr { get; set; }
       public int intIdRegShopAndEstabAct { get; set; }
       public string vchRegNo { get; set; }
       public string vchRegFile { get; set; }
       public int intBankId { get; set; }
       public string vchIFSCCode { get; set; }
       public string vchAccountNo { get; set; }
       public string vchAccHolderNm { get; set; }
       public bool bitGuide { get; set; }
       public string vchTelNo { get; set; }
       public string vchVehicleDtl { get; set; }
       public string vchVehcleJustifctn { get; set; }
       public int intNoofVisitation { get; set; }
       public bool bitSeatingArrng { get; set; }
       public int intNoofSeatingArrng { get; set; }
       public bool bitRegisterAvailble { get; set; }
       public bool bitReportSent { get; set; }
       public string vchOtherInfo { get; set; }
       public bool bitIsIssued { get; set; }
       public bool bitIsVeriReport { get; set; }
       public int intIssuedTo { get; set; }
       public string vchVerifiedRemark { get; set; }
       public string vchVerifiedFile { get; set; }
       public int intUserId { get; set; }
       public int intDesignationId { get; set; }
       public string BankName { get; set; }
       public int intApprove { get; set; }
       public string vchApproveRemark { get; set; }
       public string dtmContractFrom { get; set; }
       public string dtmContractTo { get; set; }
       public List<IssueOfficer> listOff { get; set; }
       public bool bitVehicleHired { get; set; }
       public string vchOfficeOrderNo { get; set; }
       public string vchCertNumber { get; set; }
       public int intMonth { get; set; }
       public int intYear { get;set;}
       public int intDomesticVisitor{get;set;}
       public int intInterVisitor { get; set; }
       public int intStatisticId { get; set; }

   }
   public class IssueOfficer:CommonProp
   {
       public int intOffId { get; set; }
       public int intDesigId { get; set; }
       public string vchDesig { get; set; }
       public string vchOfficerName { get; set; }
       public int SlNo { get; set; }
   }
        public class state
        {
            public int StateID { get; set; }
            public string StateNm { get; set; }
            public string StateCode { get; set; }

        }
        public class District
        {
            public int DistrictID { get; set; }
            public string DistrictNm { get; set; }
        }


        public class Location
        {
            public int LocationID { get; set; }
            public string LocationName { get; set; }
        }
        public class Bank
        {
            public int intBankId { get; set; }
            public string BankName { get; set; }
        }
        public class Facility
        {

            public int intFacilityID { get; set; }
            public string vchFacilityTitle { get; set; }
            public int FacilityDetailID { get; set; }
            public int Status { get; set; }
        }
        public class RoomType_Tariff

        {
            public int PropertyID { get; set; }
            public int intTariffConfigID { get; set; }
            public int intID { get; set; }
            public int intHotelRoomID { get; set; }
            public string vchRoomType { get; set; }
            public string vchNoOfPerson { get; set; }
            public int intExtraPerson { get; set; }
            public int intExtraBed { get; set; }
            public int vchNoOfRoomsAvailable { get; set; }
            public decimal dcmPricePerDay { get; set; }
            public decimal dcmExtraPersonRate { get; set; }
            public string AddValue { get; set; }
            public string vchRoomTypeDesc { get; set; }
        }
        public class Document
        {

            public int intPhotoTypeID { get; set; }      //1-photo,2-file,3-video,4-vertual tour
            public int intDocumentType { get; set; }     //1-registration no.,2-pan no .....
            public string vchDocumentType { get; set; }  //Registration
            public string vchPhoto { get; set; }         //photo name
            public string vchDescription { get; set; } 
           public string vchDocumentNo { get; set; }  //Transport Affiliation
           public string vchDocNm { get; set; }   //Transport Affiliation
           public string vchDocuDescription { get; set; }   //Transport Affiliation
           public string intUploadSts { get; set; }
        }
        public class Photo
        {
            public int intPhotoTypeID { get; set; }      //1-photo,2-file,3-video,4-vertual tour
            public string vchPhoto { get; set; }         //photo name
            public string vchDescription { get; set; }   // photo title
            public string intUploadSts { get; set; }
        }

        public class TrackSts
        {
            public string ApplicationNo { get; set; }
            public int ApprovalCode { get; set; }
            public string ApprovalStatus { get; set; }
            public string ApprovedDate { get; set; }
            public string PropertyName { get; set; }
            public string ContactPerson { get; set; }
            public string MobileNo { get; set; }
            public string PIN { get; set; }
            public string Address { get; set; }
            public int PaymentCode { get; set; }
            public string PaymentStatus { get; set; }
            public string Actiontakenby { get; set; }
            public string Actiontobetakenby { get; set; }
            public decimal Amount { get; set; }
            public string AppliedOn { get; set; }
        }

        public class SingleWindowTrackSts
        {
           public List<TrackSts> ListTrackSts {get;set;}
          
        }
}
