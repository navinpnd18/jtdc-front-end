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
    public class LeasePropertyDAL : ILeasePropertyDAL
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public string MngLeaseLicense(LeaseProperty objLeasPrpty)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ChrAction", objLeasPrpty.Action,
                    "P_intLicenseId",objLeasPrpty.LicenseId,
                    "P_intPropertyId",objLeasPrpty.LeasePropertyId,
                    "P_vchLesseeName",objLeasPrpty.LesseeName,
                    "P_vchMobileNo",objLeasPrpty.MobileNo,
                    "P_vchEmailId",objLeasPrpty.EmailId,
                    "P_intStateId",objLeasPrpty.StateId,
                    "P_intDistrictId",objLeasPrpty.DistrictId,
                    "P_vchAddress",objLeasPrpty.Address,
                    "P_intLicenseStatus",objLeasPrpty.LicenseStatusId,
                    "P_intCreatedBy",objLeasPrpty.CreatedBy,
                    "P_dtmTrnsferDate",objLeasPrpty.TransferDate,
                    "P_IsNewLessee",objLeasPrpty.IsNewLessee,
                    "P_TransferToLesseeId",objLeasPrpty.TransferToLesseeId,
                    "P_XML_DATA",objLeasPrpty.LicenseIds
                 };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PRO_LEASE_MANAGE_LICENSE", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
        public List<LeaseProperty> ViewLesseeDtls(LeaseProperty objLeasPrpty)
        {
            SqlDataReader reader;
            List<LeaseProperty> list = new List<LeaseProperty>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objLeasPrpty.Action,
                                            "P_intLicenseId",objLeasPrpty.LicenseId,
                                            "P_intPropertyId",objLeasPrpty.LeasePropertyId,
                                            "P_PageNo",objLeasPrpty.PageNo,
                                            "P_RecordsPerPage",objLeasPrpty.PageSize
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PRO_LEASE_MANAGE_LICENSE", arr);
                list = reader.DataReaderMapToList<LeaseProperty>(MappingDirection.Auto);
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
        public string MngLeasePaymentConfig(LeasePaymentConfig objLeasPymntPrpty)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ChrAction",objLeasPymntPrpty.Action,					
                    "P_intPaymentConfigId",objLeasPymntPrpty.PaymentConfigId,			
                    "P_intPropertyId",objLeasPymntPrpty.LeasePropertyId,				
                    "P_intLesseeLicenseId",objLeasPymntPrpty.LicenseId,	
                    "P_dtmAgreementFrom",objLeasPymntPrpty.AgreementFromDate,				
                    "P_dtmAgreementTo",objLeasPymntPrpty.AgreementToDate,			
                    "P_dcmAnnualLicenseFee",objLeasPymntPrpty.AnnualLicenseFee,			
                    "P_intAllotmentForYear",objLeasPymntPrpty.AllotmentForYear,			
                    "P_intAllotmentForMonth",objLeasPymntPrpty.AllotmentForMonth,			
                    "P_intFrequencyOfPayment",objLeasPymntPrpty.FrequencyOfPayment,		
                    "P_intLatePaymentInterestType",objLeasPymntPrpty.LatePaymentInterestType,   
                    "P_dcmLatePaymentInterestPrcnt",objLeasPymntPrpty.LatePaymentInterestPrcnt,  
                    "P_dcmServiceTax",objLeasPymntPrpty.ServiceTax,               
                    "P_dcmAnnualIncrement",objLeasPymntPrpty.AnnualIncrement,		
                    "P_intAutoAlertType",objLeasPymntPrpty.AutoAlertType,            
                    "P_intAlertBeforeDays",objLeasPymntPrpty.AlertBeforeDays,           
                    "P_intDraftStatus",objLeasPymntPrpty.DraftStatus,
                    "P_vchChqDDNo",objLeasPymntPrpty.ChqueDDNo,
			        "P_intCreatedBy",objLeasPymntPrpty.CreatedBy,
                    "P_dtmPerfSecuirtyDate",objLeasPymntPrpty.dtmPerfSecuirtyDate,
                    "P_vchPerfSecuirty",objLeasPymntPrpty.vchPerfSecuirtyRemarks,
                    "P_XML_DATA",objLeasPymntPrpty.LicenseIds
                 };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PRO_LEASE_MANAGE_PAYMENTCONFIG", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
        public List<ClsLeasePropertyDtls> ViewPaymentConfigDtls(LeasePaymentConfig objLeasPymntPrpty)
        {
            DataSet ds;
            List<ClsLeasePropertyDtls> list = new List<ClsLeasePropertyDtls>();
            List<LeasePaymentConfig> List1 = new List<LeasePaymentConfig>();
            List<GenerateXMLDetails> List2 = new List<GenerateXMLDetails>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objLeasPymntPrpty.Action,
                                            "P_intPaymentConfigId",objLeasPymntPrpty.PaymentConfigId,
                                            "P_intPropertyId",objLeasPymntPrpty.LeasePropertyId,
                                            "P_intLesseeLicenseId",objLeasPymntPrpty.LicenseId,
                                            "P_dtmAgreementFrom",objLeasPymntPrpty.AgreementFromDate,	
                                            "P_PageNo",objLeasPymntPrpty.PageNo,
                                            "P_RecordsPerPage",objLeasPymntPrpty.PageSize
                                        };
            try
            {
                ds = (DataSet)SqlHelper.ExecuteDataset(connectionString, "USP_JTDC_PRO_LEASE_MANAGE_PAYMENTCONFIG", arr);
           
                if (ds.Tables[0].Rows.Count != 0 && ds.Tables[1].Rows.Count != 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {

                        List1.Add(new LeasePaymentConfig
                        {
                            PaymentConfigId = Convert.ToInt32(row["PaymentConfigId"].ToString()),
                            LeasePropertyId = Convert.ToInt32(row["LeasePropertyId"].ToString()),
                            LicenseId = Convert.ToInt32(row["LicenseId"].ToString()),
                            AgreementFrom = row["AgreementFrom"].ToString(),
                            AgreementTo = row["AgreementTo"].ToString(),
                            AgreementPeriod = row["AgreementPeriod"].ToString(),
                            AnnualLicenseFee = Convert.ToDecimal(row["AnnualLicenseFee"].ToString()),
                            AllotmentForYear = Convert.ToInt32(row["AllotmentForYear"].ToString()),
                            AllotmentForMonth = Convert.ToInt32(row["AllotmentForMonth"].ToString()),
                            FrequencyOfPayment = Convert.ToInt32(row["FrequencyOfPayment"].ToString()),
                            LatePaymentInterestType = Convert.ToInt32(row["LatePaymentInterestType"].ToString()),
                            LatePaymentInterestPrcnt = Convert.ToDecimal(row["LatePaymentInterestPrcnt"].ToString()),
                            ServiceTax = Convert.ToDecimal(row["ServiceTax"].ToString()),
                            AnnualIncrement = Convert.ToDecimal(row["AnnualIncrement"].ToString()),
                            AutoAlertType = Convert.ToInt32(row["AutoAlertType"].ToString()),
                            AlertBeforeDays = Convert.ToInt32(row["AlertBeforeDays"].ToString()),
                            DraftStatus = Convert.ToInt32(row["DraftStatus"].ToString()),
                            LeasePropertyName = row["LeasePropertyName"].ToString(),
                            LesseeName = row["LesseeName"].ToString(),
                            TotalScheduleAmount = Convert.ToDecimal(row["TotalScheduleAmount"].ToString()),
                            PaymentFrequency = row["PaymentFrequency"].ToString(),
                            TotalCount = Convert.ToInt32(row["TotalCount"].ToString()),
                            DueDate = row["DueDate"].ToString(),
                            DueAmount = Convert.ToDecimal(row["DueAmount"].ToString()),
                            DueMonthDiff = Convert.ToInt32(row["DueMonthDiff"].ToString()),
                            InterestAmount = Convert.ToDecimal(row["InterestAmount"].ToString()),
                            AmountWithInterest = Convert.ToDecimal(row["AmountWithInterest"].ToString()),
                            ServiceTaxAmount = Convert.ToDecimal(row["ServiceTaxAmount"].ToString()),
                            TotalAmountWithTax = Convert.ToDecimal(row["TotalAmountWithTax"].ToString()),
                            LicenseStatusId = Convert.ToInt32(row["LicenseStatusId"].ToString())

                        });
                    }
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {

                        List2.Add(new GenerateXMLDetails
                        {
                            DetailsId = Convert.ToInt32(row["DetailsId"].ToString()),
                            PaymentOn = row["PaymentOn"].ToString(),
                            Amount = Convert.ToDecimal(row["Amount"].ToString()),
                            TaxID = Convert.ToInt32(row["TaxID"].ToString()),
                            TaxType = row["TaxType"].ToString(),
                            TaxPercentage = Convert.ToDecimal(row["TaxPercentage"].ToString()),
                            TaxAmount = Convert.ToDecimal(row["TaxAmount"].ToString()),
                            ToalAmount = Convert.ToDecimal(row["ToalAmount"].ToString()),
                        });
                    }
                    list.Add(new ClsLeasePropertyDtls
                    {
                        ConfigDtls = List1,
                        PaymentScheduleDtls = List2
                    });
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                arr = null;
                ds = null;
            }
            return list;
        }

        public List<GenerateXMLDetails> GetTaxValue(LeasePaymentConfig objLeasPymntPrpty)
        {
            SqlDataReader reader;
            List<GenerateXMLDetails> list = new List<GenerateXMLDetails>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objLeasPymntPrpty.Action,
                                            "P_intPaymentConfigId",objLeasPymntPrpty.LicenseId,
                                            "P_intPropertyId",objLeasPymntPrpty.LeasePropertyId,
                                            "P_dcmAnnualLicenseFee",objLeasPymntPrpty.AnnualLicenseFee,
                                            "P_dtmFrom",objLeasPymntPrpty.AgreementFrom
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PRO_LEASE_MANAGE_PAYMENTCONFIG", arr);
                list = reader.DataReaderMapToList<GenerateXMLDetails>(MappingDirection.Auto);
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
        public string SaveLeasedProperty(LeasedPropertyModel foLeasedPropertyModel)
        {
            try
            {
                object[] objArray = new object[] {
                    "p_inProperty",foLeasedPropertyModel.inProperty,
                    "p_stLicenceHolder",foLeasedPropertyModel.stLicenceHolder,
                    "p_inAllotmentYr",foLeasedPropertyModel.inAllotmentYr,
                    "p_dtAgreementFrom",foLeasedPropertyModel.dtAgreementFrom,
                    "p_dtAgreementTo",foLeasedPropertyModel.dtAgreementTo,
                    "p_stFreqPayments",foLeasedPropertyModel.stFreqPayments,
                    "p_stAnnualIncrement",foLeasedPropertyModel.stAnnualIncrement,
                    "p_stPerformanceSecurity",foLeasedPropertyModel.stPerformanceSecurity,
                    "p_bitAutoAlert",foLeasedPropertyModel.bitAutoAlert,
                    "p_inAlertDays",foLeasedPropertyModel.inAlertDays,
                    "P_XML_DATA",foLeasedPropertyModel.foSchedule.SerializeToXMLString(),
                    "p_Cby",foLeasedPropertyModel.inCby,
                 };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "usp_SaveLeasedProperty", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
    }
}
