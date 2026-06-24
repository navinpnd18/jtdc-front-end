using System.ServiceModel;
using JTDC_Entity;
using System.Collections.Generic;

namespace JTDC_BLL.Business
{
       [ServiceContract]
        partial interface IManageDocBAL
        {
            [OperationContract]
            string AddDoc(ManageDocE objDoc);
            [OperationContract]
            List<ManageDocE> ViewDoc(ManageDocE objD);
           
            
        }
    
}
