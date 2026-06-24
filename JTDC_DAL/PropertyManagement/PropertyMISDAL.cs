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
    public class PropertyMISDAL : IPropertyMISDAL
    {
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public List<ManageProperty> ViewPropertyMisDtls(ManageProperty objPrpty)
        {
            SqlDataReader reader;
            List<ManageProperty> list = new List<ManageProperty>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objPrpty.Action,
                                            "P_intPropertyTypeId",objPrpty.PropertyTypeID,
                                            "P_intPropertyId",objPrpty.PropertyID,	
                                            "P_PageNo",objPrpty.PageNo,
                                            "P_RecordsPerPage",objPrpty.PageSize


                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PRO_MIS_REPORT", arr);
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
        public List<ClsLeasePropertyDtls> ViewLeasePropertyMisDtls(LeasePaymentConfig objLeasPrpty)
        {
            DataSet ds;
            List<ClsLeasePropertyDtls> list = new List<ClsLeasePropertyDtls>();
            List<LeasePaymentConfig> List1 = new List<LeasePaymentConfig>();
            List<GenerateXMLDetails> List2 = new List<GenerateXMLDetails>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objLeasPrpty.Action,
                                            "P_intPropertyId",objLeasPrpty.LeasePropertyId,
	                                        "P_intDetailsId",objLeasPrpty.PaymentConfigId,
                                            "P_PageNo",objLeasPrpty.PageNo,
                                            "P_RecordsPerPage",objLeasPrpty.PageSize
                                        };
            try
            {
                ds = (DataSet)SqlHelper.ExecuteDataset(connectionString, "USP_JTDC_PRO_MIS_REPORT", arr);

                if (ds.Tables[0].Rows.Count != 0)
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
                            MobileNo = row["MobileNo"].ToString(),
                            EmailId = row["EmailId"].ToString()

                        });
                    }
                }
                if(ds.Tables[1].Rows.Count != 0)
                {
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {

                        List2.Add(new GenerateXMLDetails
                        {
                            DetailsId = Convert.ToInt32(row["DetailsId"].ToString()),
                            PaymentOn = row["PaymentOn"].ToString(),
                            Amount = Convert.ToDecimal(row["Amount"].ToString()),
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
        public List<ClsShopPropertyDtls> ViewShoppingComplxMisDtls(ShopPaymentConfig objShopPymntPrpty)
        {
            DataSet ds;
            List<ClsShopPropertyDtls> list = new List<ClsShopPropertyDtls>();
            List<ShopPaymentConfig> List1 = new List<ShopPaymentConfig>();
            List<GenerateShopXMLDetails> List2 = new List<GenerateShopXMLDetails>();

            object[] arr = new object[] {  
                                           
                                            "P_ChrAction", objShopPymntPrpty.Action,		
                                            "P_intPropertyId",objShopPymntPrpty.ShoppingComplexId,	
                                            "P_intShopId",objShopPymntPrpty.ShopId,        
                                            "P_intDetailsId",objShopPymntPrpty.PaymentConfigId,     
                                            "P_PageNo",objShopPymntPrpty.PageNo,			
                                            "P_RecordsPerPage",objShopPymntPrpty.PageSize	
                                        };
            try
            {
                ds = (DataSet)SqlHelper.ExecuteDataset(connectionString, "USP_JTDC_PRO_MIS_REPORT", arr);

                if (ds.Tables[0].Rows.Count != 0 && ds.Tables[1].Rows.Count != 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {

                        List1.Add(new ShopPaymentConfig
                        {
                            PaymentConfigId = Convert.ToInt32(row["PaymentConfigId"].ToString()),
                            ShoppingComplexId = Convert.ToInt32(row["ShoppingComplexId"].ToString()),
                            ShopId = Convert.ToInt32(row["ShopId"].ToString()),
                            ShopOwnerShipId = Convert.ToInt32(row["ShopOwnerShipId"].ToString()),
                            AgreementFromDate = row["AgreementFromDate"].ToString(),
                            AgreementToDate = row["AgreementToDate"].ToString(),
                            AgreementPeriod = row["AgreementPeriod"].ToString(),
                            ShopArea = Convert.ToDecimal(row["ShopArea"].ToString()),
                            RentPerSqrFeet = Convert.ToDecimal(row["RentPerSqrFeet"].ToString()),
                            ShopRent = Convert.ToDecimal(row["ShopRent"].ToString()),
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
                            ShopNo = row["ShopNo"].ToString(),
                            ShopOwnerName = row["ShopOwnerName"].ToString(),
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
                            ShoppingComplexName = row["ShoppingComplexName"].ToString(),
                            IsLastPayment = Convert.ToInt32(row["IsLastPayment"].ToString()),
                            MobileNo = row["MobileNo"].ToString(),
                            EmailId = row["EmailId"].ToString()

                        });
                    }
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {

                        List2.Add(new GenerateShopXMLDetails
                        {
                            DetailsId = Convert.ToInt32(row["DetailsId"].ToString()),
                            PaymentOn = row["PaymentOn"].ToString(),
                            Amount = Convert.ToDecimal(row["Amount"].ToString()),
                            TaxAmount = Convert.ToDecimal(row["TaxAmount"].ToString()),
                            ToalAmount = Convert.ToDecimal(row["ToalAmount"].ToString()),
                        });
                    }
                    list.Add(new ClsShopPropertyDtls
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
    }
}
