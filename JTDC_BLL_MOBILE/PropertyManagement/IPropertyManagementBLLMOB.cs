using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using System.ServiceModel.Web;
using JTDC_Entity;

namespace JTDC_BLL_MOBILE
{
    [ServiceContract]
   public  interface IPropertyManagementBLLMOB
    {
        [OperationContract]
        MOBPropertyJson view_hotels(ManageProperty objProperty);

        [OperationContract]
        MOBRoomConfigJson view_hotel_tariff(HotelTariffConfig objHotelTariffConfig);

        [OperationContract]
        MOBHotelAvailJson view_hotel_avail_status(ManageProperty objProperty);

        //[OperationContract]
        //MOBPropertyJson view_hotel_detail_status(ManageProperty objProperty);

        [OperationContract]
        HotelDetail view_hotel_detail_status(ManageProperty objProperty);

        //[OperationContract]
        //MOBPhotos view_hotel_detail_inner_status(UploadDocument objDocu);

        [OperationContract]
        MOBPropertyJson view_Location_hotel_detail(ManageProperty objProperty);

        [OperationContract]
        HotelInformation view_hotel_Receipt(OfflineHotelBooking objHotel);
    }
}
