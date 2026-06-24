using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Registration;
using System.Runtime.Serialization;

  namespace JTDC_Entity.OnlineBooking
{
    public partial class HotelBook: PaymentDetails
    {
        public string HotelID { get; set; }      
        public string BookingRefNo { get; set; }
        public int BookingType { get; set; }
        public DateTime? checkInDate { get; set; }
        public DateTime? checkOutDate { get; set; }

        //  public DateTime checkInDate { get; set; }
        //public DateTime checkOutDate { get; set; }
        public int UserType { get; set; }
        public double DiscountPer{get;set;}
        public double DiscAmount{get;set;}
        public int NoOfRoom { get; set; }
        public List<RoomDetails> RoomXML { get; set; }
        public List<TaxDetails> TaxXML { get; set; }
        //public string vchReceiverName { get; set; }
        //public string vchRecevierAddress { get; set; }
        //public string vchGSTIN { get; set; }
        //public string vchState { get; set; }
        //public int intStateCode { get; set; }
    }

   
   [DataContract]
    public class TouristDetails
    {
       [DataMember]
        public string Title { get; set; }
        [DataMember]
        public string TouristName { get; set; }
        [DataMember]
        public int Age { get; set; }
    }

    [DataContract]
    public class PaymentSummary
    {
        [DataMember]
         public int ID { get; set; }
         [DataMember]
        public string RoomType { get; set; }
         [DataMember]
        public string NoOfRoom { get; set; }
         [DataMember]
        public double Price { get; set; }
         [DataMember]
        public double SubTotal { get; set; }
         [DataMember]
        public double Discount { get; set; }
         [DataMember]
        public double InCludeTax { get; set; }
         [DataMember]
        public double Total { get; set; }
    }


      [DataContract]
    public class HotelRoomType 
    {
        [DataMember]
        public int RoomTypeId { get; set; }
        [DataMember]
        public string RoomType { get; set; }
        [DataMember]
        public string vchRoomType { get; set; }
        [DataMember]
        public string PersonAllowed { get; set; }
        [DataMember]
        public int ExtraPerson { get; set; }
        [DataMember]
        public int NoOfExtraPerson { get; set; }
        [DataMember]
        public int ExtraBed { get; set; }
        [DataMember]
        public DateTime? dtmCheckIn { get; set; }
        [DataMember]
        public DateTime? dtmCheckOut { get; set; }
        [DataMember]
        public int intHoteId { get; set; }

     
    }


     [DataContract]
     public class RoomDetails
     {
         [DataMember]
         public int SlNo { get; set; }
         [DataMember]
         public string RoomType { get; set; }
         [DataMember]
         public int RoomTypeId { get; set; }
         [DataMember]
         public int Adult { get; set; }
         [DataMember]
         public int child { get; set; }
         [DataMember]
         public int age1 { get; set; }
         [DataMember]
         public int age2 { get; set; }
         [DataMember]
         public double Price { get; set; }
          [DataMember]
         public double TotalPrice { get; set; }
          [DataMember]
         public string ExtraPerson { get; set; }
          [DataMember]
          public int intExtraPerson { get; set; }
          [DataMember]
         public double ExtraPersonRate { get; set; }
          [DataMember]
         public string ExtraBed { get; set; }
          [DataMember]
          public int intExtraBed { get; set; }
          [DataMember]
         public double ExtraBedRate { get; set; }
          [DataMember]
          public int NoOfExtraPerson { get; set; }

      
     }

     [DataContract]
     public class TaxDetails
     {
          [DataMember]
         public int TaxID { get; set; }
          [DataMember]
         public string TaxType { get; set; }
         [DataMember]
         public decimal TaxInPercnt { get; set; }
          [DataMember]
         public decimal TaxAmount { get; set; }
         [DataMember]
         public int PropertyId { get; set; }
        
         [DataMember]
         public double Amount { get; set; }
          [DataMember]
         public DateTime? BoatokingDate { get; set; }
     }

     [DataContract]
     public class HoteTarrif
     {
          [DataMember]
         public int TotalCount { get; set; }
          [DataMember]
         public int HotelTariffConfigID { get; set; }
          [DataMember]
         public string HotelRoomConfigType { get; set; }
          [DataMember]
         public string NoOfRoomsAvailable { get; set; }
          [DataMember]
         public decimal PricePerDay { get; set; }
          [DataMember]
         public decimal ExtraPersonRate { get; set; }
          [DataMember]
         public TimeSpan CheckInTime { get; set; }
    }

  
    public class PaymentDetails : UserRegistration
    {
        
        public int intPaymentId { get; set; }
        public int intBookingId { get; set; }
        public string strTransactinNo { get; set; }
     
        public string strReferenceNo { get; set; }
   
        public string strBankId { get; set; }
         
        public decimal TotalAmt { get; set; }

        public decimal PaidAmt { get; set; }

        public decimal TaxAmt { get; set; }
       
        public string strAttribute { get; set; }
         
        public string strAttribute1 { get; set; }
      
        public string strAttribute2 { get; set; }
         
        public string strAttribute3 { get; set; }
        
        public string strAttribute4 { get; set; }
         
        public string strAttribute5 { get; set; }
       
        public string strPaymentStatus { get; set; }
         
        public string strFailedStatus { get; set; }
       
        public string strFailureCause { get; set; }
         
        public DateTime? dtmCreatedOn { get; set; }

        public string consumerCode { get; set; }
        public string PaymentId { get; set; }
        public string consumerId { get; set; }
        public string serviceId { get; set; }
        public decimal txnAmount { get; set; }
        public string currency { get; set; }
       
        public string merchantID { get; set; }
        public string additionalInfo1 { get; set; }
        public string additionalInfo2 { get; set; }
        public string additionalInfo3 { get; set; }
        public string additionalInfo4 { get; set; }
        public string additionalInfo5 { get; set; }
        public string paymentGatewayID { get; set; }
        public string userMobileNumber { get; set; }
        public string userEMailID { get; set; }
        public string responseUrl { get; set; }
        public string payStatus { get; set; }
        public string cause { get; set; }
        public string transactionNo { get; set; }
        public string referenceNo { get; set; }
        
        public string TxnReferenceNo { get; set; }
        public string BankReferenceNo { get; set; }
        public string BankID { get; set; }
        public string BankMerchantID { get; set; }
        public string TxnType { get; set; }
        public string CurrencyName { get; set; }

        public string ItemCode { get; set; }
        public string SecurityType { get; set; }
        public string SecurityID { get; set; }
        public string SecurityPassword { get; set; }
        public string TxnDate { get; set; }
        public string AuthStatus { get; set; }

        public string SettlementType { get; set; }
        public string AdditionalInfo6 { get; set; }
        public string AdditionalInfo7 { get; set; }
        public string ErrorStatus { get; set; }
        public string ErrorDescription { get; set; }
        public string strStatus { get; set; }
        
        public string bitDelete { get; set; }
        //added by subhashree

        public string BookingId { get; set; }
        public decimal Amount { get; set; }
        public string vchReceiverName { get; set; }
        public string vchRecevierAddress { get; set; }
        public string vchGSTIN { get; set; }
        public string vchState { get; set; }
        public int intStateCode { get; set; }
        public string vchMRNumber { get; set; }
        public string TaxType { get; set; }
        public decimal TaxAmount { get; set; }
        public int RoomID { get; set; }
        public decimal TaxPer { get; set; }
        public Int64 SlNo { get; set; }
        public int intPropertyTypeID { get; set; }
        public int NoOfDay { get; set; }
        public string vchstatecode { get; set; }
        
    }
    
}                     
