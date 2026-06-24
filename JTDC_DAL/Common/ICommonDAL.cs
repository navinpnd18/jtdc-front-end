using System.Collections.Generic;
using JTDC_Entity;
using JTDC_Entity.TourManagement;

namespace JTDC_DAL
{
    public interface ICommonDAL
    {
        List<TourCategory> GetTourCategory();
        List<LocationDetails> GetLocation();
        List<LocationDetails> GetLocationWithPara(LocationDetails LocObj);
        int GetMaxUploadId(string Action);
        //This Function is added by Gayatri Prasad Das on 25-Jan-2016 to populate list control
        List<FillList> GetList(string Action, FillList objCntrl);
        //string MakePayment(Payments objPay);
        List<Refund> PaymentCancellation(Refund objRefund);
    }
}
