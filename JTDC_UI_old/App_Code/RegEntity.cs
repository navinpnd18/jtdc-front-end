using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RegEntity
/// </summary>
/// 
namespace Models
{
    public class RegEntity
    {
        public RegEntity()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        public class Applications
        {
            public int inRegId { get; set; }

            public string stApplicationNo { get; set; }

            public string stName { get; set; }

            public string stMobileNo { get; set; }

            public string stEmail { get; set; }

            public DateTime? dtDOB { get; set; }

            public string stAdharCardNo { get; set; }

            public string stPanCardNo { get; set; }

            public string stLandLineNo { get; set; }
            public string stLocation { get; set; }
            public string stAddress { get; set; }
            public string stPermantAdd { get; set; }
            public string stCurrentAdd { get; set; }


            public string stFax { get; set; }

            public string dtStartDateUnit { get; set; }
            public string stActivities { get; set; }
            public string stCategoryUnit { get; set; }
            
            public string stNameFirm { get; set; }

            public string stRegNoFirm { get; set; }

            public string stGstNoFirm { get; set; }

            public string stPanNoFirm { get; set; }

            public string stNameOwner { get; set; }

            public string stMobileNoOwner { get; set; }

            public string stEmailOwner { get; set; }

            public string stPermantAddOwner { get; set; }

            public string stCurrentAddOwner { get; set; }

            public string stPanNoOwner { get; set; }

            public string stLandLineNoOwner { get; set; }

            public string stFaxOwner { get; set; }

            public string stManagerName { get; set; }

            public string stManagerAddress { get; set; }

            public int? inYrConstruction { get; set; }

            public bool? bitRented { get; set; }

            public bool? bIsAffilated { get; set; }

            public string stStatutoryPos { get; set; }

            public int? inAreaSqUnit { get; set; }

            public string stOfficeLocationArea { get; set; }

            public int? inOfficeReceptionArea { get; set; }

            public bool? bIsOfficeToiletFacility { get; set; }

            public string stAreaApplied { get; set; }

            public string stLocalParticipation { get; set; }

            public bool? bitHindiSpeak { get; set; }

            public bool? bitHindiWrite { get; set; }

            public bool? bitHindiRead { get; set; }

            public bool? bitEngSpeak { get; set; }

            public bool? bitEngWrite { get; set; }

            public bool? bitEngRead { get; set; }

            public string stOther1Lang { get; set; }

            public bool? bitOther1Speak { get; set; }

            public bool? bitOther1Write { get; set; }

            public bool? bitOther1Read { get; set; }

            public string stOther2Lang { get; set; }

            public bool? bitOther2Speak { get; set; }

            public bool? bitOther2Write { get; set; }

            public bool? bitOther2Read { get; set; }

            public int? inSizeOffice { get; set; }

            public string stApplicationType { get; set; }
            public string stAppPrefix { get; set; }


            public int? inCreatedBy { get; set; }

            public DateTime? dtCreatedDate { get; set; }

            public int? inModifiedBy { get; set; }

            public DateTime? dtModifiedDate { get; set; }

            public bool? bitStatus { get; set; }

            public string stStatus { get; set; }

            public string stRemarks { get; set; }

            public bool? bitPaymentDone { get; set; }

            public DateTime? dtApproved_RejectDt { get; set; }

            public decimal? dcAppFee { get; set; }

            public decimal? dcApprovedAmt { get; set; }

            public int? inActionById { get; set; }
            public string stFolderName { get; set; }

        }

        public class AccommReg
        {
            public string stAccomUnit { get; set; }

            public int inAreaSqUnit { get; set; }
            public string stAddress { get; set; }
            public string stLandLineNo { get; set; }
            public string stMobileNo { get; set; }

            public string stFax { get; set; }

            public string stEmail { get; set; }

            public string stRegNo { get; set; }

            public string stGstNo { get; set; }

            public string stPanNo { get; set; }
            public string stOther { get; set; }

            public string stNameOwner { get; set; }
            public string stPanNoOwner { get; set; }

            public string stPermantAddOwner { get; set; }

            public string stCurrentAddOwner { get; set; }
            public string stContactNoOwner { get; set; }
            public string stFaxOwner { get; set; }

            public string stEmailOwner { get; set; }

            public string stManagerName { get; set; }

            public string stManagerQualification { get; set; }

