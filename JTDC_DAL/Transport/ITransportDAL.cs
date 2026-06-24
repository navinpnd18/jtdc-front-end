using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface ITransportDAL

    {
        string AddCategory(ManageVehicle objManageVehicle);
        List<ManageVehicle> GetCategory(ManageVehicle objManageVehicle);
        string AddSubCategory(ManageVehicle objManageVehicle);
        List<ManageVehicle> GetSubCategory(ManageVehicle objManageVehicle);
        string AddVehicleDetails(ManageVehicle objManageVehicle);
        List<ManageVehicle> GetVehicleDetails(ManageVehicle objManageVehicle);
        string AddTransportRegd(TransporterRegd objTransporterRegd);
        List<TransporterRegd> GetStateCity(TransporterRegd objTransporterRegd);
        List<TransporterRegd> GetAllTransporter(TransporterRegd objTransporterRegd);
        string AddVehicleTariff(ManageVehicle objManageVehicle);
        List<ManageVehicle> GetVehicleTariff(ManageVehicle objManageVehicle);
        string AddDocument(TransporterRegd objTransporterRegd);
        List<TransporterRegd> GetTransporterDocument(TransporterRegd objTransporterRegd);
        string ManageBus(ManageBus objManageBus);
        List<ManageBus> GetRoute(ManageBus objManageBus);
        List<ManageVehicle> ExploreVehicle(ManageVehicle objManageVehicle);
        string AddBookingDetails(ManageVehicle objManageVehicle);
        List<ManageVehicle> GetBookingDtls(ManageVehicle objManageVehicle);

        List<MobileVehicleBooking> GetVehicleMob(MobileVehicleBooking objVehicleMob);
        List<MobileVehicleBooking> GetCategoryCityMob(MobileVehicleBooking objVehicleMob);
        List<MobileVehicleBooking> GetTariffMob(MobileVehicleBooking objVehicleMob);
        List<MobileVehicleBooking> GetHistoryMob(MobileVehicleBooking objVehicleMob);

        List<ManageBus> ViewBusBooking(ManageBus objManageBus);
        List<ManageBus> GetCity(ManageBus objManageBus);
        string AddBusBooking(ManageBus objManageBus);
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        List<TransporterRegd> GetTrsportWiseVchleBooking(TransporterRegd objTrnsport);

        //----------------------Added by Subhashree Chinaray----------------------------

        List<LocalTariff> GetVehicleTariffDetail(ManageVehicle objManageVehicle);

    }
}
