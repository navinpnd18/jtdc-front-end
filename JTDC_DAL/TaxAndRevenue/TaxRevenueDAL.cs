using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.TaxAndRevenue;
using JTDC.DAL.Data;
using System.Data.SqlClient;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using JTDC_Entity.OnlineBooking;

namespace JTDC_DAL.TaxAndRevenue
{
    public class TaxRevenueDAL : ITaxRevenueDAL
    {
        #region ManageRavenueHead

        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;
        public List<ManageRavenueE> ViewManageRevenue(ManageRavenueE objMngRev)
        {
            SqlDataReader reader;
            List<ManageRavenueE> lstMngRev = new List<ManageRavenueE>();

            object[] arr = new object[] { "P_chrACTION", objMngRev.Action, 
                                          "P_intMngRevenueID", objMngRev.MngRevenueId, 
                                          "P_intPAGENO", objMngRev.PageNo, 
                                          "P_intPAGESIZE", objMngRev.PageSize,
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TR_MANAGE_RAVENUE_VIEW", arr);
                lstMngRev = reader.DataReaderMapToList<ManageRavenueE>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return lstMngRev;

        }

        public List<ManageRavenueE> ViewTaxConfig(ManageRavenueE objTaxConfig)
        {
            SqlDataReader reader;
            List<ManageRavenueE> lstTaxConfig = new List<ManageRavenueE>();

            object[] arr = new object[] { 
                                          "P_CHRACTION", objTaxConfig.Action, 
                                          "P_INTCONFIGTAXID",objTaxConfig.TaxConfigID,
                                          "P_INTREVENUEID",objTaxConfig.RevenueId,
                                          "P_INTPAGENO", objTaxConfig.PageNo, 
                                          "P_INTPAGESIZE", objTaxConfig.PageSize,
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TR_TAXCONFIG_VIEW", arr);
                lstTaxConfig = reader.DataReaderMapToList<ManageRavenueE>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return lstTaxConfig;

        }
        /// <summary>
        /// Get Miscellaneous Revenue details
        /// </summary>
        /// <param name="objMiscRev"></param>
        /// <returns></returns>
        public List<MiscRev> ViewMiscRev(MiscRev objMiscRev)
        {
            SqlDataReader reader;
            List<MiscRev> lstMiscRev = new List<MiscRev>();

            object[] arr = new object[] { 
                                          "P_CHRACTION", objMiscRev.Action, 
                                          "P_intMiscRevId",objMiscRev.MiscRevId,
                                          "P_vchRevnue",objMiscRev.Revenue,
                                          "P_intPAGENO", objMiscRev.PageNo, 
                                          "P_intPAGESIZE", objMiscRev.PageSize,
                                         
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TR_MISC_REV_VIEW", arr);
                lstMiscRev = reader.DataReaderMapToList<MiscRev>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return lstMiscRev;
        }

        public List<ConfigComm> ViewConfigComm(ConfigComm objConfigComm)
        {
            SqlDataReader reader;
            List<ConfigComm> lstConfigComm = new List<ConfigComm>();

            object[] arr = new object[] { 
                                          "P_CHRACTION", objConfigComm.Action,
                                          "P_intConfigCommId",objConfigComm.ConfigCommId,
                                          "P_intBookingTypeId",objConfigComm.BookingTypeId,
                                          "P_intAuthorityType",objConfigComm.AuthorityType,
                                          "P_vchEffectiveFrom",objConfigComm.EffectiveFrom,
                                          "P_vchEffectiveTo",objConfigComm.EffectiveTO,
                                          "P_intPAGENO", objConfigComm.PageNo, 
                                          "P_intPAGESIZE", objConfigComm.PageSize,
                                         
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TR_CONFIG_COMM_VIEW", arr);
                lstConfigComm = reader.DataReaderMapToList<ConfigComm>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return lstConfigComm;
        }
        public List<ConfigTaxVal> ViewConfigTaxValue(ConfigTaxVal enConfigTaxVal)
        {
            SqlDataReader reader;
            List<ConfigTaxVal> lstConfigTaxVal = new List<ConfigTaxVal>();

            object[] arr = new object[] { 
                                          "P_CHRACTION", enConfigTaxVal.Action, 
                                          "P_intTaxConfigValuMastId",enConfigTaxVal.TaxValMastId,
                                          "P_intRevHeadId",enConfigTaxVal.RevHeadId,
                                          "P_intRevHeadItemId",enConfigTaxVal.RevHeadItemId,
                                          "P_intTaxValueDtlsId",enConfigTaxVal.TaxValDtlsId,
                                          "P_intPAGENO", enConfigTaxVal.PageNo, 
                                          "P_intPAGESIZE", enConfigTaxVal.PageSize,
                                         
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TR_CONFIG_TAX_VAL_VIEW", arr);
                lstConfigTaxVal = reader.DataReaderMapToList<ConfigTaxVal>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return lstConfigTaxVal;
        }

        public List<ChildBooking> ViewChildBookingPol(ChildBooking enChildBooking)
        {
            SqlDataReader reader;
            List<ChildBooking> lstConfigTaxVal = new List<ChildBooking>();

            object[] arr = new object[] { 
                                          "P_CHRACTION", enChildBooking.Action, 
                                          "P_intChildBookingPolId",enChildBooking.ChildBookingPolId,
                                          "P_intBookingCatId",enChildBooking.BookingCatId,
                                          
                                          "P_intPAGENO", enChildBooking.PageNo, 
                                          "P_intPAGESIZE", enChildBooking.PageSize,
                                         
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TR_CHILD_BOOKING_POL_VIEW", arr);
                lstConfigTaxVal = reader.DataReaderMapToList<ChildBooking>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return lstConfigTaxVal;
        }


        /// <summary>
        /// Add revenue head
        /// </summary>
        /// <param name="mr"></param>
        /// <returns></returns>
        public string AddRevenueHead(ManageRavenueE mr)
        {
            object outParam = null;
            object[] objArr = new object[] { 
                                              "P_CHRACTION", mr.Action,
                                              "P_vchRevenueHeadText", mr.MngRevenueText,
                                              "P_vchDescription", mr.Description,
                                              "P_intRevenueID",mr.RevenueId,
                                              "P_intRevHeadType",mr.RevHeadType,
                                              "P_intCreatedBy",mr.CreatedBy,
                                              "P_vchRevenueHeadIDS",mr.MngRevenueIds,
                                              "@P_intRevenueID",mr.RevenueId


                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TR_MANAGE_RAVENUE_AED", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();

        }
        #endregion
        #region Tax Config
        public string AddTaxConfig(ManageRavenueE mr)
        {
            object outParam = null;
            object[] objArr = new object[] { 
                                             
                                             "P_CHRACTION", mr.Action,
                                             "P_VCHCONFIGTAXIDS",mr.TaxConfigIDS ,
                                             "P_INTCONFIGTAXID",mr.TaxConfigID,
                                             "P_INTREVENUEID", mr.RevenueId,
                                             "P_VCHDATEFFECTIVEFROM",mr.EffectiveFrom,
                                             //(mr.EffectiveFrom==null? SqlDateTime.Null:DateTime.ParseExact(mr.EffectiveFrom,"dd-MMM-yyyy",CultureInfo.InvariantCulture)),
                                             "P_INTCREATEDBY",mr.CreatedBy,
                                             "P_VCHTAXTYPE",mr.TaxType,
                                             "P_VCHDESCRIPTION",mr.Description,
                                             "P_XML",mr.XML==null? "" :mr.XML.SerializeToXMLString()

                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TR_TAXCONFIG_AED", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();

        }

        public string AddMiscRev(MiscRev entMiscRev)
        {
            object outParam = null;
            object[] arrMiscRev = new object[] { 
                                                    "P_CHRACTION",entMiscRev.Action,
                                                    "P_intMiscRevId",entMiscRev.MiscRevId,
                                                    "P_vchMiscRevIdS",entMiscRev.MiscRevIds,
                                                    "P_vchRevnue",entMiscRev.Revenue,
                                                    "P_numAmount",entMiscRev.RevAmount,
                                                    "P_dtmDate",entMiscRev.Date,
                                                    "P_vchRemarks",entMiscRev.Remarks,
                                                    "P_intCreatedBy",entMiscRev.CreatedBy,
                                                    "P_XML",entMiscRev.MiscRev_XML==null?"":entMiscRev.MiscRev_XML.SerializeToXMLString()
                                                   
                                                };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TR_MISC_REV_AED", out outParam, arrMiscRev);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public string AddConfigComm(ConfigComm enConfigComm)
        {
            object outParam = null;
            object[] arrMiscRev = new object[] { 
                                                    "P_CHRACTION",enConfigComm.Action,
                                                    "P_intConfigCommId",enConfigComm.ConfigCommId,
                                                    "P_vchConfigCommIdS",enConfigComm.ConfigCommIdS,
                                                    "P_intAuthorityType",enConfigComm.AuthorityType,
                                                    "P_COMMD_XML",enConfigComm.COMMD_XML == null? "" :enConfigComm.COMMD_XML.SerializeToXMLString(),
                                                    "P_intCreatedBy",enConfigComm.CreatedBy,
                                                    
                                                   
                                                };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TR_CONFIG_COMM_AED", out outParam, arrMiscRev);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public string AddConfigTaxValue(ConfigTaxVal enConfigTaxVal)
        {

            object outParam = null;
            object[] arrMiscRev = new object[] { 
                                                    "P_CHRACTION",enConfigTaxVal.Action,
                                                    "P_intTaxConfigValuMastId",enConfigTaxVal.TaxValMastId,
                                                    "P_intRevHeadId",enConfigTaxVal.RevHeadId,
                                                    "P_intRevHeadItemId",enConfigTaxVal.RevHeadItemId,
                                                    "P_intConfigTaxValId",enConfigTaxVal.TaxValDtlsId,
                                                     "P_XML",enConfigTaxVal.Tax_Val_XML == null? "" :enConfigTaxVal.Tax_Val_XML.SerializeToXMLString(),
                                                    "P_intCreatedBy",enConfigTaxVal.CreatedBy,
                                                    
                                                   
                                                };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TR_CONFIG_TAX_VAL", out outParam, arrMiscRev);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public string AddChildBookingPol(ChildBooking enChildBokng)
        {

            object outParam = null;
            object[] arr = new object[] { 
                                                    
                                                    "P_CHRACTION",enChildBokng.Action,
                                                    "P_VCHChildBookingPolIdS",enChildBokng.ChildBookingPolIds,
                                                    "P_intChildBookingPolId",enChildBokng.ChildBookingPolId,
                                                    "P_intBookingCatId",enChildBokng.BookingCatId,
                                                    "P_intAgeFrom",enChildBokng.AgeFrom,
                                                    "P_intAgeTo",enChildBokng.AgeTo,
                                                    "P_numDiscountPercnt",enChildBokng.DiscountPercnt,
                                                    "P_vchDescription",enChildBokng.Description,
                                                    "P_intCreatedBy",enChildBokng.CreatedBy,
                                                    "P_XML_CHILD_POL",enChildBokng.xmldata==null?"":enChildBokng.xmldata.SerializeToXMLString()

                                                    
                                                   
                                                };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TR_CHILD_BOOKING_POL_AED", out outParam, arr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        #endregion

        #region get RevenueCollection  "Added by swasti"
        public List<ReportRavenue> GetRevenueRpt(ReportRavenue objRevenue)
        {
            SqlDataReader reader;
            List<ReportRavenue> list = new List<ReportRavenue>();

            object[] arr = new object[] { "P_CHRACTION", objRevenue.Action,"P_PAGENO", objRevenue.PageNo, "P_PAGESIZE",objRevenue.PageSize,
                "P_vchFromDate",objRevenue.FromDate,"P_vchToDate",objRevenue.FromTo,"P_vchFinyear",objRevenue.FinYear,"P_intFinyear",objRevenue.FinYearId,
                "P_intPropertyTypeID",objRevenue.PropertyTypeID
                };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Rpt_RevenueCollection", arr);
                list = reader.DataReaderMapToList<ReportRavenue>(MappingDirection.Auto);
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


        public List<ReportRavenue> GetRevenueRptDetail(ReportRavenue objRevenue)
        {
            SqlDataReader reader;
            List<ReportRavenue> list = new List<ReportRavenue>();

            object[] arr = new object[] { "P_CHRACTION", objRevenue.Action,"P_PAGENO", objRevenue.PageNo, "P_PAGESIZE",objRevenue.PageSize,
                "P_vchFromDate",objRevenue.FromDate,"P_vchToDate",objRevenue.FromTo,"P_vchFinyear",objRevenue.FinYear,"P_intFinyear",objRevenue.FinYearId,
                "P_intPropertyTypeID",objRevenue.PropertyTypeID,"P_intPropertyId",objRevenue.PropertyID
                };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Rpt_RevenueCollectionView", arr);
                list = reader.DataReaderMapToList<ReportRavenue>(MappingDirection.Auto);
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
        #endregion
    }

}
