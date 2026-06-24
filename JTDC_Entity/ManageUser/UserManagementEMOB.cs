using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Registration;

namespace JTDC_Entity.ManageUser
{
  public  class UserManagementEMOB
    {
      public string status { get; set; }
      public int?   RegistrationId { get; set; }
      public string Name { get; set; }
      public string EmailId { get; set; }
      public string Mobile { get; set; }
      public string Addresss { get; set; }
      public string Photo { get; set; }
      public string login_mode { get; set; }
      public string City { get; set; }
      public string StateNm { get; set; }
      public string CountryNm { get; set; }
      public string UserName { get; set;
      }
    }
  public class UserManagementEMOBJson
  {
    public string statuss { get; set; }
    public  List<UserManagementEMOB> user_login_result { get; set; }
  }
  public class StateEMOBJson
  {

      public List<statee> state_result { get; set; }
  }
  public class CountryEMOBJson
  {

      public List<countryy> country_result { get; set; }
  }

  public class IdentityEMOBJson
  {

      public List<Identity> Identity_result { get; set; }
  }
  public class BookingHistoryMOB
  {
      public string CheckInDate { get; set; }
      public string CheckOutDate { get; set; }
      public string BookingDate { get; set; }
      public int CancelStatus { get; set; }
      public string HotelName { get; set; }
      public int NoOfRoom { get; set; }
      public string CustomerId { get; set; }
      public string TaxAmount { get; set; }
      public bool BitStatus { get; set; }
      public decimal TotalAmount { get; set; }
      public string CustomerName { get; set; }
      public int intCancelStatus { get; set; }
      public string IdentityNo { get; set; }
      public string IdentityTypeNm { get; set; }
      public int IdentityType { get; set; }
      public int intBookingId { get; set; }
      public string Addresss { get; set; }
      public decimal PaidAmount { get; set; }
      public string TransactionNo { get; set; }
      public string Gender { get; set; }
      public string PaymentStatus { get; set; }
      public string BookingRefNo { get; set; }
      public string Photo { get; set; }
      public int Adult { get; set; }
      public int child { get; set; }
      public int ExtPax { get; set; }

  }
  public class BookingHistoryMOBJson
  {
    public  List<BookingHistoryMOB> listBookHistry { get; set; }
  }
  public class UserManagementEMOB_OTPJson
  {
      public string statuss { get; set; }
      public string OTP { get; set; }
  }
 
}   
