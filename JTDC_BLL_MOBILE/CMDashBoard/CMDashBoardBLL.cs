using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;
using System.Web.Script.Serialization;
using System.ServiceModel.Web;

namespace JTDC_BLL_MOBILE
{
    public class CMDashBoardBLL:ICMDashBoardBLL
    {
        CMDashBoardDAL obj = new CMDashBoardDAL();
        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "CMDashBoard_Tourist_Details")]
        public List<TouristInflux> view_CM_DashBoard_Tourist_Details(CMdashboard objDashBoard)
        {
            List<TouristInflux> list = new List<TouristInflux>();
            list = obj.GetCMDashBoardData(objDashBoard);
            return list;
        }
        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "CMDashBoard_Financial_Details")]
        public List<FinancialData> view_CM_DashBoard_Financial_Details(CMdashboard objDashBoard)
        {
            List<FinancialData> list = new List<FinancialData>();
            list = obj.GetCMDashBoardFinancialData(objDashBoard);
            return list;
        }
        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "CMDashBoard_Tourist_FootFalls")]
        public List<TouristArrival> view_CM_DashBoard_TouristArrival_Details(CMdashboard objDashBoard)
        {
            List<TouristArrival> list = new List<TouristArrival>();
            list = obj.GetCMDashBoardTouristArrivalData(objDashBoard);
            return list;
        }

        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "CMDashBoard_HotelBooking_Data")]
        public List<HotelBookingData> CM_DashBoard_Hotel_Booking_Data(CMdashboard objDashBoard)
        {
            List<HotelBookingData> list = new List<HotelBookingData>();
            list = obj.GetCMDashBoardHotelBookingData(objDashBoard);
            return list;
        }
        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "CMDashBoard_HotelRoomBooking_Data")]
        public List<HotelRoomBookingData> CM_DashBoard_Hotel_Room_Booking_Data(CMdashboard objDashBoard)
        {
            List<HotelRoomBookingData> list = new List<HotelRoomBookingData>();
            list = obj.GetCMDashBoardHotelRoomBookingData(objDashBoard);
            return list;
        }
    }
}
