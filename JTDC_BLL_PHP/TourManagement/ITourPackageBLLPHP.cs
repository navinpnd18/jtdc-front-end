using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.TourManagement;
using JTDC_DAL.TourManagement;
using System.ServiceModel;

namespace JTDC_PHP.TourManagement
{[ServiceContract]
   public  interface ITourPackageBLLPHP
    {
    [OperationContract]
    List<TourPackage> PHPGetTourPackage(TourPackage objTourPackage);
    [OperationContract]
    TourPackage PHPGetTourPackageDetail(TourPackage objTourPackage);
    [OperationContract]
    List<LocalSightSeeing> GetLocalSightSeeing(LocalSightSeeing objlocal);
    [OperationContract]
    LocalSightSeeing GetLocalSightSeeingDetail(LocalSightSeeing objlocal);


    //  ------------------------PHP Local Site Cancellation Booking history----------------------------------------------


    [OperationContract]
    List<LocalSite> GetLocalSiteCancel(LocalSite objLocalSite);
    [OperationContract]
    TourPackage PHPGetTourPackageBookingDetail(TourPackage objTourPackage);
    [OperationContract]
    LocalSite PHPGetLocalSightSeeingBookingDetail(LocalSite objLocalSite);
    }

}
