using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;

namespace JTDC_DAL
{
    public class CancelHotelBookingDAL : ICancelHotelBookingDAL
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public List<CancelHotelBooking> ViewHotelBookingDetails(CancelHotelBooking objBooking)
        {
            SqlDataReader reader;
            List<CancelHotelBooking> list = new List<CancelHotelBooking>();

            object[] arr = new object[] { "P_CHRACTION", objBooking.Action, 
                                          "P_INTBOOKINGTYPE", objBooking.BookingType, 
                                          "P_VCHBOOKINGDATE", objBooking.BookingDate, 
                                          "P_VCHBOOKINGNO", objBooking.BookingRefNo,
                                          "P_VCHTRANSANCTIONNO",objBooking.TransactionNo,
                                          "P_PAGENO",objBooking.PageNo,
                                          "P_PAGESIZE",objBooking.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_CANCEL_HOTEL_VIEW", arr);
                list = reader.DataReaderMapToList<CancelHotelBooking>(MappingDirection.Auto);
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
        public string AddFoodItem(FoodItemE objFoodItemE)
        {
            object outParam = null;
            object[] objArr = new object[] { 
                                              "P_CHRACTION", objFoodItemE.Action,
                                              "P_intCategoryId",objFoodItemE.FoodItemCategoryId,
                                              "P_vchCategoryName",objFoodItemE.FoodItemCategory,
                                              "P_intFoodItemCatId", objFoodItemE.FoodItemCatId,
                                              "P_vchFoodItemCatIds", objFoodItemE.FoodItemCatIds,
                                              "P_vchFoodItem",objFoodItemE.FoodItem,
                                              "P_intColorId",objFoodItemE.ColorId,
                                              "P_intCreatedBy",objFoodItemE.CreatedBy,
                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_HM_FOOD_ITEM_CAT_AED", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<FoodItemE> ViewFoodItem(FoodItemE objFoodItemE)
        {
            SqlDataReader reader;
            List<FoodItemE> liFoodItem = new List<FoodItemE>();

            object[] arr = new object[] { "P_CHRACTION", objFoodItemE.Action, 
                                            "P_intFoodItemCatId",objFoodItemE.FoodItemCatId,
                                           "P_vchFoodItem",objFoodItemE.FoodItem,
                                          "P_intPAGENO",objFoodItemE.PageNo,
                                          "P_intPAGESIZE",objFoodItemE.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_FOOD_ITEM_CAT_VIEW", arr);
                liFoodItem = reader.DataReaderMapToList<FoodItemE>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }

            return liFoodItem;
        }


        public List<FoodItemE> ViewFoodItemRate(FoodItemE objFoodItemE)
        {
            SqlDataReader reader;
            List<FoodItemE> liFoodItem = new List<FoodItemE>();

            object[] arr = new object[] { "P_CHRACTION", objFoodItemE.Action, 
                                           "P_intHotelId",objFoodItemE.HotelId,
                                            "P_intFoodItemRateId",objFoodItemE.FoodItemCatId,
                                           
                                          "P_intPAGENO",objFoodItemE.PageNo,
                                          "P_intPAGESIZE",objFoodItemE.PageSize,
                                          "P_UserId",objFoodItemE.CreatedBy
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_HM_FOOD_ITEM_RATE_VIEW", arr);
                liFoodItem = reader.DataReaderMapToList<FoodItemE>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }

            return liFoodItem;
        }

        public string AddFoodItemRate(FoodItemE objFoodItemE)
        {
            object outParam = null;
            object[] objArr = new object[] { 
                                              "P_CHRACTION", objFoodItemE.Action,
                                              "P_intFoodItemRateId", objFoodItemE.FoodItemCatId,
                                              "P_vchFoodItemRateIds", objFoodItemE.FoodItemRateIds,
                                              
                                              "P_intHotelId",objFoodItemE.HotelId,
                                              "P_intFoodItemCatId",objFoodItemE.FoodItemCatId,
                                              "P_intCreatedBy",objFoodItemE.CreatedBy,
                                              "P_XML_ITEM_ENTRY",objFoodItemE.xmldata== null? "" :objFoodItemE.xmldata.SerializeToXMLString(),
                                            


                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_HM_FOOD_ITEM_RATE_AED", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
    }
}
