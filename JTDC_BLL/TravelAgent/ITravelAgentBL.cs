using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    [ServiceContract]
    partial interface ITravelAgentBL
    {
        [OperationContract]
        string AddRegisterProfile(ManageTravelAgent objAgent);

        [OperationContract]
        List<ManageTravelAgent> ViewAgentRegisterProfile(ManageTravelAgent objAgent);
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        [OperationContract]
        List<ManageTravelAgent> GetTopAgntData(ManageTravelAgent objTrvlAgnt);

        [OperationContract]
        List<ManageTravelAgent> GetAgentCommission(ManageTravelAgent objTrvlAgnt);
    }
}
