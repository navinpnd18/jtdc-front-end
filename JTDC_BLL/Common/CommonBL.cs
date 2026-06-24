using System;
using System.Collections.Generic;
using JTDC_DAL;
using JTDC_Entity;
using JTDC_BLL.Fault;



namespace JTDC_BLL.Business
{
  // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
  [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
  public partial class CommonBL : ICommonBL
    {
      public string GetName(string value)
      {
          throw new NotImplementedException();
      }
      public int GetMaxUploadId(string Action)
      {
          CommonDAL obj = new CommonDAL();
          return obj.GetMaxUploadId(Action);
      }
        //This Function is added by Gayatri Prasad Das on 25-Jan-2016 to populate list control
      public List<FillList> PopulateList(string Action, FillList objFlst)
      {
              CommonDAL obj = new CommonDAL();
              return obj.GetList(Action, objFlst);

      }
      public List<Refund> PaymentCancellation(Refund objRefund)
      {
          CommonDAL obj = new CommonDAL();
          return obj.PaymentCancellation(objRefund);
      }
    }
}
