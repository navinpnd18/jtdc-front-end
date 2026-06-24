using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_DAL;
using JTDC_Entity;

namespace JTDC_BLL.TransportManagement
{
    [ServiceContract]
    public interface ITransportManagement
    {
        [OperationContract]
        string AddCategory(ManageVehicle objManageVehicle);

        [OperationContract]
        List<ManageVehicle> GetCategory(ManageVehicle objManageVehicle);
        [OperationContract]
         string AddSubCategory(ManageVehicle objManageVehicle);

        [OperationContract]
        List<ManageVehicle> GetSubCategory(ManageVehicle objManageVehicle);
        [OperationContract]
        string AddVehicleDetails(ManageVehicle objManageVehicle);
        [OperationContract]
        List<ManageVehicle> GetVehicleDetails(ManageVehicle objManageVehicle);
        [OperationContract]
        string AddTransportRegd(TransporterRegd objTransporterRegd);
        [OperationContract]
        List<TransporterRegd> GetStateCity(TransporterRegd objTransporterRegd);
        [OperationContract]
        List<TransporterRegd> GetAllTransporter(TransporterRegd objTransporterRegd);
        [OperationContract]
        string AddVehicleTariff(ManageVehicle objManageVehicle);
        [OperationContract]
        List<ManageVehicle> GetVehicleTariff(ManageVehicle objManageVehicle);
        [OperationContract]
        string AddDocument(TransporterRegd objTransporterRegd);
        [OperationContract]
        List<TransporterRegd> GetTransporterDocument(TransporterRegd objTransporterRegd);
        [OperationContract]
        string ManageBus(ManageBus objManageBus);
        [OperationContract]
        List<ManageBus> GetRoute(ManageBus objManageBus);
        [OperationContract]
        List<ManageVehicle> ExploreVehicle(ManageVehicle objManageVehicle);
        [OperationContract]
        string AddBookingDetails(ManageVehicle objManageVehicle);
        [OperationContract]
        List<ManageVehicle> GetBookingDtls(ManageVehicle objManageVehicle);

        [OperationContract]
        List<ManageBus> ViewBusBooking(ManageBus objManageBus);
        [OperationContract]
        string AddBusBooking(ManageBus objManageBus);
        [OperationContract]
        List<ManageBus> GetCity(ManageBus objManageBus);
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        [OperationContract]
        List<TransporterRegd> GetTrsportWiseVchleBooking(TransporterRegd objTrnsport);

        //-------Added by Subhashree Chinaray--------------------------
         [OperationContract]
        List<LocalTariff> GetVehicleTariffDetail(ManageVehicle objManageVehicle);
    }
}

