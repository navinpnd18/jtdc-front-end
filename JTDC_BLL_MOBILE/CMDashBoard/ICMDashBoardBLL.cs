using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using System.ServiceModel.Web;
using JTDC_Entity;

namespace JTDC_BLL_MOBILE
{
     [ServiceContract]
    public interface ICMDashBoardBLL
    {
         [OperationContract]
         List<TouristInflux> view_CM_DashBoard_Tourist_Details(CMdashboard objDashBoard);

         [OperationContract]
         List<FinancialData> view_CM_DashBoard_Financial_Details(CMdashboard objDashBoard);

         [OperationContract]
         List<TouristArrival> view_CM_DashBoard_TouristArrival_Details(CMdashboard objDashBoard);

         [OperationContract]
         List<HotelBookingData> CM_DashBoard_Hotel_Booking_Data(CMdashboard objDashBoard);

         [OperationContract]
         List<HotelRoomBookingData> CM_DashBoard_Hotel_Room_Booking_Data(CMdashboard objDashBoard);
    }
}
