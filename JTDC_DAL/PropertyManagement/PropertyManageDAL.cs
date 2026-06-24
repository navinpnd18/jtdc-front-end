using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;
using System.Data;

namespace JTDC_DAL
{
    public class PropertyManageDAL : IPropertyManageDAL
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public List<ManageProperty> ViewPropertyManage(ManageProperty objProperty)
        {
            SqlDataReader reader;
            List<ManageProperty> list = new List<ManageProperty>();

            object[] arr = new object[] { "P_CHRACTION", objProperty.Action, 
                                          "P_INTPROPERTYID", objProperty.PropertyID, 
                                          "p_INTPROPERTYTYPEID", objProperty.PropertyTypeID, 
                                          "P_INTSTATEID", objProperty.StateID,
                                          "P_INTLOCATIONID",objProperty.LocationID,
                                          "P_INTDEFAULTID",objProperty.DefaultID,
                                          "P_VCHFDATE",objProperty.FromDate,
                                          "P_VCHTDATE",objProperty.ToDate,
                                          "P_INTUSERID",objProperty.CreatedBy,
                                          "P_PAGENO",objProperty.PageNo,
                                          "P_PAGESIZE",objProperty.PageSize,
                                          "P_intRoomTypeId",objProperty.RoomConfigID
                                          
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_MANAGE_VIEW", arr);
                list = reader.DataReaderMapToList<ManageProperty>(MappingDirection.Auto);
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

        public string AddPropertyDetails(ManageProperty objProperty)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objProperty.Action,
                    "P_intPropertyId",objProperty.PropertyID,
                    "P_vchPropertyIDS",objProperty.PropertyIDs,
                    "P_vchUnitName",objProperty.UnitName,
                    "P_intPropertyTypeId",objProperty.PropertyTypeID,
                    "P_vchPropertyTypeName",objProperty.PropertyTypeName,
                    "P_vchContactPerson",objProperty.ContactPerson,
                    "P_vchMobileNo",objProperty.MobileNo,
                    "P_vchLandLineSTDCode",objProperty.LandlineSTDCode,
                    "P_vchLandLineNo",objProperty.LandLineNo,
                    "P_vchFaxSTDCode",objProperty.FAXSTDCode,
                    "P_vchFAXNo",objProperty.FAXNo,
                    "P_vchEmailID",objProperty.EmailID,
                    "P_vchAddress",objProperty.Address,
                    "P_intStateID",objProperty.StateID,
                    "P_vchState",objProperty.State,
                    "P_intCityID", objProperty.CityID,
                    "P_vchCity", objProperty.City ,
                    "P_intDistrictID",objProperty.DistrictID,
                    "P_intLocationID",objProperty.LocationID,
                    "P_vchPIN", objProperty.PIN ,
                    "P_vchRegistrationNo", objProperty.RegistrationNo ,
                    "P_vchRegistartionFile", objProperty.RegistrationNoFile,
                    "P_vchPANNo",objProperty.PANNo,
                    "P_vchPANFile",objProperty.PANNoFile,
                    "P_vchServiceTaxNo", objProperty.ServiceTAXNo,
                    "P_vchServiceTaxFile", objProperty.ServiceTAXNoFile,
                    "P_vchLabourLicenseNo",objProperty.LabourLicenseNo,
                    "P_vchLabourLicenseFile",objProperty.LabourLicenseNoFile,
                    "P_vchPropertyInfoDetails",objProperty.PropertyDetails,
                    "P_vchSnippet",objProperty.Snippet,
                    "P_vchLatitude",objProperty.Latitude,
                    "P_vchLongitude",objProperty.Longitude,
                    "P_intCheckInType",objProperty.CheckInType,
                    "P_intCheckInTime",objProperty.CheckInTime,
                    "P_vchChkInTime",objProperty.CheckedInTime,
                    "P_vchChkOutTime",objProperty.CheckedOutTime,
                    "P_XmlFile",objProperty.XML,
                    "P_INTCREATEDBY",objProperty.CreatedBy,
                    "P_intShowInWeb",objProperty.ShowinWeb,
                    "P_intBookingAvailable",objProperty.BookingAvailable,
                    "P_intBookingURL",objProperty.BookingURL,
                    "P_vchBookingURL",objProperty.URL,
                    "P_vchPropertyAbbreviation",objProperty.Abbreviation
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PROPERTY_MANAGE_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<FacilityMaster> ViewFacilityMaster(FacilityMaster objFacility)
        {
            SqlDataReader reader;
            List<FacilityMaster> list = new List<FacilityMaster>();

            object[] arr = new object[] { "P_CHRACTION", objFacility.Action, 
                                          "P_INTFACILITYID",objFacility.FacilityID,
                                          "P_INTHOTELID", objFacility.HotelID, 
                                          "P_PAGENO",objFacility.PageNo,
                                          "P_PAGESIZE",objFacility.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_HOTEL_FACILITY_VIEW", arr);
                list = reader.DataReaderMapToList<FacilityMaster>(MappingDirection.Auto);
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

        public string AddFacilityMaster(FacilityMaster objFacility)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objFacility.Action,
                    "P_INTFACILITYID",objFacility.FacilityID,
                    "P_VCHFACILITYIDs",objFacility.FacilityIDs,
                    "P_INTHOTELID",objFacility.HotelID,
                    "P_VCHHOTELNAME",objFacility.HotelName,
                    "P_VCHFACILITYTITLE",objFacility.FacilityTitle,
                    "P_VCHFACILITYDESC",objFacility.FacilityDescription,
                    "P_XML",objFacility.XML,
                    "P_INTCREATEDBY",objFacility.CreatedBy
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PROPERTY_HOTEL_FACILITY_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<DhabaFoodItemTag> ViewDhabaFoodItem(DhabaFoodItemTag objFacility)
        {
            SqlDataReader reader;
            List<DhabaFoodItemTag> list = new List<DhabaFoodItemTag>();

            object[] arr = new object[] { "P_CHRACTION", objFacility.Action, 
                                          "P_INTHOTELID", objFacility.DhabaID
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_DHABA_FOODITEM_VIEW", arr);
                list = reader.DataReaderMapToList<DhabaFoodItemTag>(MappingDirection.Auto);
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
        public string AddDhabaFoodItem(DhabaFoodItemTag objFacility)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objFacility.Action,
                    "P_INTHOTELID",objFacility.DhabaID,
                    "P_XML",objFacility.XML,
                    "P_INTCREATEDBY",objFacility.CreatedBy
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PROPERTY_DHABA_FOODITEM_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public string ManagePropertyDocument(UploadDocument objDocument)
        {
            try
            {
                object[] objArray = new object[] {
                    "P_CHRACTION", objDocument.Action,
                    "P_intPropertyPhotoID",objDocument.HotelDocumentID,
                    "P_vchPropertyPhotoIDs",objDocument.HotelDocumentIDs,
                    "P_intDefault",objDocument.DefaultID,
                    "P_intUnitTypeID",objDocument.UnitTypeID,
                    "P_intPropertyId",objDocument.PropertyID,
                    "P_intRoomTypeId",objDocument.RoomTypeID,
                    "P_intPhotoTypeID",objDocument.TypeID,
                    "P_intDocumentType",objDocument.DocumentTypeID,
                    "P_vchDocumentType",objDocument.DocumentType,
                    "P_vchPhoto",objDocument.DocumentName,
                    "P_vchDescription",objDocument.Description,
                    "P_INTCREATEDBY",objDocument.CreatedBy,
                    "P_intPropertyTypeId",objDocument.PropertyTypeID,
                     "P_IsSelfVideo",objDocument.IsSelf,
                     "P_URL",objDocument.URL
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PROPERTY_DOCUMENT_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<UploadDocument> ViewPropertyDocument(UploadDocument objProperty)
        {
            SqlDataReader reader;
            List<UploadDocument> list = new List<UploadDocument>();

            object[] arr = new object[] { "P_CHRACTION", objProperty.Action, 
                                          "P_INTDETAILID",objProperty.HotelDocumentID,
                                          "P_INTPROPERTYID", objProperty.PropertyID, 
                                          "p_INTTYPEID", objProperty.TypeID, 
                                          "P_PAGENO",objProperty.PageNo,
                                          "P_PAGESIZE",objProperty.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_DOCUMENT_View", arr);
                list = reader.DataReaderMapToList<UploadDocument>(MappingDirection.Auto);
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

        public List<HotelRoomConfig> ViewHotelRoomConfig(HotelRoomConfig objHotelRoomConfig)
        {
            SqlDataReader reader;
            List<HotelRoomConfig> list = new List<HotelRoomConfig>();

            object[] arr = new object[] { "P_CHRACTION", objHotelRoomConfig.Action, 
                                          "P_INTPROPERTYID",objHotelRoomConfig.PropertyID,
                                          "P_INTROOMCONFIGID", objHotelRoomConfig.HotelRoomConfigID, 
                                          "P_PAGENO",objHotelRoomConfig.PageNo,
                                          "P_PAGESIZE",objHotelRoomConfig.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_HOTEL_ROOM_CONFIG_VIEW", arr);
                list = reader.DataReaderMapToList<HotelRoomConfig>(MappingDirection.Auto);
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
        public string AddRoomConfig(HotelRoomConfig objRoomConfig)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objRoomConfig.Action,
                    "P_INTROOMCONFIGID",objRoomConfig.HotelRoomConfigID,
                    "P_vchROOMCONFIGIDs",objRoomConfig.HotelRoomConfigIDs,
                    "P_INTHOTELID",objRoomConfig.PropertyID,
                    "P_vchRoomType",objRoomConfig.RoomType,
                    "P_vchDescription",objRoomConfig.Description,
                    "P_intNoOfPersonAllowed",objRoomConfig.NoOfPersonAllowed,
                    "P_intExtraBedAvailable",objRoomConfig.ExtraBedAvailable,
                    "P_XML",objRoomConfig.XML,
                    "P_INTCREATEDBY",objRoomConfig.CreatedBy
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PROPERTY_HOTEL_ROOM_CONFIG_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<HotelTariffConfig> ViewHotelTariffConfig(HotelTariffConfig objHotelTariffConfig)
        {
            SqlDataReader reader;
            List<HotelTariffConfig> list = new List<HotelTariffConfig>();

            object[] arr = new object[] { "P_CHRACTION", objHotelTariffConfig.Action, 
                                          "P_INTTARIFFCONFIGID", objHotelTariffConfig.HotelTariffConfigID, 
                                          "P_INTPROPERTYID",objHotelTariffConfig.PropertyID,
                                          "P_INTROOMCONFIGID",objHotelTariffConfig.HotelRoomConfigID,
                                          "P_PAGENO",objHotelTariffConfig.PageNo,
                                          "P_PAGESIZE",objHotelTariffConfig.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_HOTEL_TARIFF_CONFIG_VIEW", arr);
                list = reader.DataReaderMapToList<HotelTariffConfig>(MappingDirection.Auto);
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
        public string AddTariffConfig(HotelTariffConfig objTariffConfig)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objTariffConfig.Action,
                    "P_INTTARIFFCONFIGID",objTariffConfig.HotelTariffConfigID,
                    "P_VCHTARIFFCONFIGIDs",objTariffConfig.HotelTariffConfigIDs,
                    "P_VCHHOTELIDs",objTariffConfig.HotelIDs,
                    "P_VCHROOMTYPEIDs",objTariffConfig.RoomTypeIDs,
                    "P_INTHOTELID",objTariffConfig.PropertyID,
                    "P_INTROOMCONFIGID",objTariffConfig.HotelRoomConfigID,
                    "P_VCHNOOFROOMS",objTariffConfig.NoOfRoomsAvailable,
                    "P_DCMPRICEPERDAY",objTariffConfig.PricePerDay,
                    "P_DCMEXTRAPERSONRATE",objTariffConfig.ExtraPersonRate,
                    "P_VCHROOMDETAILS", objTariffConfig.RoomDetails,
                    "P_INTCREATEDBY",objTariffConfig.CreatedBy,
                    "P_DTMEFFECTDATE",objTariffConfig.EffectiveDate,
                    "P_DTMEFFECTTILL",objTariffConfig.EffectiveTill
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PROPERTY_HOTEL_TARIFF_CONFIG_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<CancellationPolicy> ViewCancellationPolicy(CancellationPolicy objPolicy)
        {
            SqlDataReader reader;
            List<CancellationPolicy> list = new List<CancellationPolicy>();

            object[] arr = new object[] { "P_CHRACTION", objPolicy.Action, 
                                          "P_INTBOOKINGCATEGORYID", objPolicy.BookingCategoryID, 
                                          "P_PAGENO",objPolicy.PageNo,
                                          "P_PAGESIZE",objPolicy.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_CANCELLATION_POLICY_VIEW", arr);
                list = reader.DataReaderMapToList<CancellationPolicy>(MappingDirection.Auto);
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
        public string AddCancellationPolicy(CancellationPolicy objPolicy)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objPolicy.Action,
                    "P_INTBOOKINGCATEGORYID",objPolicy.BookingCategoryID,
                    "P_VCHBOOKINGCATEGORY",objPolicy.BookingCategory,
                    "P_XML",objPolicy.XML,
                    "P_INTCREATEDBY",objPolicy.CreatedBy
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PROPERTY_CANCELLATION_POLICY_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        /// <summary>
        /// -------------------------------------------------------------------------Booking History-------------------------------------------------
        /// Created By Subhashree Chinaray
        /// GetBookingHistory,AddCustomerReview
        /// </summary>
        /// <param name="objHotelTariffConfig"></param>
        /// <returns></returns>
        /// 
      



        public List<BookingHistoryE> GetBookingHistory(BookingHistoryE objBook)
        {
            SqlDataReader reader;
            List<BookingHistoryE> list = new List<BookingHistoryE>();

            object[] arr = new object[] { "P_CHRACTION",objBook.Action,
                                          "P_vchCustomerId", objBook.CustomerId, 
                                          "P_vchFromdt", objBook.CheckInDate, 
                                          "P_vchTodt",objBook.CheckOutDate,
                                          "P_vchBookingRefNo",objBook.BookingRefNo,
                                          "P_vchTransactionNo",objBook.TransactionNo,
                                          "P_intEntityType",objBook.intEntityType,
                                          "P_intBookingId",objBook.intBookingId
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_GET_BOOKING_HISTORY", arr);
                list = reader.DataReaderMapToList<BookingHistoryE>(MappingDirection.Auto);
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

        public List<Room> GetHotelBookingRoom(BookingHistoryE objBook)
        {
            SqlDataReader reader;
            List<Room> list = new List<Room>();

            object[] arr = new object[] { "P_CHRACTION",objBook.Action,
                                         
                                          "P_intBookingId",objBook.intBookingId
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_GET_BOOKING_HISTORY", arr);
                list = reader.DataReaderMapToList<Room>(MappingDirection.Auto);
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

        public List<Amount> GetHotelBookingPayment(BookingHistoryE objBook)
        {
            SqlDataReader reader;
            List<Amount> list = new List<Amount>();

            object[] arr = new object[] { "P_CHRACTION",objBook.Action,
                                         
                                          "P_intBookingId",objBook.intBookingId
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_GET_BOOKING_HISTORY", arr);
                list = reader.DataReaderMapToList<Amount>(MappingDirection.Auto);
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
        public BookingHistoryE GetBookingHistoryDetail(BookingHistoryE objBook)
        {
            SqlDataReader reader;
            BookingHistoryE obj = new BookingHistoryE();
            List<Room> listRoom = new List<Room>();
            List<Amount> listA = new List<Amount>();
            List<BookingHistoryE> list = new List<BookingHistoryE>();

            try
            {
                objBook.Action = "V";
                object[] arr = new object[] { "P_CHRACTION", objBook.Action, "P_intBookingId", objBook.intBookingId, };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_GET_BOOKING_HISTORY]", arr);
                list = reader.DataReaderMapToList<BookingHistoryE>(MappingDirection.Auto);

                //objBook.Action = "R";
                //object[] arrA = new object[] { "P_CHRACTION", objBook.Action, "P_intBookingId", objBook.intBookingId, };
                //reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_GET_BOOKING_HISTORY", arrA);
                //listRoom = reader.DataReaderMapToList<Room>(MappingDirection.Auto);


                //objBook.Action = "T";
                //object[] arrB = new object[] { "P_CHRACTION", objBook.Action, "P_intBookingId", objBook.intBookingId, };
                //reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_GET_BOOKING_HISTORY", arrB);
                //listA = reader.DataReaderMapToList<Amount>(MappingDirection.Auto);

                objBook.Action = "BD";
                object[] arrA = new object[] { "P_CHRACTION", objBook.Action, "P_intBookingId", objBook.intBookingId, };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_GET_BOOKING_HISTORY", arrA);
                listRoom = reader.DataReaderMapToList<Room>(MappingDirection.Auto);

                objBook.Action = "MP";
                objBook.TotalAmount = listRoom[0].Total;
                object[] arrB = new object[] { "P_CHRACTION", objBook.Action, "P_intBookingId", objBook.intBookingId,"P_dcmAmount",objBook.TotalAmount };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_GET_BOOKING_HISTORY", arrB);
                listA = reader.DataReaderMapToList<Amount>(MappingDirection.Auto);

               
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }


            // objtour.PackageAccomodation = list;
            obj.listBook = list;
            obj.listroom = listRoom;
            obj.listamount = listA;
           


            return obj;
        }


        /// <summary>
        /// //-------intStatus   1  for customer review
			//-------intStatus   2  for visitor experience
        /// </summary>
        /// <param name="objCustR"></param>
        /// <returns></returns>

        public string AddCustomerReview(CustomerReviewE objCustR)
        {

            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objCustR.Action,
                    "P_intReviewId",objCustR.ReviewId,
                    "P_intHotelId",objCustR.HotelId,
                    "P_intCustomerId",objCustR.CustomerId,
                    "P_vchTitleReview",objCustR.TitleReview,
                    "P_vchReview",objCustR.Review,
                    "P_vchImgNm",objCustR.ImgNm,
                    "P_intStatus",objCustR.Status,
                    "P_intRating",objCustR.Rating,
                    "P_intApprovSts",objCustR.ApproveSts,
                    "P_intRejectSts",objCustR.RejectSts,
                    "P_dtmReview",objCustR.TakeActionDate,
                    "P_vchRemark",objCustR.Remark,
                    "P_INTCREATEDBY",objCustR.CreatedBy,
                    "P_CustomerImg",objCustR.Listimg==null ? "" : objCustR.Listimg.SerializeToXMLString(),
                    "P_EntityType",objCustR.intEntityType
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "Usp_JTDC_HM_ManageCustomerReview", out param, objArray).ToString();

            }
        
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();

        }


        public List<CustomerReviewE> GetCustomerReview(CustomerReviewE objCust)
        {
            SqlDataReader reader;
            List<CustomerReviewE> list = new List<CustomerReviewE>();

            object[] arr = new object[] { "P_CHRACTION", objCust.Action, 
                                          "P_intCustomerId", objCust.CustomerId,
                                          "P_intStatus",objCust.Status,
                                          "P_intHotelId",objCust.HotelId,
                                          "P_intReviewId",objCust.ReviewId,
                                          "P_PAGENO",objCust.PageNo,
                                          "P_PAGESIZE",objCust.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "Usp_JTDC_HM_ManageCustomerReview", arr);
                list = reader.DataReaderMapToList<CustomerReviewE>(MappingDirection.Auto);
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

        public string ManageUpdateHotelProfile(ManageProperty objProperty)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objProperty.Action,
                    "P_intUpdateProfileId",objProperty.UpdateProfileID,
                    "P_vchUpdateProfileIds",objProperty.UpdateProfileIDs,
                    "P_intPropertyId",objProperty.PropertyID,
                    "P_vchUnitName",objProperty.UnitName,
                    "P_intPropertyTypeId",objProperty.PropertyTypeID,
                    "P_vchPropertyTypeName",objProperty.PropertyTypeName,
                    "P_vchContactPerson",objProperty.ContactPerson,
                    "P_vchMobileNo",objProperty.MobileNo,
                    "P_vchLandLineSTDCode",objProperty.LandlineSTDCode,
                    "P_vchLandLineNo",objProperty.LandLineNo,
                    "P_vchFaxSTDCode",objProperty.FAXSTDCode,
                    "P_vchFAXNo",objProperty.FAXNo,
                    "P_vchEmailID",objProperty.EmailID,
                    "P_vchAddress",objProperty.Address,
                    "P_intStateID",objProperty.StateID,
                    "P_vchState",objProperty.State,
                    "P_intCityID", objProperty.CityID,
                    "P_vchCity", objProperty.City ,
                    "P_intDistrictID",objProperty.DistrictID,
                    "P_intLocationID",objProperty.LocationID,
                    "P_vchPIN", objProperty.PIN ,
                    "P_vchRegistrationNo", objProperty.RegistrationNo ,
                    "P_vchRegistartionFile", objProperty.RegistrationNoFile,
                    "P_vchPANNo",objProperty.PANNo,
                    "P_vchPANFile",objProperty.PANNoFile,
                    "P_vchServiceTaxNo", objProperty.ServiceTAXNo,
                    "P_vchServiceTaxFile", objProperty.ServiceTAXNoFile,
                    "P_vchLabourLicenseNo",objProperty.LabourLicenseNo,
                    "P_vchLabourLicenseFile",objProperty.LabourLicenseNoFile,
                    "P_vchPropertyInfoDetails",objProperty.PropertyDetails,
                    "P_vchSnippet",objProperty.Snippet,
                    "P_vchLatitude",objProperty.Latitude,
                    "P_vchLongitude",objProperty.Longitude,
                    "P_intCheckInType",objProperty.CheckInType,
                    "P_intCheckInTime",objProperty.CheckInTime,
                    "P_vchChkInTime",objProperty.CheckedInTime,
                    "P_vchChkOutTime",objProperty.CheckedOutTime,
                    "P_INTCREATEDBY",objProperty.CreatedBy
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_HM_UPDATEPROFILE_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<ManageProperty> GetUpdateHotelProfile(ManageProperty objProperty)
        {
            SqlDataReader reader;
            List<ManageProperty> list = new List<ManageProperty>();

            object[] arr = new object[] { "P_CHRACTION", objProperty.Action, 
                                          "P_INTPROFILEID", objProperty.UpdateProfileID,
                                          "P_PAGENO",objProperty.PageNo,
                                          "P_PAGESIZE",objProperty.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_UPDATEPROFILE_VIEW", arr);
                list = reader.DataReaderMapToList<ManageProperty>(MappingDirection.Auto);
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

        //Added by subhashree chinaray  for ropeway service
        public ManageProperty GetRopewayDetail()
        {
            SqlDataReader reader;
            ManageProperty objProperty = new ManageProperty();
            List<ManageProperty> list = new List<ManageProperty>();
            List<FairDetail> listf = new List<FairDetail>();
            List<Photo> listU = new List<Photo>();
            objProperty.Action = "RDS";

            try
            {
                object[] arr = new object[] { "P_CHRACTION", objProperty.Action, 
                                         
                                         };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_Rope_VIEW", arr);
                list = reader.DataReaderMapToList<ManageProperty>(MappingDirection.Auto);



                objProperty.Action = "RFS";
                object[] arf = new object[] { "P_CHRACTION", objProperty.Action, 
                                          
                                         };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_Rope_VIEW", arf);
                listf = reader.DataReaderMapToList<FairDetail>(MappingDirection.Auto);


                objProperty.Action = "RPS";
                object[] arp = new object[] { "P_CHRACTION", objProperty.Action, 
                                         
                                         };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PROPERTY_Rope_VIEW", arp);
                listU = reader.DataReaderMapToList<Photo>(MappingDirection.Auto);


                objProperty.Photos = listU;
                objProperty.FairDetail = listf;
                objProperty.ListMP = list;

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return objProperty;
        }
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        public List<ManageProperty> GetHotlOcupncyData(ManageProperty objPrpty)
        {
            SqlDataReader reader;
            List<ManageProperty> list = new List<ManageProperty>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objPrpty.Action,
                                            "P_int_FrstCondition",objPrpty.PropertyID,
                                            "P_int_ScndCondition",objPrpty.DefaultID,
                                            "P_int_ThrdCondition",objPrpty.PropertyDetailID,
                                            "P_PageNo",objPrpty.PageNo,
                                            "P_RecordsPerPage",objPrpty.PageSize,
                                            "P_Month",objPrpty.CityID,
                                            "p_year",objPrpty.StateID,
                                           
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_DASHBOARD_REPORT", arr);
                list = reader.DataReaderMapToList<ManageProperty>(MappingDirection.Auto);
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
        /// Added by Sonasri Tripathy on 03-Mar-2017 for Hotel booking cancelled through Counter
        /// </summary>
        /// <param name="objPrpty"></param>
        /// <returns></returns>
        public List<ManageProperty> CancelCounterBooking(ManageProperty objPrpty)
        {
            SqlDataReader reader;
            List<ManageProperty> list = new List<ManageProperty>();

            object[] arr = new object[] {  
                                            "P_CHRACTION", objPrpty.Action,
                                            "P_INTFRSTCONDITION",objPrpty.PropertyID,
                                            "P_INTSCNDCONDITION",objPrpty.DefaultID,
                                            "P_MONTH",objPrpty.CityID,
                                            "P_YEAR",objPrpty.StateID,
                                            "P_PAGENO",objPrpty.PageNo,
                                            "P_RECORDSPERPAGE",objPrpty.PageSize,
                                           
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_CANCEL_COUNTER_BOOKING", arr);
                list = reader.DataReaderMapToList<ManageProperty>(MappingDirection.Auto);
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
        public List<LeasedPropertyModel> GetLeasedPropertyDtls(int fiPropertyId)
        {
            SqlDataReader reader;
            List<LeasedPropertyModel> list = new List<LeasedPropertyModel>();

            object[] arr = new object[] { "P_inProperty", fiPropertyId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_LeasedPropertyDtl", arr);
                list = reader.DataReaderMapToList<LeasedPropertyModel>(MappingDirection.Auto);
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

        public LeasedPropertyDls GetLeasedPropertyDtlsByPropertyId(int fiPropertyId)
        {
            object[] arr = new object[] { "P_inProperty", fiPropertyId };
            LeasedPropertyDls list = new LeasedPropertyDls();
            try
            {
                LeasedPropertyModel List1 = new LeasedPropertyModel();
                List<LeasedPropertyModel.Schedule> List2 = new List<LeasedPropertyModel.Schedule>();
                DataSet ds = SqlHelper.ExecuteDataset(connectionString, "usp_GetLeasedPropertyDtls", arr);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow loDataRow = ds.Tables[0].Rows[0];
                        LeasedPropertyModel loLeasedPropertyModel = new LeasedPropertyModel();
                        List1 = DataBaseHelper.ToObject<LeasedPropertyModel>(loDataRow);
                    }
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        List2 = DataBaseHelper.ConvertDataTable<LeasedPropertyModel.Schedule>(ds.Tables[1]);
                    }
                    list.LeasedPropertyModel = List1;
                    list.Schedule = List2;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return list;
        }
        public List<LeasedPropertyModel.Schedule> GetScedule(int fiPropertyId)
        {
            SqlDataReader reader;
            List<LeasedPropertyModel.Schedule> list = new List<LeasedPropertyModel.Schedule>();

            object[] arr = new object[] { "P_inProperty", fiPropertyId};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_GetSchedule", arr);
                list = reader.DataReaderMapToList<LeasedPropertyModel.Schedule>(MappingDirection.Auto);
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
    }
}
