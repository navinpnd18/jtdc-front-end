using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_DAL;
using JTDC_Entity;
using JTDC_BLL.Fault;
using System.IO;
using JTDC_PHP.CustomClass;
using System.Web;

//using System.Collections.Specialized;
//using System.Configuration;
//using System.Net;

namespace JTDC_PHP.Transporter
{
    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
    public class TransporterPHP : ITransporterPHP
    {
        TransportDAL objdal = new TransportDAL();
        string msg;
        JTDC_DAL.CommonDAL objcommdal = new JTDC_DAL.CommonDAL();
        public List<ManageVehicle> ExploreVehicle(ManageVehicle objManageVehicle)
        {
            return objdal.ExploreVehicle(objManageVehicle);
        }
        public string AddBookingDetails(ManageVehicle objManageVehicle)
        {
            string rval = objdal.AddBookingDetails(objManageVehicle);
            string[] rtnVal = new string[5];
            rtnVal = rval.Split('/');
            if (rtnVal[0] == "1")
            {
                msg = rval;
            }
            else if (rtnVal[0] == "59")
            {
                msg = "59" + "/" + "Transaction error occured.";

            }
            return msg;
        }
        public List<TransporterRegd> GetStateCity(TransporterRegd objTransporterRegd)
        {
            return objdal.GetStateCity(objTransporterRegd);
        }
        public List<ManageVehicle> GetCategory(ManageVehicle objManageVehicle)
        {
            return objdal.GetCategory(objManageVehicle);
        }
        public List<ManageVehicle> GetSubCategory(ManageVehicle objManageVehicle)
        {
            return objdal.GetSubCategory(objManageVehicle);
        }


        public List<ManageBus> ViewBusBooking(ManageBus objManageBus)
        {
            return objdal.ViewBusBooking(objManageBus);
        }
        public List<ManageBus> GetCity(ManageBus objManageBus)
        {
            return objdal.GetCity(objManageBus);
        }
        public List<ManageBus> GetRoute(ManageBus objManageBus)
        {
            return objdal.GetRoute(objManageBus);
        }
        public string AddBusBooking(ManageBus objManageBus)
        {
            return objdal.AddBusBooking(objManageBus);
        }

        //Added Subhashree Chinaray 
        //Tariff Service for Website
        public ManageVehicle GetTariff()
        {
            List<LocalTariff> listLocal = new List<LocalTariff>();
            List<OutStationTariff> listOut = new List<OutStationTariff>();
            ManageVehicle objVehicle = new ManageVehicle();
            objVehicle.Action = "LT";
            listLocal = objdal.GetLocalTariff(objVehicle);

            objVehicle.Action = "OT";
            listOut = objdal.GetOutStationTariff(objVehicle);

            objVehicle.listLTariff = listLocal;
            objVehicle.listOTariff = listOut;

            return objVehicle;


        }
    }
}
