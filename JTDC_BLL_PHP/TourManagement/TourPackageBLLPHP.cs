using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.TourManagement;
using JTDC_DAL.TourManagement;
using System.ServiceModel;
using System.Data.SqlClient;
using JTDC.DAL.Data;
namespace JTDC_PHP.TourManagement
{
  public  class TourPackageBLLPHP:ITourPackageBLLPHP
  {
      TourManagementDAL obj = new TourManagementDAL();
      public List<TourPackage> PHPGetTourPackage(TourPackage objTourPackage)
      {
        return  obj.PHPGetTourPackage(objTourPackage);
      }

      public TourPackage PHPGetTourPackageDetail(TourPackage objTourPackage)
      {
          return obj.PHPGetTourPackageDetail(objTourPackage);
      }

      public List<LocalSightSeeing> GetLocalSightSeeing(LocalSightSeeing objlocal)
      {
          return obj.GetLocalSightSeeing(objlocal);
      }
      public LocalSightSeeing GetLocalSightSeeingDetail(LocalSightSeeing objlocal)
      {
          return obj.GetLocalSightSeeingDetail(objlocal);
      }
      public List<LocalSite> GetLocalSiteCancel(LocalSite objLocalSite)
      {
          return obj.GetLocalSiteCancel(objLocalSite);
      }


      public TourPackage PHPGetTourPackageBookingDetail(TourPackage objTourPackage)
      {
          return obj.PHPGetTourPackageBookingDetail(objTourPackage);
      }


      public LocalSite PHPGetLocalSightSeeingBookingDetail(LocalSite objLocalSite)
      {
          return obj.PHPGetLocalSightSeeingBookingDetail(objLocalSite);
      }



  }
}
