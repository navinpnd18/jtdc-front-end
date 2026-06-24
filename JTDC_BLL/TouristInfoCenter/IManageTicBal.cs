using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;

namespace JTDC_BLL.Business
{
    [ServiceContract]
    public partial interface IManageTicBal
    {
        [OperationContract]
        string AddTic(ManageTicE objTic);
        [OperationContract]
        List<ManageTicE> ViewTic(ManageTicE objTic);
        [OperationContract]
        List<ManageTicE> Fillddlst(ManageTicE objfldlst);
        [OperationContract]
        string ManageDocCategory(ManageTicE objTic);
        [OperationContract]
        List<ManageTicE> ViewDocCategory(ManageTicE objTic);

    }
}
