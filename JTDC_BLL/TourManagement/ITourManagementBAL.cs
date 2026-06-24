using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_DAL.TourManagement;
using JTDC_Entity.TourManagement;
using JTDC_Entity;


namespace JTDC_BLL.TourManagement
{
    [ServiceContract]
    public interface ITourManagementBAL
    {
        [OperationContract]
        string AddTourCategory(TourPackage objTourPkg);
        [OperationContract]
        List<TourPackage> DisplayTourCatrgory(TourPackage objTourPackage);
        [OperationContract]
         string ManageTour(TourManagementE Tourobj);
         [OperationContract]
        List<TourCategory> GetTourCategory();
        [OperationContract]
         string UpdateTourPlace(TourManagementE Tourobj);
         [OperationContract]
        List<TourManagementE> GetTourPlaceList(TourManagementE objTourPlace);
        [OperationContract]
         List<TourManagementE> GetTourPlace(TourManagementE objTourPlace);
        #region Tour Package
        [OperationContract]
        string AddTourPackage(TourPackage objTourPkg);
        [OperationContract]
        
        List<TourPackage> GetTourPackage(TourPackage objTourPackage);
        [OperationContract]
        List<Accomodation> GetAccomodation(TourPackage objTourPackage);
        [OperationContract]
        List<Itinerary> GetItinerary(TourPackage objTourPackage);
        [OperationContract]
        List<Vehicle> GetVehicle(TourPackage objTourPackage);
        [OperationContract]
        List<SiteSeeing> GetSiteSeeing(TourPackage objTourPackage);
        [OperationContract]
        TourPackage GetTourPackageDetail(TourPackage objTourPackage);
        [OperationContract]
        List<TaxDetail> GetTax(TourPackage objTourPackage);
        [OperationContract]
        List<DiscountDetail> GetDiscount(TourPackage objTourPackage);
        [OperationContract]
        List<TourPackage> GetTourPackageCancel(TourPackage objTourPackage);
        [OperationContract]
        List<TourPackage> GetTourPackageCancelApprovePaid(TourPackage objTourPackage);
        [OperationContract]
        List<TourPackage> GetPaymentDynamic(TourPackage objTourPackage);
        [OperationContract]
        string AddLocalSite(LocalSite objLocalSite);
         [OperationContract]
        List<LocalSite> GetPackage(LocalSite objLocalSite);

         [OperationContract]
         List<LocalSite> GetLocalPaymentDynamic(LocalSite objLocalSite);

         [OperationContract]
         List<LocalSite> GetLocalSiteCancel(LocalSite objLocalSite);
         [OperationContract]
         List<LocalSite> GetCancelLocalSite(LocalSite objlocal);

        [OperationContract]
         string AddPickUpPoint(PickUp objPick);
        [OperationContract]
        List<PickUp> GetPickUpPoint(PickUp objPick);
        [OperationContract]
        List<Vehicle> GetPaymentDynamicVehicle(TourPackage objTourPackage);
        [OperationContract]
        List<TaxDetail> GetTourPackageAmountDetail(TourPackage objTourPackage);
        [OperationContract]
        List<TaxDetail> GetLocalSightSeenAmountDetail(TourPackage objTourPackage);
        [OperationContract]
        List<PackageDetail> GetPackageDetail(TourPackage objTourPackage);
        [OperationContract]
        List<Destination> GetDestination(LocalSite objLocalSite);
        [OperationContract]
        List<PickUp> GetLSSPickUpPoint(PickUp objPick);
        [OperationContract]
        string AddLSSPickUpPoint(PickUp objPick);
        [OperationContract]
        List<Vehicle> GetPaymentDynamicVehicle_LSS(LocalSite objLocalSite);
        [OperationContract]
        List<PackageDetail> GetLSSVehiclePrice(LocalSite objlocal);
        [OperationContract]
        List<TaxDetail> GetLSSPrice(LocalSite objlocal);
        #endregion

    }
}
