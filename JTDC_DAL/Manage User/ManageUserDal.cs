using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.ManageUser;
using System.Data.SqlClient;
using JTDC.DAL.Data;
using System.Configuration;
using System.IO;
using System.Xml.Serialization;

namespace JTDC_DAL.Manage_User
{
   public class ManageUserDal:IManageUserDal
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

       List<ManageUserE> lst = new List<ManageUserE>();
       ManageUserE objmng;
        public List<ManageUserE> GetList(ManageUserE objmng)
        {
            SqlDataReader reader;
            List<ManageUserE> list = new List<ManageUserE>();

            object[] arr = new object[] { "P_CHARACTION", objmng.Action, "P_intEntityTypeID", objmng.intEntityTypeID, "P_intEntityID", objmng.intEntityID, "p_pageNo", objmng.PageNo, "p_pageSize", objmng.PageSize, "p_intLevelDetailId",objmng.intLevelDetailId };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_MU_TAG_USER", arr);
                list = reader.DataReaderMapToList<ManageUserE>(MappingDirection.Auto);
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

       

        public string ManageUser(ManageUserE objmng)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHARACTION", objmng.Action,
                    "P_intEntityTypeID",objmng.intEntityTypeID,
                    "P_intEntityID",objmng.intEntityID,
                    "P_intUserId",objmng.intUserId,
                    "P_intLevelDetailId",objmng.intLevelDetailId,
                    "mytable",objmng.TaggingUser==null ?"": objmng.TaggingUser.SerializeToXMLString(),
                    "P_intCreatedBy", objmng.CreatedBy,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_MU_TAG_USER", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }



        public string ManageVisitor(ManageUserE objmng)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objmng.Action,
                   
                    "P_INTREGISTRATIONID",objmng.intUserId,
                    "P_VCHUSERNAME",objmng.vchUnitName,
                    "P_vchdtBlkEffective",objmng.dtBlkEffective,
                    "p_vchBlkRemrk",objmng.vchBlkRemrk,
                    "p_intBlockUnblockId",objmng.intBlockUnblockId,
                    "P_VCHEMAILID",objmng.EmailId,
                    "P_VCHVISITORNAME",objmng.vchUserName,
                    "P_VCHADDRESS",objmng.Addresss,
                      "P_VCHCELLPHN",objmng.Mobile,
                    "P_INTCREATEDBY", objmng.CreatedBy,
                    "P_MSGOUT",string.Empty,
                    "P_intUserId",objmng.intUserId,
                    "P_intLevelDetailId",objmng.intLevelDetailId,
                    "P_vchPassword",objmng.NewPassword
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_USER_UserRegistration", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        public List<SMSEmail> ViewSMSEmail(SMSEmail objSE)
        {
            SqlDataReader reader;
            List<SMSEmail> lstItemCat = new List<SMSEmail>();

            object[] arr = new object[] { 
                                          "P_CHRACTION", objSE.Action, 
                                          "P_intDesigId",objSE.DesigId,
                                          "P_vchDesigIds",objSE.DesigIds,
                                          "P_EntityType",objSE.intEntityTypeID,
                                          "P_EntityID",objSE.intEntityID,
                                          "P_INTPAGENO",objSE.PageNo,
                                          "P_INTPAGESIZE",objSE.PageSize                                         
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_MU_SMS_EMAIL_VIEW", arr);
                lstItemCat = reader.DataReaderMapToList<SMSEmail>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return lstItemCat;
        }

        public string LoginCrediantial(SMSEmail objSMSEmail)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objSMSEmail.Action,
                    "P_intUserId",objSMSEmail.intUserId,
                    "P_vchPassWord",objSMSEmail.password,
                    
                    "P_intCreatedBy", objSMSEmail.CreatedBy,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_MU_LOGIN_CRED_ADD", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }

        //public DataTable ExecuteQuery(string strQuery)
        //{
        //    SqlConnection sqlcon = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminAppConnectionProd"].ConnectionString);
        //    DataTable dt = new DataTable();
        //    try
        //    {

        //        if (sqlcon.State == System.Data.ConnectionState.Closed)
        //        {
        //            sqlcon.Open();
        //        }
        //        SqlDataAdapter sqlDa = new SqlDataAdapter();
        //        sqlDa.SelectCommand = new SqlCommand(strQuery, sqlcon);
        //        sqlDa.Fill(dt);
        //        sqlDa.Dispose();
        //        sqlcon.Close();

        //    }

        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message.ToString());
        //    }
        //    return dt;
        //}
        public string ExecuteQuery(string strQuery)
        {
            SqlConnection sqlcon = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminAppConnectionProd"].ConnectionString);
            DataTable dt = new DataTable();
            dt.TableName = "Query";
            try
            {

                if (sqlcon.State == System.Data.ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                SqlDataAdapter sqlDa = new SqlDataAdapter();
                sqlDa.SelectCommand = new SqlCommand(strQuery, sqlcon);
                sqlDa.Fill(dt);
                sqlDa.Dispose();
                sqlcon.Close();
                //using (StringWriter sw = new StringWriter())
                //{
                //    dt.WriteXml(sw);
                //    RetValue = sw.ToString();
                //}
                //XmlSerializer xmlSerializer = new XmlSerializer(dt.GetType());
                //StringWriter textWriter = new StringWriter();

                //xmlSerializer.Serialize(textWriter, dt);
                //return textWriter.ToString();

                
                MemoryStream str = new MemoryStream();
                    dt.WriteXml(str, true);
                    str.Seek(0, SeekOrigin.Begin);StreamReader sr = new StreamReader(str);
                    //string xmlstr;
                    RetValue = sr.ReadToEnd();
                    //return (RetValue);

            }

            catch (Exception ex)
            {
                RetValue ="Error:-"+ ex.Message.ToString();
                //throw new Exception(ex.Message.ToString());
            }
            return RetValue;
        }
        public string ExecuteCUDQuery(string strQuery)
        {
            SqlConnection sqlcon = new SqlConnection(ConfigurationManager.ConnectionStrings["AdminAppConnectionProd"].ConnectionString);
            DataTable dt = new DataTable();
            dt.TableName = "Query";
            try
            {
                if (sqlcon.State == System.Data.ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                using (SqlCommand loSqlCommand = new SqlCommand())
                {
                    loSqlCommand.Connection = sqlcon;
                    loSqlCommand.CommandType = CommandType.Text;
                    loSqlCommand.CommandText = strQuery;
                    RetValue = Convert.ToString(loSqlCommand.ExecuteNonQuery());
                }
            }
            catch (Exception ex)
            {
                RetValue = "Error:-" + ex.Message.ToString();
                //throw new Exception(ex.Message.ToString());
            }
            finally

            {
                sqlcon.Close();
            }
            return RetValue;
        }


        public List<ManageUserE> GetVisitor(ManageUserE objSE)
        {
            SqlDataReader reader;
            List<ManageUserE> lstItemCat = new List<ManageUserE>();

            object[] arr = new object[] { 
                                          "P_CHRACTION", objSE.Action, 
                                          "P_INTREGISTRATIONID",objSE.intUserId,
                                          "P_INTPAGENO",objSE.PageNo,
                                          "P_INTPAGESIZE",objSE.PageSize,
                                          "P_VCHVISITORNAME",objSE.vchUserName,
                                          "p_intBlockUnblockId",objSE.intBlockUnblockId
                                         
                                         };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_USER_UserRegistration", arr);
                lstItemCat = reader.DataReaderMapToList<ManageUserE>(MappingDirection.Auto);
            }
            catch (SqlException ex)
            {
                //throw new Exception(ex.Message.ToString());
            }
            finally
            {
                reader = null;
            }
            return lstItemCat;
        }

        public string MngNotficCatgory(Notification objNotficCat)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ChrAction", objNotficCat.Action,
                    "P_intCategoryId",objNotficCat.CategoryId,
                    "P_vchCategoryName",objNotficCat.CategoryName,
                    "P_vchDescription",objNotficCat.Description,
                    "P_intUploadDocId",objNotficCat.UploadDocId,
                    "P_intDocType",objNotficCat.DocType,
                    "P_vchActualDocName",objNotficCat.ActualUpldFileName,
                    "P_vchUploadDoc",objNotficCat.UploadFileName,
                    "P_dtmIssueDt",objNotficCat.IssueDate,
                    "P_vchLetterNo",objNotficCat.LetterNo,
                    "P_intCreatedBy",objNotficCat.CreatedBy,
                    "P_XML_DATA",objNotficCat.DetailsIds
                 };
                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_MANAGE_NOTIFIC_CATEGORY", out param, objArray).ToString();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }

            return param.ToString();
        }
        public List<Notification> ViewNotficCatgoryDtls(Notification objNotficCat)
        {
            SqlDataReader reader;
            List<Notification> list = new List<Notification>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objNotficCat.Action,
                                            "P_intCategoryId",objNotficCat.CategoryId,
                                            "P_intUploadDocId",objNotficCat.UploadDocId,
                                            "P_PageNo",objNotficCat.PageNo,
                                            "P_RecordsPerPage",objNotficCat.PageSize
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_MANAGE_NOTIFIC_CATEGORY", arr);
                list = reader.DataReaderMapToList<Notification>(MappingDirection.Auto);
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
        public List<Notification> GetDashBoardNotific(Notification objNotfic)
        {
            SqlDataReader reader;
            List<Notification> list = new List<Notification>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objNotfic.Action,
                                            "P_int_FrstCondition",objNotfic.CategoryId,
                                            "P_int_ScndCondition",objNotfic.UploadDocId,
                                            "P_vch_Condition",objNotfic.CategoryName,
                                            "P_PageNo",objNotfic.PageNo,
                                            "P_RecordsPerPage",objNotfic.PageSize
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_DASHBOARD_REPORT", arr);
                list = reader.DataReaderMapToList<Notification>(MappingDirection.Auto);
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



        public string CreatePassword(SMSEmail objSMSEmail)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objSMSEmail.Action,
                    "P_intUserId",objSMSEmail.intUserId,
                    "P_vchPassWord",objSMSEmail.Passwordd,
                    "P_EncryptPswd",objSMSEmail.password,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_MU_SMS_EMAIL_VIEW", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
            }
            return param.ToString();
        }


        public List<ManageUserE> Get_User_SMS_MAIL(ManageUserE objmng)
        {
            SqlDataReader reader;
            List<ManageUserE> list = new List<ManageUserE>();

            object[] arr = new object[] { "P_CHRACTION", objmng.Action, "P_PAGENO", objmng.PageNo, "P_PAGESIZE", objmng.PageSize };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_USER_SMS_MAIL_TO_USER]", arr);
                list = reader.DataReaderMapToList<ManageUserE>(MappingDirection.Auto);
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

        public string SendUserSMSEmail(ManageUserE objmng)
        {
            try
            {
                object[] objArray = new object[] { 
            
                    "P_CHRACTION", objmng.Action,
                    "P_intEntityTypeID",objmng.intEntityTypeID,
                    "P_userdetail",objmng.Listuserdetail==null ?"": objmng.Listuserdetail.SerializeToXMLString(),
                    "P_INTCREATEDBY", objmng.CreatedBy,
                    "P_MSGOUT",string.Empty
                    };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_USER_SMS_MAIL_TO_USER", out param, objArray).ToString();

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }



    }
}
