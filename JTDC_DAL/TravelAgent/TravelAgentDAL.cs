using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;

namespace JTDC_DAL
{
    public class TravelAgentDAL : ITravelAgentDAL
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public string AddRegisterProfile(ManageTravelAgent objAgent)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objAgent.Action,
                    "P_intAgentId",objAgent.AgentID,
                    "P_vchAgentIDS",objAgent.AgentIDs,
                    "P_vchAgentName",objAgent.AgentName,
                    "P_vchAddress",objAgent.Address,
                    "P_vchContactPerson",objAgent.ContactPerson,
                    "P_vchMobileNo",objAgent.MobileNo,
                    "P_vchLandLineSTDCode",objAgent.LandlineSTDCode,
                    "P_vchLandLineNo",objAgent.LandLineNo,
                    "P_vchFaxSTDCode",objAgent.FAXSTDCode,
                    "P_vchFAXNo",objAgent.FAXNo,
                    "P_vchEmailID",objAgent.EmailID,
                    "P_vchRegistrationNo", objAgent.RegistrationNo ,
                    "P_vchIdentityNo",objAgent.IdentityNo,
                    "P_vchFileupload",objAgent.Fileupload,
                    //"P_intStateID",objAgent.StateID,
                    //"P_intDistrictID",objAgent.DistrictID,
                    //"P_intLocationID",objAgent.LocationID,
                    "P_vchPIN", objAgent.PIN ,
                    "P_vchVehicleFleetDetails", objAgent.VehicleFleetDetails,
                    "P_dtmContratctFrom",objAgent.ContractFrom,
                    "P_dtmContractTo",objAgent.ContractTo,
                    "P_vchContractAgreementNo", objAgent.ContractAgreementNo,
                    "P_vchAccountNo", objAgent.AccountNo,
                    "P_intBankID",objAgent.BankID,
                    "P_vchBranchName",objAgent.BranchName,
                    "P_vchIFSCCode",objAgent.IFSCCode,
                    "P_vchFacilityProvidedToTourist",objAgent.FacilityProvidedToTourist,
                     "P_vchServiceTaxDocuNo",objAgent.vchServiceTaxDocuNo,
                    "P_vchServiceTaxFile",objAgent.vchServiceTaxFile,
                    "P_vchPanCardDocuNo",objAgent.vchPanCardDocuNo,
                    "P_vchPanCardFile",objAgent.vchPanCardFile,
                    "P_vchLabourLicDocuNo",objAgent.vchLabourLicDocuNo,
                    "P_vchLabourLicFile",objAgent.vchLabourLicFile,
                    "P_vchOtherDocuNo",objAgent.vchOtherDocuNo,
                    "P_vchOtherFile",objAgent.vchOtherFile,
                    "P_INTCREATEDBY",objAgent.CreatedBy
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TA_REGISTER_PROFILE_ADD", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
        public List<ManageTravelAgent> ViewAgentRegisterProfile(ManageTravelAgent objAgent)
        {
            SqlDataReader reader;
            List<ManageTravelAgent> list = new List<ManageTravelAgent>();

            object[] arr = new object[] { "P_CHRACTION", objAgent.Action, 
                                          "P_INTAGENTID", objAgent.AgentID, 
                                          "P_INTUSERID",objAgent.CreatedBy,
                                          "P_PAGENO",objAgent.PageNo,
                                          "P_PAGESIZE",objAgent.PageSize
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TA_REGISTER_PROFILE_VIEW", arr);
                list = reader.DataReaderMapToList<ManageTravelAgent>(MappingDirection.Auto);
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
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        public List<ManageTravelAgent> GetTopAgntData(ManageTravelAgent objTrvlAgnt)
        {
            SqlDataReader reader;
            List<ManageTravelAgent> list = new List<ManageTravelAgent>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objTrvlAgnt.Action,
                                            "P_int_FrstCondition",objTrvlAgnt.StateID,
                                            "P_int_ScndCondition",objTrvlAgnt.DistrictID,
                                            "P_int_ThrdCondition",objTrvlAgnt.AgentID,
                                            "P_PageNo",objTrvlAgnt.PageNo,
                                            "P_RecordsPerPage",objTrvlAgnt.PageSize
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_DASHBOARD_REPORT", arr);
                list = reader.DataReaderMapToList<ManageTravelAgent>(MappingDirection.Auto);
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
        public List<ManageTravelAgent> GetAgentCommission(ManageTravelAgent objTrvlAgnt)
        {
            SqlDataReader reader;
            List<ManageTravelAgent> list = new List<ManageTravelAgent>();

            object[] arr = new object[] {
                                            "Action",objTrvlAgnt.Action,
                                            "intAgentID",objTrvlAgnt.AgentID,
                                            "FromDate",objTrvlAgnt.FromDate,
                                            "ToDate",objTrvlAgnt.ToDate
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "usp_getAgentCommission", arr);
                list = reader.DataReaderMapToList<ManageTravelAgent>(MappingDirection.Auto);
            }
            catch (SqlException ex)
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
