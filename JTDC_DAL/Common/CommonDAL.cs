using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;
using JTDC_Entity.TourManagement;

namespace JTDC_DAL
{
    public class CommonDAL : ICommonDAL
    {

        object param = new object();
        int _retValue;
        LocationDetails objlocatiob = new LocationDetails();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public List<TourCategory> GetTourCategory()
        {
            SqlDataReader reader;
            List<TourCategory> list = new List<TourCategory>();
            try
            {

                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_GetTourCategory");

                list = reader.DataReaderMapToList<TourCategory>(MappingDirection.Auto);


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
        public List<LocationDetails> GetLocation()
        {
            SqlDataReader reader;
            List<LocationDetails> list = new List<LocationDetails>();
            try
            {
                //object[] arr = new object[] { "char_action", objlocatiob.Action, "intParentId", objlocatiob.ParentId, "intLocationId", objlocatiob.LocationId, };
     
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_Get_Location");

                list = reader.DataReaderMapToList<LocationDetails>(MappingDirection.Auto);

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


        public List<LocationDetails> GetLocationWithPara(LocationDetails LocObj)
        {
            SqlDataReader reader;
            List<LocationDetails> list = new List<LocationDetails>();
            object[] arr = new object[] { "char_action", LocObj.Action, "intParentId", LocObj.ParentId, "intLocationId", LocObj.LocationId };
            try
            {

                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_Get_Location",arr);

                list = reader.DataReaderMapToList<LocationDetails>(MappingDirection.Auto);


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

        /// <summary>
        /// Created By Bindeswari on 18-JAN-2016 to get max id from maxphotoid table.
        /// </summary>
        /// <param name="objCom"></param>
        /// <returns></returns>
        public int GetMaxUploadId(string Action)
        {
            object[] arr = new object[] { "@P_CHRACTION", Action };
            try
            {
                _retValue = (int)SqlHelper.ExecuteScalar(connectionString, "USP_JTDC_COMMON", arr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return _retValue;

        }
        /// <summary>
        /// Created By Gayatri Prasad Das on 25-JAN-2016 to populate list control.
        /// </summary>
        /// <param name="objFlst"></param>
        /// <returns>List<FillList></returns>
        public List<FillList> GetList(string Action, FillList objFlst)
        {
            SqlDataReader reader;
            List<FillList> list = new List<FillList>();
            object[] arr = null;
            arr = new object[] { "P_ACTION", Action, "P_FRSTCONDITION", objFlst.FrstConditionId, "P_SCNDCONDITION", objFlst.ScndConditionId, "P_CONDITION", objFlst.Condition};
            try
            {

                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_COMMON_POPULATE", arr);
                list = reader.DataReaderMapToList<FillList>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                arr = null;
                reader = null;
            }
            return list;
        }

       
        //public string MakePayment(Payments objPay)
        //{
        //    object[] arr = null;
        //    arr = new object[] { "P_CHRACTION", objPay.Action, "P_decTxnAmt", objPay.txnAmount, "P_strConsumerCode", objPay.consumerCode
        //                        ,"P_intConsumerId", objPay.consumerId,"P_intServiceId",objPay.serviceId,"P_vchMobileNo",objPay.userMobileNumber
        //                        ,"P_vchEmail",objPay.userEMailID,"P_intPayStatus",objPay.payStatus,"P_vchCause",objPay.cause
        //                       };
        //    try
        //    {
        //        SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_MANAGETENDER", out outParam, objArr);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    return outParam.ToString();
        //}
        public List<Refund> PaymentCancellation(Refund objRefund)
        {
            SqlDataReader reader;
            List<Refund> list = new List<Refund>();
            object[] arr = null;
            arr = new object[] { "P_CHRACTION", objRefund.Action, "P_intServiceId", objRefund.ServiceId, "P_vchServiceId", objRefund.BookingIds };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PAY_REFUND", arr);
                list = reader.DataReaderMapToList<Refund>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                arr = null;
                reader = null;
            }
            return list;
        }
    }

}
