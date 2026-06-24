using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;

namespace JTDC_PHP.PropertyManagement
{
    [ServiceContract]
   public interface IPropertyManagement
    {
        [OperationContract]
        List<ManageProperty> ViewPropertyManage(ManageProperty objProperty);

        [OperationContract]
        List<FacilityMaster> ViewFacilityMaster(FacilityMaster objFacility);

        [OperationContract]
        List<HotelTariffConfig> ViewHotelTariffConfig(HotelTariffConfig objHotelTariffConfig);

        [OperationContract]
        List<UploadDocument> ViewPropertyDocument(UploadDocument objProperty);
        [OperationContract]
        List<BookingHistoryE> GetBookingHistory(BookingHistoryE objBook);

        [OperationContract]
        string AddCustomerReview(CustomerReviewE objCustR);

        [OperationContract]
        List<CustomerReviewE> GetCustomerReview(CustomerReviewE objCust);
        [OperationContract]
        BookingHistoryE GetBookingHistoryDetail(BookingHistoryE objBook);

        [OperationContract]
         List<FoodItemE> FoodChart(FoodItemE objFoodItemE);

        [OperationContract]
        List<DhabaFoodItemTag> ViewDhabaFoodItem(DhabaFoodItemTag objFacility);

        [OperationContract]
        ManageProperty GetRopewayDetail();

        [OperationContract]
        List<FoodItemE> FoodChart1(FoodItemE objFoodItemE);

        [OperationContract]
        int SendEmailIDCustomerReview(string ToMailId);
    }
}
