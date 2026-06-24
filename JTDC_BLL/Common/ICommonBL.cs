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
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    partial interface ICommonBL
    {
        [OperationContract]
        string GetName(string value);
        [OperationContract]
        int GetMaxUploadId(string Action);
        [OperationContract]
         List<FillList> PopulateList(string Action, FillList objFlst);
      
        //[OperationContract]
        //string ManageData(TestData objTestDt);
        [OperationContract]
        List<Refund> PaymentCancellation(Refund objRefund);
    }

    // Use a data contract as illustrated in the sample below to add composite types to service operations
   
}