            public string stManagerAddress { get; set; }

            public string inYrConstruction { get; set; }

            public Boolean bitRented { get; set; }

            public string dtStartDateUnit { get; set; }

            public string stLocalParticipation { get; set; }
            public string stSafetyEqp { get; set; }

        }
        public class TourOperatorDetails
        {
            public string stTourOperatorUnit { get; set; }
            public string stPermantAddress { get; set; }
            public string stCurrentAddress { get; set; }

            public int inAreaSqUnit { get; set; }
            public string stAddress { get; set; }
            public string stLandLineNo { get; set; }
            public string stMobileNo { get; set; }

            public string stFax { get; set; }

            public string stEmail { get; set; }

            public string stCompanyName { get; set; }

            public string stGstNo { get; set; }

            public string stPanNo { get; set; }
            public string stOther { get; set; }

            public string stOwnerName { get; set; }

            public string stMobileNoOwner { get; set; }

            public string stOwnerTelephone { get; set; }
            public string stRegNoFirm { get; set; }
            public string stGstNoFirm { get; set; }
            public string stPanNoFirm { get; set; }

            public string stOtherFirm { get; set; }

            public string stPanNoOwner { get; set; }

            public string stPermantAddOwner { get; set; }

            public string stCurrentAddOwner { get; set; }
            public string stContactNoOwner { get; set; }
            public string stFaxOwner { get; set; }

            public string stEmailOwner { get; set; }

            public string stManagerName { get; set; }

            public string stManagerQualification { get; set; }

            public string stManagerAddress { get; set; }

            public string inYrConstruction { get; set; }

            public int inOfficeArea { get; set; }
            public string stOfficeLocationArea { get; set; }
            public int inOfficeReceptionArea { get; set; }
            public string stOfficeToiletFacility { get; set; }
            public string stCategoryAdventure { get; set; }
            public string dtStartDateUnit { get; set; }

            public string stLocalParticipation { get; set; }
            public string stActivities { get; set; }

        }
        public class Registration
        {
            public Registration()
            {

            }
            public Applications Applications { get; set; }
            public List<Accom> Accom { get; set; }
            public List<Documents> Documents { get; set; }
        }
        public class Registrations
        {
            public AccommReg AccommReg { get; set; }
            public List<Accom> Accom { get; set; }
            public List<Documents> Documents { get; set; }


        }

        public class TravelAgentReg
        {
            public TravelAgeDetails TravelAgeDetails { get; set; }
            public List<Documents> Documents { get; set; }


        }
        public class TravelAgeDetails
        {
            public Boolean bIsAffilated { get; set; }
            public string stName { get; set; }
            public string stLocation { get; set; }
            public string stMobileNo { get; set; }
            public string stFax { get; set; }

            public string stEmail { get; set; }
            public string stLandLineNo { get; set; }
            public string stAddress { get; set; }
            public int inSize { get; set; }
            //Details of the offfice premises

            public int inAreaSqUnit { get; set; }
            public string stOfficeLocationArea { get; set; }
            public int inOfficeReceptionArea { get; set; }
            public Boolean bIsOfficeToiletFacility { get; set; }

            public DateTime dtStartDateUnit { get; set; }
            public string stActivities { get; set; }
            public string stStatutoryPos { get; set; }
            //Details of the Company Details
            public string stFirmName { get; set; }
            public string stRegNoFirm { get; set; }

            public string stGstNoFirm { get; set; }

            public string stPanNoFirm { get; set; }
            public string stOtherFirm { get; set; }
            //Partner / Owner /Director Details

            public string stNameOwner { get; set; }
            public string stPanNoOwner { get; set; }

            public string stPermantAddOwner { get; set; }

            public string stCurrentAddOwner { get; set; }
            public string stMobileNoOwner { get; set; }
            public string stEmailOwner { get; set; }

            public string stLocalParticipation { get; set; }
            public decimal dcAppFee { get; set; }

        }
        public class Accom
        {
            public Accom()
            {

            }
            public string stGuestRoom { get; set; }
            public string stNoRoom { get; set; }
            public string stAreaSqUnit { get; set; }
            public string stFacilities { get; set; }
            public string stRoomTariff { get; set; }

        }

        public class EntertainmentDetails
        {
            public string stEntertainmentUnit { get; set; }
            public string stAddress { get; set; }
            public string stLandLineNo { get; set; }
            public string stMobileNo { get; set; }

