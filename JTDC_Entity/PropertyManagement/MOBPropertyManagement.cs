using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
   public class MOBPropertyManagement
    {
        public int PropertyID { get; set; }
        public string UnitName { get; set; }
        public string Address { get; set; }
        public int LocationID { get; set; }
        public string LocationName { get; set; }
        public string Snippet { get; set; }
        public string Photo { get; set; }
        public int TotalRooms { get; set; }
        public string PriceRange { get; set; }
        public string MobileNo { get; set; }
        public int BookingAvailable { get; set; }
        public int ShowInWeb { get; set; }
        public string desciption { get; set; }
        public int Rating { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public List<Photos> PhotoUrl { get; set; }
        public int BookingURL { get; set; }
        public string URL { get; set; }
    }
   
   public class MOBPhotos
   {
       public List<Photos> fullimageUrl { get; set; }

   }
   public class MOBPropertyJson
   {
       public List<MOBPropertyManagement> view_hotelsResult { get; set; }
       
   }

   public class MOBRoomConfigDetails
   {
       public string HotelRoomConfigType { get; set; }
       public string NoOfRoomsAvailable { get; set; }
       public decimal PricePerDay { get; set; }
       public decimal ExtraPersonRate { get; set; }
   }
   public class MOBRoomConfigJson
   {
       public List<MOBRoomConfigDetails> view_hotel_tariffResult { get; set; }
   }

   public class MOBHotelAvailDetails
   {
       public int PropertyID { get; set; }
       public int RoomConfigID { get; set; }
       public string RoomConfig { get; set; }
       public int TotalRooms { get; set; }
       public int AvailableRooms { get; set; }
       public decimal PricePerDay { get; set; }
       public decimal ExtraPersonRate { get; set; }
   }
   public class MOBHotelAvailJson
   {
       public List<MOBHotelAvailDetails> view_hotel_avail_statusResult { get; set; }
   }

   public class Address
   {
       public string address_str { get; set; }
       public string email { get; set; }
       public string mob { get; set; }
       public string phone { get; set; }
       public string fax { get; set; }
   }
   public class Photos
   {
       public string PhotoName { get; set; }
   }

   public class Videos
   {
       public string VideoName { get; set; }
       public string DocumentType { get; set; }
   }
   public class Facilities
   {
       public string facility { get; set; }
   }
   public class KeyNames
   {
       public string keyName { get; set; }
   }

   public class HotelDetail
   {
       public List<KeyNames> KeyNames { get; set; }
       public string Photo { get; set; }
       public string Description { get; set; }
       public List<Facilities> Facilities { get; set; }
       public Address AddressObj { get; set; }
       public List<Photos> Images { get; set; }
       public List<Videos> Videos { get; set; }

   }

   public class BookingInfo
   {
       public string BookingRef { get; set; }
       public string BookingDateTime { get; set; }
       public string CustomerName { get; set; }
       public string CustAddress { get; set; }
       public string MobileNo { get; set; }
       public string Email { get; set; }
       public string CheckInDateandTime { get; set; }
       public string CheckOutDateandTime { get; set; }
       public int NoOfday { get; set; }
       public string BookingType { get; set; }
       public string ModeOfPayment { get; set; }
       public string CardNumber { get; set; }
   }
   public class ReceiverDetail
   {
       public string ReceiverName { get; set; }
       public string ReceiverAddress { get; set; }
       public string GSTIN { get; set; }
       public string ReceiverState { get; set; }
       public string ReceiverStateCode { get; set; }
   }
   public class PriceDetail
   {
       public string Name { get; set; }
       public decimal Amount { get; set; }
   }
   public class RoomBookingDetail
   {
       public long SlNo { get; set; }
       public string Status { get; set; }
       public int RoomId { get; set; }
       public string RoomType { get; set; }
       public int Adult { get; set; }
       public int Child { get; set; }
       public int ExtPax  { get; set; }
       public decimal RR { get; set; }//Room price /day
       public decimal ExtPaxRt { get; set; }//Extpax/day
       public decimal TotalPrice { get; set; }
       public string TaxType { get; set; }
       public decimal TaxAmount  { get; set; }
       public decimal TotalAmt { get; set; }
       public decimal TotalOfTotalPrice { get; set; }
   }
   public class ExtraPersonDetail
   {
       public string Name { get; set; }
       public int Age { get; set; }
       public string Relation { get; set; }
   }
   public class TxDetail
   {
       public string Taxtype { get; set; }
       public decimal TaxAmount { get; set; }
   }
   public class RoomTax
   {
       public int RoomIdd { get; set; }
       public List<TxDetail> lstTax { get; set; }

   }
   public class HotelInformation
   {
       public string UnitName { get; set; }
       public string HSNCode { get; set; }
       public string MRNo { get; set; }
       public string State { get; set; }
       public string MRDate { get; set; }
       public string StateCode { get; set; }
       public string GSTIN_F { get; set; }
       public BookingInfo objBookingInfo { get; set; }
       public ReceiverDetail objReceiverDetail { get; set; }
       public List<RoomBookingDetail> objRoomBooking { get; set; }
       public List<PriceDetail> objPriceDetail { get; set; }
       public List<ExtraPersonDetail> objExtraPersonDetail { get; set; }
       public List<RoomTax> lstRoomtax { get; set; }
   }

}
