using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity.TourManagement;
using JTDC_Entity;


namespace JTDC_PHP.Common
{
   [ServiceContract]
   public interface ICommonObj
    {
        [OperationContract]
        List<TourCategory> GetTourCategory();

        [OperationContract]
        List<LocationDetails> GetLocation();

        [OperationContract(Name = "GetLocationIDWise")]

        List<LocationDetails> GetLocationWithPara(LocationDetails location);
        [OperationContract]
        int GetMaxUploadId(string Action);
     
    }
}
