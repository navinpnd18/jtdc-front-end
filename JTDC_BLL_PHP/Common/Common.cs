using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.TourManagement;
using JTDC_DAL.TourManagement;
using JTDC_Entity;
using JTDC_DAL;
using System.Runtime.Serialization;

namespace JTDC_PHP.Common
{
    public class CommonObj:ICommonObj
    {
        TourManagementDAL dalobj = new TourManagementDAL();
        CommonDAL PHPObj = new CommonDAL();
       
        public List<TourCategory> GetTourCategory()
        {
            return dalobj.GetTourCategory();
        }

     
      
        public List<LocationDetails> GetLocation()
        {

            return PHPObj.GetLocation();
        }

        public List<LocationDetails> GetLocationWithPara(LocationDetails location)
        {
            
            return PHPObj.GetLocationWithPara(location);
        }

        public int GetMaxUploadId(string Action)
        {
            CommonDAL obj = new CommonDAL();
            return obj.GetMaxUploadId(Action);
        }


    }
}
