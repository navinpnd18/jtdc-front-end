using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;


namespace JTDC_BLL.Business
{
    public partial class PropertyManageBL :IPropertyManageBL
    {
        public List<ManageProperty> ViewPropertyManage(ManageProperty objProperty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ViewPropertyManage(objProperty);
        }
        public string AddPropertyDetails(ManageProperty objProperty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.AddPropertyDetails(objProperty);
        }

        public List<FacilityMaster> ViewFacilityMaster(FacilityMaster objFacility)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ViewFacilityMaster(objFacility);
        }
        public string AddFacilityMaster(FacilityMaster objFacility)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.AddFacilityMaster(objFacility);
        }

        public List<DhabaFoodItemTag> ViewDhabaFoodItem(DhabaFoodItemTag objFacility)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ViewDhabaFoodItem(objFacility);
        }

        public string AddDhabaFoodItem(DhabaFoodItemTag objFacility)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.AddDhabaFoodItem(objFacility);
        }

        public string ManagePropertyDocument(UploadDocument objDocument)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ManagePropertyDocument(objDocument);
        }
        public List<UploadDocument> ViewPropertyDocument(UploadDocument objProperty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ViewPropertyDocument(objProperty);
        }

        public List<HotelRoomConfig> ViewHotelRoomConfig(HotelRoomConfig objHotelRoomConfig)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ViewHotelRoomConfig(objHotelRoomConfig);
        }
        public string AddRoomConfig(HotelRoomConfig objRoomConfig)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.AddRoomConfig(objRoomConfig);
        }

        public List<HotelTariffConfig> ViewHotelTariffConfig(HotelTariffConfig objHotelTariffConfig)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ViewHotelTariffConfig(objHotelTariffConfig);
        }
        public string AddTariffConfig(HotelTariffConfig objTariffConfig)
        {
            
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.AddTariffConfig(objTariffConfig);
        }

        public List<CancellationPolicy> ViewCancellationPolicy(CancellationPolicy objPolicy)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ViewCancellationPolicy(objPolicy);
        }
        public string AddCancellationPolicy(CancellationPolicy objPolicy)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.AddCancellationPolicy(objPolicy);
        }

        public List<CustomerReviewE> GetCustomerReview(CustomerReviewE objCust)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetCustomerReview(objCust);
        }

        public string ManageUpdateHotelProfile(ManageProperty objProperty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ManageUpdateHotelProfile(objProperty);
        }

        public List<ManageProperty> GetUpdateHotelProfile(ManageProperty objProperty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetUpdateHotelProfile(objProperty);
        }
        public string AddCustomerReview(CustomerReviewE objCustR)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.AddCustomerReview(objCustR);
        }
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        public List<ManageProperty> GetHotlOcupncyData(ManageProperty objPrpty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetHotlOcupncyData(objPrpty);
        }


        public List<BookingHistoryE> GetBookingHistory(BookingHistoryE objBook)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetBookingHistory(objBook);
        }

        public List<Amount> GetHotelBookingPayment(BookingHistoryE objBook)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetHotelBookingPayment(objBook);
        }

        public BookingHistoryE GetBookingHistoryDetail(BookingHistoryE objBook)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetBookingHistoryDetail(objBook);
        }
        public List<Room> GetHotelBookingRoom(BookingHistoryE objBook)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetHotelBookingRoom(objBook);
        }

        /// <summary>
        /// Added by Sonasri Tripathy on 03-Mar-2017 for for Hotel booking cancelled through Counter
        /// </summary>
        /// <param name="objPrpty"></param>
        /// <returns></returns>
        public List<ManageProperty> CancelCounterBooking(ManageProperty objPrpty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.CancelCounterBooking(objPrpty);
        }
        public string SaveLeasedProperty(LeasedPropertyModel foLeasedPropertyModel)
        {
            LeasePropertyDAL obj = new LeasePropertyDAL();
            return obj.SaveLeasedProperty(foLeasedPropertyModel);
        }
        public List<LeasedPropertyModel> GetLeasedPropertyDtls(int fiPropertyId)
        {

            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetLeasedPropertyDtls(fiPropertyId);
        }
        public LeasedPropertyDls GetLeasedPropertyDtlsByPropertyId(int fiPropertyId)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetLeasedPropertyDtlsByPropertyId(fiPropertyId);
        }
        public List<LeasedPropertyModel.Schedule> GetSchedule(int fiPropertyId)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetScedule(fiPropertyId);
        }
    }
}
