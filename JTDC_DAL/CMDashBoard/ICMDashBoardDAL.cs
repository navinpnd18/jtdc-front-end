using System.Collections.Generic;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface ICMDashBoardDAL
    {
        List<TouristInflux> GetCMDashBoardData(CMdashboard objDashBoard);
        List<FinancialData> GetCMDashBoardFinancialData(CMdashboard objDashBoard);
        List<TouristArrival> GetCMDashBoardTouristArrivalData(CMdashboard objDashBoard);
        List<HotelBookingData> GetCMDashBoardHotelBookingData(CMdashboard objDashBoard);
        List<HotelRoomBookingData> GetCMDashBoardHotelRoomBookingData(CMdashboard objDashBoard);
    }
}
