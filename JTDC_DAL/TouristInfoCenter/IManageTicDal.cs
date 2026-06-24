using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{

    public interface IManageTic
    {
        string AddTic(ManageTicE objTic);
        List<ManageTicE> ViewTic(ManageTicE objTic);
        List<ManageTicE> Fillddlst(ManageTicE objfldlst);
        string ManageDocCategory(ManageTicE objTic);
        List<ManageTicE> ViewDocCategory(ManageTicE objTic);
    }

}
