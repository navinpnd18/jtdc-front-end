using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class BookingHistoryE :CommonProp
    {
       public string BookingDate { get; set; }
       public string CheckInDate { get; set; }
       public string CheckOutDate { get; set; }
       public string BookingRefNo { get; set; }
       public string TransactionNo { get; set; }
       public Boolean BitStatus { get; set; }
       public int CancelStatus { get; set; }
       public string HotelName { get; set; }
       public int AdultsNo { get; set; }
       public int ChildNo { get; set; }
       public int RoomTypeID { get; set; }
       public int NoOfRoom { get; set; }
       public decimal TotalAmount { get; set; }
       //public decimal? TaxAmount { get; set; }
       public string CustomerName { get; set; }
       public string CustomerId { get; set; }
       public string Gender { get; set; }
       public string IdentityNo { get; set; }
       public int IdentityType { get; set; }
       public string IdentityTypeNm { get; set; }
       public string Addresss{get;set;}
       public decimal PaidAmount { get;set;}
       public decimal PendingAmnt { get; set; }
       public string PaymentStatus { get; set; }
       public decimal numDiscPer { get; set; }
       public decimal numDiscAmount { get; set; }
       public string PaidDate { get; set; }
       public int intBookingId { get; set; }
       public List<Room> listroom { get; set; }
       public List<Amount> listamount { get; set; }
       public List<BookingHistoryE> listBook { get; set; }
       public int intCancelStatus {get;set;}
       public string TaxAmount { get; set; }
       public int intEntityType { get; set; }
       public int intHoteId { get; set; }
       public string RoomType { get; set; }
       public int intExtendStatus { get; set; }

       public int intExtraPerson { get; set; }
        public int intFChildAge { get; set; }
       public decimal numExtraBed { get; set; }
       public decimal numExtraPerson { get; set; }
        public int intExtraBed { get; set; }
        public string CheckinTime { get; set; }
        public string CheckOutTime { get; set; }
    }
    public class Room
    {
        public string RoomType { get; set; }
        public int AdultsNo { get; set; }
        public int ChildNo { get; set; }
        public int intExtraPerson { get; set; }
        public int intFChildAge { get; set; }
        public decimal numExtraBed { get; set; }
        public decimal numExtraPerson { get; set; }
        public int RoomId { get; set; }
        public decimal Total { get; set; }
        public decimal PricePerDay { get; set; }
        public decimal Amount { get; set; }
        public int BookingID { get; set; }
        public string Remarks { get; set; }
        public int NationalityType { get; set;}


    }
    public class Amount
    {
        public decimal PaidAmount { get; set; }
        public decimal PendingAmnt { get; set; }
        public string PaidDate { get; set; }
        public string name { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public int intBookingId { get; set; }
        public int BookingType { get; set; }
    }
   

}
