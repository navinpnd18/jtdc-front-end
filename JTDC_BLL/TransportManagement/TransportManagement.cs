using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_DAL;
using JTDC_Entity;
using JTDC_BLL.Fault;

namespace JTDC_BLL.TransportManagement
{
     [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
    public class TransportManagement : ITransportManagement
    {
        public string AddCategory(ManageVehicle objManageVehicle)
        {
             TransportDAL obj = new TransportDAL();
             return obj.AddCategory(objManageVehicle);   
        }
        public List<ManageVehicle> GetCategory(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetCategory(objManageVehicle);
        }
        public string AddSubCategory(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.AddSubCategory(objManageVehicle);
        }
        public List<ManageVehicle> GetSubCategory(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetSubCategory(objManageVehicle);
        }
        public string AddVehicleDetails(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.AddVehicleDetails(objManageVehicle);
        }
        public List<ManageVehicle> GetVehicleDetails(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetVehicleDetails(objManageVehicle);
        }
        public string AddTransportRegd(TransporterRegd objTransporterRegd)
        {
            TransportDAL obj = new TransportDAL();
            return obj.AddTransportRegd(objTransporterRegd);
        }
        public List<TransporterRegd> GetStateCity(TransporterRegd objTransporterRegd)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetStateCity(objTransporterRegd);
        }
        public List<TransporterRegd> GetAllTransporter(TransporterRegd objTransporterRegd)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetAllTransporter(objTransporterRegd);
        }
        public string AddVehicleTariff(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.AddVehicleTariff(objManageVehicle);
        }
        public List<ManageVehicle> GetVehicleTariff(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetVehicleTariff(objManageVehicle);
        }
        public string AddDocument(TransporterRegd objTransporterRegd)
        {
            TransportDAL obj = new TransportDAL();
            return obj.AddDocument(objTransporterRegd);
        }
        public List<TransporterRegd> GetTransporterDocument(TransporterRegd objTransporterRegd)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetTransporterDocument(objTransporterRegd);
        }
        public string ManageBus(ManageBus objManageBus)
        {
            TransportDAL obj = new TransportDAL();
            return obj.ManageBus(objManageBus);
        }
        public List<ManageBus> GetRoute(ManageBus objManageBus)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetRoute(objManageBus);
        }
        public List<ManageVehicle> ExploreVehicle(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.ExploreVehicle(objManageVehicle);
        }
        public string AddBookingDetails(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.AddBookingDetails(objManageVehicle);
        }
        public List<ManageVehicle> GetBookingDtls(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetBookingDtls(objManageVehicle);
        }

        public List<ManageBus> ViewBusBooking(ManageBus objManageBus)
        {
            TransportDAL obj = new TransportDAL();
            return obj.ViewBusBooking(objManageBus);
        }
        public string AddBusBooking(ManageBus objManageBus)
        {
            TransportDAL obj = new TransportDAL();
            return obj.AddBusBooking(objManageBus);
        }
        public List<ManageBus> GetCity(ManageBus objManageBus)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetCity(objManageBus);
        }
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        public List<TransporterRegd> GetTrsportWiseVchleBooking(TransporterRegd objTrnsport)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetTrsportWiseVchleBooking(objTrnsport);
        }

         //---------------------------Added by Subhashree Chinaray---------------------------------------------


        public List<LocalTariff> GetVehicleTariffDetail(ManageVehicle objManageVehicle)
        {
            TransportDAL obj = new TransportDAL();
            return obj.GetVehicleTariffDetail(objManageVehicle);
        }
    }
}
