using System;
using System.Collections.Generic;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;

namespace JTDC_DAL
{
    public class TransportDAL : ITransportDAL
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;
        #region Transporter
        /// <summary>
        /// Add/Edit/Delete Category
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public string AddCategory(ManageVehicle objManageVehicle)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objManageVehicle.Action,
                    "P_INTCATEGORY",objManageVehicle.CategoryId,
                    "P_VCHCATEGORYNM",objManageVehicle.CategoryName,
                    "P_VCHDESC",objManageVehicle.CategoryDesc,
                    "P_INTCREATEDBY", objManageVehicle.CreatedBy,
                    
                    
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_Category", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        /// <summary>
        /// Get all Category
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public List<ManageVehicle> GetCategory(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<ManageVehicle> list = new List<ManageVehicle>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_INTCATEGORY", objManageVehicle.CategoryId, "p_pageNo", objManageVehicle.PageNo, "p_pageSize", objManageVehicle.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_Category", arr);
                list = reader.DataReaderMapToList<ManageVehicle>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        /// <summary>
        /// Add/Edit/Delete SubCategory
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public string AddSubCategory(ManageVehicle objManageVehicle)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objManageVehicle.Action,
                    "P_INTSUBCATEGORY",objManageVehicle.SubCategoryId,
                    "P_INTCATEGORY",objManageVehicle.CategoryId,
                    "P_VCHSUBCATEGORYNM",objManageVehicle.SubCategoryName,
                    "P_VCHDESC",objManageVehicle.SubCategoryDesc,
                    "P_INTCREATEDBY", objManageVehicle.CreatedBy,
                    "P_intCityId",objManageVehicle.City,
                    "P_vchPhotoNm",objManageVehicle.Photo
                    
                    
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_SubCategory", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        /// <summary>
        /// Get all SubCategory
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public List<ManageVehicle> GetSubCategory(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<ManageVehicle> list = new List<ManageVehicle>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_INTCATEGORY", objManageVehicle.CategoryId, "P_INTSUBCATEGORY", 
                objManageVehicle.SubCategoryId, "p_pageNo", objManageVehicle.PageNo, "p_pageSize", objManageVehicle.PageSize,
            "P_intCityId",objManageVehicle.City};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_SubCategory", arr);
                list = reader.DataReaderMapToList<ManageVehicle>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        /// <summary>
        ///  Add/Edit/Delete Vehicle details
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public string AddVehicleDetails(ManageVehicle objManageVehicle)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objManageVehicle.Action,
                    "P_intVehicleDtlId",objManageVehicle.VehicleDtlId,
                    "P_intTransporterId",objManageVehicle.TransporterId,
                    "P_INTCATEGORY",objManageVehicle.CategoryId,
                    "P_intSubCategoryId",objManageVehicle.SubCategoryId,
                    "P_vchModel",objManageVehicle.ModelNo,
                    "P_intVehicleType",objManageVehicle.VehicleType,
                    "P_vchVehicleNo",objManageVehicle.VehicleNo,
                    "P_vchNoOfSeats",objManageVehicle.NoOfSeats,
                    "P_intFuleType",objManageVehicle.FuleType,
                    "P_vchPhoto",objManageVehicle.Photo,
                    "P_VCHDESC",objManageVehicle.DESC,
                    "P_INTCREATEDBY", objManageVehicle.CreatedBy,
                    
                    
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_VehicleDtails", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        /// <summary>
        /// Get Vehicle Details
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public List<ManageVehicle> GetVehicleDetails(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<ManageVehicle> list = new List<ManageVehicle>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_INTCATEGORY", objManageVehicle.CategoryId, "P_intSubCategoryId", objManageVehicle.SubCategoryId, "p_pageNo", objManageVehicle.PageNo, "p_pageSize", objManageVehicle.PageSize, "P_intVehicleDtlId", objManageVehicle.VehicleDtlId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleDtails", arr);
                list = reader.DataReaderMapToList<ManageVehicle>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        /// <summary>
        /// Add Transporter
        /// </summary>
        /// <param name="objTransporterRegd"></param>
        /// <returns></returns>
        public string AddTransportRegd(TransporterRegd objTransporterRegd)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objTransporterRegd.Action,
                    "P_intTransporterId",objTransporterRegd.TransporterId,
                    //"P_intCertificateId",objTransporterRegd.CertificateId,
                    "P_vchTransporterName",objTransporterRegd.TransporterName,
                    "P_vchAddress",objTransporterRegd.Address,
                    "P_vchContactPerson",objTransporterRegd.ContactPerson,
                    "P_vchMob",objTransporterRegd.Mobile,
                    "P_vchSTDPho",objTransporterRegd.STDPhone,
                    "P_vchPhone",objTransporterRegd.Phone,
                    "P_vchSTDF",objTransporterRegd.STDF,
                    "P_vchFax",objTransporterRegd.Fax,
                    "P_vchEmailId",objTransporterRegd.EmailId,
                    "P_vchAggrementNo",objTransporterRegd.AggrementNo,
                    "P_vchContractFrom",objTransporterRegd.ContractFrom,
                    "P_vchContractTo",objTransporterRegd.ContractTo,
                    "P_intState",objTransporterRegd.State,
                    "P_intCity",objTransporterRegd.City,
                    "P_intPin",objTransporterRegd.Pin,
                    "P_vchDescp",objTransporterRegd.Description,
                    "P_intOperationStatus",objTransporterRegd.OperationStatus,
                    "P_vchAccountNo",objTransporterRegd.AccountNo,
                    "P_intBankNm",objTransporterRegd.BankNm,
                    "P_vchBranchNm",objTransporterRegd.BranchNm,
                    "P_vchIFSC",objTransporterRegd.IFSC,
                    "P_INTCREATEDBY", objTransporterRegd.CreatedBy,
                    "P_intUserId", objTransporterRegd.User
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_TransporterRegd", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        /// <summary>
        /// Fill State,City,Bank,Transporter
        /// </summary>
        /// <param name="objTransporterRegd"></param>
        /// <returns></returns>
        public List<TransporterRegd> GetStateCity(TransporterRegd objTransporterRegd)
        {
            SqlDataReader reader;
            List<TransporterRegd> list = new List<TransporterRegd>();

            object[] arr = new object[] { "P_CHRACTION", objTransporterRegd.Action, "P_intState", objTransporterRegd.State };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_TransporterRegd", arr);
                list = reader.DataReaderMapToList<TransporterRegd>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        /// <summary>
        /// Get All Trasporter
        /// </summary>
        /// <param name="objTransporterRegd"></param>
        /// <returns></returns>
        public List<TransporterRegd> GetAllTransporter(TransporterRegd objTransporterRegd)
        {
            SqlDataReader reader;
            List<TransporterRegd> list = new List<TransporterRegd>();

            object[] arr = new object[] { "P_CHRACTION", objTransporterRegd.Action, "P_intTransporterId", objTransporterRegd.TransporterId, "P_vchContractFrom", objTransporterRegd.ContractFrom, "P_vchContractTo", objTransporterRegd.ContractTo, "P_intUserId", objTransporterRegd.User, "p_pageNo", objTransporterRegd.PageNo, "p_pageSize", objTransporterRegd.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_TransporterRegd", arr);
                list = reader.DataReaderMapToList<TransporterRegd>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        /// <summary>
        /// Add VehicleTariff
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public string AddVehicleTariff(ManageVehicle objManageVehicle)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objManageVehicle.Action,
                    "P_intLocalTarifId",objManageVehicle.LocalTarifId,
                    "P_intTLocalTarifId",objManageVehicle.TLocalTarifId,
                    "P_intCategoryId",objManageVehicle.CategoryId,
                    "P_intVehicleType",objManageVehicle.VehicleType,
                    "P_vchExtraKMAmt",objManageVehicle.ExtraKMAmt,
                    "P_vchExtraHRAmt",objManageVehicle.ExtraHRAmt,
                    "P_vchRateAmt",objManageVehicle.RateAmt,
                    "P_vchNeightHalt",objManageVehicle.NeightHalt,
                    "P_vchDescp",objManageVehicle.DESC,
                    "P_INTCREATEDBY", objManageVehicle.CreatedBy,
                    "P_vchRules", objManageVehicle.RulesRegulation,
                    "P_XMlTariff",objManageVehicle.XMLTariff == null? "" : objManageVehicle.XMLTariff.SerializeToXMLString()
                    
                    
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_VehicleTariff", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        /// <summary>
        /// Get Vehicle Tariff
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public List<ManageVehicle> GetVehicleTariff(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<ManageVehicle> list = new List<ManageVehicle>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_intCategoryId", objManageVehicle.CategoryId, "P_intLocalTarifId", objManageVehicle.LocalTarifId, "p_pageNo", objManageVehicle.PageNo, "p_pageSize", objManageVehicle.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleTariff", arr);
                list = reader.DataReaderMapToList<ManageVehicle>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        public List<LocalTariff> GetVehicleTariffDetail(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<LocalTariff> list = new List<LocalTariff>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_intCategoryId", objManageVehicle.CategoryId, "P_intLocalTarifId", objManageVehicle.LocalTarifId, "p_pageNo", objManageVehicle.PageNo, "p_pageSize", objManageVehicle.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleTariff", arr);
                list = reader.DataReaderMapToList<LocalTariff>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        public List<LocalTariff> GetLocalTariff(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<LocalTariff> list = new List<LocalTariff>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_intCategoryId", objManageVehicle.CategoryId, "P_intLocalTarifId", objManageVehicle.LocalTarifId, "p_pageNo", objManageVehicle.PageNo, "p_pageSize", objManageVehicle.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleTariff", arr);
                list = reader.DataReaderMapToList<LocalTariff>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        public List<OutStationTariff> GetOutStationTariff(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<OutStationTariff> list = new List<OutStationTariff>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_intCategoryId", objManageVehicle.CategoryId, "P_intLocalTarifId", objManageVehicle.LocalTarifId, "p_pageNo", objManageVehicle.PageNo, "p_pageSize", objManageVehicle.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleTariff", arr);
                list = reader.DataReaderMapToList<OutStationTariff>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }



        /// <summary>
        /// Upload Document
        /// </summary>
        /// <param name="objTransporterRegd"></param>
        /// <returns></returns>
        public string AddDocument(TransporterRegd objTransporterRegd)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objTransporterRegd.Action,
                    "P_intDoctId",objTransporterRegd.DocId,
                    "P_intTransportId",objTransporterRegd.TransporterId,
                    "P_intDocumentType",objTransporterRegd.DocumentType,
                    "P_vchDocumentType",objTransporterRegd.DocumentTypeNm,
                    "P_vchDocumentNo",objTransporterRegd.DocNo,
                    "P_vchDescription",objTransporterRegd.Description,
                    "P_vchDocNm",objTransporterRegd.vchFileNm,
                    "P_INTCREATEDBY", objTransporterRegd.CreatedBy   
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_DOCUMENT", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        /// <summary>
        /// Get Transporter Document
        /// </summary>
        /// <param name="objTransporterRegd"></param>
        /// <returns></returns>
        public List<TransporterRegd> GetTransporterDocument(TransporterRegd objTransporterRegd)
        {
            SqlDataReader reader;
            List<TransporterRegd> list = new List<TransporterRegd>();

            object[] arr = new object[] { "P_CHRACTION", objTransporterRegd.Action, "P_intTransportId", objTransporterRegd.TransporterId, "P_intDoctId", objTransporterRegd.DocId, "P_PAGENO", objTransporterRegd.PageNo, "P_PAGESIZE", objTransporterRegd.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_DOCUMENT", arr);
                list = reader.DataReaderMapToList<TransporterRegd>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        /// <summary>
        /// Manage Bus
        /// </summary>
        /// <param name="objManageBus"></param>
        /// <returns></returns>
        public string ManageBus(ManageBus objManageBus)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objManageBus.Action,
                    "P_intRouteNameId",objManageBus.RouteNameId,
                    "P_vchRouteName",objManageBus.RouteName,
                    "P_vchRouteFrom",objManageBus.RouteFrom,
                    "P_vchRouteTo",objManageBus.RouteTo,
                    "P_vchDistance",objManageBus.Distance,
                    "P_vchFromLat",objManageBus.FromLat,
                    "P_vchFromLong",objManageBus.FromLong,
                    "P_vchToLat",objManageBus.ToLat,
                    "P_vchToLong",objManageBus.ToLong,
                    "P_vchDescp", objManageBus.Descp,
                    "P_intBusDtailsId", objManageBus.BusDtailsId,
                    "P_vchBusName", objManageBus.BusName,
                    "P_vchBusNo", objManageBus.BusNo,
                    "P_vchContactPerson", objManageBus.ContactPerson,
                    "P_vchMobileNo", objManageBus.MobileNo,
                    "P_vchAddress", objManageBus.Address,
                    "P_intBusCategory", objManageBus.BusCategory,
                    "P_vchBusCategoryName", objManageBus.BusCategoryName,
                    "P_intNoOfSeats", objManageBus.NoOfSeats,
                    "P_vchPricePerKM", objManageBus.PricePerKM,
                    "P_vchBlockSeats", objManageBus.BlockSeats,
                    "P_intRouteMapId", objManageBus.RouteMapId,
                    "P_intBusNo", objManageBus.BusNumber,
                    "P_vchStartDeparture", objManageBus.StartDeparture,
                    "P_vchEndingArival", objManageBus.EndingArival,
                    "P_vchRouteMapName", objManageBus.RouteMapName,
                    "P_vchSource", objManageBus.Source,
                    "P_vchDestination", objManageBus.Destination,
                    "P_INTCREATEDBY", objManageBus.CreatedBy,
                    "P_XMlBus",objManageBus.XMLBus == null? "" : objManageBus.XMLBus.SerializeToXMLString(),
                    "P_XMlRouteMap",objManageBus.XMLRouteMap == null? "" : objManageBus.XMLRouteMap.SerializeToXMLString(),
                    "P_intBusDtailsId",objManageBus.BusDtailsId,
                    "P_vchDate",objManageBus.ReleaseDate,
                    "P_intStreamStatus",objManageBus.StreamStatus,
                    "P_intBackseat",objManageBus.BackSeat,
                    "P_intSeatArregment",objManageBus.SeatArrengment

                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_ManageBus", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        /// <summary>
        /// Get 
        /// </summary>
        /// <param name="objTransporterRegd"></param>
        /// <returns></returns>
        public List<ManageBus> GetRoute(ManageBus objManageBus)
        {
            SqlDataReader reader;
            List<ManageBus> list = new List<ManageBus>();

            object[] arr = new object[] { "P_CHRACTION", objManageBus.Action, "P_intRouteNameId", objManageBus.RouteNameId, 
                "P_intBusDtailsId", objManageBus.BusDtailsId, "P_intRouteMapId",objManageBus.RouteMapId,"P_intStreamStatus",objManageBus.StreamStatus, 
                "p_pageNo", objManageBus.PageNo, "p_pageSize", objManageBus.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_ManageBus", arr);
                list = reader.DataReaderMapToList<ManageBus>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        /// <summary>
        /// Explore Vehicle
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        #endregion

        #region vehicle Booking

        public List<ManageVehicle> ExploreVehicle(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<ManageVehicle> list = new List<ManageVehicle>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_intTransporterId", objManageVehicle.TransporterId,"P_intVehicleTariffType",objManageVehicle.VehicleTariffType,"P_vchEstimatedTime",objManageVehicle.EstimatedTime,"P_vchDistance",objManageVehicle.Distance, 
                "P_intCity", objManageVehicle.City, "P_intCategoryId",objManageVehicle.CategoryId,"P_intSubCategoryId",objManageVehicle.SubCategoryId,"P_PickupDate",objManageVehicle.PickUpDate, 
                "p_pageNo", objManageVehicle.PageNo, "p_pageSize", objManageVehicle.PageSize,"P_vchFrom",objManageVehicle.LocationFrom,"P_vchTo",objManageVehicle.LocationTo,"P_vchTicketno", objManageVehicle.TicketNo,"P_vchRefrenceCode",objManageVehicle.TransactionNo,
                "P_intUserType",objManageVehicle.UserTypeId,"P_intBookingId",objManageVehicle.BookingId,"P_intUserId",objManageVehicle.intUserId,"P_intDriverId",objManageVehicle.intDriverId};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleBooking", arr);
                list = reader.DataReaderMapToList<ManageVehicle>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        /// <summary>
        /// Add Booking Details of vehicle
        /// </summary>
        /// <param name="objManageVehicle"></param>
        /// <returns></returns>
        public string AddBookingDetails(ManageVehicle objManageVehicle)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objManageVehicle.Action,
                    "P_intTransporterId",objManageVehicle.TransporterId,
                    "P_intCategoryId",objManageVehicle.CategoryId,
                    "P_intSubCategoryId",objManageVehicle.SubCategoryId,
                    "P_intVehicleDtlId",objManageVehicle.VehicleDtlId,
                    "P_intCityId",objManageVehicle.City,
                    "P_PickupDate",objManageVehicle.PickUpDate,
                    "P_INTCREATEDBY",objManageVehicle.CreatedBy,
                    "P_intVehicleTariffType",objManageVehicle.VehicleTariffType,
                    "P_intNoOfPerson",objManageVehicle.NoOfPerson,
                    "P_vchLocationFrom",objManageVehicle.LocationFrom,
                    "P_vchLocationTo",objManageVehicle.LocationTo,
                    "P_vchEstimatedTime",objManageVehicle.EstimatedTime,
                    "P_vchDistance",objManageVehicle.Distance,
                    "P_vchCost",objManageVehicle.Cost,
                    "P_vchPickUpTime",objManageVehicle.PickUpTime,
                    "P_vchVisitorName",objManageVehicle.VisitorName,
                    "P_vchVisitorMobile",objManageVehicle.VisitorMobile,
                    "P_vchEmail",objManageVehicle.VisitorEmail,
                    "P_vchAddress",objManageVehicle.Address,
                    "P_vchBookingRemarks",objManageVehicle.BookingRemarks,
                    "P_intBookingId",objManageVehicle.BookingId,
                    "P_vchTotBillAmt",objManageVehicle.Amount,
                    "P_vchPayAmt",objManageVehicle.PayAmt,
                    "P_vchRemarks",objManageVehicle.PayRemarks,
                    "P_vchBillDate",objManageVehicle.BillDate,
                    "P_vchActualPickUpTime",objManageVehicle.ActualPickUpTime,
                    "P_vchActualPickUpFrom",objManageVehicle.ActualPickUpFrom,
                    "P_vchActualPickUpTo",objManageVehicle.ActualPickUpTo,
                    "P_vchInitialMeter",objManageVehicle.InitialMeter,
                    "P_vchFinalMeter",objManageVehicle.FinalMeter,
                    "P_vchActualKM",objManageVehicle.ActualKM,
                    "P_vchActualDuration",objManageVehicle.ActualDuration,
                    "P_vchTotBillGAmt",objManageVehicle.TotAmount,
                    "P_vchDiscount",objManageVehicle.Discounts,
                    "P_vchDiscountAmt",objManageVehicle.DiscountAmt,
                    "P_vchAfterDiscountAmt",objManageVehicle.AfterDiscountAmt,
                    "P_vchServiceTaxAmt",objManageVehicle.ServiceTax,
                    "P_vchTotPayblAmt",objManageVehicle.AfterServiceTaxAmt,
                    "P_vchTotPaidAmt",objManageVehicle.TotPaidAmt,
                    "P_vchBalanceDue",objManageVehicle.BalanceDue,

                    "P_vchVisitorBank",objManageVehicle.VisitorBankNm,
                    "P_intBankId",objManageVehicle.BankId,
                    "P_vchBranchName",objManageVehicle.BranchName,
                    "P_vchIFSCCode",objManageVehicle.IFSCCode,
                    "P_vchAccountNo",objManageVehicle.AccountNo,
                    "P_vchBankRemarks",objManageVehicle.BankRemarks,
                    "P_vchBookingTypeId",objManageVehicle.BookingTypeId,
                    "P_intUserType",objManageVehicle.UserTypeId,
                    "P_intModeOfPayment",objManageVehicle.ModeOfPayment,
                    "P_vchIssueDate",objManageVehicle.IssueDate,
                    "P_vchCheckDDNo",objManageVehicle.CheckDDNo,
                    "P_intNightHalt",objManageVehicle.CheckNeightHalt,
                    "P_vchNightOthers",objManageVehicle.NeightOther,
                    "P_xmlApproveDetails",objManageVehicle.XMLTariff == null? "" : objManageVehicle.XMLTariff.SerializeToXMLString(),
                    "P_intTrDurationType",objManageVehicle.intTrDurationType,
                    "P_vchDriverName",objManageVehicle.vchDriverName,
                    "P_vchMob",objManageVehicle.vchMob,
                    "P_vchVehicleNo",objManageVehicle.vchVehicleNo,
                    "P_intDriverId",objManageVehicle.intDriverId
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_VehicleBooking", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        public List<ManageVehicle> GetBookingDtls(ManageVehicle objManageVehicle)
        {
            SqlDataReader reader;
            List<ManageVehicle> list = new List<ManageVehicle>();

            object[] arr = new object[] { "P_CHRACTION", objManageVehicle.Action, "P_vchTicketno", objManageVehicle.TicketNo, "P_intCategoryId", objManageVehicle.CategoryId, "P_intBookingId", objManageVehicle.BookingId, "P_intTBookingId", objManageVehicle.TBookingId,
            "P_vchActualKM",objManageVehicle.ActualKM,"P_vchActualDuration",objManageVehicle.ActualDuration,"P_intVehicleTariffType",objManageVehicle.VehicleTariffType,"P_vchDiscount",objManageVehicle.Discounts,
            "P_INTCREATEDBY",objManageVehicle.CreatedBy,"P_vchBookingTypeId",objManageVehicle.BookingTypeId,"P_intUserType",objManageVehicle.UserTypeId,"P_PickupDate",objManageVehicle.PickUpDate,
            "P_intSubCategoryId",objManageVehicle.SubCategoryId,"P_vchAfterDiscountAmt",objManageVehicle.AfterDiscountAmt,"P_vchTotPaidAmt",objManageVehicle.TotPaidAmt,"P_PAGENO",objManageVehicle.PageNo,"P_PAGESIZE",objManageVehicle.PageSize};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleBooking", arr);
                list = reader.DataReaderMapToList<ManageVehicle>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        #endregion

        #region Mobile Appication
        public List<MobileVehicleBooking> GetVehicleMob(MobileVehicleBooking objVehicleMob)
        {
            SqlDataReader reader;
            List<MobileVehicleBooking> list = new List<MobileVehicleBooking>();

            object[] arr = new object[] { "P_CHRACTION", objVehicleMob.Action, "P_intCity", objVehicleMob.City, "P_intCategoryId", objVehicleMob.CategoryId, "P_intSubCategoryId", objVehicleMob.SubCategoryId }; 
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleBooking", arr);
                list = reader.DataReaderMapToList<MobileVehicleBooking>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        public List<MobileVehicleBooking> GetCategoryCityMob(MobileVehicleBooking objVehicleMob)
        {
            SqlDataReader reader;
            List<MobileVehicleBooking> list = new List<MobileVehicleBooking>();

            object[] arr = new object[] { "P_CHRACTION", objVehicleMob.Action, "P_Type", objVehicleMob.LoadType };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_Category", arr);
                list = reader.DataReaderMapToList<MobileVehicleBooking>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        public List<MobileVehicleBooking> GetTariffMob(MobileVehicleBooking objVehicleMob)
        {
            SqlDataReader reader;
            List<MobileVehicleBooking> list = new List<MobileVehicleBooking>();

            object[] arr = new object[] { "P_CHRACTION", objVehicleMob.Action, "P_intCategoryId", objVehicleMob.CategoryId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleTariff", arr);
                list = reader.DataReaderMapToList<MobileVehicleBooking>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        public List<MobileVehicleBooking> GetHistoryMob(MobileVehicleBooking objVehicleMob)
        {
            SqlDataReader reader;
            List<MobileVehicleBooking> list = new List<MobileVehicleBooking>();

            object[] arr = new object[] { "P_CHRACTION", objVehicleMob.Action, "p_pageNo", objVehicleMob.PageNo, "p_pageSize", objVehicleMob.PageSize, "P_vchFrom", objVehicleMob.FromDate, "P_vchTo", objVehicleMob.ToDate, "P_intUserType", objVehicleMob.UserId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_VehicleBooking", arr);
                list = reader.DataReaderMapToList<MobileVehicleBooking>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        #endregion

        #region Bus Booking
        public List<ManageBus> ViewBusBooking(ManageBus objManageBus)
        {
            SqlDataReader reader;
            List<ManageBus> list = new List<ManageBus>();

            object[] arr = new object[] { "P_CHRACTION", objManageBus.Action,"P_PAGENO", objManageBus.PageNo, "P_PAGESIZE",objManageBus.PageSize,
                "P_vchRouteFrom",objManageBus.RouteFrom,"P_vchRouteTo",objManageBus.RouteTo,"P_intRouteMapId",objManageBus.RouteMapId,"P_vchBookingDate",objManageBus.BookingDate,
                "P_vchBookingRefNo",objManageBus.BookingRefNo,"P_intbookingid",objManageBus.BookingId,"P_vchTicketNo",objManageBus.TicketNo,"P_intUserType",objManageBus.UserType,
                "P_vchFrom",objManageBus.From,"P_vchTo",objManageBus.To,"P_intStreamStatus",objManageBus.StreamStatus,"P_intBusDtailsId",objManageBus.BusDtailsId ,
                "P_intRouteNameId" ,objManageBus.RouteNameId
                };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_BookingBus", arr);
                list = reader.DataReaderMapToList<ManageBus>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        public List<ManageBus> GetCity(ManageBus objManageBus)
        {
            SqlDataReader reader;
            List<ManageBus> list = new List<ManageBus>();

            object[] arr = new object[] { "P_CHRACTION", objManageBus.Action };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TM_BookingBus", arr);
                list = reader.DataReaderMapToList<ManageBus>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }

        public string AddBusBooking(ManageBus objManageBus)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objManageBus.Action,
                    "P_intbookingid",objManageBus.BookingId,
                    "P_intRouteNameId",objManageBus.RouteNameId,
                    "P_intRouteMapId",objManageBus.RouteMapId,
                    "P_intBusDtailsId",objManageBus.BusDtailsId,
                    "P_vchBookingDate",objManageBus.BookingDate,  
                    "P_vchRouteFrom",objManageBus.RouteFrom,
                    "P_vchRouteTo",objManageBus.RouteTo,
                    "P_vchBusName",objManageBus.BusName,
                    "P_vchDepartTime",objManageBus.StartDeparture,
                    "P_vchArriveTime",objManageBus.EndingArival,
                    "P_vchDuration",objManageBus.TimeDuration,
                    "P_intSeatAvaible",objManageBus.SeatAvaible,
                    "P_vchTotFare",objManageBus.BusFare,
                    "P_vchCustomerName",objManageBus.CustomerName,
                    "P_vchCustomerMob",objManageBus.CustomerMob,
                    "P_vchCustomerAddress",objManageBus.CustomerAddress,
                    "P_vchCustomerMailId",objManageBus.CustomerMailId,
                    "P_INTCREATEDBY",objManageBus.CreatedBy,
                    "P_intUserType",objManageBus.UserType,
                    "P_bookedSeat",objManageBus.bookedSeat,
                    "P_vchTotBillAmt",objManageBus.BusFare,
                    "P_vchDiscountPercnt",objManageBus.DiscountValue,
                    "P_vchDiscountAmt",objManageBus.Discount,
                    "P_vchAfterDiscountAmt",objManageBus.AfterDiscountAmt,
                    "P_vchServiceTaxAmt",objManageBus.ServiceTax,
                    "P_vchTotPayblAmt",objManageBus.AfterServiceTaxAmt,
                    "P_intStreamStatus",objManageBus.StreamStatus,
                    "P_XMlSeat",objManageBus.XMlSeat == null? "" : objManageBus.XMlSeat.SerializeToXMLString(),
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TM_BookingBus", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        public List<TransporterRegd> GetTrsportWiseVchleBooking(TransporterRegd objTrnsport)
        {
            SqlDataReader reader;
            List<TransporterRegd> list = new List<TransporterRegd>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objTrnsport.Action,
                                            "P_int_FrstCondition",objTrnsport.User,
                                            "P_int_ScndCondition",objTrnsport.EntityId,
                                            "P_int_ThrdCondition",objTrnsport.TransporterId,
                                            "P_PageNo",objTrnsport.PageNo,
                                            "P_RecordsPerPage",objTrnsport.PageSize
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_DASHBOARD_REPORT", arr);
                list = reader.DataReaderMapToList<TransporterRegd>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        #endregion

    }
     
}
