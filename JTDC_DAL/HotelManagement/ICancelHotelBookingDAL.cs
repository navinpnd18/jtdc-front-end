using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface ICancelHotelBookingDAL
    {
        List<CancelHotelBooking> ViewHotelBookingDetails(CancelHotelBooking objBooking);
        List<FoodItemE> ViewFoodItem(FoodItemE objFoodItemE);
        string AddFoodItem(FoodItemE objFoodItemE);
        string AddFoodItemRate(FoodItemE objFoodItemE);
        List<FoodItemE> ViewFoodItemRate(FoodItemE objFoodItemE);
    }
}
