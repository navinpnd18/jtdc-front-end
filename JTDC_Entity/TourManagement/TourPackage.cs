using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.TourManagement
{
    public class TourPackage : CommonProp
    {
        public int SlNo { get; set; }
        public int TourPackageId { get; set; }
        public string PackageName { get; set; }
        public string Sightseen { get; set; }
        public string Location { get; set; }
        
        public string Price { get; set; }
        public string ContactDetails { get; set; }
        public int CouplePackage { get; set; }
        public string Inclusions { get; set; }
        public string Exclusions { get; set; }
        public string SmallSegmentPrice { get; set; }
        public string UpperSegmentPrice { get; set; }
        public string MUVsPrice { get; set; }
        public string SUVsPrice { get; set; }
        public string Descp { get; set; }
        public string AddValue { get; set; }
        public int LocationId { get; set; }
        public string LocationNm { get; set; }
        public int HotelId { get; set; }
        public string HotelNm { get; set; }
        public string Place { get; set; }
        public int PriceId { get; set; }
        public int CatId { get; set; }
        public string CatS { get; set; }
        public int SiteId { get; set; }
        public List<TourPackage> PackagePrice { get; set; }
        public List<TourPackage> PackageSiteSeen { get; set; }
        
        public int AccomodationId { get; set; }
        public List<TourPackage> PackageAccomodation { get; set; }
        public int HotelName { get; set; }
        public int RoomType { get; set; }
        public string HotelNameS { get; set; }
        public string RoomTypeS { get; set; }
        public int NoOfNight { get; set; }
        public int NoOfDays { get; set; }

        public int FileId { get; set; }
        //public List<TourPackage> PackageFile { get; set; }
        public string vchTitle { get; set; }
        public int TypeI { get; set; }
        public string TypeS { get; set; }
        public string FFileName { get; set; }

        public int ItineraryId { get; set; }
        public List<TourPackage> PackageItinerary { get; set; }
        public int ItineraryDay { get; set; }
        public string Origin { get; set; }
        public string Departure { get; set; }
        public string Destination { get; set; }
        public string Arrival { get; set; }
        public string Particulars { get; set; }

        public int DiscountId { get; set; }
        public int TDiscountId { get; set; }
        

        public List<TourPackage> PkgDiscount1 { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int DiscountSeasonIn { get; set; }
        public string DiscountSeasonAmt { get; set; }
        public int StatusAddMoreS { get; set; }

        public List<TourPackage> PkgDiscount2 { get; set; }
        public int DiscountNormalFor { get; set; }
        public int DiscountNormalIn { get; set; }
        public string DiscountNormalAmt { get; set; }
        public int StatusAddMoreN { get; set; }
        public List<Accomodation> Accomodation { get; set; }
        public List<Itinerary> Itinerary { get; set; }
        public List<Vehicle> Vehicle { get; set; }
        public List<SiteSeeing> SiteSeeing { get; set; }
        public List<PhotoVideoVirtualTour> Photo { get; set; }
        public List<PackageDetail> PackageDetail { get; set; }
        public List<PhotoVideoVirtualTour> VideoVirtualTour { get; set; }
        public List<TaxDetail> taxdetail { get; set; }
        public int intTourPackageId { get; set; }
        public string vchPackageName { get; set; }
        public int intNoOfDays { get; set; }
        public int intNoOfNight { get; set; }
        public string vchFileName { get; set; }
        public string ValidFrom { get; set; }
        public string ValidTo { get; set; }
        public int EntityType { get; set; }

       
        public int intFileId {get;set;}
        public string vchTypeId {get;set;}
		public int intUserType {get;set;}
		public int intUserId {get;set;}

        public decimal numbaseAmt { get; set; }
        public decimal numDiscountedAmt { get; set; }
        public decimal numLuxuryTax { get; set; }
        public decimal numServixTaxAmt { get; set; }
        public decimal numTotalAmt { get; set; }
        public string bookingDt { get; set; }
        public int intBookingId { get; set; }
        public string vchInvoiceNo { get; set; }
        public string vchUpdatedOn { get; set; }
        public string dtPayment { get; set; }
        public string dtIssudate { get; set; }
        public string vchChqueDDNo { get; set; }
        public int intPaymentmode { get; set; }
        public string vchVisitorName { get; set; }
        public string vchMobile { get; set; }
        public string vchEmailId { get; set; }
        public string vchAddress { get; set; }
        public int PaymentSts { get; set; }
        public int intBookingType { get; set; }
        public string dtmCheckIn { get; set; }
        public string dtmCheckOut { get; set; }
        public string vchPaymentStatus { get; set; }
        public string vchFailedStatus { get; set; }
        public string vchFailureCause { get; set; }
        public string vchbookingRef { get; set; }
        public string vchTransactinNo { get; set; }
        public decimal decbaseAmt { get; set; }
        public decimal decDiscountedAmt { get; set; }
        public decimal decLuxuryTax { get; set; }
        public decimal decServixTaxAmt { get; set; }
        public decimal decTotalAmt { get; set; }
        public decimal dcmCancellationCharges { get; set; }
        public decimal dcmTotalPayable { get; set; } //refundable amt
        public int intCancelStatus { get; set; }
        public int intCancelID { get; set; }
        public int intApprovedStatus { get; set; }
        public int intPaymentStatus { get; set; }
        public int intDefault { get; set; }
        public int intNoofPpl { get; set; }

        public int intNoofChild { get; set; }
        public int intSqNo { get; set; }
        public string CancelledBy { get; set; }
        public int intTourLocalType { get; set; }

        public string vchTouristCategoryNameE { get; set; }
        public string nvchTouristCategoryNameH { get; set; }
        public string vchSnipetE { get; set; }
        public string nvchSnipetH { get; set; }
       
        public int intTourCategoryId { get; set; }
        public int LevelDetailId { get; set; }

        public string PackageAccomodationStr { get; set; }
        public int intPickUpId { get; set; }
        public List<PickUp> ListPickUp { get; set; }
        public string vchDriverName { get; set; }
        public string vchMob { get; set; }
        public string vchVehicleNo { get; set; }
        public int ShowinWeb { get; set; }
        public string ShowinWebsite { get; set; }
        public int BookingAvailable { get; set; }
        public string BookingAvail { get; set; }

        public decimal numFoodCharge { get; set; }
        public decimal numRecreation { get; set; }
        public string varFoodDesc { get; set; }
        public string varRecreation { get; set; }
        public string vchReceiverName { get; set; }
        public string vchRecevierAddress { get; set; }
        public string vchGSTIN { get; set; }
        public string vchStateCode { get; set; }
        public int intState { get; set; }
        public string vchState { get; set; }
    }
    public class Accomodation
    {
        public int intTourPackageId { get; set; }
        public int intAccomodationId { get; set; }
        public int intHotelName { get; set; }
        public string vchRoomType { get; set; }
        public string vchUnitName { get; set; }
        public int intNoOfDays { get; set; }
        public int intNoOfNight { get; set; }
        public int intRoomType { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int intSqNo { get; set; }
        public int SlNo { get; set; }
        public int CreatedBy { get; set; }
        public string dtmCheckIn { get; set; }
        public string dtmCheckOut { get; set; }
        public string vchBookingRefNo { get; set; }
        public decimal dcmRoomPrice { get; set; }
        public decimal dcmExtPaxPrice { get; set; }
        public string varAccImageNm { get; set; }
        public string vardescrip { get; set; }
        public string varAccImagePath { get; set; }
       

    }
    public class Itinerary : CommonProp
    {
        public int intTourPackageId { get; set; }
        public int intItineraryId { get; set; }
        public int intDay { get; set; }
        public string vchOrigin { get; set; }
        public string vchDeparture { get; set; }
        public string vchArrival { get; set; }
        public string vchDestination { get; set; }
        public string vchParticulars { get; set; }
        public int SlNo { get; set; }
        public string varItineImageNm { get; set; }
        public string varItiImagePath { get; set; }
    }

    public class Vehicle:CommonProp
    {
        public int intTourPackageId { get; set; }
        public int intCategory { get; set; }
        public string vchPrice { get; set; }
        public string vchCategoryName { get; set; }
        public int intPriceId { get; set; }
        public int SlNo { get; set; }
        public string vchInvoiceNo { get; set; }
        public decimal numbaseAmt { get; set; }
        public int intBookingId { get; set; }
        public string bookingDt { get; set; }
        public int intSeatNo { get; set; }
        public int intBackSeatNo { get; set; }
        public string vchBusName { get; set; }
        public decimal TaxInPerct { get; set; }
    }
    public class PhotoVideoVirtualTour
    {
        public int intTourPackageId { get; set; }
        public int intFileId { get; set; }
        public string vchType { get; set; }
        public string vchFileName { get; set; }
       
    }
    public class SiteSeeing:CommonProp
    {
        public int intTourPackageId { get; set; }
        public int intSiteId { get; set; }
        public string vchLocation { get; set; }
        public string vchPlace { get; set; }
        public int SlNo { get; set; }
        public string varSiteImageNM { get; set; }
        public string varSiteImagePath { get; set; }

    }
    public class PackageDetail
    {
        public int intTourPackageId { get; set; }
        public string vchPackageName { get; set; }
        public int intNoOfDays { get; set; }
        public int intNoOfNight { get; set; }
        public string vchValidFrom { get; set; }
        public string vchValidTo { get; set; }
        public string vchCategory { get; set; }
        public string vchPrice { get; set; }
        public string vchRoomType { get; set; }
        public int intCategory { get; set; }
        public int intSeatNo { get; set; }
        public int intAdult { get; set; }
        public int intChild { get; set; }
        public int intExtPax { get; set; }
        public int intRoomNo { get; set; }
        public Int64 slno { get; set; }
        public decimal decvehiclePrc { get; set; }
        public int intpriceid { get; set; }
        public int TotalSeat { get; set; }
      
    }
    public class TaxDetail
    {
        public int TaxID { get; set; }
        public string TaxType { get; set; }
        public decimal TaxInPercnt { get; set; }
        public decimal TaxAmount { get; set; }
        public string vchBookingCat { get; set; }
        public int intChildBookingPolId { get; set; }
        public int intBookingCatId { get; set; }

        
    }
    public class DiscountDetail
    {
        public int DiscountMode { get; set; }
        public decimal Discount { get; set; }
        public decimal AfterDiscountAmount { get; set; }
        public decimal Amount { get; set; }

    }

    public class PickUp : CommonProp
    {
        public int intTourPackageId { get; set; }
        public int intPickUpId { get; set; }
        public string vchPickUpPtNm { get; set; }
        public string vchPickUpTime { get; set; }
        public int intPickupTagId { get; set; }
        public List<PickUp> ListPickUp { get; set; }
        public string intPickUpIds { get; set; }
        public int Status { get; set; }
        public string XML { get; set; }


    }


}


									