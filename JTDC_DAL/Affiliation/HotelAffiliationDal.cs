using System;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC.DAL.Data;
using System.Data.SqlClient;
using System.Data;
using System.IO;

using JTDC_Entity.Affiliation;

namespace JTDC_DAL.Affiliation
{
    public class HotelAffiliationDal : IHotelAffiliationDal
    {
        string RetValue;
        object param = new object();
        string cafnumber;
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;
        // , List<RoomType_Tariff> listr, List<Document> listd, List<Photo> listp
        public string ManageHotelAffiliation(HotelAffiliationE objAffl)//List<Facility> listf
        {

            try
            {
                if (objAffl.CAFNo == "")
                {
                    cafnumber = "NA";
                }
                else
                {
                    cafnumber = objAffl.CAFNo;
                }

                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objAffl.Action,
                    "P_INTPROPERTYID",objAffl.PropertyID,
                    "P_INTPROPERTYTYPEID",objAffl.intPropertyTypeID,
                    "P_VCHUNITNAME", objAffl.UnitName,
                    "P_VCHCONTACTPERSON",objAffl.ContactPerson,
                    "P_VCHMOBILENO",objAffl.MobileNo,
                    "P_VCHLANDLINESTDCODE",objAffl.LandlineSTDCode,
                    "P_VCHLANDLINENO",objAffl.LandLineNo,
                    "P_VCHFAXSTDCODE",objAffl.FAXSTDCode,
                    "P_VCHFAXNO",objAffl.FAXNo,
                    "P_VCHEMAILID", objAffl.EmailID,
                    "P_INTSTATEID",objAffl.StateID,
                    "P_INTDISTRICTID",objAffl.DistrictID,
                    "P_INTLOCATIONID",objAffl.LocationID,
                    "P_VCHPIN",objAffl.PIN,
                    "P_VCHADDRESS",objAffl.Address,
                    "P_VCHREGISTRATIONNO",objAffl.RegistrationNo,
                    "P_VCHPANNO", objAffl.PANNo,
                    "P_VCHSERVICETAXNO",objAffl.ServiceTAXNo,
                    "P_VCHLABOURLICENSENO",objAffl.LabourLicenseNo,
                    "P_INTAPPROVALSTS",objAffl.intApprovalSts,
                    "P_INTBANKID",objAffl.intBankId,
                    "P_VCHBRANCHNAME",objAffl.vchBranchName,
                    "P_VCHIFSCCODE",objAffl.vchIFSCCode,
                    "P_VCHACCCOUNTNO",objAffl.vchAcccountNo,
                    "P_INTHOTELROOMID",objAffl.intHotelRoomID,
                    "P_INTFACILITYID",objAffl.intFacilityID,
                    "MYTABLEFACILITY",objAffl.listFacility==null?"":objAffl.listFacility.SerializeToXMLString(),
                    "MYTABLEROOMTYPE_TARRIF",objAffl.listRoomType_Tariff==null?"":objAffl.listRoomType_Tariff.SerializeToXMLString(),
                    "MYTABLEDOCUMENT",objAffl.listDocumnt==null?"":objAffl.listDocumnt.SerializeToXMLString(),
                    "MYTABLEPHOTO",objAffl.listPhoto==null?"":objAffl.listPhoto.SerializeToXMLString(),
                    "P_vchSnippet",objAffl.vchSnippet,
                    "p_vchLatitude",objAffl.vchLatitude,
                    "p_vchLongitude",objAffl.vchLongitude,
                    "P_intCheckInType",objAffl.intCheckInType,
                    "P_intCheckInTime",objAffl.intCheckInTime,
                    "P_vchChkInTime",objAffl.CheckedInTime,
                    "P_vchChkOutTime",objAffl.CheckedOutTime,
                    "P_vchPropertyInfoDetails",objAffl.vchPropertyInfoDetails,
                    "P_INTAPPROVALSTS",objAffl.intApprovalSts,
                    "P_dtmApproveddt", objAffl.dtmapproveddt,
                    "P_intAfflId",objAffl.intaffilid,
                    "P_vchapplicationno",objAffl.vchapplicationno,
                    "P_intPaymentSts",0,
                    "P_vchRemark",objAffl.vchRemark,
                    "P_dtmContractEndeddt",objAffl.dtmcontractendeddt,
                    "P_dtmContractStarteddt",objAffl.dtmcontractstarteddt,
                    "P_intNoofApproval",objAffl.intNoofApproval,
                    "P_intlevelid",objAffl.intlevelid,
                    "P_intBlockSts",objAffl.intBlockSts,
                    "P_vchBlockUnblockRemrk",objAffl.vchBlockRemrk,
                    "P_dtEffectiveDt",objAffl.vchEffectiveDt,
                    "P_PAGENO",objAffl.PageNo,
                    "P_PAGESIZE",objAffl.PageSize,
                    "P_intCreatedBy", objAffl.CreatedBy,
                    "P_dcmAmount",objAffl.amount,
                    "P_intCountryId",objAffl.intCountryId,
					"P_vchCity",objAffl.vchCity,
                    "P_vchphoto",objAffl.vchPhoto,
                    "P_intDefault",objAffl.intDefault,
                    "P_vchBankName",objAffl.vchBankName,
                    "P_vchLuxuryTaxNo",objAffl.vchLuxuryTaxNo,
                    "P_vchEPFNo",objAffl.vchEPFNo,
                    "P_vchESICNo",objAffl.vchESICNo,
                    "P_vchOther",objAffl.vchOther,
                    "P_vchCAFNo",cafnumber,
                    "P_vchAccountHolderName",objAffl.vchAccountHolderName,
                    "P_intIsRegistered",objAffl.intIsRegistered,
                    
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();


        }


        public string ManageAgencyRegistration(AgencyRegistration objAgncy)//List<Facility> listf
        {

            try
            {


                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objAgncy.Action,
                    "P_vchAgencyName",objAgncy.vchAgencyName,
                    "P_vchAddress",objAgncy.vchAddress,
                    "P_vchDistFrmBusStand", objAgncy.vchDistFrmBusStand,
                    "P_vchDistFromRailwayStatn",objAgncy.vchDistFromRailwayStatn,
                    "P_vchDistFrmAirPort",objAgncy.vchDistFrmAirPort,
                    "P_dtmEstablishDt",objAgncy.dtmEstablishDt,
                    "P_vchDirectrNm",objAgncy.vchDirectrNm,
                    "P_vchEduQualifDirectr",objAgncy.vchEduQualifDirectr,
                    "P_intIdRegShopAndEstabAct",objAgncy.intIdRegShopAndEstabAct,
                    "P_vchRegNo", objAgncy.vchRegNo,
                    "P_vchRegFile",objAgncy.vchRegFile,
                    "P_intBankId",objAgncy.intBankId,
                    "P_vchIFSCCode",objAgncy.vchIFSCCode,
                    "P_vchAccountNo",objAgncy.vchAccountNo,
                    "P_vchAccHolderNm",objAgncy.vchAccHolderNm,
                    "P_bitGuide", objAgncy.bitGuide,
                    "P_vchTelNo",objAgncy.vchTelNo,
                    "P_vchVehicleDtl",objAgncy.vchVehicleDtl,
                    "P_vchVehcleJustifctn",objAgncy.vchVehcleJustifctn,
                    "P_intNoofVisitation",objAgncy.intNoofVisitation,
                    "P_bitSeatingArrng",objAgncy.bitSeatingArrng,
                    "P_intNoofSeatingArrng",objAgncy.intNoofSeatingArrng,
                    "P_bitRegisterAvailble",objAgncy.bitRegisterAvailble,
                    "P_vchOtherInfo",objAgncy.vchOtherInfo,
                    "P_intCreatedBy",objAgncy.CreatedBy,
                    "P_MSGOUT",string.Empty,
                    "P_bitReportSent",objAgncy.bitReportSent,
                    "P_intAgencyId",objAgncy.intAgencyId,
                    "P_intApprove",objAgncy.intApprove,
                    "P_dtmContractFrom",objAgncy.dtmContractFrom,
                    "P_dtmContractTo",objAgncy.dtmContractTo,
                    "P_ListOff", objAgncy.listOff == null? "" : objAgncy.listOff.SerializeToXMLString(),
                    "P_vchVerifiedRemark",objAgncy.vchVerifiedRemark,
                    "P_vchVerifiedFile",objAgncy.vchVerifiedFile,
                    "P_bitVehicleHired",objAgncy.bitVehicleHired,
                    "P_vchApproveRemark",objAgncy.vchApproveRemark
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_AFF_MANAGE_Agency_Registration", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();


        }


        public string ManageTouristStatistic(AgencyRegistration objAgncy)
        {

            try
            {


                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objAgncy.Action,
                    "P_intCreatedBy",objAgncy.CreatedBy,
                    "P_MSGOUT",string.Empty,
                    "P_intMonth",objAgncy.intMonth,
                    "P_intYear",objAgncy.intYear,
                    "P_intDomesticVisitor",objAgncy.intDomesticVisitor,
                    "P_intInterVisitor",objAgncy.intInterVisitor
                   
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_AFF_MANAGE_Tour_Statistic", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();


        }


        public List<state> GetState(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<state> list = new List<state>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION", arr);
                list = reader.DataReaderMapToList<state>(MappingDirection.Auto);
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


        // Added by Subhashree Chinaray on 11-08-2017
        public List<state> GetGSTINState(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<state> list = new List<state>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_intStateID", objAffl.StateID };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_VIEW_AGENT_AFFILIATION_DETAILS", arr);
                list = reader.DataReaderMapToList<state>(MappingDirection.Auto);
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


        public List<District> GetDistrict(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<District> list = new List<District>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION", arr);
                list = reader.DataReaderMapToList<District>(MappingDirection.Auto);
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

        public List<Location> GetLocation(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<Location> list = new List<Location>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTDISTRICTID", objAffl.DistrictID };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION", arr);
                list = reader.DataReaderMapToList<Location>(MappingDirection.Auto);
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

        public List<Facility> GetFacility(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<Facility> list = new List<Facility>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTDISTRICTID", objAffl.DistrictID };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION", arr);
                list = reader.DataReaderMapToList<Facility>(MappingDirection.Auto);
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

        public List<RoomType_Tariff> GetRoomType(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<RoomType_Tariff> list = new List<RoomType_Tariff>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTDISTRICTID", objAffl.DistrictID };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION", arr);
                list = reader.DataReaderMapToList<RoomType_Tariff>(MappingDirection.Auto);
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

        public List<Bank> GetBank(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<Bank> list = new List<Bank>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTDISTRICTID", objAffl.DistrictID };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION", arr);
                list = reader.DataReaderMapToList<Bank>(MappingDirection.Auto);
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

        public List<HotelAffiliationE> GetHotelAffiliation(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<HotelAffiliationE> list = new List<HotelAffiliationE>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTPROPERTYID", objAffl.PropertyID, "P_vchapplicationno", objAffl.vchapplicationno, "p_pageNo", objAffl.PageNo, "p_pageSize", objAffl.PageSize, "P_dtmContractStarteddt", objAffl.dtmcontractstarteddt, "P_dtmContractEndeddt", objAffl.dtmcontractendeddt, "P_intAffilId", objAffl.intaffilid,
                "P_intPaymentSts",objAffl.intPaymentSts,"P_intApprovalSts",objAffl.intApprovalSts,"P_IntServiceId",objAffl.intlevelid };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_VIEW_HOTEL_AFFILIATION_DETAILS", arr);
                list = reader.DataReaderMapToList<HotelAffiliationE>(MappingDirection.Auto);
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
        public List<RoomType_Tariff> GetHotelAffiliationRoom(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<RoomType_Tariff> list = new List<RoomType_Tariff>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTPROPERTYID", objAffl.PropertyID, "P_vchapplicationno", objAffl.vchapplicationno };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_VIEW_HOTEL_AFFILIATION_DETAILS", arr);
                list = reader.DataReaderMapToList<RoomType_Tariff>(MappingDirection.Auto);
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

        //----------------------------------------------------------------------------------Transport Affiliation
        public List<Category> GetCategory(TransportAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<Category> list = new List<Category>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_intCategoryId", objAffl.intCategoryId, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_TRANSPORT_AFFILIATION", arr);
                list = reader.DataReaderMapToList<Category>(MappingDirection.Auto);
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

        public List<SubCategory> GetSubCategory(TransportAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<SubCategory> list = new List<SubCategory>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_intCategoryId", objAffl.intCategoryId, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_TRANSPORT_AFFILIATION", arr);
                list = reader.DataReaderMapToList<SubCategory>(MappingDirection.Auto);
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

        public List<City> GetCity(TransportAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<City> list = new List<City>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_intCategoryId", objAffl.intCategoryId,"P_intState",objAffl.StateID };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_TRANSPORT_AFFILIATION", arr);
                list = reader.DataReaderMapToList<City>(MappingDirection.Auto);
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


        public string ManageTransportAffiliation(TransportAffiliationE objAffl)
        {
            try
            {
                if (objAffl.vchCAFNo == "")
                {
                    cafnumber = "NA";
                }
                else
                {
                    cafnumber = objAffl.vchCAFNo;
                }
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objAffl.Action,
                    "P_intCategoryId",objAffl.intCategoryId,
                    "P_intTransporterId",objAffl.PropertyID,
                    "P_vchTransporterName", objAffl.vchTransporterName,
                    "P_vchAddress",objAffl.vchAddress,
                    "P_vchContactPerson",objAffl.vchContactPerson,
                    "P_vchMob",objAffl.vchMob,
                    "P_vchSTDPho",objAffl.vchSTDPho,
                    "P_vchPhone",objAffl.vchPhone,
                    "P_vchSTDF",objAffl.vchSTDF,
                    "P_vchFax", objAffl.vchFax,
                    "P_vchEmailId",objAffl.vchEmailId,
                    "P_vchAggrementNo",objAffl.vchAggrementNo,
                    "P_vchContractFrom",objAffl.vchContractFrom,
                    "P_vchContractTo",objAffl.vchContractTo,
                    "P_intState",objAffl.StateID,
                    "P_intCity",objAffl.intCity,
                    "P_intPin", objAffl.intPin,
                    "P_vchDescp",objAffl.vchDescp,
                    "P_vchAccountNo",objAffl.vchAccountNo,
                    
                    "P_intBankNm",objAffl.intBankId,
                    "P_vchBranchNm",objAffl.vchBranchNm,
                    "P_VCHIFSC",objAffl.vchIFSC,
                    "P_intIfCertified",objAffl.intIfCertified,
                    "P_vchServiceTaxDocNo",objAffl.vchServiceTaxDocNo,
                    "P_vchPanCardDocNo",objAffl.vchPanCardDocNo,
                    "MYTABLEVEHICLE",objAffl.listVehicel==null?"":objAffl.listVehicel.SerializeToXMLString(),
                    //"MYTABLEFACILITY",objAffl.listFacility==null?"":lstf.SerializeToXMLString(),
                    
                    "MYTABLEDOCUMENT",objAffl.listDocumnt==null?"":objAffl.listDocumnt.SerializeToXMLString(),
                   
                    "P_vchLabourDocNo",objAffl.vchLabourDocNo,
                    "P_vchAdditionalDocNo",objAffl.vchAdditionalDocNo,
                    "P_intNoofApproval",objAffl.intNoofApproval,
                    "P_intlevelid",objAffl.intlevelid,
                    "P_vchapplicationno",objAffl.vchApplicationNo ,
                    "P_intPaymentSts",0,
                    "P_INTAPPROVALSTS",objAffl.intApprovalSts,
                    "P_dtmApproveddt",objAffl.dtmapproveddt,
                    "P_dtmContractStarteddt",objAffl.dtmcontractstarteddt,
                    "P_dtmContractEndeddt",objAffl.dtmcontractendeddt,
                    "P_dcmAmount",objAffl.amount,
                    "P_vchRemark",objAffl.vchRemark,
                    "P_intAfflId",objAffl.intaffilId,
                    "P_intBlockSts",objAffl.intBlockSts,
                    "P_vchBlockUnblockRemrk",objAffl.vchBlockRemrk,
                    "P_dtEffectiveDt",objAffl.vchEffectiveDt,
                    "P_PAGENO",objAffl.PageNo,
                    "P_PAGESIZE",objAffl.PageSize,
                    "P_intCreatedBy", objAffl.CreatedBy,
                    "P_intCountryId",objAffl.intCountryId,
					"P_vchCity",objAffl.vchCity,
                    "P_MSGOUT",string.Empty,
                    "P_vchCAFNo",cafnumber
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_AFF_MANAGE_TRANSPORT_AFFILIATION", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();


        }
        public List<TransportAffiliationE> GetTransportAffiliation(TransportAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<TransportAffiliationE> list = new List<TransportAffiliationE>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTPROPERTYID", objAffl.PropertyID, "P_vchapplicationno", objAffl.vchApplicationNo, "p_pageNo", objAffl.PageNo, "p_pageSize", objAffl.PageSize, "P_intAffilId", objAffl.intaffilId,
             "P_intPaymentSts",objAffl.intPaymentSts,"P_intApprovalSts",objAffl.intApprovalSts,"P_dtmContractStarteddt",objAffl.dtmcontractstarteddt,"P_dtmContractEndeddt",objAffl.dtmcontractendeddt};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_VIEW_TRANSPORT_AFFILIATION_DETAILS", arr);
                list = reader.DataReaderMapToList<TransportAffiliationE>(MappingDirection.Auto);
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

        public string ManageAgentAffiliation(AgentAffiliationE objAffl)
        {
            try
            {

                if (objAffl.vchCAFNo == "")
                {
                    cafnumber = "NA";
                }
                else
                {
                    cafnumber = objAffl.vchCAFNo;
                }
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objAffl.Action,
                    "P_intAgentID",objAffl.PropertyID,
                    "P_vchAgentName",objAffl.vchAgentName,
                    "P_vchAddress", objAffl.vchAddress,
                    "P_vchContactPerson",objAffl.vchContactPerson,
                    "P_vchMobileNo",objAffl.vchMobileNo,
                    "P_vchLandLineSTDCode",objAffl.vchLandLineSTDCode,
                    "P_vchLandLineNumber",objAffl.vchLandLineNumber,
                    "P_vchFaxSTDCode",objAffl.vchFaxSTDCode,
                    "P_vchFaxNumber",objAffl.vchFaxNumber,
                    "P_vchEmailID", objAffl.vchEmailID,
                    "P_vchRegistrationNo",objAffl.vchRegistrationNo,
                    "P_intStateID",objAffl.StateID,
                    "P_intDistrictID",objAffl.intDistrictID,
                    "P_intLocationID",objAffl.intLocationID,
                    "P_vchPIN",objAffl.vchPIN,
                    "P_vchVehicleFleetDetails",objAffl.vchVehicleFleetDetails,
                    "P_vchContractAgreementNo",objAffl.vchContractAgreementNo,
                    "P_vchAccountNo",objAffl.vchAccountNo,
                    "P_intBankID",objAffl.intBankID,
                    "P_vchBranchName",objAffl.vchBranchName,
                    "P_vchIFSCCode",objAffl.vchIFSC,
                    "P_vchFacilityProvidedToTourist", WebUtility.HtmlDecode(objAffl.vchFacilityProvidedToTourist),
                    "P_intBlockSts",objAffl.intBlockSts,
                    "P_vchBlockUnblockRemrk",objAffl.vchBlockRemrk,
                    "P_dtEffectiveDt",objAffl.vchEffectiveDt,
                    "P_intApprovalSts",objAffl.vchApprovests,
                    "P_intAgentTypeId",1,
                    "P_intNoofApproval",objAffl.intNoofApproval,
                    "P_intlevelid",objAffl.intlevelid,
                    "P_intdesigid",objAffl.intdesigid,
                    "P_vchapplicationno",objAffl.vchapplicationNo,
                    "P_intPaymentSts",objAffl.vchPaymentSts,
                    "P_dtmApproveddt",objAffl.dtmapproveddt,
                    "P_dtmContractStarteddt",objAffl.dtmcontractstarteddt,
                    "P_dtmContractEndeddt",objAffl.dtmcontractendeddt,
                    "P_dcmAmount",objAffl.amount,
                    "P_vchRemark",objAffl.vchRemark,
                    "P_intAfflId",objAffl.intaffilId,
                    "P_vchVehicleFleetDetails",objAffl.vchVehicleFleetDetails,
                    "P_vchRegistrationNo",objAffl.vchRegistrationNo,
                    "P_PAGENO",objAffl.PageNo,
                    "P_PAGESIZE",objAffl.PageSize,
                    "P_intCreatedBy", objAffl.CreatedBy,
                    "P_intCountryId",objAffl.intCountryId,
					"P_vchCity",objAffl.vchCity,
                    "P_vchServiceTaxDocuNo",objAffl.vchServiceTaxDocuNo,
                    "P_vchServiceTaxFile",objAffl.vchServiceTaxFile,
                    "P_vchPanCardDocuNo",objAffl.vchPanCardDocuNo,
                    "P_vchPanCardFile",objAffl.vchPanCardFile,
                    "P_vchLabourLicDocuNo",objAffl.vchLabourLicDocuNo,
                    "P_vchLabourLicFile",objAffl.vchLabourLicFile,
                    "P_vchOtherDocuNo",objAffl.vchOtherDocuNo,
                    "P_vchOtherFile",objAffl.vchOtherFile,
                    "P_MSGOUT",string.Empty,
                    "P_vchCAFNo",cafnumber,
                    "P_vchOfceAddressProofFile",objAffl.vchOfceAddressProofFile,	 
                    "P_vchRegUnderDeptTourismNo",objAffl.vchRegUnderDeptTourismNo,	
                    "P_vchRegUnderDeptTourismFile",objAffl.vchRegUnderDeptTourismFile,
                    "P_vchRegUnderShpEstabNo",objAffl.vchRegUnderShpEstabNo,    
                    "P_vchRegUnderShpEstabFile" ,objAffl.vchRegUnderShpEstabFile,
                    "P_bitUnderDeptTourism",objAffl.bitUnderDeptTourism,
                    "P_intRegUnderDeptTourismStateId",objAffl.intRegUnderDeptTourismStateId,
                    // Added by subhashree chinaray on 11-08-2017
                    "P_vchAadharNo",objAffl.vchAadharNo,
                    "P_intGstinStateId",objAffl.intGstinStateId,
                    "P_vchStateCode",objAffl.vchStateCode,
                    "P_vchGSTINNo",objAffl.vchGSTINNo,
                    "P_vchGSTINFileNm",objAffl.vchGSTINFileNm,
                    "P_vchSignedCertiNm",objAffl.vchSignedCertiNm,
                    "P_intCityID",objAffl.intCityID
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();

        }

        public List<AgentAffiliationE> GetAgentAffiliation(AgentAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<AgentAffiliationE> list = new List<AgentAffiliationE>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTPROPERTYID", objAffl.PropertyID, "P_vchapplicationno", objAffl.vchapplicationNo, "p_pageNo", objAffl.PageNo, "p_pageSize", objAffl.PageSize, "P_dtmContractStarteddt", objAffl.dtmcontractstarteddt, "P_dtmContractEndeddt", objAffl.dtmcontractendeddt, "P_intAffilId", objAffl.intaffilId,
            "P_intPaymentSts",objAffl.vchPaymentSts,"P_intApprovalSts",objAffl.vchApprovests};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_AFF_VIEW_AGENT_AFFILIATION_DETAILS]", arr);
                list = reader.DataReaderMapToList<AgentAffiliationE>(MappingDirection.Auto);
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

        public List<AgentAffiliationE> GetTIC(AgentAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<AgentAffiliationE> list = new List<AgentAffiliationE>();

            object[] arr = new object[] { "P_ACTIONCODE", objAffl.Action, "P_STATE", objAffl.StateID, "P_CITY", objAffl.intCityID, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_MANAGE_TIC", arr);
                list = reader.DataReaderMapToList<AgentAffiliationE>(MappingDirection.Auto);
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


        public List<AgentAffiliationE> GetAgentAffiliationPaymentDtl(AgentAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<AgentAffiliationE> list = new List<AgentAffiliationE>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_INTPROPERTYID", objAffl.PropertyID, "P_vchapplicationno", objAffl.vchapplicationNo, "p_pageNo", objAffl.PageNo, "p_pageSize", objAffl.PageSize, "P_dtmContractStarteddt", objAffl.dtmcontractstarteddt, "P_dtmContractEndeddt", objAffl.dtmcontractendeddt, "P_intAffilId", objAffl.intaffilId,
            "P_intPaymentSts",objAffl.vchPaymentSts,"P_intApprovalSts",objAffl.vchApprovests,"P_intStateID",objAffl.StateID,"P_intCityID",objAffl.intCityID};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_AFF_VIEW_AGENT_AFFILIATION_Payment_DETAILS]", arr);
                list = reader.DataReaderMapToList<AgentAffiliationE>(MappingDirection.Auto);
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
        public string ManageAgentBlockUnblock(AgentAffiliationE objAgent)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objAgent.Action,
                    "P_intBlockSts",objAgent.intBlockSts,
                    "P_vchBlockRemrk",objAgent.vchBlockRemrk,
                    "P_vchUnblockRmrk",objAgent.vchUnblockRmrk,
                    "P_dtUnBlockedEffectiveDt",objAgent.vchEffectiveDt,
                    "P_intAgentID",objAgent.PropertyID,
                    "P_dtBlockedEffectiveDt	",objAgent.vchBlockEffectiveDt,
                    "P_INTCREATEDBY",objAgent.CreatedBy
                    
                    
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TA_BLOCK_UNBLOCK", out param, objArray).ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }

        public string ManageAffiliationConfiguration(HotelAffiliationE objAffl)
        {

            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objAffl.Action,
                    "P_intConfigId",objAffl.intaffilid,
                    "P_intAffilTypeId",objAffl.intDocumentType,
                    "P_dtmEffectiveFrom",objAffl.dtmcontractstarteddt,
                    "P_dcmAffiliFee",objAffl.amount,
                    "P_INTCREATEDBY",objAffl.CreatedBy
                    
                    
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_Aff_ManageAffFeeConfig", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                objAffl = null;
            }
            return param.ToString();
        }

        public List<HotelAffiliationE> GetAffiliationConfiguration(HotelAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<HotelAffiliationE> list = new List<HotelAffiliationE>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_intConfigId", objAffl.intaffilid, "P_intAffilTypeId", objAffl.intDocumentType, 
                "p_pageNo", objAffl.PageNo, "p_pageSize", objAffl.PageSize};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Aff_ManageAffFeeConfig", arr);
                list = reader.DataReaderMapToList<HotelAffiliationE>(MappingDirection.Auto);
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

        public List<AgencyRegistration> GetAgencyRegistration(AgencyRegistration objAgent)
        {
            SqlDataReader reader;
            List<AgencyRegistration> list = new List<AgencyRegistration>();

            object[] arr = new object[] { "p_chraction", objAgent.Action, "P_intAgencyId", objAgent.intAgencyId, "P_vchAgencyRegNo", objAgent.vchAgencyRegNo, 
                "p_pageNo", objAgent.PageNo, "p_pageSize", objAgent.PageSize};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_Agency_Registration", arr);
                list = reader.DataReaderMapToList<AgencyRegistration>(MappingDirection.Auto);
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

        public List<AgencyRegistration> GetTouristStatistic(AgencyRegistration objAgent)
        {
            SqlDataReader reader;
            List<AgencyRegistration> list = new List<AgencyRegistration>();

            object[] arr = new object[] { "p_chraction", objAgent.Action, "P_intStatisticId", objAgent.intStatisticId, "P_intMonth", objAgent.intMonth,"P_intYear",objAgent.intYear, 
                "p_pageNo", objAgent.PageNo, "p_pageSize", objAgent.PageSize};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_AFF_MANAGE_Tour_Statistic", arr);
                list = reader.DataReaderMapToList<AgencyRegistration>(MappingDirection.Auto);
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

        public string ManageDeemedApproval(AgentAffiliationE objAffl)
        {
            try
            {

                object[] objArray = new object[] {             
                    "P_CHRACTION", objAffl.Action,
                    "P_intAgentID",objAffl.PropertyID,
                    "P_vchAgentName",objAffl.vchAgentName,
                    "P_vchAddress", objAffl.vchAddress
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_AFF_MANAGE_Deemed_Approval_AGENT_AFFILIATION", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();

        }

        public string ManageAgentAffiliationProfile(AgentAffiliationE objAffl)
        {
            try
            {

                if (objAffl.vchCAFNo == "")
                {
                    cafnumber = "NA";
                }
                else
                {
                    cafnumber = objAffl.vchCAFNo;
                }
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objAffl.Action,
                    "P_intAgentID",objAffl.PropertyID,
                    "P_vchAgentName",objAffl.vchAgentName,
                    "P_vchAddress", objAffl.vchAddress,
                    "P_vchContactPerson",objAffl.vchContactPerson,
                    "P_vchMobileNo",objAffl.vchMobileNo,
                    "P_vchLandLineSTDCode",objAffl.vchLandLineSTDCode,
                    "P_vchLandLineNumber",objAffl.vchLandLineNumber,
                    "P_vchFaxSTDCode",objAffl.vchFaxSTDCode,
                    "P_vchFaxNumber",objAffl.vchFaxNumber,
                    "P_vchEmailID", objAffl.vchEmailID,
                    "P_vchRegistrationNo",objAffl.vchRegistrationNo,
                    "P_intStateID",objAffl.StateID,
                    "P_intDistrictID",objAffl.intDistrictID,
                    "P_intLocationID",objAffl.intLocationID,
                    "P_vchPIN",objAffl.vchPIN,
                    "P_vchVehicleFleetDetails",objAffl.vchVehicleFleetDetails,
                    "P_vchContractAgreementNo",objAffl.vchContractAgreementNo,
                    "P_vchAccountNo",objAffl.vchAccountNo,
                    "P_intBankID",objAffl.intBankID,
                    "P_vchBranchName",objAffl.vchBranchName,
                    "P_vchIFSCCode",objAffl.vchIFSC,
                    "P_vchFacilityProvidedToTourist", WebUtility.HtmlDecode(objAffl.vchFacilityProvidedToTourist),                    
                    "P_vchBlockUnblockRemrk",objAffl.vchBlockRemrk,
                    "P_dtEffectiveDt",objAffl.vchEffectiveDt,
                    "P_intAgentTypeId",1,
                    "P_intNoofApproval",objAffl.intNoofApproval,
                    "P_intlevelid",objAffl.intlevelid,
                    "P_intdesigid",objAffl.intdesigid,
                    "P_vchapplicationno",objAffl.vchapplicationNo,
                    "P_intAfflId",objAffl.intaffilId,
                    "P_vchVehicleFleetDetails",objAffl.vchVehicleFleetDetails,
                    "P_vchRegistrationNo",objAffl.vchRegistrationNo,
                    "P_PAGENO",objAffl.PageNo,
                    "P_PAGESIZE",objAffl.PageSize,
                    "P_intCreatedBy", objAffl.CreatedBy,
                    "P_intCountryId",objAffl.intCountryId,
					"P_vchCity",objAffl.vchCity,
                    "P_vchServiceTaxDocuNo",objAffl.vchServiceTaxDocuNo,
                    "P_vchServiceTaxFile",objAffl.vchServiceTaxFile,
                    "P_vchPanCardDocuNo",objAffl.vchPanCardDocuNo,
                    "P_vchPanCardFile",objAffl.vchPanCardFile,
                    "P_vchLabourLicDocuNo",objAffl.vchLabourLicDocuNo,
                    "P_vchLabourLicFile",objAffl.vchLabourLicFile,
                    "P_vchOtherDocuNo",objAffl.vchOtherDocuNo,
                    "P_vchOtherFile",objAffl.vchOtherFile,
                    "P_MSGOUT",string.Empty,
                    "P_vchCAFNo",cafnumber,
                    "P_vchOfceAddressProofFile",objAffl.vchOfceAddressProofFile,	 
                    "P_vchRegUnderDeptTourismNo",objAffl.vchRegUnderDeptTourismNo,	
                    "P_vchRegUnderDeptTourismFile",objAffl.vchRegUnderDeptTourismFile,
                    "P_vchRegUnderShpEstabNo",objAffl.vchRegUnderShpEstabNo,    
                    "P_vchRegUnderShpEstabFile" ,objAffl.vchRegUnderShpEstabFile,
                    "P_bitUnderDeptTourism",objAffl.bitUnderDeptTourism,
                    "P_intRegUnderDeptTourismStateId",objAffl.intRegUnderDeptTourismStateId,
                    // Added by subhashree chinaray on 11-08-2017
                    "P_vchAadharNo",objAffl.vchAadharNo,
                    "P_intGstinStateId",objAffl.intGstinStateId,
                    "P_vchStateCode",objAffl.vchStateCode,
                    "P_vchGSTINNo",objAffl.vchGSTINNo,
                    "P_vchGSTINFileNm",objAffl.vchGSTINFileNm,
                    "P_vchSignedCertiNm",objAffl.vchSignedCertiNm,
                    "P_intCityID",objAffl.intCityID,
                    "P_numAmount",objAffl.amount,
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_AFF_MANAGE_AGENT_Profile_AFFILIATION", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();

        }

        public List<AgentAffiliationE> GetAgentAffiliationForProfileEditPermit(AgentAffiliationE objAffl)
        {
            SqlDataReader reader;
            List<AgentAffiliationE> list = new List<AgentAffiliationE>();

            object[] arr = new object[] { "P_CHRACTION", objAffl.Action, "P_intAgentID", objAffl.PropertyID, "P_intAfflId",objAffl.intaffilId, "P_vchapplicationno", objAffl.vchapplicationNo, "p_pageNo", objAffl.PageNo, "p_pageSize", objAffl.PageSize, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_AFF_MANAGE_AGENT_Profile_AFFILIATION]", arr);
                list = reader.DataReaderMapToList<AgentAffiliationE>(MappingDirection.Auto);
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


    

