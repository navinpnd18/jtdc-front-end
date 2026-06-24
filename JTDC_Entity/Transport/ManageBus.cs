using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class ManageBus : CommonProp
    {
        public int RouteNameId  { get; set; }
        public string RouteName { get; set; }
        public string RouteFrom { get; set; }
        public string RouteTo { get; set; }
        public string Distance { get; set; }
        public string FromLat { get; set; }
        public string FromLong { get; set; }
        public string ToLat { get; set; }
        public string ToLong { get; set; }
        public string Descp { get; set; }
        public int BusDtailsId { get; set; }
        public int TBusDtailsId { get; set; }
        public int intTBlockSeatId { get; set; }
        public string BusName { get; set; }
        public string BusNo { get; set; }
        public string ContactPerson { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public int BusCategory { get; set; }
        public string BusCategoryName { get; set; }
        public int NoOfSeats { get; set; }
        public string PricePerKM { get; set; }
        public string BlockSeats { get; set; }
        public string DistanceFromSource { get; set; }
        public string BoardingPlace { get; set; }
        public List<ManageBus> XMLBus { get; set; }
        public int RouteMapId { get; set; }
        public int TRouteMapId { get; set; }
        public int BusNumber { get; set; }

        public string StartDeparture { get; set; }
        public string EndingArival { get; set; }
        public string RouteMapName { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public string Station { get; set; }
        public string Arrival { get; set; }
        public string Departure { get; set; }
        public string TimeDuration { get; set; }
        public List<ManageBus> XMLRouteMap { get; set; }
        public string AddValue { get; set; }

        public decimal BusFare { get; set; }
        public int City { get; set; }
        public string CityName { get; set; }
        public string BookingDate { get; set; }
        public int SeatAvaible { get; set; }

        public string CustomerName { get; set; }
        public string CustomerMob { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerMailId { get; set; }

        public string bookedSeat { get; set; }
        public List<ManageBus> XMlSeat { get; set; }
        public int BookingId { get; set; }
        public int TBookingId { get; set; }
        public string BookingRefNo { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string SeatNos { get; set; }
        public int Age { get; set; }
        public decimal Discount { get; set; }
        public decimal AfterDiscountAmt { get; set; }
        public decimal ServiceTax { get; set; }
        public decimal AfterServiceTaxAmt { get; set; }
        public string ReleaseDate { get; set; }
        public int ReleseId { get; set; }
        public int UserType { get; set; }
        public string TicketNo { get; set; }
        public int DiscountIn { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TaxValue { get; set; }
        public string BookingType { get; set; }
        public int UserTypeId { get; set; }
        public int CancelStatus { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public int StreamStatus { get; set; }
        public int SeatArrengment { get; set; }
        public int BackSeat { get; set; }
    }
}
