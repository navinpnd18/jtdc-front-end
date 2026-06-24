using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using System.ServiceModel.Web;
using JTDC_Entity.TourManagement;

namespace JTDC_BLL_MOBILE
{
    [ServiceContract]
   public interface ITouristBLLMOB
    {
      
        [OperationContract]
        List<TourCategory> GetTourCategory();

    }
}
