using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface IPropertyManageDAL
    {
        List<ManageProperty> ViewPropertyManage(ManageProperty objProperty);
        string AddPropertyDetails(ManageProperty objProperty);

        List<FacilityMaster> ViewFacilityMaster(FacilityMaster objFacility);
        string AddFacilityMaster(FacilityMaster objFacility);

        List<DhabaFoodItemTag> ViewDhabaFoodItem(DhabaFoodItemTag objFacility);
        string AddDhabaFoodItem(DhabaFoodItemTag objFacility);
       
        string ManagePropertyDocument(UploadDocument objDocument);
        List<UploadDocument> ViewPropertyDocument(UploadDocument objProperty);

        List<HotelRoomConfig> ViewHotelRoomConfig(HotelRoomConfig objHotelRoomConfig);
        string AddRoomConfig(HotelRoomConfig objRoomConfig);

        List<HotelTariffConfig> ViewHotelTariffConfig(HotelTariffConfig objHotelTariffConfig);
        string AddTariffConfig(HotelTariffConfig objTariffConfig);

        List<CancellationPolicy> ViewCancellationPolicy(CancellationPolicy objPolicy);
        string AddCancellationPolicy(CancellationPolicy objPolicy);


        List<Amount> GetHotelBookingPayment(BookingHistoryE objBook);
       /// <summary>
       /// //CREATED BY SUBHASHREE CHINARAY
        /// GetBookingHistory,AddCustomerReview
       /// </summary>
       /// <param name="objBook"></param>
       /// <returns></returns>

        List<BookingHistoryE> GetBookingHistory(BookingHistoryE objBook);
        string AddCustomerReview(CustomerReviewE objCustR);
        List<CustomerReviewE> GetCustomerReview(CustomerReviewE objCust);
        BookingHistoryE GetBookingHistoryDetail (BookingHistoryE objBook);


        string ManageUpdateHotelProfile(ManageProperty objProperty);
        List<ManageProperty> GetUpdateHotelProfile(ManageProperty objProperty);
        ManageProperty GetRopewayDetail();
        
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        List<ManageProperty> GetHotlOcupncyData(ManageProperty objPrpty);

        List<Room> GetHotelBookingRoom(BookingHistoryE objBook);

        //Added by Sonasri Tripathy for Hotel booking cancelled through Counter on 03-Mar-2017
        List<ManageProperty> CancelCounterBooking(ManageProperty objPrpty);

        LeasedPropertyDls GetLeasedPropertyDtlsByPropertyId(int fiPropertyId);


    }
}
