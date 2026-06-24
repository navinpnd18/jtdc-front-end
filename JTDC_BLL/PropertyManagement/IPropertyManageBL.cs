using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    [ServiceContract]
    partial interface IPropertyManageBL
    {
        [OperationContract]
        List<ManageProperty> ViewPropertyManage(ManageProperty objProperty);
        [OperationContract]
        string AddPropertyDetails(ManageProperty objProperty);

        [OperationContract]
        List<FacilityMaster> ViewFacilityMaster(FacilityMaster objFacility);
        [OperationContract]
        string AddFacilityMaster(FacilityMaster objFacility);

        [OperationContract]
        List<DhabaFoodItemTag> ViewDhabaFoodItem(DhabaFoodItemTag objFacility);
        [OperationContract]
        string AddDhabaFoodItem(DhabaFoodItemTag objFacility);

        [OperationContract]
        string ManagePropertyDocument(UploadDocument objDocument);
        [OperationContract]
        List<UploadDocument> ViewPropertyDocument(UploadDocument objProperty);

        [OperationContract]
        List<HotelRoomConfig> ViewHotelRoomConfig(HotelRoomConfig objHotelRoomConfig);
        [OperationContract]
        string AddRoomConfig(HotelRoomConfig objRoomConfig);

        [OperationContract]
        List<HotelTariffConfig> ViewHotelTariffConfig(HotelTariffConfig objHotelTariffConfig);
        [OperationContract]
        string AddTariffConfig(HotelTariffConfig objTariffConfig);

        [OperationContract]
        List<CancellationPolicy> ViewCancellationPolicy(CancellationPolicy objPolicy);
        [OperationContract]
        string AddCancellationPolicy(CancellationPolicy objPolicy);

        /// <summary>
        /// / Created by Subhashree Chinaray
        /// Date 19/02/2016
        /// </summary>
        /// <param name="objCust"></param>
        /// <returns></returns>
        [OperationContract]

        List<CustomerReviewE> GetCustomerReview(CustomerReviewE objCust);


        [OperationContract]
        string AddCustomerReview(CustomerReviewE objCustR);

        [OperationContract]
        string ManageUpdateHotelProfile(ManageProperty objProperty);

        [OperationContract]
        List<ManageProperty> GetUpdateHotelProfile(ManageProperty objProperty);

        //Below function is added by Gayatri Prasad Das for DashBoard Report
        [OperationContract]
        List<ManageProperty> GetHotlOcupncyData(ManageProperty objPrpty);


        //Added By subhashree For Agent Hotel Booking History

        [OperationContract]
        List<BookingHistoryE> GetBookingHistory(BookingHistoryE objBook);

        [OperationContract]
        List<Amount> GetHotelBookingPayment(BookingHistoryE objBook);

        [OperationContract]
        List<Room> GetHotelBookingRoom(BookingHistoryE objBook);

        //Added by Sonasri Tripathy on 03-Mar-2017 for for Hotel booking cancelled through Counter
        [OperationContract]
        List<ManageProperty> CancelCounterBooking(ManageProperty objPrpty);

        [OperationContract]
        string SaveLeasedProperty(LeasedPropertyModel foLeasedPropertyModel);
        [OperationContract]
        List<LeasedPropertyModel> GetLeasedPropertyDtls(int fiPropertyId);
        [OperationContract]
        List<LeasedPropertyModel.Schedule> GetSchedule(int fiPropertyId);
        [OperationContract]
        LeasedPropertyDls GetLeasedPropertyDtlsByPropertyId(int fiPropertyId);
    }
}
