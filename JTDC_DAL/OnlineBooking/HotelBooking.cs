using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using JTDC_Entity.OnlineBooking;
using JTDC.DAL.Data;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC_Entity.Registration;
using System.Data.SqlTypes;

namespace JTDC_DAL.OnlineBooking
{

    public partial class D_HotelBooking : IHotelBooking_DAL
    {

        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public string BookHotel(HotelBook obj)
        {
            try
            {
                object[] objArray = new object[] { 
               
                "@charAction","A",  
                "@intBookingType",obj.BookingType,
	            "@vchBookingRefNo",obj.BookingRefNo,     
	            "@intHoteId",obj.HotelID,          
	            "@dtmCheckIn",obj.checkInDate,    
                "@tmCheckInTime",new TimeSpan(8,0,0),
	            "@dtmCheckOut",obj.checkOutDate,    
                "@tmCheckOutTime",new TimeSpan(8,0,0),
	            "@NoOfRoom",obj.NoOfRoom,
                "@intCustomerType",obj.UserType,
	            "@vchCustomerName",obj.VisitorName,     
	            "@vchCustomerId",obj.RegistrationId,  
                "@numDiscPer",obj.DiscountPer,
                "@numDiscAmount",obj.DiscAmount,
	            "@numTotalAmount",obj.TotalAmt,      
	            "@numTaxAmount",obj.TaxAmt,        
	            "@intCancelStatus","0",     
                          
                //--Payemnet Details  
	            "@vchCustomerAddress",obj.Addresss,  
                "@vchEmailID",obj.EmailId,
	            "@vchMobileNo",obj.Mobile,
                "@intIdentityTypeID",obj.IdentityId,     
	            "@vchIdentityType",obj.IdentityName,     
	            "@vchIdentityNo",obj.IdentityNo,       
	            "@vchTransactinNo",obj.strTransactinNo,     
	            "@vchReferenceNo",obj.strReferenceNo,      
	            "@vchBankId",obj.strBankId,           
	            "@vchPaymentStatus",obj.strPaymentStatus,    
	            "@vchFailedStatus",obj.strFailedStatus,     
	            "@vchFailureCause",obj.strFailureCause,     
	            //--Room Details with Xml  
	            "@vchRoomXML",obj.RoomXML.SerializeToXMLString(),         
	            "@vchTaxXML",obj.TaxXML.SerializeToXMLString(),
                //---- Receiver Detail
                "@P_vchReceiverName",obj.vchReceiverName,
                "@P_vchRecevierAddress",obj.vchRecevierAddress,
                "@P_vchGSTIN",obj.vchGSTIN,
                "@P_intStateID",obj.StateID,
                "@P_vchStateCode",obj.vchstatecode
	                     
                };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "usp_HM_OnlineHotelBooking", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }


            return param.ToString();
        }

        public string UpdatePaymentDetails(PaymentDetails objPay)
        {
            try
            {
                object[] objArray = new object[] { 
                                         "P_chrAction"            ,objPay.Action ,
                                         "P_vchmerchantID"        ,objPay.merchantID, 
                                         "P_vchconsumerId" 		  ,objPay.consumerId ,
                                         "P_vchTxnReferenceNo" 	  ,objPay.TxnReferenceNo 	,
                                         "P_vchBankReferenceNo"	  ,objPay.BankReferenceNo 	,
                                         "P_vchtxnAmount" 		  ,objPay.txnAmount		,
                                         "P_vchBankID" 			  ,objPay.BankID			,
                                         "P_vchBankMerchantID"	  ,objPay.BankMerchantID	,
                                         "P_vchTxnType" 		  ,objPay.TxnType 			,
                                         "P_vchcurrency"		  ,objPay.currency 		,
                                         "P_vchItemCode"		  ,objPay.ItemCode 		,
                                         "P_vchSecurityType" 	  ,objPay.SecurityType		,
                                         "P_vchSecurityID" 		  ,objPay.SecurityID		,
                                         "P_vchSecurityPassword"  ,objPay.SecurityPassword ,
                                         "P_vchTxnDate"   		  ,objPay.TxnDate 			,
                                         "P_vchAuthStatus" 		  ,objPay.AuthStatus 		,
                                         "P_vchSettlementType"	  ,objPay.SettlementType 	,
                                         "P_vchadditionalInfo1"   ,objPay.additionalInfo1 	,
                                         "P_vchadditionalInfo2"   ,objPay.additionalInfo2	,
                                         "P_vchadditionalInfo3"   ,objPay.additionalInfo3	,
                                         "P_vchadditionalInfo4"   ,objPay.additionalInfo4	,
                                         "P_vchadditionalInfo5"   ,objPay.additionalInfo5	,
                                         "P_vchAdditionalInfo6"   ,objPay.AdditionalInfo6	,
                                         "P_vchAdditionalInfo7"   ,objPay.AdditionalInfo7	,
                                         "P_vchErrorStatus" 	  ,objPay.ErrorStatus 		,
                                         "P_vchErrorDescription"  ,objPay.ErrorDescription , 
                                         "P_vchStatus"            ,objPay.strStatus
	                     
                };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "usp_HM_OnlineHotelBooking_Payment", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }


            return param.ToString();
        }

