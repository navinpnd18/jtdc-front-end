using System;
using System.Collections.Generic;
using System.Linq;
using JTDC_Entity;
using JTDC_DAL;
using System.Web.Script.Serialization;
using System.ServiceModel.Web;
using System.Text;

namespace JTDC_BLL_MOBILE
{
    public class VehicleBLLMob : IVehicleBLLMob
    {
        TransportDAL obj = new TransportDAL();
        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "view_vehicle")]
        public MOBVehicleJson view_vehicle(MobileVehicleBooking objVehicleMob)
        {
            MOBVehicleJson objJsonData = new MOBVehicleJson();
            IEnumerable<VehicleMob> retval = from s in obj.GetVehicleMob(objVehicleMob)
                                             select new VehicleMob
                                                        {
                                                            VehicleDtlId = s.VehicleDtlId,
                                                            Type = s.Type,
                                                            VehicleName = s.VehicleName,
                                                            IsAc = s.IsAc ,
                                                            NoOfSeat=s.NoOfSeat,
                                                            Photo=s.Photo,
                                                            City=s.City,
                                                            CategoryId=s.CategoryId,
                                                            SubCategoryId=s.SubCategoryId,
                                                            SubCategoryName = s.SubCategoryName,
                                                            Name = s.Name
                                                        };
            objJsonData.view_vehiclesResult = retval.ToList();
            return objJsonData;
        }

        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "load_city_category")]
        public MOBCategoryCityJson load_city_category(MobileVehicleBooking objVehicleMob)
        {
            MOBCategoryCityJson objJsonData = new MOBCategoryCityJson();
            IEnumerable<VehicleCatCityMob> retval = from s in obj.GetCategoryCityMob(objVehicleMob)
                                                    select new VehicleCatCityMob
                                             {
                                                 Id = s.Id,
                                                 Name = s.Name 
                                             };
            objJsonData.load_city_categoryResult = retval.ToList();
            return objJsonData;
        }

        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "vehicle_tariff")]
        public MOBTariffJson vehicle_tariff(MobileVehicleBooking objVehicleMob)
        {
            MOBTariffJson objJsonData = new MOBTariffJson();
            IEnumerable<VehicleTariffMob> retval = from s in obj.GetTariffMob(objVehicleMob)
                                                   select new VehicleTariffMob
                                                    {
                                                        LocalTarifId = s.LocalTarifId,
                                                        UptoHRS = s.UptoHRS,
                                                        UptoKMS = s.UptoKMS,
                                                        Amount = s.Amount,
                                                        ExtraKMAmt = s.ExtraKMAmt,
                                                        ExtraHRAmt = s.ExtraHRAmt,
                                                        CategoryName=s.CategoryName,
                                                        RateAmt = s.RateAmt,
                                                        NeightHalt = s.NeightHalt

                                                    };
            objJsonData.vehicle_tariff_local = retval.ToList();
            return objJsonData;
        }

        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "my_vehicle_booking")]
        public MOBHistoryJson my_vehicle_booking(MobileVehicleBooking objVehicleMob)
        {
            MOBHistoryJson objJsonData = new MOBHistoryJson();
            IEnumerable<BookingHistoryMob> retval = from s in obj.GetHistoryMob(objVehicleMob)
                                                    select new BookingHistoryMob
                                                   {
                                                       TransporterName = s.TransporterName,
                                                       BookingDate = s.BookingDate,
                                                       TicketNo = s.TicketNo,
                                                       VisitorName = s.VisitorName,
                                                       VisitorMobile = s.VisitorMobile,
                                                       VisitorAddress = s.VisitorAddress,
                                                       TotAmount = s.TotAmount,
                                                       BookingId = s.BookingId,
                                                       Email=s.Email,
                                                       LocationFrom=s.LocationFrom,
                                                       LocationTo=s.LocationTo,
                                                       PickUpTime=s.PickUpTime,
                                                       PickUpDate=s.PickUpDate,
                                                       BookingStatus=s.BookingStatus,
                                                       TransactionNo=s.TransactionNo,
                                                       UserId=s.UserId,
                                                       IsAc=s.IsAc,
                                                       CancelStatus=s.CancelStatus
                                                   };
            objJsonData.my_vehicle_bookingResult = retval.ToList();
            return objJsonData;
        }

    }
    
}
