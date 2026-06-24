using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;
using System.Configuration;

namespace JTDC_DAL
{
    public class OfflineHotelBookingDAL : IOfflineHotelBookingDAL
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;
        public List<OfflineHotelBooking> GetOfflineHotelBooking(OfflineHotelBooking objBooking)
        {
            SqlDataReader reader;
            List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();
            object[] arr = new object[] { "P_CHRACTION", objBooking.Action, 
                                          "P_intBookingID",objBooking.BookingID,
                                          "P_INTPROPERTYID", objBooking.PropertyID,                                          
                                          "P_INTROOMTYPEID",objBooking.RoomType,
                                          "P_VCHFDATE",objBooking.CheckinDate,
                                          "P_VCHTDATE",objBooking.CheckOutDate,
                                          "P_vchBookingRefNo",objBooking.BookingRefNo,
                                          "P_dcmAmount",objBooking.Amount,
                                          "P_PAGENO",objBooking.PageNo,
                                          "P_PAGESIZE",objBooking.PageSize,
                                          "P_intPaymentID",objBooking.ModeOfPayment,
                                          "P_intEntityType",objBooking.BookingType,
                                          "P_ExtraPersonRate",objBooking.ExtraPersonRate,
                                          "P_ChequeDDNo",objBooking.ChequeDDNo,
                                          "P_Discount",objBooking.Discount,
                                          "P_xmlBookingDetails",objBooking.XMLHotelBookingDetails,
                                          "P_intUserId",objBooking.CreatedBy
                                          
                                          
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_OFFLINE_HOTELBOOKING_VIEW", arr);
                list = reader.DataReaderMapToList<OfflineHotelBooking>(MappingDirection.Auto);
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
    
        public List<OfflineHotelBooking> GetRateBreakUp(OfflineHotelBooking objBooking)
        {
            SqlDataReader reader;
            List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();

            object[] arr = new object[] { "charAction", objBooking.Action, 
                                          "intHoteId", objBooking.PropertyID, 
                                          "dtmCheckIn",objBooking.CheckinDate,
                                          "dtmCheckOut",objBooking.CheckOutDate,
                                          "P_xmlBookingDetails",objBooking.XMLHotelBookingDetails
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_HM_OnlineHotelBooking", arr);
                list = reader.DataReaderMapToList<OfflineHotelBooking>(MappingDirection.Auto);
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

        public string AddOfflineHotelDetails(OfflineHotelBooking objBooking)
        {
            try
            {
                object[] objArray = new object[] {
                    "P_CHRACTION", objBooking.Action,
                    "P_intBookingID",objBooking.BookingID,
                    "P_intPropertyId",objBooking.PropertyID,
                    "P_vchCustomerName",objBooking.CustomerName,
                    "P_vchMobileNo",objBooking.MobileNo,
                    "P_vchAddress",objBooking.Address,
                    "P_vchEmailID",objBooking.EmailID,
                    "P_intIdentityTypeId",objBooking.IdentityTypeID,
                    "P_vchIdentityTypeName",objBooking.IdentityTypeName,
                    "P_vchIdentityNo",objBooking.IdentityNo,
                    "P_vchIdentityFile",objBooking.IdentityFile,
                    "P_intNationality",objBooking.NationalityType,
                    "P_vchCheckInDate",objBooking.CheckinDate,
                    "P_vchCheckInTime",objBooking.CheckinTime,
                    "P_vchCheckOutDate",objBooking.CheckOutDate,
                    "P_vchCheckOutTime",objBooking.CheckOutTime,
                    "P_numTotalAmount",objBooking.TotalAmount,
                    "P_xmlBookingDetails",objBooking.XMLHotelBookingDetails,
                    "P_xmlExtraPersonDetails",objBooking.XMLExtraPersonDetails,
                    "P_xmlAmountDetails",objBooking.XMLAmountDetails,
                    "P_vchBookingRefNo",objBooking.BookingRefNo,
                    "P_dtmBillDate",objBooking.BillDate,
                    "P_dcmAmount",objBooking.Amount,
                    "P_dcmDiscount",objBooking.Discount,
                    "P_intModeOfPayment",objBooking.ModeOfPayment,
                    "P_dtmIssueDate",objBooking.IssueDate,
                    "P_vchChecqueDDNo",objBooking.ChequeDDNo,
                    "P_vchRemarks",objBooking.Remarks,
                    "P_INTCREATEDBY", objBooking.CreatedBy,
                    "P_numSubTotalAmount",objBooking.ExtraPersonRate,
                    "P_vchActualCheckInDate",objBooking.ChildAge1,
                    "P_vchBookedCheckOutDate",objBooking.ChildAge2,
                    "P_vchReceiverName",objBooking.vchReceiverName,
                    "P_vchRecevierAddress",objBooking.vchRecevierAddress,
                    "P_vchGSTIN",objBooking.vchGSTIN,
                    "P_vchState",objBooking.vchState,
                    "P_vchStateCode",objBooking.vchStateCode,
                    "P_intStateID",objBooking.intStateID,
                    "P_UpiTransactionDate",objBooking.UpiTransactionDate,
                    "P_UtrNumber",objBooking.UtrNumber
                     //"P_inExtraPersonId",objBooking.ExtraPerson
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_HM_OFFLINE_HOTELBOOKING_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public string CancelHotelBooking(OfflineHotelBooking objBooking)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objBooking.Action,
                    "P_intBookingType",objBooking.BookingType,
                    "P_intBookingID",objBooking.BookingID,
                    "P_dcmTotalAmount",objBooking.TotalAmount,
                    "P_dcmTaxAmount",objBooking.TaxAmount,
                    "P_dcmCancellationCharges",objBooking.Discount,
                    "P_dcmAdvanceAmount",objBooking.PricePerDay,
                    "P_dcmTotalPayable",objBooking.Amount,
                    "P_vchRemarks",objBooking.Remarks,
                    "P_xmlApproveDetails",objBooking.XMLHotelBookingDetails,
                    "P_INTCREATEDBY", objBooking.CreatedBy,
                    "P_vchRoomIds",objBooking.RoomNo,
                    "P_dcmRoomAmount",objBooking.TaxPercentage
                   
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_HM_CANCEL_HOTELBOOKING", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<OfflineHotelBooking> GetCancelHotelBooking(OfflineHotelBooking objBooking)
        {
            SqlDataReader reader;
            List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();

            object[] arr = new object[] { "P_CHRACTION", objBooking.Action, 
                                          "P_VCHFDATE",objBooking.CheckinDate,
                                          "P_VCHTDATE", objBooking.CheckOutDate, 
                                          "P_intBookingType",objBooking.BookingType,
                                          "P_PAGENO",objBooking.PageNo,
                                          "P_PAGESIZE",objBooking.PageSize,
                                          "P_intCancelID",objBooking.CancelID,
                                          "P_vchBookingRefNo",objBooking.BookingRefNo
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_CANCEL_HOTELBOOKING_VIEW", arr);
                list = reader.DataReaderMapToList<OfflineHotelBooking>(MappingDirection.Auto);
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

        public List<RestaurantBillDetils> GetRestaurantBillDetails(RestaurantBillDetils objBill)
        {
            SqlDataReader reader;
            List<RestaurantBillDetils> list = new List<RestaurantBillDetils>();

            object[] arr = new object[] { "P_CHRACTION", objBill.Action, 
                                          "P_INTBOOKINGID",objBill.BookingID,
                                          "P_INTHOTELID",objBill.PropertyID,
                                          "P_INTFOODITEMID", objBill.FoodItemCatId, 
                                          "P_VCHBOOKINGREFNO",objBill.ReferenceNo,
                                          "P_dcmAmount",objBill.TotalAmount,
                                          "P_INTPAGENO",objBill.PageNo,
                                          "P_INTPAGESIZE",objBill.PageSize,
                                          "P_UserId",objBill.CreatedBy
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_RESTAURANTBILL_VIEW", arr);
                list = reader.DataReaderMapToList<RestaurantBillDetils>(MappingDirection.Auto);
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

        public string GenerateRestaurantBill(RestaurantBillDetils objBill)
        {
            try
            {
                object[] objArray = new object[] { 
                                                    "P_CHRACTION", objBill.Action,
                                                    "P_intBookingID",objBill.BookingID,
                                                    "P_intResturantBillIDs",objBill.ResturantBillIDs,
                                                    "P_intPropertyId",objBill.PropertyID,
                                                    "P_vchCustomerName",objBill.CustomerName,
                                                    "P_vchReferenceNo",objBill.ReferenceNo,
                                                    "P_xmlFoodDetails",objBill.XMLData,
                                                    "P_vchCheckIn",objBill.CheckinDate,
                                                    "P_vchCheckOut",objBill.CheckOutDate,     
                                                    "P_dcmAmount",objBill.TotalAmount,       
                                                    "P_dcmMiscllaneous",objBill.MiscllaneousAmount, 
                                                    "P_intModeOfPayment",objBill.ModeOfPayment,
                                                    "P_dtmBillDate",objBill.BillDate,     
                                                    "P_dtmIssueDate",objBill.IssueDate,    
                                                    "P_vchChecqueDDNo",objBill.ChequeDDNo,  
                                                    "P_vchRemarks",objBill.Remarks,      
                                                    "P_INTCREATEDBY", objBill.CreatedBy
                                                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_HM_RESTAURANTBILL_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<OfflineHotelBooking> GetHotelReport(OfflineHotelBooking objHt2)
        {
            SqlDataReader reader;
            List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();

            object[] arr = new object[] { "P_CHRACTION", objHt2.Action, 
                                           "P_DTMFROMDT",objHt2.CheckinDate,
                                           "P_HotelID",objHt2.PropertyID,
                                           "P_DTINTERVAL",objHt2.DTINTERVAL,
                                           "P_DTMTODT",objHt2.CheckOutDate,
                                           "P_PAGENO",objHt2.PageNo,
                                           "P_PAGESIZE",objHt2.PageSize,
                                           "P_intUserId",objHt2.CreatedBy
                                         };   
          
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PRO_HOTEL_BOOKING_REPORT", arr);
                list = reader.DataReaderMapToList<OfflineHotelBooking>(MappingDirection.Auto);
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

        public List<BlockHotelRoom> GetHotelRoomDetails(BlockHotelRoom objHtl)
        {
            SqlDataReader reader;
            List<BlockHotelRoom> list = new List<BlockHotelRoom>();

            object[] arr = new object[] {  "P_CHRACTION", objHtl.Action, 
                                           "P_INTRELEASEID",objHtl.ReleaseID,
                                           "P_INTPROPERTYID",objHtl.PropertyID,
                                           "P_INTROOMTYPEID",objHtl.RoomType,
                                           "P_VCHFDATE",objHtl.BlockFromDate,
                                           "P_VCHTODATE",objHtl.BlockToDate,
                                           "P_PAGENO",objHtl.PageNo,
                                           "P_PAGESIZE",objHtl.PageSize,
                                           "P_intBlockRoomID",objHtl.BlockRoomID
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_BLOCK_HOTELROOMS_VIEW", arr);
                list = reader.DataReaderMapToList<BlockHotelRoom>(MappingDirection.Auto);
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

        public string AddBlockHotelRooms(BlockHotelRoom objBlock)
        {
            try
            {
                object[] objArray = new object[] { 
                                                    "P_CHRACTION", objBlock.Action,
                                                    "P_intPropertyId",objBlock.PropertyID,
                                                    "P_intRoomType",objBlock.RoomType,
                                                    "P_intTotalRooms",objBlock.NoOfRooms,
                                                    "P_intBlockRooms",objBlock.BlockRooms,
                                                    "P_dtmReleaseDate",objBlock.ReleaseDate,
                                                    "P_intReleaseRooms",objBlock.ReleaseRooms,
                                                    "P_intReleaseID",objBlock.ReleaseID,
                                                    "P_vchReleaseIDs",objBlock.ReleaseIDs,
                                                    "P_INTCREATEDBY", objBlock.CreatedBy,
                                                    "P_dtmBlockFromDate",objBlock.BlockFromDate,
                                                    "P_dtmBlockToDate",objBlock.BlockToDate,
                                                    "P_vchRemarks",objBlock.Remarks,
                                                    "P_intBlockRoomID",objBlock.BlockRoomID
                                                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_HM_BLOCK_HOTELROOMS_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }

        public List<OfflineHotelBooking> GetDetailsToCancelByDept(OfflineHotelBooking objHtl)
        {
            SqlDataReader reader;
            List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();

            object[] arr = new object[] {  "P_Action", objHtl.Action,
                                           "P_HotelID",objHtl.PropertyID,
                                           "P_CheckinDate",objHtl.CheckinDate
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_HM_CANCELBYDEPT", arr);
                list = reader.DataReaderMapToList<OfflineHotelBooking>(MappingDirection.Auto);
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
        // By Subhashree Chinaray on 14-Nov-2017
        public List<OfflineHotelBooking> GetOfflineBookingToCancelByDept(OfflineHotelBooking objHtl)
        {
            SqlDataReader reader;
            List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();

            object[] arr = new object[] {  "P_Action", objHtl.Action,
                                           "P_HotelID",objHtl.PropertyID,
                                           "P_CheckinDate",objHtl.CheckinDate,
                                           "P_PAGENO",objHtl.PageNo,
                                           "P_PAGESIZE",objHtl.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_HM_Offline_CANCELBYDEPT", arr);
                list = reader.DataReaderMapToList<OfflineHotelBooking>(MappingDirection.Auto);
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

        // By Kunja Bihari Sahoo on 03-Jan-2018
        public List<OfflineHotelBooking> GetOverBookingHotelReport(OfflineHotelBooking objHtl)
        {
            SqlDataReader reader;
            List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();

            object[] arr = new object[] {  "P_CHRACTION", objHtl.Action,
                                           "P_INTPROPERTYID",objHtl.PropertyID,
                                           "P_INTROOMTYPEID",objHtl.RoomType,
                                           "P_VCHFDATE",objHtl.CheckinDate,
                                           "P_VCHTODATE",objHtl.CheckOutDate,
                                           "P_PAGENO",objHtl.PageNo,
                                           "P_PAGESIZE",objHtl.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_HOTELBOOKING_REPORT", arr);
                list = reader.DataReaderMapToList<OfflineHotelBooking>(MappingDirection.Auto);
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

        // By Kunja Bihari Sahoo on 07-Feb-2018
        public List<OfflineHotelBooking> GetUnitWiseBookingReport(OfflineHotelBooking objHtl)
        {
            SqlDataReader reader;
            List<OfflineHotelBooking> list = new List<OfflineHotelBooking>();

            object[] arr = new object[] {  "P_CHRACTION", objHtl.Action,
                                           "P_INTPROPERTYID",objHtl.PropertyID,
                                           "P_INTMONTH",objHtl.Month,
                                           "P_INTYear",objHtl.Year,
                                           "P_VCHFDATE",objHtl.CheckinDate,
                                           "P_VCHTODATE",objHtl.CheckOutDate,
                                           "P_PAGENO",objHtl.PageNo,
                                           "P_PAGESIZE",objHtl.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_UNITWISE_HOTELBOOKING_REPORT", arr);
                list = reader.DataReaderMapToList<OfflineHotelBooking>(MappingDirection.Auto);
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
