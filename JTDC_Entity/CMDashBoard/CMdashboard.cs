using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class CMdashboard
    {
        public string Action { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
    }
    public class TouristInflux
    {
        public int InternationalTourist { get; set; }
        public int NationalTourist { get; set; }
        public int Year { get; set; }
    }
    public class FinancialData
    {
        public int Financial_Year { get; set; }
        public string Source_Fund { get; set; }
        public decimal Budget_Outlay { get; set; }
        public decimal Fund_Received { get; set; }
        public decimal Expenditure { get; set; }
        public decimal Surrendered_Amount { get; set; }
    }
    public class TouristArrival
    {
        public string District { get; set; }
        public string Block { get; set; }
        public string Location { get; set; }
        public string Destination { get; set; }
        public int TouristFootFalls { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
    }
    public class HotelBookingData
    {
        public string DistrictName { get; set; }
        public string BlockName { get; set; }
        public string Location { get; set; }
        public string PropertyName { get; set; }
        public string TotalNoofRoomBooked { get; set; }
        public string TotalAmount { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
    }
    public class HotelRoomBookingData
    {
        public string DistrictName { get; set; }
        public string BlockName { get; set; }
        public string Location { get; set; }
        public string PropertyName { get; set; }
        public int ManualBooking { get; set; }
        public int OnlineBooking { get; set; }
        public int OfflineBooking { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
    }
}
