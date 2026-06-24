using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.TourManagement;
using JTDC_DAL.TourManagement;
using System.Web.Script.Serialization;
using System.ServiceModel.Web;

namespace JTDC_BLL_MOBILE
{

   public class TouristBLLMOB:ITouristBLLMOB
    {
       TourManagementDAL dalobj = new TourManagementDAL();
       List<TourCategory> list = new List<TourCategory>();

       [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, UriTemplate = "GetTourCategory")]
       public List<TourCategory> GetTourCategory()
        {
             return dalobj.GetTourCategory();
           
            //JavaScriptSerializer jss = new JavaScriptSerializer();

            //string output = jss.Serialize(list);
            //return output;
        }
    }
}
