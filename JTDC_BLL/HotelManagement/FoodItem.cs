using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.HotelManagement
{
    public class FoodItem:IFoodItem
    {
        public string AddFoodItem(FoodItemE objFoodItemE)
        {
            CancelHotelBookingDAL obj = new CancelHotelBookingDAL();
            return obj.AddFoodItem(objFoodItemE);
        }
        public List<FoodItemE> ViewFoodItem(FoodItemE objBooking)
        {
            CancelHotelBookingDAL obj = new CancelHotelBookingDAL();
            return obj.ViewFoodItem(objBooking);
        }
        public string AddFoodItemRate(FoodItemE objFoodItemE)
        {
            CancelHotelBookingDAL obj = new CancelHotelBookingDAL();
            return obj.AddFoodItemRate(objFoodItemE);
        }
        public List<FoodItemE> ViewFoodItemRate(FoodItemE objFoodItemE)
        {
            CancelHotelBookingDAL obj = new CancelHotelBookingDAL();
            return obj.ViewFoodItemRate(objFoodItemE);
        }

    }
}