        public List<PaymentDetails> GetAffilationUserDetails(PaymentDetails objPay)
        {
            SqlDataReader reader;
            List<PaymentDetails> list = new List<PaymentDetails>();

            object[] arr = new object[] { "P_chrAction", objPay.Action, "P_vchadditionalInfo1", objPay.additionalInfo1, "P_vchadditionalInfo3", objPay.additionalInfo3 };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_HM_OnlineHotelBooking_Payment", arr);
                list = reader.DataReaderMapToList<PaymentDetails>(MappingDirection.Auto);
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

        public string UpdateBookHotel(HotelBook obj)
        {
            try
            {
                object[] objArray = new object[] { 
               
                "@charAction","U",  
                "@intPymentID",obj.intPaymentId,
	            "@vchBookingRefNo",obj.BookingRefNo,     
	            "@intHoteId",obj.HotelID,                                
                //--Payemnet Details  	               
	            "@vchTransactinNo",obj.strTransactinNo,     
	            "@vchReferenceNo",obj.strReferenceNo,      
	            "@vchBankId",obj.strBankId,           
	            "@vchPaymentStatus",obj.strPaymentStatus,    
	            "@vchFailedStatus",obj.strFailedStatus,     
	            "@vchFailureCause",obj.strFailureCause,     
	            //--Room Details with Xml  
	                 
	                     
                };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "usp_HM_OnlineHotelBooking", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }


            return param.ToString();
        }






        public List<ManageProperty> ViewHotelDtails(ManageProperty objProperty)
        {
            SqlDataReader reader;
            List<ManageProperty> list = new List<ManageProperty>();

            object[] arr = new object[] { "@CharActionCode", objProperty.Action, //Action Code= V
                                          "@P_INTPROPERTYID", objProperty.PropertyID, 
                                          "@P_VCHFDATE", objProperty.FromDate, 
                                          "@P_VCHTDATE", objProperty.ToDate
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_get_HotelDetails", arr);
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


        public List<ManageProperty> ViewRoomAvailability(ManageProperty objProperty)
        {
            SqlDataReader reader;
            List<ManageProperty> list = new List<ManageProperty>();

            object[] arr = new object[] { "@CharActionCode", objProperty.Action, //Action Code= E
                                          "@P_INTPROPERTYID", objProperty.PropertyID, 
                                          "@P_VCHFDATE", objProperty.FromDate, 
                                          "@P_VCHTDATE", objProperty.ToDate,
                                          "@P_INTROOMTYPE",objProperty.RoomConfigID,
                                          "@XMLRoom",objProperty.XML
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_get_HotelDetails", arr);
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

        public List<UserRegistration> ViewCustomerDetails(int UserID, string Action)
        {
            SqlDataReader reader;
            List<UserRegistration> list = new List<UserRegistration>();

            object[] arr = new object[] { "@CharActionCode",Action, //Action Code= E
                                          "@P_USERID", UserID
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_get_HotelDetails", arr);
                list = reader.DataReaderMapToList<UserRegistration>(MappingDirection.Auto);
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

        public List<HotelRoomType> GetRoomType(HotelRoomType objRoomTyp)
        {
            SqlDataReader reader;
            List<HotelRoomType> list = new List<HotelRoomType>();

            object[] arr = new object[] { "@CharActionCode","X", //Action Code= E
                                          "@P_INTPROPERTYID", objRoomTyp.intHoteId,
                                          "@P_VCHFDATE",objRoomTyp.dtmCheckIn,
                                          "@P_VCHTDATE",objRoomTyp.dtmCheckOut,
                                         };
            if (arr[2] == null)
                arr[2] = SqlDateTime.Null;
            if (arr[3] == null)
                arr[3] = SqlDateTime.Null;

            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_get_HotelDetails", arr);
                list = reader.DataReaderMapToList<HotelRoomType>(MappingDirection.Auto);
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
        
        public List<TaxDetails> GetTaxDetils(TaxDetails objTax)
        {
            SqlDataReader reader;
            List<TaxDetails> list = new List<TaxDetails>();

            object[] arr = new object[] { "@CharActionCode","R", //Action Code= E
                                          "@P_INTPROPERTYID", objTax.PropertyId,
                                       
                                          "@P_VCHTDATE",((DateTime)objTax.BoatokingDate).ToString("dd-MMM-yyyy"),
                                            "@P_AMOUNT",objTax.Amount,
                                            "@P_xmlBookingDetails",objTax.TaxType
                                         };
            if (arr[2] == null)
                arr[2] = SqlDateTime.Null;
            if (arr[3] == null)
                arr[3] = SqlDateTime.Null;

            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_get_HotelDetails", arr);
                list = reader.DataReaderMapToList<TaxDetails>(MappingDirection.Auto);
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


        public List<PaymentSummary> GetPaymentSummarry()
        {
            return null;
        }

        public List<PaymentDetails> GetPaymentDetails(int PaymentID)
        {
            SqlDataReader reader;
            List<PaymentDetails> list = new List<PaymentDetails>();
            object[] arr = new object[] { "@CharActionCode","P", //Action Code= E
                                          "@intPaymentId", PaymentID
                                         };

            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_get_HotelDetails", arr);
                list = reader.DataReaderMapToList<PaymentDetails>(MappingDirection.Auto);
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
        public List<PaymentDetails> GetTaxAmountDetails(PaymentDetails objPayment)
        {
            SqlDataReader reader;
            List<PaymentDetails> list = new List<PaymentDetails>();
            object[] arr = new object[] { "@CharActionCode",objPayment.Action, 
                                          "@intPaymentId", objPayment.intBookingId,
                                          "@P_AMOUNT",objPayment.TotalAmt,
                                          "@P_INTPROPERTYID",objPayment.intPaymentId,
                                         };

            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_get_HotelDetails", arr);
                list = reader.DataReaderMapToList<PaymentDetails>(MappingDirection.Auto);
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

        public List<HoteTarrif> GetHotelTarrif(int PropertyType)
        {
            SqlDataReader reader;
            List<HoteTarrif> list = new List<HoteTarrif>();

            object[] arr = new object[] { "@CharActionCode","H", //Action Code= E
                                          "@P_INTPROPERTYID", PropertyType
                                         };
            if (arr[2] == null)
                arr[2] = SqlDateTime.Null;
            if (arr[3] == null)
                arr[3] = SqlDateTime.Null;

            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_get_HotelDetails", arr);
                list = reader.DataReaderMapToList<HoteTarrif>(MappingDirection.Auto);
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



        bool disposed = false;
        // Instantiate a SafeHandle instance.
        SafeHandle handle = new SafeFileHandle(IntPtr.Zero, true);
        // Public implementation of Dispose pattern callable by consumers.
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Protected implementation of Dispose pattern.
        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                handle.Dispose();
                // Free any other managed objects here.
                //
            }

            // Free any unmanaged objects here.
            //
            disposed = true;
        }
        //Added by Subhashree Chinaray

        public List<PaymentDetails> GetPaymentStatus(HotelBook objPay)
        {

            SqlDataReader reader;
            List<PaymentDetails> list = new List<PaymentDetails>();

            object[] arr = new object[] { "P_CHRACTION", objPay.Action, "P_BOOKINGID", objPay.intBookingId, "P_PAGENO", objPay.PageNo, "P_PAGESIZE", objPay.PageSize,
          "P_INTSERVICEID",objPay.BookingType,"P_INTPAYMENTSTATUS",objPay.UserType,"P_VCHFROMDT",objPay.strAttribute,"P_VCHTODT",objPay.strAttribute1};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PaymentGetwayReport", arr);
                list = reader.DataReaderMapToList<PaymentDetails>(MappingDirection.Auto);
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


