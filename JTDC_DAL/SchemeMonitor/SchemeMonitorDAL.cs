using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.SchemeMonitor;
using JTDC.DAL.Data;
using System.Data.SqlClient;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;

namespace JTDC_DAL.SchemeMonitor
{
    public class SchemeMonitorDAL : ISchemeMonitorDAL
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;
        public string AddScheme(SchemeE sm)
        {
            object outParam = null;
            object[] arrMiscRev = new object[] { 
                                                    "P_CHRACTION",sm.Action,
                                                    "P_intSchmMastId",sm.SchmMastId,
                                                    "P_vchSchmMastIds",sm.SchmMastIds,
                                                    "P_vchSchmNo",sm.SchmNo,
                                                    "P_intState",sm.StateID,
                                                    "P_intDistrict",sm.DistrictID,
                                                    "P_intLocation",sm.LocationID,
                                                    "P_vchAddress",sm.Address,
                                                    "P_vchSchmName",sm.SchmName,
                                                    "P_dtSanctionDate",sm.SanctionDate,
                                                    "P_numSanctionAmount",sm.SanctionAmount,
                                                    "P_numConsArea",sm.ConsArea,
                                                    "P_intConsPeriod",sm.ConsPeriod,
                                                    "P_dtStartDate",sm.StartDate,
                                                    "P_dtEndDate",sm.EndDate,
                                                    "P_dtExtendDate",sm.ExtendDate,
                                                    "P_vchDescription",sm.Description,
                                                    "P_vchContractorName",sm.ContractorName,
                                                    "P_vchMobileNo",sm.MobileNo,
                                                    "P_vchPhoneNo",sm.PhoneNo,
                                                    "P_vchConstructorAddress",sm.ConstructorAddress,
                                                    "P_vchLicenseNo",sm.LicenseNo,
                                                    "P_vchWorkOrderNo",sm.WorkOrderNo,
                                                    "P_vchPanNo",sm.PanNo,
                                                    "P_vchServiceTaxNo",sm.ServiceTaxNo,
                                                    "P_vchTinNo",sm.TinNo,
                                                    "P_vchAgencyName",sm.AgencyName,
                                                    "P_vchSanctionOrderNo",sm.SanctionOrderNo,
                                                    "P_vchAccountNo",sm.AccountNo,
                                                    "P_intBankId",sm.BankId,
                                                    "P_vchBranch",sm.Branch,
                                                    "P_vchIFSCCode",sm.IFSCCode,
                                                    "P_intCreatedBy",sm.CreatedBy
                                                  
                                                   
                                                };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_SM_SCHEME_ADD", out outParam, arrMiscRev);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<SchemeE> ViewScheme(SchemeE sm)
        {
            SqlDataReader reader;
            List<SchemeE> liSM = new List<SchemeE>();

            object[] arr = new object[] { 
                                           "P_CHRACTION", sm.Action, 
                                           "P_intSchmMastId", sm.SchmMastId,
                                          
                                           "P_intState",sm.StateID,
                                           "P_intDistrict",sm.DistrictID,
                                           "P_intLocation",sm.LocationID,
                                           "P_intPAGENO", sm.PageNo, 
                                           "P_intPAGESIZE", sm.PageSize,
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_SM_SCHEME_VIEW", arr);
                liSM = reader.DataReaderMapToList<SchemeE>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;

            }
            return liSM;

        }


        public string AddSchemeAllotment(SchemeAllotment sa)
        {
            object outParam = null;
            object[] arrMiscRev = new object[] { 
                                                    "P_CHRACTION",sa.Action,
                                                    "P_intAllotmentId",sa.AllotmentId,
                                                    "P_vchAllotmentIds",sa.AllotmentIds,
                                                    "P_intSchmMastId",sa.SchmMastId,
                                               
                                                    "P_XML_SCHM_ALL",sa.XML==null? "" :sa.XML.SerializeToXMLString(),
                                                    "P_intCreatedBy",sa.CreatedBy
                                                  
                                                };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_SM_SCHEME_ALLOTMENT_ADD", out outParam, arrMiscRev);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<SchemeAllotment> ViewSchemeAllotment(SchemeAllotment sa)
        {
            SqlDataReader reader;
            List<SchemeAllotment> liSA = new List<SchemeAllotment>();

            object[] arr = new object[] { 
                                           "P_CHRACTION", sa.Action, 
                                           "P_intAllotmentId",sa.AllotmentId,
                                           "P_intSchmMastId", sa.SchmMastId,
                                         
                                           "P_intPAGENO", sa.PageNo, 
                                           "P_intPAGESIZE", sa.PageSize,
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_SM_SCHEME_ALLOTMENT_VIEW", arr);
                liSA = reader.DataReaderMapToList<SchemeAllotment>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;

            }
            return liSA;

        }
        public string AddStatus(Status sa)
        {
            object outParam = null;
            object[] arrMiscRev = new object[] { 
                                                    "P_CHRACTION",sa.Action,
                                                    "P_intStatusId",sa.StatusId,
                                                    "P_vchStatusIds",sa.StatusIds,
                                                    "P_intSchmMastId",sa.SchmMastId,
                                                    "P_intYear",sa.Year,
                                                    "P_intMonth",sa.Month,
                                                    "P_numFinancialProgress",sa.FinancialProgress,
                                                    "P_intPhysicalProgress",sa.PhysicalProgress,
                                                    "P_vchPhysicalProgress",sa.PhyProg,
                                                    "P_vchImage",sa.Image,
                                                    "P_vchRemarks",sa.Remarks,
                                                    "P_vchDRPDetail",sa.DRPDetail,
                                                    "P_vchMBDetail",sa.MBDetail,
                                                    "P_vchBillDetail",sa.BillDetail,
                                                    "P_vchUCDetail",sa.UCDetail,
                                                    "P_vchBlackList",sa.BlackList,
                                                    "P_intCreatedBy",sa.CreatedBy,

                                                  
                                                };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_SM_STATUS_ADD", out outParam, arrMiscRev);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Status> ViewStatus(Status sa)
        {
            SqlDataReader reader;
            List<Status> liSA = new List<Status>();

            object[] arr = new object[] { 
                                           "P_CHRACTION", sa.Action, 
                                           
                                           "P_intSchmMastId", sa.SchmMastId,
                                           "P_intStatusId", sa.StatusId,
                                           "P_intState", sa.StateID,
                                           "P_intDistrict",sa.DistrictID,
                                           "P_intLocation", sa.LocationID,
                                           "P_intYear", sa.Year,
                                           "P_intMonth", sa.Month,
                                           "P_intPAGENO", sa.PageNo, 
                                           "P_intPAGESIZE", sa.PageSize,
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_SM_STATUS_VIEW", arr);
                liSA = reader.DataReaderMapToList<Status>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;

            }
            return liSA;

        }

        public List<Report> ViewReport(Report re)
        {
            SqlDataReader reader;
            List<Report> liRA = new List<Report>();

            object[] arr = new object[] { 
                                           "P_CHRACTION", re.Action, 
                                           
                                           "P_intSchmMastId", re.SchmMastId,
                                           "P_intStatusId", re.StatusId,
                                           "P_intState", re.StateID,
                                           "P_intDistrict",re.DistrictID,
                                           "P_intLocation", re.LocationID,
                                           "P_intYear", re.Year,
                                           "P_intMonth", re.Month,
                                           "P_intPAGENO", re.PageNo, 
                                           "P_intPAGESIZE", re.PageSize,
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_SM_REPORT", arr);
                liRA = reader.DataReaderMapToList<Report>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;

            }
            return liRA;

        }

    }
}
