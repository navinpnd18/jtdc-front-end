using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class MobileVehicleBooking
    {
        public string Action { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public int VehicleDtlId { get; set; }
        public string Type { get; set; }
        public string VehicleName { get; set; }
        public string IsAc { get; set; }
        public string NoOfSeat { get; set; }
        public string Photo { get; set; }
        public int TransporterId { get; set; }
        public int City { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int LoadType { get; set; }
        public int LocalTarifId { get; set; }

        public string ExtraKMAmt { get; set; }
        public string ExtraHRAmt { get; set; }
        public string UptoHRS { get; set; }
        public string UptoKMS { get; set; }
        public string Amount { get; set; }
        public string CategoryName { get; set; }
        public string RateAmt { get; set; }
        public string NeightHalt { get; set; }
        public int TotalCount { get; set; }
        public string TransporterName { get; set; }
        public string BookingDate { get; set; }
        public string TicketNo { get; set; }
        public string VisitorName { get; set; }
        public string VisitorMobile { get; set; }
        public string VisitorAddress { get; set; }
        public decimal TotAmount { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int BookingId { get; set; }
        public string Email { get; set; }
        public int UserId { get; set; }
        public string PickUpDate { get; set; }
        public string PickUpTime { get; set; }
        public string BookingStatus { get; set; }
        public string TransactionNo { get; set; }
        public int CancelStatus { get; set; }
        public string LocationFrom { get; set; }
        public string LocationTo { get; set; }
    }


    public class VehicleMob
    {
        public int CategoryId { get; set; }
        public int VehicleDtlId { get; set; }
        public string Type { get; set; }
        public string VehicleName { get; set; }
        public string IsAc { get; set; }
        public string NoOfSeat { get; set; }
        public string Photo { get; set; }
        public int TransporterId { get; set; }
        public int City { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public string Name { get; set; }
    }
    public class MOBVehicleJson
    {
        public List<VehicleMob> view_vehiclesResult { get; set; }
    }
    public class VehicleCatCityMob
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class MOBCategoryCityJson
    {
        public List<VehicleCatCityMob> load_city_categoryResult { get; set; }
    }

    public class VehicleTariffMob
    {
        public int LocalTarifId { get; set; }
        public string ExtraKMAmt { get; set; }
        public string ExtraHRAmt { get; set; }
        public string UptoHRS { get; set; }
        public string UptoKMS { get; set; }
        public string Amount { get; set; }
        public string CategoryName { get; set; }
        public string RateAmt { get; set; }
        public string NeightHalt { get; set; }
    }

    public class MOBTariffJson
    {
        public List<VehicleTariffMob> vehicle_tariff_local { get; set; }
    }

    public class BookingHistoryMob
    {
        public string Action { get; set; }
        public int TotalCount { get; set; }
        public string TransporterName { get; set; }
        public string BookingDate { get; set; }
        public string TicketNo { get; set; }
        public string VisitorName { get; set; }
        public string VisitorMobile { get; set; }
        public string VisitorAddress { get; set; }
        public decimal TotAmount { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int BookingId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Email { get; set; }
        public int UserId { get; set; }
        public string LocationFrom { get; set; }
        public string LocationTo { get; set; }
        public string IsAc { get; set; }
        public string PickUpDate { get; set; }
        public string PickUpTime { get; set; }
        public string BookingStatus { get; set; }
        public string TransactionNo { get; set; }
        public int CancelStatus { get; set; }
    }
    public class MOBHistoryJson
    {
        public List<BookingHistoryMob> my_vehicle_bookingResult { get; set; }
    }
 
}
