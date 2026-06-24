using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    public partial class TravelAgentBL :ITravelAgentBL
    {
        public string AddRegisterProfile(ManageTravelAgent objAgent)
        {
            TravelAgentDAL obj = new TravelAgentDAL();
            return obj.AddRegisterProfile(objAgent);
        }

        public List<ManageTravelAgent> ViewAgentRegisterProfile(ManageTravelAgent objAgent)
        {
            TravelAgentDAL obj = new TravelAgentDAL();
            return obj.ViewAgentRegisterProfile(objAgent);
        }
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        public List<ManageTravelAgent> GetTopAgntData(ManageTravelAgent objTrvlAgnt)
        {
            TravelAgentDAL obj = new TravelAgentDAL();
            return obj.GetTopAgntData(objTrvlAgnt);
        }
        public List<ManageTravelAgent> GetAgentCommission(ManageTravelAgent objTrvlAgnt)
        {
            TravelAgentDAL obj = new TravelAgentDAL();
            return obj.GetAgentCommission(objTrvlAgnt);
        }
    }
}
