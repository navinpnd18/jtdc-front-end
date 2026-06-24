using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.TourManagement
{
    //used for transaction
    public class LocalSite : CommonProp
    {
        public int LocalSitePackageId { get; set; }
        public string PackageName { get; set; }
        public string PackageList { get; set; }
        public decimal Price { get; set; }
        public int Monday { get; set; }
        public int Tuesday { get; set; }
        public int Wednesday { get; set; }
        public int Thursday { get; set; }
        public int Friday { get; set; }
        public int Saturday { get; set; }
        public int Sunday { get; set; }
        public DateTime Depart { get; set; }
        public string Dptime { get; set; }
        public DateTime Arrival { get; set; }
        public string Artime { get; set; }
        public DateTime Validfrom { get; set; }
        public DateTime Validto { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Description { get; set; }
        public string Iteration { get; set; }
        public string vchSnippet { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<LocalSite> PaymentDetails { get; set; }
        public List<LocalSite> PassengerDetails { get; set; }
        public string vchInvoiceNo { get; set; }
        public decimal numbaseAmt { get; set; }
        public string vchTypeId { get; set; }
        public int intBookingType { get; set; }
        public int intUserType { get; set; }
        public int intUserId { get; set; }
        public string dtBookingDt { get; set; }
        public string dtPayment{get;set;}
        public string dtIssudate { get; set; }
        public string vchChqueDDNo { get; set; }
        public int intPaymentmode { get; set; }
        public string vchVisitorName { get; set; }
        public string vchMobile { get; set; }
        public string vchEmailId { get; set; }
        public string vchAddress { get;set;}
        public int intNoofAdlt { get; set; }
        public int intNoofChlid { get; set; }
        public int intNoofPackgSelect { get; set; }
        public int intBookingId { get; set; }
        public string vchPaymentStatus { get; set; }
        public string vchFailedStatus { get; set; }
        public string vchFailureCause { get; set; }
        public string ValidFrom { get; set; }
        public string ValidTo { get; set; }
        public string vchcreatedOn { get; set; }
        public string vchLocation { get; set; }
        public string vchbookingRef { get; set; }
        public int intCancelStatus { get; set; }
        public decimal numTotalAmt { get; set; }
        public decimal numServixTaxAmt { get; set; }
        public decimal numLuxuryTax { get; set; }
        public decimal dcmCancellationCharges { get; set; }
        public decimal numRefundAmt { get; set; }
        public decimal dcmPrice { get; set; }
        public decimal numDiscountedAmt { get; set; }
        public int intCancelID { get; set; }
        public string CancelledBy { get; set; }
        public decimal dcmTaxAmount { get; set; }
        public int intApprovedStatus { get; set; }
        public int intPaymentStatus { get; set; }
        public decimal numDiscountAmt { get; set; }
        public string VFromDate { get; set; }
        public string VToDate { get; set; }
        public int CatId { get; set; }
        public int PriceId { get; set; }
        public string CatS { get; set; }
        public List<LocalSite> PackagePrice { get; set; }
        public List<Vehicle> PackageVehiclePrice { get; set; } //Used for showing detail in website
        public int LevelDetailId { get; set; }
        public Int64 SlNo { get; set; }
        public int intVehicleId { get; set; }
        public List<TaxDetail> LocalSightPayment { get; set; }
        public List<LocalSite> PackageDetail { get; set; }
        public int ShowinWeb { get; set; }
        public string ShowinWebsite { get; set; }
        public int BookingAvailable { get; set; }
        public string BookingAvail { get; set; }
        public string vchInclusion { get; set; }
        public string vchExclusion { get; set; }
        public string vchItinerary { get; set; }
        public List<Destination> lstDesti { get; set; }
        public decimal numFoodPrice { get; set; }
        public decimal numRecreationPrice { get; set; }
        public string vchFoodDesc { get; set; }
        public string vchRecreationDesc { get; set; }
        public List<PackageDetail> lstPackDtl { get; set; }
        public string vchReceiverName { get; set; }
        public string vchRecevierAddress { get; set; }
        public string vchGSTIN { get; set; }
        public int intStateId { get; set; }
        public string vchstatecode { get; set; }
        public int intIdentityId { get; set; }
        public string vchIdentity { get; set; }
        public string vchIdentityNo { get; set; }
        public int intPickUpId { get; set; }
        public string dtMRDt { get; set; }
        public string vchMRNumber { get; set; }
        }

    //Used for service 
  public  class LocalSightSeeing:CommonProp
    {
        public int intLocalSitePackageId { get; set; }
        public string vchPackageName { get; set; }
        public decimal dcmPrice { get; set; }
        public int PackageIteration { get; set; }
        public string dtDepart { get; set; }
        public string dtArrival { get; set; }
        public string vchDepart { get; set; }
        public string vchArrival { get; set; }
        public string dtValidFrom { get; set; }
        public string dtValidTo { get; set; }
        public string vchDescp { get; set; }
        public string vchDays { get; set; }
        public string vchFileName { get; set; }
        public List<LocalSightSeeing> list { get; set; }
        public List<Photo> listp { get; set; }
        public List<Photo> listv { get; set; }
        public string vchSnippet { get; set; }
        public string CatS { get; set; }
        public string vchPrice { get; set; } // used in website while showing price detail like 2000.00/8999.00
        public int ShowinWeb { get; set; }
        public int BookingAvailable { get; set; }
        public List<TaxDetail> lsttaxDtl { get; set; }
        public List<Destination> lstDesti { get; set; }
        public string vchMobile { get; set; }
        public string vchInclusion { get; set; }
        public string vchExclusion { get; set; }
        public string vchItinerary { get; set; }
    }

  public class Photo
  {

      public string vchFileName { get; set; }

  }

  public class Destination : CommonProp
  {
      public int intLocalSitePackageId { get; set; }
      public int intDestId { get; set; }
      public string vchLocation { get; set; }
      public string vchPlace { get; set; }
      public int SlNo { get; set; }
      public string varDestiImageNM { get; set; }
      public string varDestiImagePath { get; set; }
  }
 
  
}
