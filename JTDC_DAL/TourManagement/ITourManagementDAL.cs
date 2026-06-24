using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using JTDC_Entity.TourManagement;



namespace JTDC_DAL.TourManagement
{
   
  public interface ITourManagementDAL
    {

      string ManageTour(TourManagementE Tourobj);

     
      List<Accomodation> GetAccomodation(TourPackage objTourPackage);
      List<Itinerary> GetItinerary(TourPackage objTourPackage);
      List<Vehicle> GetVehicle(TourPackage objTourPackage);
      List<SiteSeeing> GetSiteSeeing(TourPackage objTourPackage);
      string UpdateTourPlace(TourManagementE Tourobj);

      List<TourManagementE> GetTourPlace(TourManagementE objTourPlace);

     List<TourManagementE> GetTourPlaceList(TourManagementE objTourPlace);

        #region Tour Package
     string AddTourCategory(TourPackage objTourPkg);
     
     string AddTourPackage(TourPackage objTourPkg);
     List<TourPackage> GetTourPackage(TourPackage objTourPackage);
     List<TourPackage> PHPGetTourPackage(TourPackage objTourPackage);
     List<TaxDetail> GetTax(TourPackage objTourPackage);
     List<DiscountDetail> GetDiscount(TourPackage objTourPackage);
     TourPackage PHPGetTourPackageDetail(TourPackage objTourPackage);
     List<TourPackage> GetPaymentDynamic(TourPackage objtourpkg);
     List<LocalSightSeeing> GetLocalSightSeeing(LocalSightSeeing objlocal);
     LocalSightSeeing GetLocalSightSeeingDetail(LocalSightSeeing objlocal);
        #endregion
     string AddLocalSite(LocalSite objLocalSite);
     List<LocalSite> GetPackage(LocalSite objLocalSite);
     List<LocalSite> GetLocalPaymentDynamic(LocalSite objLocalSite);
     List<LocalSite> GetLocalSiteCancel(LocalSite objLocalSite);
     List<LocalSite> GetCancelLocalSite(LocalSite objlocal);

     TourPackage PHPGetTourPackageBookingDetail(TourPackage objTourPackage);
     string AddPickUpPoint(PickUp objPick);
     List<PickUp> GetPickUpPoint(PickUp objPick);
     List<Vehicle> GetPaymentDynamicVehicle(TourPackage objTourPackage);
     List<TaxDetail> GetTourPackageAmountDetail(TourPackage objTourPackage);
     List<TaxDetail> GetLocalSightSeenAmountDetail(TourPackage objTourPackage);
     LocalSite PHPGetLocalSightSeeingBookingDetail(LocalSite objLocalSite);
     List<PackageDetail> GetPackageDetail(TourPackage objTourPackage);
     List<Destination> GetDestination(LocalSite objLocalSite);
     List<PickUp> GetLSSPickUpPoint(PickUp objPick);
     string AddLSSPickUpPoint(PickUp objPick);
     List<Vehicle> GetPaymentDynamicVehicle_LSS(LocalSite objLocalSite);
     List<PackageDetail> GetLSSVehiclePrice(LocalSite objlocal);
     List<TaxDetail> GetLSSPrice(LocalSite objlocal);
    }
}
