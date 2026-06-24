using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Customercare;
using JTDC.DAL.Data;
using System.Data.SqlClient;
using System.Data;
using System.IO;

namespace JTDC_DAL.CustomerCare
{
    public class CustomerCareDAL : ICustomerCareDAL
    {
        #region Feedback Management
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        FeedbackE objfeedback = new FeedbackE();
        public string PHPManageFeedback(FeedbackE objfeedback)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objfeedback.Action,
                    "P_intFeedbackId",objfeedback.FeedbackId,
                    "P_vchTokenId",objfeedback.TokenId,
                    "P_vchName",objfeedback.Name,
                    "P_vchEmailId", objfeedback.EmailId,
                    "P_vchPhone",objfeedback.Phone,
                    "p_vchSubject",objfeedback.Subjectt,
                    "P_vchFeedback",objfeedback.Feedback,
                    "P_intCreatedBy", objfeedback.CreatedBy,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_CC_ManageFeedback", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }

        public List<FeedbackE> GetFeedbackList(FeedbackE objfeedback)
        {
            SqlDataReader reader;
            List<FeedbackE> list = new List<FeedbackE>();
            if (objfeedback.TokenId == null)
            {
                objfeedback.TokenId ="";
            }

            object[] arr = new object[] { "P_CHRACTION", objfeedback.Action, "P_vchTokenId", objfeedback.TokenId, "p_pageNo", objfeedback.PageNo, "p_pageSize", objfeedback.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageFeedback", arr);
                list = reader.DataReaderMapToList<FeedbackE>(MappingDirection.Auto);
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
        
          public List<FeedbackE> PHPGetFeedbackList(FeedbackE objfeedback)
        {
            SqlDataReader reader;
            List<FeedbackE> list = new List<FeedbackE>();
            if (objfeedback.TokenId == null)
            {
                objfeedback.TokenId = "";
            }

            object[] arr = new object[] { "P_CHRACTION", objfeedback.Action, "P_vchTokenId", objfeedback.TokenId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageFeedback", arr);
                list = reader.DataReaderMapToList<FeedbackE>(MappingDirection.Auto);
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




          public string ManageFeedback(FeedbackE objfeedback)
          {
              try
              {
                  object[] objArray = new object[] { 
            
                    //"P_CHRACTION", objfeedback.Action,
                    //"P_VCHFEEDBACK",azobjfeedback.Feedback,
                    //"P_intCreatedBy", objfeedback.CreatedBy,
                    //"P_MSGOUT",string.Empty
                    //};


                  
                    "P_CHRACTION", objfeedback.Action,
                    "P_intFeedbackId",objfeedback.FeedbackId,
                    "P_vchTokenId",objfeedback.TokenId,
                    "P_vchName",objfeedback.Name,
                    "P_vchEmailId", objfeedback.EmailId,
                    "P_vchPhone",objfeedback.Phone,
                    "p_vchSubject",objfeedback.Subjectt,
                    "P_vchFeedback",objfeedback.Feedback,
                    "P_intCreatedBy", objfeedback.CreatedBy,
                    "P_MSGOUT",string.Empty};

                  RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_CC_ManageFeedback", out param, objArray).ToString();
              }
              catch (Exception ex)
              {
                  throw new Exception(ex.Message.ToString());
              }
              return param.ToString();
          }


        #endregion

        #region RTI Management

        public string PHPManageRTI(RTIE objRTI)
        {

            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objRTI.Action,
                    "P_intRTI",objRTI.RTIId,
                    "P_vchTokenId",objRTI.TokenId,
                    "P_vchApplicantNm",objRTI.ApplicantName,
                    "P_chrGender", objRTI.Gender,
                    "P_vchAddress",objRTI.Addresss,
                    "P_vchPincode",objRTI.Pincode,
                    "P_intCountry",objRTI.Country,
                    "P_vchCountryName",objRTI.CountryName,
                    "P_intStateId",objRTI.RTIstateid,
                    "P_vchPhone",objRTI.Phone,
                    "P_vchMobile", objRTI.Mobile,
                    "P_vchEmailid",objRTI.EmailId,
                    "P_intIdentityType",objRTI.IdentityId,
                    "P_vchIdentityFile",objRTI.IdentityFileName,
                    "P_intCitizen",objRTI.Citizen,
                    "P_intBPL",objRTI.BPL,
                    "P_vchBPLcardNo",objRTI.BPLCardNo,
                    "p_vchIssueYr", objRTI.IssueYr,
                    "p_vchIssueAuth",objRTI.IssueAuth,
                    "P_vchBPLFile",objRTI.BPLFileName,
                    "P_vchSubject",objRTI.Subjectt,
                    "P_vchInformation",objRTI.Information,
                    "P_vchDOC",objRTI.DOCUFileName,
                    
                    "P_dtmFromdt",objRTI.Fromdt,
                    "p_dtmTodt",objRTI.Todt,
                    "P_vchUploadedGuideLineFile",objRTI.UploadedGuideLine,
                     "P_intPIOType",objRTI.intPIOType,
                    "P_intCreatedBy", objRTI.CreatedBy,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_CC_ManageRTI", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();


        }

        public List<RTIE> PHPGetRTIList(RTIE objRTI)
        {
            SqlDataReader reader;
            List<RTIE> list = new List<RTIE>();
            if (objRTI.TokenId == null)
            {
                objRTI.TokenId = "";
            }

            object[] arr = new object[] { "P_CHRACTION", objRTI.Action, "P_vchTokenId", objRTI.TokenId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageRTI", arr);
                list = reader.DataReaderMapToList<RTIE>(MappingDirection.Auto);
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

        public List<RTIstate> PHPGetRTIStateList(RTIE objRTI)
        {
            SqlDataReader reader;
            List<RTIstate> list = new List<RTIstate>();
           
            object[] arr = new object[] { "P_CHRACTION", objRTI.Action,};
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageRTI", arr);
                list = reader.DataReaderMapToList<RTIstate>(MappingDirection.Auto);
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

        }//--------------------------RTI State

        public List<RTIStatus> PHPGetRTIIStatusList(RTIE objRTI)
        {
            SqlDataReader reader;
            List<RTIStatus> list = new List<RTIStatus>();

            object[] arr = new object[] { "P_CHRACTION", objRTI.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageRTI", arr);
                list = reader.DataReaderMapToList<RTIStatus>(MappingDirection.Auto);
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

        }//-----------------------RTI Status
        public List<RTIIdentity> PHPGetRTIIdentityList(RTIE objRTI)
        {
            SqlDataReader reader;
            List<RTIIdentity> list = new List<RTIIdentity>();

            object[] arr = new object[] { "P_CHRACTION", objRTI.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageRTI", arr);
                list = reader.DataReaderMapToList<RTIIdentity>(MappingDirection.Auto);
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

        }//--------------------RTI Identity



        public List<RTIE> GetRTIDetailList(RTIE objRTI)
        {
            SqlDataReader reader;
            List<RTIE> list = new List<RTIE>();
            if (objRTI.RTIId == null)
            {
                objRTI.RTIId = 0;
            }

            object[] arr = new object[] { "P_CHRACTION", objRTI.Action, "P_intRTI", objRTI.RTIId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageRTI", arr);
                list = reader.DataReaderMapToList<RTIE>(MappingDirection.Auto);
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




        public List<RTIE> GetRTIList(RTIE objRTI)
        {
            SqlDataReader reader;
            List<RTIE> list = new List<RTIE>();
            if (objRTI.TokenId == null)
            {
                objRTI.TokenId = "";
            }

            object[] arr = new object[] { "P_CHRACTION", objRTI.Action, "P_vchTokenId", objRTI.TokenId, "P_dtmFromdt", objRTI.Fromdt, "p_dtmTodt", objRTI.Todt, "P_intUGLineId", objRTI.RTIId, "p_pageNo", objRTI.PageNo, "p_pageSize", objRTI.PageSize, "P_intPIOType", objRTI.intPIOType, "P_intDesigId", objRTI.DesigId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageRTI", arr);
                list = reader.DataReaderMapToList<RTIE>(MappingDirection.Auto);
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
        }//--------------------RTI List


        public string TakeAction(RTIE objRTI)
        {
            try
            {
                object[] objArray = new object[] { 
            
                   
                    "P_CHRACTION", objRTI.Action,
                    "P_intRTI",objRTI.RTIId,
                    "P_vchTokenId",objRTI.TokenId,
                    "P_vchEmailid",objRTI.EmailId,
                    "P_vchInformation",objRTI.Information,
                    "P_intStatusId",objRTI.StatusId,
                    "P_intActionToBeTakenBy",objRTI.ActionToBeTakenBy,
                    "P_dtmActionTackendt",objRTI.ActionTakendt,
                    "P_vchInformation",objRTI.ActionTakenInfo,
                    "P_intCreatedBy", objRTI.CreatedBy,
                    "P_VCHDOC",objRTI.DOCUFileName,
                    "P_MSGOUT",string.Empty
                    };
                 

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_CC_ManageRTI", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();

        } //-----------------------------Take Action RTI

        public List<ForwaredUser> GetRTIUserList(RTIE objRTI)//----------------------------------Get RTI User
        {
            SqlDataReader reader;
            List<ForwaredUser> list = new List<ForwaredUser>();

            object[] arr = new object[] { "P_CHRACTION", objRTI.Action };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageRTI", arr);
                list = reader.DataReaderMapToList<ForwaredUser>(MappingDirection.Auto);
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
        public List<RTIStatus> GetRTIIUserId(RTIE objRTI) //---------------------------------Get User Id on RTIID
        {
            SqlDataReader reader;
            List<RTIStatus> list = new List<RTIStatus>();

            object[] arr = new object[] { "P_CHRACTION", objRTI.Action,"P_intRTI",objRTI.RTIId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageRTI", arr);
                list = reader.DataReaderMapToList<RTIStatus>(MappingDirection.Auto);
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

        #region Complaint

        public List<ComplaintE> GetComplaintList(ComplaintE objComplaint)
        {
            SqlDataReader reader;
            List<ComplaintE> list = new List<ComplaintE>();
            if (objComplaint.TokenId == null)
            {
                objComplaint.TokenId = "";
            }

            object[] arr = new object[] { "P_CHRACTION", objComplaint.Action,
                                          "P_vchTokenId", objComplaint.TokenId,
                                          "P_intComplaintId", objComplaint.ComplaintId,
                                          "p_intStatusid",objComplaint.StatusId,
                                          "P_intComplaintCategId",objComplaint.ComplaintCategoryId,
                                          "P_dtmComplaintDate",objComplaint.ComplaintDt,
                                          "p_pageNo", objComplaint.PageNo, 
                                          "p_pageSize", objComplaint.PageSize 
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageComplaint", arr);
                list = reader.DataReaderMapToList<ComplaintE>(MappingDirection.Auto);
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

        public string ManageComplaint(ComplaintE objComplaint)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objComplaint.Action,
                    "P_intComplaintId",objComplaint.ComplaintId,
                    "P_vchTokenId",objComplaint.TokenId,
                    "P_intComplaintCategId",objComplaint.ComplaintCategoryId,
                    "P_vchComplaintName", objComplaint.ComplaintName,
                    "P_chrGender",objComplaint.Gender,
                    "P_intCountryId",objComplaint.CountryId,
                    "P_intStateId",objComplaint.StateId,
                    "P_intDistId",objComplaint.DistId,
                    "P_vchAddress",objComplaint.Addess,
                    "P_vchEmailId", objComplaint.EmailId,
                    "P_vchPhone",objComplaint.Phone,
                    "P_dtmComplaintDate",objComplaint.ComplaintDt,
                    "P_vchComplaintDetail",objComplaint.ComplaintDetail,
                    "P_intActionToBeTakenBy",objComplaint.ActionToBeTakenBy,
                    "P_vchDOC",objComplaint.DocuFilename,
                    "P_intStatusId", objComplaint.StatusId,
                    "P_vchRemark",objComplaint.Remark,
                    "P_INTCREATEDBY", objComplaint.CreatedBy,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_CC_ManageComplaint", out param, objArray).ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();

        }

        public List<ForwaredUser> GetComplUserList(ComplaintE objCompl)//----------------------------------Get RTI User
        {
            SqlDataReader reader;
            List<ForwaredUser> list = new List<ForwaredUser>();

            object[] arr = new object[] { "P_CHRACTION", objCompl.Action };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageComplaint", arr);
                list = reader.DataReaderMapToList<ForwaredUser>(MappingDirection.Auto);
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
        public List<ComplainStatus> PHPGetComplStatusList(ComplaintE objCompl)
        {
            SqlDataReader reader;
            List<ComplainStatus> list = new List<ComplainStatus>();

            object[] arr = new object[] { "P_CHRACTION", objCompl.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageComplaint", arr);
                list = reader.DataReaderMapToList<ComplainStatus>(MappingDirection.Auto);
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

        }//-----------------------Complain Status

        public List<ComplainCategory> PHPGetComplCategoryList(ComplaintE objCompl)
        {
            SqlDataReader reader;
            List<ComplainCategory> list = new List<ComplainCategory>();

            object[] arr = new object[] { "P_CHRACTION", objCompl.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageComplaint", arr);
                list = reader.DataReaderMapToList<ComplainCategory>(MappingDirection.Auto);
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

        }//-----------------------Complain Category


        public List<ComplainDistrict> PHPGetComplDistList(ComplaintE objCompl)
        {
            SqlDataReader reader;
            List<ComplainDistrict> list = new List<ComplainDistrict>();

            object[] arr = new object[] { "P_CHRACTION", objCompl.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageComplaint", arr);
                list = reader.DataReaderMapToList<ComplainDistrict>(MappingDirection.Auto);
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

        }//-----------------------Complain District
        public List<ComplainStatus> GetComplaintStatusFromComplaintId(ComplaintE objComplaint)
        {
            SqlDataReader reader;
            List<ComplainStatus> list = new List<ComplainStatus>();

            object[] arr = new object[] { "P_CHRACTION", objComplaint.Action, "P_intComplaintId", objComplaint.ComplaintId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageComplaint", arr);
                list = reader.DataReaderMapToList<ComplainStatus>(MappingDirection.Auto);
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

        public List<ComplainStatus> GetComplStatusList(ComplaintE objCompl)
        {
            SqlDataReader reader;
            List<ComplainStatus> list = new List<ComplainStatus>();

            object[] arr = new object[] { "P_CHRACTION", objCompl.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_CC_ManageComplaint", arr);
                list = reader.DataReaderMapToList<ComplainStatus>(MappingDirection.Auto);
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

        }//-----------------------------------------Complain Status used for Admin
        #endregion


        public string MAXPHOTOID()
        {
            string maxid;
            try
            {
                maxid = Convert.ToString(SqlHelper.ExecuteScalar(connectionString, "USP_JTDC_MAXPHOTOID"));
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }


            return maxid;
        }



        #region Admin



        #region RTI



        public string ManageRTI(RTIE objRTI)
        {

            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objRTI.Action,
                    "P_intRTI",objRTI.RTIId,
                    "P_intUGLineId",objRTI.RTIId,
                    "P_vchTokenId",objRTI.TokenId,
                    "P_dtmFromdt",objRTI.Fromdt,
                    "p_dtmTodt",objRTI.Todt,
                    "P_vchUploadedGuideLineFile",objRTI.UploadedGuideLine,
                    "P_vchDOC",objRTI.DOCUFileName,
                    "P_intCreatedBy", objRTI.CreatedBy,
                    "P_intPIOType",objRTI.intPIOType,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_CC_ManageRTI", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();


        }//--------------------------------------------- Guideline Upload




        #endregion








        #endregion



        public List<GlobalLink> GetGLink(RTIE ObjCom)
        {
            SqlDataReader reader;
            List<GlobalLink> list = new List<GlobalLink>();

            object[] arr = new object[] { "PCHRACTION", ObjCom.Action, "PINTGLINKID",ObjCom.GLinkId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_VIEWLINK]", arr);
                list = reader.DataReaderMapToList<GlobalLink>(MappingDirection.Auto);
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

        public List<PrimaryLink> GetPLink(RTIE ObjCom)
        {
            SqlDataReader reader;
            List<PrimaryLink> list = new List<PrimaryLink>();

            object[] arr = new object[] { "PCHRACTION", ObjCom.Action, "PINTGLINKID",ObjCom.GLinkId  };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_VIEWLINK]", arr);
                list = reader.DataReaderMapToList<PrimaryLink>(MappingDirection.Auto);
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

        public List<Designation> GetDesignation(RTIE ObjCom)
        {
            SqlDataReader reader;
            List<Designation> list = new List<Designation>();

            object[] arr = new object[] { "PCHRACTION", ObjCom.Action, };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_VIEWLINK]", arr);
                list = reader.DataReaderMapToList<Designation>(MappingDirection.Auto);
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






        public string ManageComponent(RTIE ObjRTI)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "PCHRACTION", ObjRTI.Action,
                    "PINTGLINKID",ObjRTI.GLinkId,
                    "PINTPLINKID",ObjRTI.PLinkId,
                    "PVCHCOMP",ObjRTI.Component,
                    "PINTCOMPONENTID",ObjRTI.ComponentId,
                    "pintcreatedby",ObjRTI.CreatedBy,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_VIEWLINK", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }


        public List<RTIE> GetComponentList(RTIE ObjRTI)
        {
            SqlDataReader reader;
            List<RTIE> list = new List<RTIE>();

            object[] arr = new object[] { "PCHRACTION", ObjRTI.Action, "PINTGLINKID", ObjRTI.GLinkId, "PINTCOMPONENTID",ObjRTI.ComponentId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_VIEWLINK]", arr);
                list = reader.DataReaderMapToList<RTIE>(MappingDirection.Auto);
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


        public List<ComponentCls> GetComponent(RTIE ObjRTI)
        {
            SqlDataReader reader;
            List<ComponentCls> list = new List<ComponentCls>();

            object[] arr = new object[] { "PCHRACTION", ObjRTI.Action, "PINTPLINKID", ObjRTI.PLinkId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_VIEWLINK]", arr);
                list = reader.DataReaderMapToList<ComponentCls>(MappingDirection.Auto);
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


        public string ManageAuthoritySetting(RTIE ObjRTI)
        {
            DataTable dt;
            dt = ObjRTI.TagDesignationDT;
            dt.TableName = "mytable";
           
            try
            {

            using (StringWriter sw = new StringWriter())
            {
                dt.WriteXml(sw);
                ObjRTI.result = sw.ToString();
            }

            object[] objArray = new object[] { 
            
                    "P_CHR_ACTION", ObjRTI.Action,
                    "P_intGlinkId",ObjRTI.GLinkId,
                    "P_intPlinkId",ObjRTI.PLinkId,
                    "P_intComponentId",ObjRTI.ComponentId,
                    "P_INT_CREATEDBY",ObjRTI.CreatedBy,
                    "P_intNoOfApproval",ObjRTI.NoOfApproval,
                    "mytable",ObjRTI.result,
                    "P_CHR_OUTPUT",string.Empty
                    };

            RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_SETAPPROVAL", out param, objArray).ToString();
             }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
           public List<RTIE> EDITApproveAuthority(RTIE objRTI)
           {
               SqlDataReader reader;
            List<RTIE> list = new List<RTIE>();

            object[] arr = new object[] { "P_CHR_ACTION", objRTI.Action,"P_intGlinkId",objRTI.GLinkId, "PINTPLINKID", objRTI.PLinkId,"P_intComponentId",objRTI.ComponentId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_ASMIS_SETAPPROVAL]", arr);
                list = reader.DataReaderMapToList<RTIE>(MappingDirection.Auto);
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


           public DataSet EDITApproveAuthorityDs(RTIE objRTI)
           {
               SqlDataReader reader;
               DataSet ds;
               List<RTIE> list = new List<RTIE>();

               object[] arr = new object[] { "P_CHR_ACTION", objRTI.Action, "P_intGlinkId", objRTI.GLinkId, "P_intPlinkId", objRTI.PLinkId, "P_intComponentId", objRTI.ComponentId };
               try
               {
                   ds = (DataSet)SqlHelper.ExecuteDataset(connectionString, "[USP_JTDC_SETAPPROVAL]", arr);
                   //list = reader.DataReaderMapToList<RTIE>(MappingDirection.Auto);
               }
               catch (SqlException ex)
               {
                   throw new Exception(ex.Message.ToString());
               }
               finally
               {
                   reader = null;
               }
               return ds;

           }




           public List<RTIE> VIEWApproveAuthority(RTIE objRTI)
           {
               SqlDataReader reader;
               List<RTIE> list = new List<RTIE>();

               object[] arr = new object[] { "P_CHR_ACTION", objRTI.Action, "P_INT_APPROVALID", objRTI.ApprovalId, "P_PAGENO", objRTI.PageNo, "P_PAGESIZE", objRTI.PageSize };
               try
               {
                   reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_ASMIS_VIEWAPPROVAL]", arr);
                   list = reader.DataReaderMapToList<RTIE>(MappingDirection.Auto);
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


       


