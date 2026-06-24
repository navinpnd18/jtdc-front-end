using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface ITravelAgentDAL
    {
        string AddRegisterProfile(ManageTravelAgent objAgent);
        List<ManageTravelAgent> ViewAgentRegisterProfile(ManageTravelAgent objAgent);
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        List<ManageTravelAgent> GetTopAgntData(ManageTravelAgent objTrvlAgnt);
    }
}
