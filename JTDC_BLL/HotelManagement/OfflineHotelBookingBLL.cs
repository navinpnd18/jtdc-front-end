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
    public partial class OfflineHotelBookingBLL : IOfflineHotelBookingBLL
    {
        public List<OfflineHotelBooking> GetOfflineHotelBooking(OfflineHotelBooking objBooking)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetOfflineHotelBooking(objBooking);
        }
        public string AddOfflineHotelDetails(OfflineHotelBooking objBooking)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.AddOfflineHotelDetails(objBooking);
        }

        public string CancelHotelBooking(OfflineHotelBooking objBooking)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.CancelHotelBooking(objBooking);
        }
        public List<OfflineHotelBooking> GetCancelHotelBooking(OfflineHotelBooking objBooking)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetCancelHotelBooking(objBooking);
        }
        public List<RestaurantBillDetils> GetRestaurantBillDetails(RestaurantBillDetils objBill)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetRestaurantBillDetails(objBill);
        }
        public string GenerateRestaurantBill(RestaurantBillDetils objBill)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GenerateRestaurantBill(objBill);
        }
        public List<OfflineHotelBooking> GetHotelReport(OfflineHotelBooking objHtl)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetHotelReport(objHtl);
        }
        public List<BlockHotelRoom> GetHotelRoomDetails(BlockHotelRoom objHtl)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetHotelRoomDetails(objHtl);
        }

        public string AddBlockHotelRooms(BlockHotelRoom objBlock)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.AddBlockHotelRooms(objBlock);
        }


        public List<OfflineHotelBooking> GetRateBreakUp(OfflineHotelBooking objBooking)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetRateBreakUp(objBooking);
        }

        public List<OfflineHotelBooking> GetDetailsToCancelByDept(OfflineHotelBooking objHtl)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetDetailsToCancelByDept(objHtl);
        }

        public List<OfflineHotelBooking> GetOfflineBookingToCancelByDept(OfflineHotelBooking objHtl)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetOfflineBookingToCancelByDept(objHtl);
        }
        public List<OfflineHotelBooking> GetOverBookingHotelReport(OfflineHotelBooking objHtl)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetOverBookingHotelReport(objHtl);
        }

        public List<OfflineHotelBooking> GetUnitWiseBookingReport(OfflineHotelBooking objHtl)
        {
            OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
            return obj.GetUnitWiseBookingReport(objHtl);
        }
    }
}
