using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL
{
    [ServiceContract]
   public interface IHotelManagement
    {
        [OperationContract]
        List<CancelHotelBooking> ViewHotelBookingDetails(CancelHotelBooking objBooking);
         [OperationContract]
         List<FoodItemE> ViewFoodItem(FoodItemE objFoodItemE);
       
         [OperationContract]
         string AddFoodItem(FoodItemE objFoodItemE);
    }
}
