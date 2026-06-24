using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.OnlineBooking;
using JTDC_Entity;
using JTDC_Entity.Registration;

namespace JTDC_DAL.OnlineBooking
{
    
    interface IHotelBooking_DAL
    {
        string BookHotel(HotelBook obj);
        string UpdatePaymentDetails(PaymentDetails objPay);
        List<PaymentDetails> GetAffilationUserDetails(PaymentDetails objPay);
        List<ManageProperty> ViewHotelDtails(ManageProperty objProperty);

        List<ManageProperty> ViewRoomAvailability(ManageProperty objProperty);

        List<UserRegistration> ViewCustomerDetails(int UserID,string Action);

        List<HotelRoomType> GetRoomType(HotelRoomType objRoomTyp);

        List<TaxDetails> GetTaxDetils(TaxDetails objTax);

        List<HoteTarrif> GetHotelTarrif(int PropertyType);
        List<PaymentSummary> GetPaymentSummarry();

        string UpdateBookHotel(HotelBook obj);
        List<PaymentDetails> GetPaymentDetails(int PaymentID);
        new void Dispose();

        //Added by Subhashree Chinaray

        List<PaymentDetails> GetPaymentStatus(HotelBook objPay);
        List<PaymentDetails> GetTaxAmountDetails(PaymentDetails objPayment);
    }
}
