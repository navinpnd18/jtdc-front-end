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
    public  interface IVehicleBLLMob
    {
        [OperationContract]
        MOBVehicleJson view_vehicle(MobileVehicleBooking objVehicleMob);

        [OperationContract]
        MOBCategoryCityJson load_city_category(MobileVehicleBooking objVehicleMob);
        [OperationContract]
        MOBTariffJson vehicle_tariff(MobileVehicleBooking objVehicleMob);
        [OperationContract]
        MOBHistoryJson my_vehicle_booking(MobileVehicleBooking objVehicleMob);
    }
}
