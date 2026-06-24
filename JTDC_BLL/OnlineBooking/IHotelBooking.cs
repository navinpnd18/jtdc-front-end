using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;

using JTDC_Entity.OnlineBooking;
using JTDC_Entity;
using JTDC_Entity.TourManagement;

namespace JTDC_BLL.OnlineBooking
{
    [ServiceContract]
    interface IHotelBooking_BLL
    {
        [OperationContract]
        string BookHotel(HotelBook obj);

        [OperationContract]
        string UpdatePaymentDetails(PaymentDetails objPay);

        [OperationContract]
        List<PaymentDetails> GetAffilationUserDetails(PaymentDetails objPay);

        [OperationContract]
        List<ManageProperty> ViewHotelDetails(ManageProperty objProperty);

        [OperationContract]
        List<JTDC_Entity.Registration.UserRegistration> ViewCustomerDetails(int UserID, string Action);

        [OperationContract]
        List<ManageProperty> CheckAvailability(ManageProperty objProperty);
        [OperationContract]
        List<HotelRoomType> GetRoomType(HotelRoomType objRoomTyp);
        [OperationContract]
        List<TaxDetails> GetTaxDetils(TaxDetails objTax);
        [OperationContract]
        List<HoteTarrif> GetHotelTarrif(int PropertyType);
        [OperationContract]
        List<PaymentSummary> GetPaymentSummarry();
        [OperationContract]
        List<RoomDetails> GetRoomDetails();
        [OperationContract]
        string UpdateBookHotel(HotelBook obj);
        [OperationContract]
        List<PaymentDetails> GetPaymentDetails(int PaymentID);
        [OperationContract]
        List<PaymentDetails> GetPaymentStatus(HotelBook objPay);

        [OperationContract]
        List<PaymentDetails> GetTaxAmountDetails(PaymentDetails objPayment);
    }
}
