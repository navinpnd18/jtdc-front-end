using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_BLL.Fault;
using JTDC_Entity.TourManagement;
using JTDC_DAL.TourManagement;


namespace JTDC_BLL.TourManagement
{
  ///// <summary>
  ///// 
  ///// </summary>
    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
   public class TourManagementBAL:ITourManagementBAL
    {

       TourManagementDAL dalobj = new TourManagementDAL();
      public string ManageTour(TourManagementE Tourobj)
      {
         return dalobj.ManageTour(Tourobj);
      }


      public List<TourCategory> GetTourCategory()
      {
          return dalobj.GetTourCategory();
      }


      public string UpdateTourPlace(TourManagementE Tourobj)
      {
        return  dalobj.UpdateTourPlace(Tourobj);
      }


      public List<TourManagementE> GetTourPlaceList(TourManagementE objTourPlace)
      {
        return  dalobj.GetTourPlaceList(objTourPlace);
      }


      public List<TourManagementE> GetTourPlace(TourManagementE objTourPlace)
      {
          return dalobj.GetTourPlace(objTourPlace);
      }


      #region Tour Package
      public string AddTourPackage(TourPackage objTourPkg)
      {
          return dalobj.AddTourPackage(objTourPkg);
      }
      public List<TourPackage> GetTourPackage(TourPackage objTourPackage)
      {
          return dalobj.GetTourPackage(objTourPackage);
      }

      public List<Accomodation> GetAccomodation(TourPackage objTourPackage)
      {
          return dalobj.GetAccomodation(objTourPackage);
      }

      public List<PackageDetail> GetPackageDetail(TourPackage objTourPackage)
      {
          return dalobj.GetPackageDetail(objTourPackage);
      }

      public List<Itinerary> GetItinerary(TourPackage objTourPackage)
      {
          return dalobj.GetItinerary(objTourPackage);
      }

      public List<Vehicle> GetVehicle(TourPackage objTourPackage)
 {
          return dalobj.GetVehicle(objTourPackage);
      }
      public List<SiteSeeing> GetSiteSeeing(TourPackage objTourPackage)
      {
          return dalobj.GetSiteSeeing(objTourPackage);
      }
      #endregion


      public TourPackage GetTourPackageDetail(TourPackage objTourPackage)
      {
          return dalobj.PHPGetTourPackageDetail(objTourPackage);
      }


      public List<TaxDetail> GetTax(TourPackage objTourPackage)
      {
          return dalobj.GetTax(objTourPackage);
      }

      public List<DiscountDetail> GetDiscount(TourPackage objTourPackage)
      {
          return dalobj.GetDiscount(objTourPackage);
      }
      public List<TourPackage> GetTourPackageCancel(TourPackage objTourPackage)
      {
          return dalobj.GetTourPackageForCancel(objTourPackage);

      }
      public List<TourPackage> GetTourPackageCancelApprovePaid(TourPackage objTourPackage)
      {
          return dalobj.GetTourPackageCancelApprovePaid(objTourPackage);
      }

      public List<TourPackage> GetPaymentDynamic(TourPackage objTourPackage)
      {
          return dalobj.GetPaymentDynamic(objTourPackage);
      }


      public string AddLocalSite(LocalSite objLocalSite)
      {
         return dalobj.AddLocalSite(objLocalSite);
      }

      public List<LocalSite> GetPackage(LocalSite objLocalSite)
      {
          return dalobj.GetPackage(objLocalSite);
      }


      public List<LocalSite> GetLocalPaymentDynamic(LocalSite objLocalSite)
      {
          return dalobj.GetLocalPaymentDynamic(objLocalSite);
      }

      public List<LocalSite> GetLocalSiteCancel(LocalSite objLocalSite)
      {

          return dalobj.GetLocalSiteCancel(objLocalSite);
      }

      public List<LocalSite> GetCancelLocalSite(LocalSite objlocal)
      {
          return dalobj.GetCancelLocalSite(objlocal);
      }

      public string AddTourCategory(TourPackage objTourPkg)
      {
          return dalobj.AddTourCategory(objTourPkg);
      }

      public List<TourPackage> DisplayTourCatrgory(TourPackage objTourPackage)
      {
          return dalobj.DisplayTourCatrgory(objTourPackage);
      }


      public string AddPickUpPoint(PickUp objPick)
      {
          return dalobj.AddPickUpPoint(objPick);
      }

      public List<PickUp> GetPickUpPoint(PickUp objPick)
      {
          return dalobj.GetPickUpPoint(objPick);
      }


      public List<Vehicle> GetPaymentDynamicVehicle(TourPackage objTourPackage)
      {
          return dalobj.GetPaymentDynamicVehicle(objTourPackage);
      }
      public List<TaxDetail> GetTourPackageAmountDetail(TourPackage objTourPackage)
      {
          return dalobj.GetTourPackageAmountDetail(objTourPackage);
      }




      public List<TaxDetail> GetLocalSightSeenAmountDetail(TourPackage objTourPackage)
      {
          return dalobj.GetLocalSightSeenAmountDetail(objTourPackage);
      }
      public List<Destination> GetDestination(LocalSite objLocal)
      {
          return dalobj.GetDestination(objLocal);
      }
      public List<PickUp> GetLSSPickUpPoint(PickUp objPick)
      {
          return dalobj.GetLSSPickUpPoint(objPick);
      }
      public string AddLSSPickUpPoint(PickUp objPick)
      {
          return dalobj.AddLSSPickUpPoint(objPick);
      }
      public List<Vehicle> GetPaymentDynamicVehicle_LSS(LocalSite objLocalSite)
      {
          return dalobj.GetPaymentDynamicVehicle_LSS(objLocalSite);
      }
      public List<PackageDetail> GetLSSVehiclePrice(LocalSite objlocal)
      {
          return dalobj.GetLSSVehiclePrice(objlocal);
      }
      public List<TaxDetail> GetLSSPrice(LocalSite objlocal)
      {
          return dalobj.GetLSSPrice(objlocal);
      }
    }
}
