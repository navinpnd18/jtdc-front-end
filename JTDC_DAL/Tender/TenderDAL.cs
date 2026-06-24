using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data; 

namespace JTDC_DAL
{
    public class TenderDAL : ITenderDAL
    {
        int RetValue = 0;
        string RetValu;
        object param = null;
        object outParam;
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;
        private SqlDataReader reader;
        private List<Tender> list;
        private List<Bidders> Bidderlist;
        private List<MandatoryDoc> objLlist;
        public string ManageTender(Tender objTender)
        {

            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_intTenderId",objTender.TenderId
	                                        ,"P_dtmTenderCreation",objTender.TenderCreationDate
                                            ,"P_vchCREATIONTIME",objTender.TenderCreationTime
	                                        ,"P_vchTenderNo",objTender.TenderNo
	                                        ,"P_vchWorkNo",objTender.WorkNo
	                                        ,"P_vchTenderType",objTender.TenderType
	                                        ,"P_intNoofStages",objTender.NoofStage
	                                        ,"P_intDocCategoryId",objTender.DocCategoryId
	                                        ,"P_vchTenderCalledFor",objTender.TenderCalledFor
	                                        ,"P_vchMobileNo",objTender.MobileNo
	                                        ,"P_vchEmailId",objTender.EmailId
	                                        ,"P_vchPhoneNo",objTender.PhoneNo
	                                        ,"P_decEstimatedCost",objTender.EstimatedCost
	                                        ,"P_decEMD",objTender.EMD
	                                        ,"P_decCostofBOQ",objTender.CostofBOQ
	                                        ,"P_decServiceCharge",objTender.ServiceCharge
	                                        ,"P_intRegion",objTender.Region
	                                        ,"P_intCOT",objTender.COT
	                                        ,"P_intMultipleSubmission",objTender.MultipleSubmission
	                                        ,"P_intGenUploadDocReq",objTender.GenUploadDocReq
	                                        ,"P_vchWorkDec",objTender.WorkDec
	                                        ,"P_vchRemarks",objTender.Remarks
	                                        ,"P_dtmTenderRequstFrom",objTender.TenderRequstFrom
	                                        ,"P_dtmTenderRequestTo",objTender.TenderRequestTo
	                                        ,"P_vchRequestTimeFrom",objTender.RequestTimeFrom
	                                        ,"P_vchRequestTimeTo",objTender.RequestTimeTo
	                                        ,"P_dtmBOQCreation",objTender.BOQCreation
	                                        ,"P_vchBOQTime",objTender.BOQTime
	                                        ,"P_dtmBidClar",objTender.BidClar
	                                        ,"P_vchBidClarTime",objTender.BidClarTime
	                                        ,"P_dtmTenderClosingFrom",objTender.TenderClosingFrom
	                                        ,"P_vchTenderClosingTime",objTender.TenderClosingTime
                                            ,"P_dtmGenBidOpen", objTender.GenBidOpen
											,"P_vchGenBidOpenTime",objTender.GenBidOpenTime
											,"P_dtmTechBidOpen",objTender.TechBidOpen
											,"P_vchTechBidOpenTime",objTender.TechBidOpenTime
	                                        ,"P_dtmCostBidOpen",objTender.CostBidOpen
	                                        ,"P_vchCostBidOpenTime",objTender.CostBidOpenTime
	                                        ,"P_intCreatedBy",objTender.CreatedBy
                                            //,"P_intBidType",objTender.BidType
                                            ,"p_intFinishStatus", objTender.FinishStatus
                                            //,"P_VCHREFNO",objTender.RefNo
                                            ,"P_VCHOUT",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_MANAGETENDER", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public string ManageUnappliedTender(Tender objTender)
        {
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_vchTenderNo",objTender.TenderNo
	                                        ,"P_intCreatedBy",objTender.CreatedBy
                                            ,"P_VCHOUT",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_MANAGEUNAPPLIEDTENDER", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewUnappliedTender(Tender objTender)
        {
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action,"P_INTTENDERTYPE",objTender.BidType,"p_intTenderId",objTender.TenderId
                                            ,"p_intPageNo",objTender.PageNo,"p_intpageSize",objTender.PageSize
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_MANAGEUNAPPLIEDTENDER", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public string ManageThreeBidTender(Tender objTender)
        {
            object outParam;
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_intTenderId",objTender.TenderId
	                                        ,"P_dtmTenderCreation",objTender.TenderCreationDate
	                                        ,"P_vchTenderNo",objTender.TenderNo
	                                        ,"P_vchWorkNo",objTender.WorkNo
	                                        ,"P_intProcurementId",objTender.ProcurementId
	                                        ,"P_intNoofStages",objTender.NoofStage
	                                        ,"P_intDocCategoryId",objTender.DocCategoryId
	                                        ,"P_vchTenderCalledFor",objTender.TenderCalledFor
	                                        ,"P_vchMobileNo",objTender.MobileNo
	                                        ,"P_vchEmailId",objTender.EmailId
	                                        ,"P_vchPhoneNo",objTender.PhoneNo
	                                        ,"P_decEstimatedCost",objTender.EstimatedCost
	                                        ,"P_decEMD",objTender.EMD
	                                        ,"P_decCostofBOQ",objTender.CostofBOQ
	                                        ,"P_decServiceCharge",objTender.ServiceCharge
	                                        ,"P_intRegion",objTender.Region
	                                        ,"P_intCOT",objTender.COT
	                                        ,"P_intMultipleSubmission",objTender.MultipleSubmission
	                                        ,"P_intGenUploadDocReq",objTender.GenUploadDocReq
	                                        ,"P_vchWorkDec",objTender.WorkDec
	                                        ,"P_vchRemarks",objTender.Remarks
	                                        ,"P_dtmTenderRequstFrom",objTender.TenderRequstFrom
	                                        ,"P_dtmTenderRequestTo",objTender.TenderRequestTo
	                                        ,"P_vchRequestTimeFrom",objTender.RequestTimeFrom
	                                        ,"P_vchRequestTimeTo",objTender.RequestTimeTo
	                                        ,"P_dtmBOQCreation",objTender.BOQCreation
	                                        ,"P_vchBOQTime",objTender.BOQTime
	                                        ,"P_dtmBidClar",objTender.BidClar
	                                        ,"P_vchBidClarTime",objTender.BidClarTime
	                                        ,"P_dtmTenderClosingFrom",objTender.TenderClosingFrom
	                                        ,"P_vchTenderClosingTime",objTender.TenderClosingTime
	                                        ,"P_dtmCostBidOpen",objTender.CostBidOpen
	                                        ,"P_vchCostBidOpenTime",objTender.CostBidOpenTime
                                            ,"P_dtmTechBidOpen",objTender.TechBidOpen
                                            ,"P_vchTechBidOpenTime",objTender.TechBidOpenTime
                                            ,"P_dtmGenBidOpen",objTender.GenBidOpen
                                            ,"P_vchGenBidOpenTime",objTender.GenBidOpenTime
	                                        ,"P_intCreatedBy",objTender.CreatedBy
                                            ,"P_VCHOUT",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_TEN_THREEBIDMANAGETENDER", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewTender(Tender objTender)
        {
            SqlDataReader reader;
            List<Tender> list = new List<Tender>();

            object[] arr = new object[] { "P_CHR_ACTION", objTender.Action, "P_INTBIDTYPE", objTender.BidType, "P_VCHTENDERNO", objTender.TenderNo, "P_intTenderId", objTender.TenderId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_TEN_VIEWTENDER", arr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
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

        public string ManageCurrentTender(CurTender objTender)
        {
            object[] objArr = new object[] {    "P_CHR_ACTION", objTender.Action
                                                ,"P_intTenderId",objTender.TenderId
                                                ,"P_NoofVenderRequested",objTender.NoofVenderRequested
                                                ,"P_NoofVenderRejected",objTender.NoofVenderRejected
                                                ,"P_NoofVenderReceived",objTender.NoofVenderReceived
                                                ,"P_NoofVenderSubmitted",objTender.NoofVenderSubmitted
                                                ,"P_NoofVenderWithdraw",objTender.NoofVenderWithdraw
                                                ,"P_VCHREMARKS",objTender.Remarks
	                                            ,"P_intCreatedBy",objTender.CreatedBy
                                                ,"P_VCHOUT",""
	                                        };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_CURRENTTENDER_MANAGE", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewCurrentTender(Tender objTender)
        {
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action,"P_INTTENDERCOVERTYPE",objTender.BidType
                                            ,"P_intTenderId",objTender.TenderId
                                            ,"p_intPageNo",objTender.PageNo,"p_intpageSize",objTender.PageSize
                                            ,"P_INTCREATEDBY",objTender.CreatedBy
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_CURRENTTENDER_MANAGE", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }

        public string ManageOpenedTender(CurTender objTender)
        {
            object[] objArr = new object[] {    "P_CHR_ACTION", objTender.Action
                                                ,"P_INTTENDERCOVERTYPE",objTender.BidType
                                                ,"P_INTTENDERID",objTender.TenderId
                                                ,"P_INTBIDDERID",objTender.BidderId
                                                ,"P_VCHTENDERNO",objTender.TenderNo
                                                ,"P_VCHREMARKS",objTender.Remarks
                                                ,"P_INTEMDAUTHSTATUS",objTender.EMDAuth
                                                ,"P_INTBOQAUTHSTATUS",objTender.BOQAuth
                                                ,"P_INTDISQUALIFYSTATUS",objTender.Disqualify
	                                            ,"P_INTCREATEDBY",objTender.CreatedBy
                                                ,"P_VCHOUT",""
	                                        };

            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_OPENTENDER_MANAGE", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewOpenedTender(Tender objTender)
        {
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action,"P_INTTENDERCOVERTYPE",objTender.BidType
                                             ,"P_INTTENDERID",objTender.TenderId,"P_VCHTENDERNO",objTender.TenderNo
                                            ,"p_intPageNo",objTender.PageNo,"p_intpageSize",objTender.PageSize
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_OPENTENDER_MANAGE", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public string ManageAwardTender(Bidders objBidder)
        {
            object[] objArr = new object[] {    "P_CHR_ACTION", objBidder.Action
                                                ,"P_INTTENDERCOVERTYPE",objBidder.BidCategory
                                                ,"P_INTTENDERID",objBidder.TendId
                                                ,"P_AwardedBidderIds",objBidder.AwardedeBidderIds
                                                ,"P_RejectedBidderIds",objBidder.RejectedBidderIds
                                                ,"P_VCHREMARKS",objBidder.AwardedRemarks
                                                ,"P_VCHRejectedREMARKS",objBidder.RejectedRemarks
	                                            ,"P_INTCREATEDBY",objBidder.CreatedBy
                                                ,"P_VCHOUT",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_AWARDED_TENDER", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Bidders> ViewAwardTender(Bidders objBidder)
        {
            object[] objArr = new object[] { "P_CHR_ACTION", objBidder.Action,"P_INTTENDERCOVERTYPE",objBidder.BidCategory
                                             ,"P_INTTENDERID",objBidder.TendId
                                            ,"p_intPageNo",objBidder.PageNo,"p_intpageSize",objBidder.PageSize
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_AWARDED_TENDER", objArr);
                Bidderlist = reader.DataReaderMapToList<Bidders>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return Bidderlist;
        }
        public List<Tender> ViewTenderstobeAwarded(Tender objTender)
        {
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action,"P_INTTENDERCOVERTYPE",objTender.BidType
                                            ,"p_intPageNo",objTender.PageNo,"p_intpageSize",objTender.PageSize
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_AWARDED_TENDER", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public string ManageBidderRegistration(Bidders objBidder)
        {
            object[] objArr = new object[] {    "P_CHRACTION",objBidder.Action
                                                ,"P_intBidderId",objBidder.BidderId
	                                            ,"P_intNationality",objBidder.Nationality
	                                            ,"P_vchCurrency",objBidder.Currency
	                                            ,"P_vchUserId",objBidder.UserId
	                                            ,"P_vchPassword",objBidder.Password
	                                            ,"P_intOrgType",objBidder.OrgType
	                                            ,"P_vchCompanyName",objBidder.CompanyName
	                                            ,"P_vchContactPerson",objBidder.ContactPerson
	                                            ,"P_vchDesignation",objBidder.Designation
	                                            ,"P_vchSignCertSlno",objBidder.SignCertSlno
	                                            ,"P_vchCertUserName",objBidder.CertUserName
	                                            ,"P_vchCertOwner",objBidder.CertOwner
	                                            ,"P_dtmCertExpiry",objBidder.CertExpiry
	                                            ,"P_vchCertAuthCAIssuer",objBidder.CertAuthCAIssuer
	                                            ,"P_vchCertClass",objBidder.CertClass
	                                            ,"P_vchCepherCertSlno",objBidder.CepherCertSlno
	                                            ,"P_vchCepherUserName",objBidder.CepherUserName
	                                            ,"P_vchCepherOwner",objBidder.CepherOwner
	                                            ,"P_dtmCepherExpiry",objBidder.CepherExpiry
	                                            ,"P_vchCepherAuthCAIssuer",objBidder.CepherAuthCAIssuer
	                                            ,"P_vchCepherClass",objBidder.CepherClass
	                                            ,"P_intCreatedBy",objBidder.CreatedBy
                                                ,"p_intQuestion",objBidder.QuestionId
                                                ,"P_vchAnswer",objBidder.Answer
	                                            ,"P_VCHOUTMSG",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_BIDDER_REGD_MANAGE", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Bidders> ViewBidderRegistration(Bidders objBidder)
        {
            object[] objArr = new object[] {    "P_CHRACTION",objBidder.Action
                                                ,"P_intBidderId",objBidder.BidderId
	                                            ,"P_vchUserId",objBidder.UserId
	                                            ,"P_VCHOUTMSG",""
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_BIDDER_REGD_MANAGE", objArr);
                Bidderlist = reader.DataReaderMapToList<Bidders>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return Bidderlist;
        }
        public List<Tender> ViewCancelledTender(Tender objTender)
        {
            object[] objArr = new object[] {    "P_CHR_ACTION",objTender.Action
                                                ,"P_INTTENDERCOVERTYPE",objTender.BidType
	                                            ,"p_intPageNo",objTender.PageNo
                                                ,"p_intpageSize",objTender.PageSize
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_CANCEL_VIEW", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public List<Bidders> BiddersLogin(Bidders objBidder)
        {
            object[] objArr = new object[] {    "P_CHRACTION",objBidder.Action
	                                            ,"P_vchUserId",objBidder.UserId
	                                            ,"P_vchPassword",objBidder.Password
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_BIDDERS_LOGIN", objArr);
                Bidderlist = reader.DataReaderMapToList<Bidders>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return Bidderlist;
        }
        public string ManageBidderLogin(Bidders objBidder)
        {
            object[] objArr = new object[] {    "P_CHRACTION",objBidder.Action
	                                            ,"P_vchUserId",objBidder.UserId
	                                            ,"P_vchPassword",objBidder.Password
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_BIDDERS_LOGIN", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Bidders> ViewBidders(Bidders objBidder)
        {
            object[] objArr = new object[] { "P_CHR_ACTION", objBidder.Action
                                             ,"P_INTTENDERID",objBidder.TendId
                                            ,"p_intPageNo",objBidder.PageNo,"p_intpageSize",objBidder.PageSize
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_COMMON", objArr);
                Bidderlist = reader.DataReaderMapToList<Bidders>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return Bidderlist;
        }
        public List<Tender> FillCommonDropdown(Tender objTender)
        {
            object[] objArr = new object[] {    "P_CHR_ACTION",objTender.Action
                                                ,"P_vchTenderNo",objTender.TenderNo
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_COMMON", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public string UploadCorrigenderDoc(Tender objTender)
        {
            object outParam;
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_INTTENDERID",objTender.TenderId
                                            ,"P_vchRefNo",objTender.RefNo
	                                        ,"P_VCHFILENAME",objTender.FilesName
	                                        ,"P_vchFileType",objTender.FileType
	                                        ,"P_vchRemarks",objTender.Remarks
                                            ,"P_vchFileId",objTender.FileId
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
	                                        ,"p_vchmsgout",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_UPLOAD_CORRIGENDUM_FILES", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewAddendumorcorrigendum(Tender objTender)
        {
            object[] objArr = new object[] {    "P_CHR_ACTION",objTender.Action
                                                ,"P_INTTENDERID",objTender.TenderId
                                                ,"P_vchFileType",objTender.FileType
                                                ,"P_INTPAGENO",objTender.PageNo
                                                ,"P_INTPAGESIZE",objTender.PageSize
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_UPLOAD_CORRIGENDUM_FILES", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public string ManageUploadBOQ(Tender objTender)
        {
            object outParam;
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_INTTENDERID",objTender.TenderId
                                            ,"P_XMLDATA",objTender.TenderList.SerializeToXMLString()
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
                                            //,"p_vchmsgout",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_UPLOADBOQ", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewUploadBOQ(Tender objTender)
        {
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_INTTENDERID",objTender.TenderId
                                            //,"P_XMLDATA",objTender.TenderList.SerializeToXMLString()
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
                                            //,"p_vchmsgout",""
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_UPLOADBOQ", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public string ManageCommittee(Tender objTender)
        {
            object outParam;
            object[] objArr = new object[] { "P_ACTIONCODE", objTender.Action
                                            ,"P_COMMITTESETUPID",objTender.commitsetid
                                            ,"P_TENDERID",objTender.TenderId
	                                        ,"P_WORKNO",objTender.WorkNo
                                            //,"p_COMMITEMEMBER",objTender.FileType
	                                        ,"P_TYPE",objTender.committype
                                            ,"P_DESCRIPTION",objTender.commitdesc
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
                                            ,"P_COMMITTESETUPIDS",objTender.commitsetids
	                                        ,"p_vchmsgout",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_COMMITTE_MANAGE", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewCommittee(Tender objTender)
        {
            object[] objArr = new object[] {   "P_ACTIONCODE", objTender.Action
                                                ,"P_COMMITTESETUPID",objTender.commitsetid
                                                ,"P_TENDERID",objTender.TenderId
	                                            ,"P_WORKNO",objTender.WorkNo
	                                            ,"P_TYPE",objTender.committype
                                                ,"P_DESCRIPTION",objTender.Description
	                                            ,"P_INTCREATEDBY",objTender.CreatedBy
                                                ,"P_COMMITTESETUPIDS",objTender.commitsetids
                                                ,"P_PAGENO",objTender.PageNo
                                                ,"P_PAGESIZE",objTender.PageSize
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_COMMITTE_MANAGE", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }

        public string ManageLibrary(Tender objTender)
        {
            object outParam;
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_INTTENDERID",objTender.TenderId
                                            ,"P_XMLDATA",objTender.TenderList !=null ? objTender.TenderList.SerializeToXMLString():null
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
                                            ,"P_UPLOADDOCIDS",objTender.UploadDocIds
                                            //,"p_vchmsgout",""
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_DOCUMENT_LIBRARY", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewLibrary(Tender objTender)
        {
            object[] objArr = new object[] {   "P_CHR_ACTION", objTender.Action
                                                ,"P_INTTENDERID",objTender.TenderId
	                                            ,"P_INTUPLOADDOCID",objTender.UploadDocId
	                                            ,"p_intPageNo",objTender.PageNo
                                                ,"p_intpageSize",objTender.PageSize
                                                ,"P_INTCREATEDBY",objTender.CreatedBy
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_DOCUMENT_LIBRARY", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public string ManageMandatoryDocs(MandatoryDoc objTender)
        {
            object outParam;
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_intManDocId",objTender.MandatoryDocId
                                            ,"P_intDocumentId",objTender.DocId
                                            ,"P_intTenderId",objTender.TenId
	                                        ,"P_Title",objTender.Title
                                            ,"P_vchFileName",objTender.DocName
                                            ,"P_intCreatedBy",objTender.CreatedBy
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_WEB_MANDATORY_DOC", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<MandatoryDoc> ViewMandatoryDocs(MandatoryDoc objTender)
        {

            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_intManDocId",objTender.MandatoryDocId
                                            ,"P_intTenderId",objTender.TenId
	                                        ,"P_Title",objTender.Title
                                            ,"P_vchFileName",objTender.DocName
                                            ,"P_intCreatedBy",objTender.CreatedBy
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_WEB_MANDATORY_DOC", objArr);
                objLlist = reader.DataReaderMapToList<MandatoryDoc>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return objLlist;
        }

        #region Created By Rakesh Rana
        public List<Tender> Fillddlst(Tender objfldlst)
        {
            List<Tender> lstT = new List<Tender>();

            try
            {

                object[] objArray = new object[] { 
                    "P_ACTIONCODE" ,objfldlst.Action
			   
                 };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_UPLDDOC", objArray);
                lstT = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            finally
            {
                reader = null;
            }

            return lstT;

        }
        public List<Tender> FillWNddlst(Tender objdd)
        {
            List<Tender> lstTW = new List<Tender>();

            try
            {

                object[] objArray = new object[] { 
                    "P_ACTIONCODE" ,objdd.Action,
			         "P_TENDERNO",objdd.TenderNo
                 };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_UPLDDOC", objArray);
                lstTW = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            finally
            {
                reader = null;
            }

            return lstTW;

        }
        public string AddUploadDocument(Tender objUpld)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ACTIONCODE",objUpld.Action,
                    "P_UPLOADDOCID",objUpld.UploadDocId,
                    "P_TENDERID",objUpld.TenderId,
                    "P_TENDERNO",objUpld.TenderNo,
                    "P_WORKNO",objUpld.WorkNo,
                    "P_ATACHMENTCATG",objUpld.AttachMntCatId,
                    "p_UPLOADFILE",objUpld.UploadFile,
                    "p_SEQNO",objUpld.SeqNo,
                    "P_ATACHMENTNM",objUpld.AttachMntNm,
                    "P_DESCRIPTION",objUpld.Description,
                    "P_INTCREATEDBY",objUpld.CreatedBy,
                    "P_UPLOADDOCIDS",objUpld.UploadDocIds,
                    "P_INTOPENSTAGE",objUpld.NoofStage
                 };

                RetValu = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_UPLDDOC", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        public List<Tender> ViewTndrDoc(Tender objTnV)
        {
            List<Tender> list = new List<Tender>();

            try
            {
                object[] objArray = new object[] { 
                    "P_ACTIONCODE",objTnV.Action,
                    "P_UPLOADDOCID",objTnV.UploadDocId,
                    "P_TENDERNO",objTnV.TenderNo,
                    "P_WORKNO",objTnV.WorkNo,
                    "P_ATACHMENTCATG",objTnV.AttachMntCatId,
                    "p_UPLOADFILE",objTnV.UploadFile,
                    "p_SEQNO",objTnV.SeqNo,
                    "P_ATACHMENTNM",objTnV.AttachMntNm,
                    "P_DESCRIPTION",objTnV.Description,
                    "P_INTCREATEDBY",objTnV.CreatedBy,
                    "P_PAGENO",objTnV.PageNo,
                    "P_PAGESIZE",objTnV.PageSize,
                    "P_NOOFSTAGE",objTnV.intNoOfStages,
                    "P_TENDERID",objTnV.TenderId,
                    "P_INTOPENSTAGE",objTnV.NoofStage
                 };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_UPLDDOC", objArray);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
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
        public List<Tender> ViewTenderDocuments(Tender objTender)
        {
            List<Tender> list = new List<Tender>();

            try
            {
                object[] objArray = new object[] { 
                    "P_CHR_ACTION",objTender.Action,
                    "P_INTTENDERID",objTender.TenderId,
                    "P_INTDOCCATEGORYID",objTender.DocCategoryId,
                    "p_intPageNo",objTender.PageNo,
                    "p_intpageSize",objTender.PageSize,
                    "P_vchTenderNo",objTender.TenderNo,
                 };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_TenderDocument", objArray);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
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
        #endregion

        #region Bid Tender
        public string ManageBidTender(Tender objTender)
        {
            object outParam;
            object[] objArr = new object[] { "P_CHR_ACTION",objTender.Action
	                                        ,"P_INTUPLOADDOCID",objTender.UploadDocId
	                                        ,"P_INTREQUESTID",objTender.RequestId
                                            //,"P_INTBIDDERID",objTender.BidId
	                                        ,"P_INTDOCUMENTUPLOADSTATUS",objTender.Status
	                                        ,"P_DECEMDAMT",objTender.EMD
	                                        ,"P_DECBOQAMT",objTender.CostofBOQ
	                                        ,"P_INTEMDPAYSTATUS",objTender.EMDStatus
	                                        ,"P_INTBOQPAYSTATUS",objTender.BOQStatus
	                                        ,"P_INTWITHDRAWSTATUS",objTender.WithdrawStatus
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_BIDTENDER", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
        public List<Tender> ViewBidTender(Tender objTender)
        {
            object[] objArr = new object[] { "P_CHR_ACTION",objTender.Action
	                                        ,"P_INTUPLOADDOCID",objTender.UploadDocId
	                                        ,"P_INTTENDERID",objTender.TenderId
	                                        ,"P_INTBIDDERID",objTender.BidId
	                                        ,"P_INTDOCUMENTUPLOADSTATUS",objTender.Status
	                                        ,"P_DECEMDAMT",objTender.EMD
	                                        ,"P_DECBOQAMT",objTender.CostofBOQ
	                                        ,"P_INTEMDPAYSTATUS",objTender.EMDStatus
	                                        ,"P_INTBOQPAYSTATUS",objTender.BOQStatus
	                                        ,"P_INTWITHDRAWSTATUS",objTender.WithdrawStatus
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
	                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_BIDTENDER", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        #endregion
        public List<Tender> NewTender(Tender objTender)
        {
            list = new List<Tender>();
            try
            {

                object[] objArray = new object[] { 
                    "@p_CHRACTION" ,objTender.Action
                     ,"P_INTCREATEDBY",objTender.CreatedBy
                 };

                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_BID_NEWTENDER", objArray);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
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
        public string ManageNewTender(Tender objTender)
        {
            object outParam;
            object[] objArr = new object[] { "@p_CHRACTION", objTender.Action
                                            ,"P_INTTENDERID",objTender.TenderId
                                            ,"P_INTBIDDERID",objTender.BidId
                                            ,"P_VCHREQUESTDATE",objTender.TenderRequstFrom
                                            ,"p_vchDescription",objTender.Description
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_BID_NEWTENDER", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }

        public string ManageBidderDocs(Tender objTender)
        {
            object outParam;
            object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_INTTENDERID",objTender.TenderId
                                            ,"P_XMLDATA",objTender.TenderList !=null ? objTender.TenderList.SerializeToXMLString():null 
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
                                            ,"P_INTBIDID",objTender.BidId
                                            ,"P_INTFINISHSTATUS",objTender.FinishStatus
                                            ,"P_decEMDAmt",objTender.EMD
                                            ,"P_decBOQAmt",objTender.CostofBOQ,
                                            //---------Added  by Subhashree Chinaray-------------------------------

                                            "p_vchTitle",objTender.vchTitle,
                                            "P_vchUploadFile",objTender.vchUploadFile,
                                            "p_intBOQDocuId",objTender.intBOQDocuId,
                                            "P_vchGenTitle",objTender.vchGenTitle,
                                            "P_vchGenUploadFile",objTender.vchGenUploadFile,
                                            "P_intGenDocuId",objTender.intGenDocuId

	                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_BID_UPLOAD", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }

        public List<Tender> ViewBidderDocs(Tender objTender)
        {
            list = new List<Tender>();
            try
            {

                object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_INTTENDERID",objTender.TenderId
	                                        ,"P_INTCREATEDBY",objTender.CreatedBy
                                            
	                                        };

                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_BID_UPLOAD", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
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
        public List<Tender> ViewAllDocs(Tender objTender)
        {
            list = new List<Tender>();
            try
            {

                object[] objArr = new object[] { "P_CHR_ACTION", objTender.Action
                                            ,"P_intTenderId",objTender.TenderId
	                                        ,"p_intPageNo",objTender.PageNo
                                            ,"p_intpageSize",objTender.PageSize
	                                        };

                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_TENDERSTATUS", objArr);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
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

        #region Mandatory Document
        public string AddMandatoryDocument(Tender objTender)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ACTIONCODE",objTender.Action,
                    "P_WORKNO",objTender.WorkNo,
                    "p_SEQNO",objTender.SeqNo,
                    "P_ATACHMENTNM",objTender.AttachMntNm,
                    "P_DESCRIPTION",objTender.Description,
                    "P_INTCREATEDBY",objTender.CreatedBy,
                    "P_UPLOADDOCID",objTender.UploadDocId,
                    "P_UPLOADDOCIDS",objTender.UploadDocIds
                 };

                RetValu = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TEN_MANDATORYDOCS", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        public List<Tender> ViewMandatoryDocument(Tender objTender)
        {
            List<Tender> list = new List<Tender>();

            try
            {
                object[] objArray = new object[] { 
                    "P_ACTIONCODE",objTender.Action,
                    "P_UPLOADDOCID",objTender.UploadDocId,
                    "P_WORKNO",objTender.WorkNo,
                    "p_SEQNO",objTender.SeqNo,
                    "P_ATACHMENTNM",objTender.AttachMntNm,
                    "P_DESCRIPTION",objTender.Description,
                    "P_INTCREATEDBY",objTender.CreatedBy,
                    "P_PAGENO",objTender.PageNo,
                    "P_PAGESIZE",objTender.PageSize,
                    "P_TENDERID",objTender.TenderId
                 };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TEN_MANDATORYDOCS", objArray);
                list = reader.DataReaderMapToList<Tender>(MappingDirection.Auto);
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
        #endregion

    }
}
