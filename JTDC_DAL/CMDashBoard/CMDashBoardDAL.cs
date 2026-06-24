using System;
using System.Collections.Generic;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;

namespace JTDC_DAL
{
    public class CMDashBoardDAL:ICMDashBoardDAL
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;


        public List<TouristInflux> GetCMDashBoardData(CMdashboard objDashBoard)
        {
            SqlDataReader reader;
            List<TouristInflux> list = new List<TouristInflux>();
            object[] arr = new object[] { "P_Action", objDashBoard.Action, "P_Month", objDashBoard.Month, "P_Year", objDashBoard.Year };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_CMD_DASHBOARD", arr);
                list = reader.DataReaderMapToList<TouristInflux>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        public List<FinancialData> GetCMDashBoardFinancialData(CMdashboard objDashBoard)
        {
            SqlDataReader reader;
            List<FinancialData> list = new List<FinancialData>();
            object[] arr = new object[] { "P_Action", objDashBoard.Action, "P_Month", objDashBoard.Month, "P_Year", objDashBoard.Year };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_CMD_DASHBOARD", arr);
                list = reader.DataReaderMapToList<FinancialData>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        public List<TouristArrival> GetCMDashBoardTouristArrivalData(CMdashboard objDashBoard)
        {
            SqlDataReader reader;
            List<TouristArrival> list = new List<TouristArrival>();
            object[] arr = new object[] { "P_Action", objDashBoard.Action, "P_Month", objDashBoard.Month, "P_Year", objDashBoard.Year };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_CMD_DASHBOARD", arr);
                list = reader.DataReaderMapToList<TouristArrival>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        public List<HotelBookingData> GetCMDashBoardHotelBookingData(CMdashboard objDashBoard)
        {
            SqlDataReader reader;
            List<HotelBookingData> list = new List<HotelBookingData>();
            object[] arr = new object[] { "P_Action", objDashBoard.Action, "P_Month", objDashBoard.Month, "P_Year", objDashBoard.Year };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_CMD_DASHBOARD", arr);
                list = reader.DataReaderMapToList<HotelBookingData>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                reader = null;
            }
            return list;
        }
        public List<HotelRoomBookingData> GetCMDashBoardHotelRoomBookingData(CMdashboard objDashBoard)
        {
            SqlDataReader reader;
            List<HotelRoomBookingData> list = new List<HotelRoomBookingData>();
            object[] arr = new object[] { "P_Action", objDashBoard.Action, "P_Month", objDashBoard.Month, "P_Year", objDashBoard.Year };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_CMD_DASHBOARD", arr);
                list = reader.DataReaderMapToList<HotelRoomBookingData>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                reader = null;
            }
            return list;
        }
    }
}
