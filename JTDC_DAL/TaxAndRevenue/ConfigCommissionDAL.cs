using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;

namespace JTDC_DAL
{
    public class ConfigCommissionDAL : IConfigCommissionDAL
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public List<ConfigCommission> ViewConfigCommission(ConfigCommission objConfigComisonPrpty)
        {
            SqlDataReader reader;
            List<ConfigCommission> list = new List<ConfigCommission>();

            object[] arr = new object[] {
                                            "P_ChrAction", objConfigComisonPrpty.Action,
                                            "P_CommissionConfigId",objConfigComisonPrpty.CommissionConfigId,
                                            "P_intEntityTypId",objConfigComisonPrpty.CommissionEntityTypeId,
                                            "P_PageNo",objConfigComisonPrpty.PageNo,
                                            "P_intYear",objConfigComisonPrpty.Year,
                                            "P_RecordsPerPage",objConfigComisonPrpty.PageSize
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TR_MANAGE_COMMISSION", arr);
                list = reader.DataReaderMapToList<ConfigCommission>(MappingDirection.Auto);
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
        public string MngConfigCommission(ConfigCommission objConfigComisonPrpty)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ChrAction", objConfigComisonPrpty.Action,
                    "P_CommissionConfigId",objConfigComisonPrpty.CommissionConfigId,
                    "P_intEntityTypId",objConfigComisonPrpty.CommissionEntityTypeId,
                    "P_intCreatedBy",objConfigComisonPrpty.CreatedBy,
                    "P_XML_DATA",objConfigComisonPrpty.CommissionConfigDetails
                 };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TR_MANAGE_COMMISSION", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
        public List<ConfigCommission> ViewComisonPymntDtls(ConfigCommission objComisonPymntPrpty)
        {
            SqlDataReader reader;
            List<ConfigCommission> list = new List<ConfigCommission>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objComisonPymntPrpty.Action,
                                            "P_CommissionConfigId",objComisonPymntPrpty.CommissionConfigId,
                                            "P_intEntityTypId",objComisonPymntPrpty.CommissionEntityTypeId,
                                            "P_intEntityId",objComisonPymntPrpty.CommissionEntityId,
                                            "P_intYear",objComisonPymntPrpty.Year,
                                            "P_intCreatedBy",objComisonPymntPrpty.CreatedBy,
                                            "P_intMonth",objComisonPymntPrpty.Month,
                                            "P_PageNo",objComisonPymntPrpty.PageNo,
                                            "P_RecordsPerPage",objComisonPymntPrpty.PageSize
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TR_MANAGE_COMMISSION", arr);
                list = reader.DataReaderMapToList<ConfigCommission>(MappingDirection.Auto);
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
        public string MngComisonPymnt(ConfigCommission objPymntComisonPrpty)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ChrAction", objPymntComisonPrpty.Action,
                    "P_CommissionConfigId",objPymntComisonPrpty.CommissionConfigId,
                    "P_intEntityTypId",objPymntComisonPrpty.CommissionEntityTypeId,
                    "P_intEntityId",objPymntComisonPrpty.CommissionEntityId,
                    "P_intYear",objPymntComisonPrpty.Year,
                    "P_intMonth",objPymntComisonPrpty.Month,
                    "P_intRecvMode",objPymntComisonPrpty.ModeOfPymnt,
                    "P_vchChqueNo",objPymntComisonPrpty.ChequeDDNo,
                    "P_dtmChqueDt",objPymntComisonPrpty.ChequeDDDate,
                    "P_dcmAmount",objPymntComisonPrpty.AmountToBePaid,
                    "P_dcmBokingAmnt",objPymntComisonPrpty.BookingAmount,
                    "P_dcmComisonAmnt",objPymntComisonPrpty.CommissionAmount,
                    "P_intCreatedBy",objPymntComisonPrpty.CreatedBy,
                    "P_XML_DATA",objPymntComisonPrpty.CommissionConfigDetails

                 };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TR_MANAGE_COMMISSION", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
    }
}
