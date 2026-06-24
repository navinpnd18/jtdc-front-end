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
    public interface IOfflineHotelBookingBLL
    {
        [OperationContract]
        List<OfflineHotelBooking> GetOfflineHotelBooking(OfflineHotelBooking objBooking);

        [OperationContract]
        string AddOfflineHotelDetails(OfflineHotelBooking objBooking);
        //[OperationContract]
        //string SaveExtraPersons(ExtraPersonMaster foExtraPersonMasterReq);

        [OperationContract]
        string CancelHotelBooking(OfflineHotelBooking objBooking);

        [OperationContract]
        List<OfflineHotelBooking> GetCancelHotelBooking(OfflineHotelBooking objBooking);

        [OperationContract]
        List<RestaurantBillDetils> GetRestaurantBillDetails(RestaurantBillDetils objBill);
        [OperationContract]
        string GenerateRestaurantBill(RestaurantBillDetils objBill);
        [OperationContract]
        List<OfflineHotelBooking> GetHotelReport(OfflineHotelBooking objHtl);

        [OperationContract]
        List<BlockHotelRoom> GetHotelRoomDetails(BlockHotelRoom objHtl);
        [OperationContract]
        string AddBlockHotelRooms(BlockHotelRoom objBlock);

        [OperationContract]
        List<OfflineHotelBooking> GetRateBreakUp(OfflineHotelBooking objBooking);

        [OperationContract]
        List<OfflineHotelBooking> GetDetailsToCancelByDept(OfflineHotelBooking objHtl);
        [OperationContract]
        List<OfflineHotelBooking> GetOfflineBookingToCancelByDept(OfflineHotelBooking objHtl);
        [OperationContract]
        List<OfflineHotelBooking> GetOverBookingHotelReport(OfflineHotelBooking objHtl);
        [OperationContract]
        List<OfflineHotelBooking> GetUnitWiseBookingReport(OfflineHotelBooking objHtl);
    }
}
