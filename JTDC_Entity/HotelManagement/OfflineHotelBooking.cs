using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class OfflineHotelBooking
    {
        public string Action { get; set; }
        public int BookingID { get; set; }
        public int PropertyID { get; set; }
        public string PropertyName { get; set; }
        public string BookingDate { get; set; }
        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
        public string EmailID { get; set; }
        public string Address { get; set; }
        public int IdentityTypeID { get; set; }
        public string IdentityTypeName { get; set; }
        public string IdentityNo { get; set; }
        public string IdentityFile { get; set; }
        public int NationalityType { get; set; }
        public string Nationality { get; set; }
        public string CheckinDate { get; set; }
        public string CheckinTime { get; set; }
        public string CheckOutDate { get; set; }
        public string CheckOutTime { get; set; }
        public Decimal ExtraPersonRate { get; set; }
        public Decimal PricePerDay { get; set; }
        public Decimal Amount { get; set; }
        public Decimal Discount { get; set; }
        public Decimal TotalAmount { get; set; }
        public int RoomType { get; set; }
        public string RoomTypeName { get; set; }
        public int NoOfAdult { get; set; }
        public int NoOfChild { get; set; }
        public string ChildAge1 { get; set; }
        public string ChildAge2 { get; set; }
        public int ExtraPersonAllowed { get; set; }
        public int RoomBookingID { get; set; }
        public int RoomID { get; set; }
        public string RoomNo { get; set; }
        public int NoOfPerson { get; set; }
        public int ExtraPerson { get; set; }
        public string AllowedExtraPerson { get; set; }
        public string ExtraPersonName { get; set; }
        public string Age { get; set; }
        public string Relation { get; set; }
        public string XMLHotelBookingDetails { get; set; }
        public string XMLExtraPersonDetails { get; set; }
        public string XMLAmountDetails { get; set; }
        public string BookingRefNo { get; set; }
        public string TaxType { get; set; }
        public Decimal TaxPercentage { get; set; }
        public Decimal TaxAmount { get; set; }
        public int ModeOfPayment { get; set; }
        public string PaymentMode { get; set; }
        public string IssueDate { get; set; }
        public string ChequeDDNo { get; set; }
        public string BillDate { get; set; }
        public string Remarks { get; set; }
        public int NoOfDay { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int CancelID { get; set; }
        public int BookingType { get; set; }
        public int NoofBooking { get; set; }
        public int TotalNoOfRoom { get; set; }
        public int DTINTERVAL { get; set; }
        public bool bitStatus { get; set; }
        public DateTime CheckinDatee { get; set; }
        public long SlNo { get; set; }
        public List<OfflineHotelBooking> ListHotelBooking { get; set; }
        public string vchReceiverName { get; set; }
        public string vchRecevierAddress { get; set; }
        public string vchGSTIN { get; set; }
        public string vchState { get; set; }
        public int intStateCode { get; set; }
        public string vchMRNumber { get; set; }
        public int intStateID { get; set; }
        public string vchStateCode { get; set; }
        public int BlockRooms { get; set; }
        public int ReleaseRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int ExceptionBooking { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public string UpiTransactionDate { get; set; }
        //public string UpiImagefile { get; set; }
        public string UtrNumber { get; set; }

    }

}
