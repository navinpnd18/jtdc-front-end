using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;


namespace JTDC_DAL
{
    public interface IOfflineHotelBookingDAL
    {
        List<OfflineHotelBooking> GetOfflineHotelBooking(OfflineHotelBooking objBooking);
        string AddOfflineHotelDetails(OfflineHotelBooking objBooking);
        string CancelHotelBooking(OfflineHotelBooking objBooking);
        List<OfflineHotelBooking> GetCancelHotelBooking(OfflineHotelBooking objBooking);
        List<RestaurantBillDetils> GetRestaurantBillDetails(RestaurantBillDetils objBill);
        string GenerateRestaurantBill(RestaurantBillDetils objBill);
        List<OfflineHotelBooking> GetHotelReport(OfflineHotelBooking objHtl);
        List<BlockHotelRoom> GetHotelRoomDetails(BlockHotelRoom objHtl);
        string AddBlockHotelRooms(BlockHotelRoom objBlock);
        List<OfflineHotelBooking> GetRateBreakUp(OfflineHotelBooking objBooking);
        List<OfflineHotelBooking> GetDetailsToCancelByDept(OfflineHotelBooking objHtl);
        List<OfflineHotelBooking> GetOfflineBookingToCancelByDept(OfflineHotelBooking objHtl);
        List<OfflineHotelBooking> GetOverBookingHotelReport(OfflineHotelBooking objHtl);
        List<OfflineHotelBooking> GetUnitWiseBookingReport(OfflineHotelBooking objHtl);
    }
}
