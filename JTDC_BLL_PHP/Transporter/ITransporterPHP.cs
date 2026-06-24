using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;

namespace JTDC_PHP.Transporter
{
    [ServiceContract]
    interface ITransporterPHP
    {
        [OperationContract]
        List<ManageVehicle> ExploreVehicle(ManageVehicle objManageVehicle);
        [OperationContract]
        string AddBookingDetails(ManageVehicle objManageVehicle);
        [OperationContract]
        List<TransporterRegd> GetStateCity(TransporterRegd objTransporterRegd);
        [OperationContract]
        List<ManageVehicle> GetCategory(ManageVehicle objManageVehicle);
        [OperationContract]
        List<ManageVehicle> GetSubCategory(ManageVehicle objManageVehicle);

        [OperationContract]
        List<ManageBus> ViewBusBooking(ManageBus objManageBus);
        [OperationContract]
        List<ManageBus> GetCity(ManageBus objManageBus);
        [OperationContract]
        List<ManageBus> GetRoute(ManageBus objManageBus);
        [OperationContract]
        string AddBusBooking(ManageBus objManageBus);
        [OperationContract]
        ManageVehicle GetTariff();
    }
}
