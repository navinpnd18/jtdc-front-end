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
    public class ShoppingComplexDAL : IShoppingComplexDAL
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public string MngShop(ShoppingComplex objShopComplx)
        {
            try
            {
                object[] objArray = new object[] { 
                   "P_ChrAction", objShopComplx.Action,
                   "P_intShopId",objShopComplx.ShopId,	    
                   "P_intPropertyId",objShopComplx.ShoppingComplexId,
                   "P_vchShopNo",objShopComplx.ShopNo,
                   "P_dcmShopArea",objShopComplx.ShopArea,   
                   "P_vchFloorNo",objShopComplx.FloorNo,
                   "P_intCreatedBy",objShopComplx.CreatedBy,
                   "P_XML_DATA",objShopComplx.ShopIds
                };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PRO_SHOPPINGCOMPLEX_MANAGE_SHOP", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
        public List<ShoppingComplex> ViewShopDtls(ShoppingComplex objShopComplx)
        {
            SqlDataReader reader;
            List<ShoppingComplex> list = new List<ShoppingComplex>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objShopComplx.Action,
                                            "P_intShopId",objShopComplx.ShopId,
                                            "P_intPropertyId",objShopComplx.ShoppingComplexId,
                                            "P_intShopOwnerShipId",objShopComplx.ShopOwnerShipId,
                                            "P_PageNo",objShopComplx.PageNo,
                                            "P_RecordsPerPage",objShopComplx.PageSize
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PRO_SHOPPINGCOMPLEX_MANAGE_SHOP", arr);
                list = reader.DataReaderMapToList<ShoppingComplex>(MappingDirection.Auto);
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
        public string MngShopOwnerShip(ShoppingComplex objShopComplx)
        {
            try
            {
                object[] objArray = new object[] { 
                   "P_ChrAction", objShopComplx.Action,
                   "P_intShopOwnerShipId",objShopComplx.ShopOwnerShipId,	    
                   "P_intPropertyId",objShopComplx.ShoppingComplexId,
                   "P_vchOwnerName",objShopComplx.ShopOwnerName,
                   "P_vchMobileNo" ,objShopComplx.MobileNo,   
                   "P_vchEmailId",objShopComplx.EmailId,      
                   "P_intStateId",objShopComplx.StateId,      
                   "P_intDistrictId",objShopComplx.DistrictId,  
                   "P_vchAddress" ,objShopComplx.Address,
                   "P_OwnerShipStatusId",objShopComplx.OwnerShipStatus,
                   "P_OwnerShipGroupId",objShopComplx.ShopLesseeGroupId,
                   "P_intCreatedBy",objShopComplx.CreatedBy,
                   "P_dtmTrnsferDate",objShopComplx.TransferDate,
                   "P_IsNewOwner",objShopComplx.IsNewOwner,
                   "P_TransferToOwnerId",objShopComplx.TransferToOwnerId,
                   "P_intShopId",objShopComplx.ShopId,
                   "P_XML_DATA",objShopComplx.ShopIds
                };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PRO_SHOPPINGCOMPLEX_MANAGE_SHOP", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
        public string MngShopPaymentConfig(ShopPaymentConfig objShopPymntPrpty)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ChrAction",objShopPymntPrpty.Action,					
                    "P_intPaymentConfigId",objShopPymntPrpty.PaymentConfigId,
			        "P_intPropertyId",objShopPymntPrpty.ShoppingComplexId,
                    "P_intShopId",objShopPymntPrpty.ShopId,
                    "P_intOwnerShipId",objShopPymntPrpty.ShopOwnerShipId,
                    "P_dcmShopArea",objShopPymntPrpty.ShopArea,
                    "P_dcmRentPerSqrFeet",objShopPymntPrpty.RentPerSqrFeet,
                    "P_dtmAgreementFrom",objShopPymntPrpty.AgreementFrom,				
                    "P_dtmAgreementTo",objShopPymntPrpty.AgreementTo,
                    "P_dcmTotalAreaRent",objShopPymntPrpty.ShopRent,
                    "P_intAllotmentForYear",objShopPymntPrpty.AllotmentForYear,			
                    "P_intAllotmentForMonth",objShopPymntPrpty.AllotmentForMonth,			
                    "P_intFrequencyOfPayment",objShopPymntPrpty.FrequencyOfPayment,
                    "P_intLatePaymentInterestType",objShopPymntPrpty.LatePaymentInterestType,   
                    "P_dcmLatePaymentInterestPrcnt",objShopPymntPrpty.LatePaymentInterestPrcnt, 
                    "P_dcmServiceTax",objShopPymntPrpty.ServiceTax,       
                    "P_dcmMaintainanceCharges",objShopPymntPrpty.MaintainanceCharges,
                    "P_dcmCorporationTaxCharges",objShopPymntPrpty.CorporationTaxCharges,
                    "P_dcmAnnualIncrement",objShopPymntPrpty.AnnualIncrement,		
                    "P_intAutoAlertType",objShopPymntPrpty.AutoAlertType,            
                    "P_intAlertBeforeDays",objShopPymntPrpty.AlertBeforeDays,           
                    "P_intDraftStatus",objShopPymntPrpty.DraftStatus,
                    "P_vchChqDDNo",objShopPymntPrpty.ChqueDDNo,
			        "P_intCreatedBy",objShopPymntPrpty.CreatedBy,
                    "P_XML_DATA",objShopPymntPrpty.ShopIds
                 };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_PRO_SHOP_MANAGE_PAYMENTCONFIG", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
        public List<ClsShopPropertyDtls> ViewShopPaymentConfigDtls(ShopPaymentConfig objShopPymntPrpty)
        {
            DataSet ds;
            List<ClsShopPropertyDtls> list = new List<ClsShopPropertyDtls>();
            List<ShopPaymentConfig> List1 = new List<ShopPaymentConfig>();
            List<GenerateShopXMLDetails> List2 = new List<GenerateShopXMLDetails>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objShopPymntPrpty.Action,
                                            "P_intPaymentConfigId",objShopPymntPrpty.PaymentConfigId,
                                            "P_intPropertyId",objShopPymntPrpty.ShoppingComplexId,
                                            "P_intShopId",objShopPymntPrpty.ShopId,
                                            "P_intOwnerShipId",objShopPymntPrpty.ShopOwnerShipId,
                                            "P_dtmAgreementFrom",objShopPymntPrpty.AgreementFrom,	
                                            "P_PageNo",objShopPymntPrpty.PageNo,
                                            "P_RecordsPerPage",objShopPymntPrpty.PageSize
                                        };
            try
            {
                ds = (DataSet)SqlHelper.ExecuteDataset(connectionString, "USP_JTDC_PRO_SHOP_MANAGE_PAYMENTCONFIG", arr);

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
                            OwnerShipStatus = Convert.ToInt32(row["OwnerShipStatus"].ToString()),
                            CorporationTaxCharges = Convert.ToDecimal(row["CorporationTax"].ToString()),
                            MaintainanceCharges = Convert.ToDecimal(row["MaintainanceCharges"].ToString())

                        });
                    }
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {

                        List2.Add(new GenerateShopXMLDetails
                        {
                            DetailsId = Convert.ToInt32(row["DetailsId"].ToString()),
                            PaymentOn = row["PaymentOn"].ToString(),
                            Amount = Convert.ToDecimal(row["Amount"].ToString()),
                            TaxID = Convert.ToInt32(row["TaxID"].ToString()),
                            TaxType = row["TaxType"].ToString(),
                            TaxPercentage = Convert.ToDecimal(row["TaxPercentage"].ToString()),
                            TaxAmount = Convert.ToDecimal(row["TaxAmount"].ToString()),
                            ToalAmount = Convert.ToDecimal(row["ToalAmount"].ToString()),
                            MaintainanceAmount = Convert.ToDecimal(row["MaintainanceAmount"].ToString()),
                            MaintainanceTaxID = Convert.ToInt32(row["MaintainanceTaxID"].ToString()),
                            MaintainanceTaxType = row["MaintainanceTaxType"].ToString(),
                            MaintainanceTaxPercentage = Convert.ToDecimal(row["MaintainanceTaxPercentage"].ToString()),
                            MaintainanceTaxAmount = Convert.ToDecimal(row["MaintainanceTaxAmount"].ToString()),
                            CorporationTaxAmount = Convert.ToDecimal(row["CorporationAmount"].ToString())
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
        public List<GenerateShopXMLDetails> GetShopTaxValue(ShopPaymentConfig objShopPymntPrpty)
        {
            SqlDataReader reader;
            List<GenerateShopXMLDetails> list = new List<GenerateShopXMLDetails>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objShopPymntPrpty.Action,
                                            "P_intPaymentConfigId",objShopPymntPrpty.PaymentConfigId,
                                            "P_intPropertyId",objShopPymntPrpty.ShopId,
                                            "P_dcmTotalAreaRent",objShopPymntPrpty.ShopRent,
                                            "P_dtmFrom",objShopPymntPrpty.AgreementFromDate
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PRO_SHOP_MANAGE_PAYMENTCONFIG", arr);
                list = reader.DataReaderMapToList<GenerateShopXMLDetails>(MappingDirection.Auto);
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