            public string stFax { get; set; }

            public string stEmail { get; set; }

            public string stRegNo { get; set; }

            public string stGstNo { get; set; }

            public string stPanNo { get; set; }
            public string stOther { get; set; }

            public string stOwnerName { get; set; }

            public string stPanNoOwner { get; set; }

            public string stPermantAddOwner { get; set; }

            public string stCurrentAddOwner { get; set; }
            public string stContactNoOwner { get; set; }
            public string stFaxOwner { get; set; }

            public string stEmailOwner { get; set; }
            public string stMobileNoOwner { get; set; }
            public string stLandLineNoOwner { get; set; }

            public string stManagerName { get; set; }


            public string stManagerAddress { get; set; }

            public string inYrConstruction { get; set; }
            public DateTime dtStartDateUnit { get; set; }

            public string stFacilities { get; set; }
            public string stCategoryEntertainment { get; set; }

        }
        public class TourismDetails
        {
            public string stTourismUnit { get; set; }
            public string stPermantAddress { get; set; }
            public string stCurrentAddress { get; set; }

            public string stLandLineNo { get; set; }
            public string stMobileNo { get; set; }

            public string stFax { get; set; }

            public string stEmail { get; set; }
            public string stCompanyName { get; set; }
            public string stRegNoFirm { get; set; }

            public string stGstNoFirm { get; set; }

            public string stPanNoFirm { get; set; }
            public string stOtherFirm { get; set; }

            public string stOwnerName { get; set; }

            public string stPanNoOwner { get; set; }

            public string stPermantAddOwner { get; set; }

            public string stCurrentAddOwner { get; set; }
            public string stContactNoOwner { get; set; }

            public string stEmailOwner { get; set; }
            public string stMobileNoOwner { get; set; }
            public string stOwnerTelephone { get; set; }
            public string stFaxOwner { get; set; }

            public string stManagerName { get; set; }


            public string stManagerAddress { get; set; }

            public int inOfficeArea { get; set; }

            public string stOfficeLocationArea { get; set; }
            public int inOfficeReceptionArea { get; set; }
            public string stOfficeToiletFacility { get; set; }

            public DateTime dtStartDateUnit { get; set; }

            public string stCategoryAdventure { get; set; }


        }
        public class TourGuideDetails
        {
            public string stName { get; set; }
            public DateTime dtDOB { get; set; }
            public string stAdharCardNo { get; set; }

            public string stPanCardNo { get; set; }

            public string stMobileNo { get; set; }
            public string stEmail { get; set; }
            public string stAreaApplied { get; set; }
            public string stPermantAdd { get; set; }
            public string stCurrentAdd { get; set; }
            public string bitHindiSpeak { get; set; }
            public Boolean bitHindiWrite { get; set; }
            public Boolean bitHindiRead { get; set; }
            public Boolean bitEngSpeak { get; set; }
            public Boolean bitEngRead { get; set; }
            public Boolean bitEngWrite { get; set; }

            public string stOther1Lang { get; set; }

            public Boolean bitOther1Speak { get; set; }
            public Boolean bitOther1Write { get; set; }
            public Boolean bitOther1Read { get; set; }
            public string stOther2Lang { get; set; }

            public Boolean bitOther2Speak { get; set; }
            public Boolean bitOther2Write { get; set; }
            public Boolean bitOther2Read { get; set; }
        }
        public class PhotoGraphyDetails
        {
            public string stName { get; set; }
            public DateTime dtDOB { get; set; }
            public string stAdharCardNo { get; set; }

            public string stPanCardNo { get; set; }

            public string stMobileNo { get; set; }
            public string stEmail { get; set; }
            public string stAreaApplied { get; set; }
            public string stPermantAdd { get; set; }
            public string stCurrentAdd { get; set; }
            public string bitHindiSpeak { get; set; }
            public Boolean bitHindiWrite { get; set; }
            public Boolean bitHindiRead { get; set; }
            public Boolean bitEngSpeak { get; set; }
            public Boolean bitEngRead { get; set; }
            public Boolean bitEngWrite { get; set; }

            public string stOther1Lang { get; set; }

            public Boolean bitOther1Speak { get; set; }
            public Boolean bitOther1Write { get; set; }
            public Boolean bitOther1Read { get; set; }
            public string stOther2Lang { get; set; }

