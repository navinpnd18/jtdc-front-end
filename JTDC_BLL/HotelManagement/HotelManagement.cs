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
    public partial class HotelManagement : IHotelManagement
    {
        public List<CancelHotelBooking> ViewHotelBookingDetails(CancelHotelBooking objBooking)
        {
            CancelHotelBookingDAL obj = new CancelHotelBookingDAL();
            return obj.ViewHotelBookingDetails(objBooking);
        }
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
       
    }
}