            public Boolean bitOther2Speak { get; set; }
            public Boolean bitOther2Write { get; set; }
            public Boolean bitOther2Read { get; set; }
        }
        public class BoatOperatorDetails
        {
            public string stName { get; set; }
            public DateTime dtDOB { get; set; }
            public string stAdharCardNo { get; set; }


            public string stPanCardNo { get; set; }

            public string stMobileNo { get; set; }
            public string stEmail { get; set; }

            public Boolean bitBoatRented { get; set; }
            public string stAreaApplied { get; set; }

            public string stActivity { get; set; }
            public string stPermantAdd { get; set; }
            public string stCurrentAdd { get; set; }
            public string bitHindiSpeak { get; set; }
            public Boolean bitHindiWrite { get; set; }
            public Boolean bitHindiRead { get; set; }
            public Boolean bitEngSpeak { get; set; }
            public Boolean bitEngRead { get; set; }
            public Boolean bitEngWrite { get; set; }

            public string stOther1Lang { get; set; }

            public Boolean bitOther1Speak { get; set; }
            public Boolean bitOther1Write { get; set; }
            public Boolean bitOther1Read { get; set; }
            public string stOther2Lang { get; set; }

            public Boolean bitOther2Speak { get; set; }
            public Boolean bitOther2Write { get; set; }
            public Boolean bitOther2Read { get; set; }
        }
        public class Documents
        {
            public Documents()
            {

            }
            public string stDocof { get; set; }
            public string stDocName { get; set; }
            public string stDocPath { get; set; }

        }
        public class EntertainmentReg
        {
            public EntertainmentDetails EntertainmentDetails { get; set; }
            public List<Documents> Documents { get; set; }
        }
        public class TourismReg
        {
            public TourismDetails TourismDetails { get; set; }
            public List<Documents> Documents { get; set; }
        }
        public class TourOperatorReg
        {
            public TourOperatorDetails TourOperatorDetails { get; set; }
            public List<Documents> Documents { get; set; }
        }
        public class TourGuideReg
        {
            public TourGuideDetails TourGuideDetails { get; set; }
            public List<Documents> Documents { get; set; }
        }
        public class PhotoGraphyReg
        {
            public PhotoGraphyDetails PhotoGraphyDetails { get; set; }
            public List<Documents> Documents { get; set; }
        }
        public class BoatOperatorReg
        {
            public BoatOperatorDetails BoatOperatorDetails { get; set; }
            public List<Documents> Documents { get; set; }
        }
        public class RegRequest
        {
            public int inRegId { get; set; }
            public int inDesgId { get; set; }
            public string stCategory { get; set; }
            public int inCategoryAmt { get; set; }

            public bool bitApprovedByDGM { get; set; }

            public DateTime dtApprovedByDGM { get; set; }
            public string stApprovedByDGMRemarks { get; set; }
            public bool bitApprovedByGM { get; set; }
            public DateTime dtApprovedByGM { get; set; }
            public string stApprovedByGMRemarks { get; set; }

            public bool bitApprovedByMD { get; set; }

            public string Action { get; set; }
            public decimal dcApprovedAmt { get; set; }
            public string stStatus { get; set; }
            public string stRemarks { get; set; }
            public int inActionById { get; set; }
            public DateTime dtDate { get; set; }
            public int PageIndex { get; set; }
            public int PageSize { get; set; }

        }
        public class BillDeskResponse
        {
            public int inRegId { get; set; }
            public string stTableName { get; set; }
            public string stAppFor { get; set; }
            public string MerchantId { get; set; }
            public string stCustomerID { get; set; }
            public string stMemberID { get; set; }

            public int inCustomerID { get; set; }

            public string TxnReferenceNo { get; set; }
            public string BankReferenceNo { get; set; }
            public decimal TxnAmount { get; set; }
            public string BankID { get; set; }
            public string BankMerchantID { get; set; }
            public string TxnType { get; set; }
            public string TxnDate { get; set; }
            public string SettlementType { get; set; }
            public Int16 PaymentStatus { get; set; }
            public string AuthStatus { get; set; }
            public string ErrorStatus { get; set; }
            public string ErrorDescription { get; set; }

            public string Msg { get; set; }

        }
    }
}