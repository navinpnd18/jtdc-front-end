using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC.DAL.Data;
using System.Data.SqlClient;
using JTDC_Entity.Registration;
using JTDC_Entity;

namespace JTDC_DAL.UserRegistrationDAL
{
   public class UserRegistrationDAL:IUserRegistrationDAL
   {

       #region UserRegistration
       string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public string AddUserRegistration(UserRegistration objUser)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_CHRACTION", objUser.Action,
                    "P_INTREGISTRATIONID",objUser.RegistrationId,
                    "P_VCHVISITORNAME",objUser.VisitorName,
                    "P_DTMDOB",objUser.DOB,
                    "P_DTMDOA", objUser.DOA==string.Empty ? null : objUser.DOA,
                    "P_VCHORGANISATIONNAME",objUser.Organisation,
                    "P_VCHEMAILID",objUser.EmailId,                    
                    "P_VCHHPHN", objUser.HomePhone,
                    "P_VCHCELLPHN",objUser.Mobile,                   
                    "P_VCHADDRESS",objUser.Addresss,
                    "P_INTSTATEID",objUser.StateID,
                    "P_INTCOUNTRYID", objUser.CountryID,
                    "P_VCHCITY",objUser.City,
                    "P_VCHPOSTALCODE",objUser.Postalcode,
                    "P_VCHUSERNAME",objUser.Username,
                    "P_vchPassword", objUser.Passwordd,
                    "P_vchNewPassword",objUser.NewPassword,
                    "P_VCHUPLOADEDIMGPATH",objUser.Imgpath,
                    "P_intCreatedBy",objUser.CreatedBy,
                    "P_vchTitle",objUser.Title,
                    "P_intIdentityId",objUser.IdentityId,
                    "P_vchIdNo",objUser.IdentityNo,
                    "P_chrGender",objUser.Gender,
                    "P_vchIdCopyName",objUser.IdCopyName,
                    "P_MSGOUT",string.Empty,
                    "P_intLevelDetailId",objUser.LevelDetailId
                  
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_USER_UserRegistration", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }


        public List<UserRegistration> ListUser(UserRegistration objUser)
        {
            SqlDataReader reader;
            List<UserRegistration> list = new List<UserRegistration>();
            
            object[] arr = new object[] { "P_CHRACTION", objUser.Action,
                                          "P_INTREGISTRATIONID", objUser.RegistrationId,
                                          "P_VCHEMAILID",objUser.EmailId, 
                                          "P_intLevelDetailId", objUser.LevelDetailId, 
                                          "P_VCHUSERNAME", objUser.Username, 
                                          "P_vchPassword",objUser.Passwordd,
                                          // Added by kunja on 20-06-2016 for Facebook & Google Login//
                                          "P_INTLOGINTYPE",objUser.LoginType,
                                          "P_VCHVISITORNAME",objUser.FullName,
                                          "P_VCHUPLOADEDIMGPATH",objUser.Imgpath,
                                          "P_intLevelDetailId",objUser.LevelDetailId
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_USER_UserRegistration", arr);
                list = reader.DataReaderMapToList<UserRegistration>(MappingDirection.Auto);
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


        public List<country> GetCountry(UserRegistration objUser)
        {
            SqlDataReader reader;
            List<country> list = new List<country>();
            try
            {
                object[] arr = new object[] { "P_CHRACTION", objUser.Action, "P_INTCOUNTRYID", objUser.CountryID };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_USER_UserRegistration", arr);

              

                list = reader.DataReaderMapToList<country>(MappingDirection.Auto);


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


       public List<state>  GetState(UserRegistration objUser)
        {
            SqlDataReader reader;
            List<state> list = new List<state>();
            try
            {
                object[] arr = new object[] { "P_CHRACTION", objUser.Action, "P_INTCOUNTRYID", objUser.CountryID };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_USER_UserRegistration",arr);

                list = reader.DataReaderMapToList<state>(MappingDirection.Auto);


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


       public string CheckAvailability(UserRegistration UserName)
       {
           object[] arr = new object[] { "P_CHRACTION", UserName.Action, "@P_VCHUSERNAME", UserName.Username};
           

        var e=   SqlHelper.ExecuteNonQuery(connectionString, "USP_USER_UserRegistration", out param, arr).ToString();

        return param.ToString();
       }

       #endregion


       public List<UserType> GetUserType(UserRegistration objUser)
       {
           SqlDataReader reader;
           List<UserType> list = new List<UserType>();
           try
           {
               object[] arr = new object[] { "P_CHRACTION", objUser.Action, "P_INTCOUNTRYID", objUser.CountryID };
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_USER_UserRegistration", arr);

               list = reader.DataReaderMapToList<UserType>(MappingDirection.Auto);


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

       public List<Identity> GetIdentity(UserRegistration objUser)
       {
           SqlDataReader reader;
           List<Identity> list = new List<Identity>();
           try
           {
               object[] arr = new object[] { "P_CHRACTION", objUser.Action, "P_INTCOUNTRYID", objUser.CountryID };
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_USER_UserRegistration", arr);

               list = reader.DataReaderMapToList<Identity>(MappingDirection.Auto);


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

       #region MOBILE OTP

      public List<UserRegistration> GetOTP(UserRegistration objUser)
       {
           SqlDataReader reader;
           List<UserRegistration> list = new List<UserRegistration>();
           try
           {
               object[] arr = new object[] { "P_CHAR_ACTION", objUser.Action, "P_INTREGISTRATIONID", objUser.RegistrationId, "VCH_User_NAME",objUser.VisitorName };
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_User_OTP", arr);



               list = reader.DataReaderMapToList<UserRegistration>(MappingDirection.Auto);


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

      public string AddOTP(UserRegistration objUser)
      {
          try
          {
              object[] objArray = new object[] { 
                    "P_CHAR_ACTION", objUser.Action,
                    "P_INTREGISTRATIONID",objUser.RegistrationId,
                    "P_VCH_User_NAME",objUser.VisitorName,
                    "P_VCH_OFF_MOBILE",objUser.Mobile,
                    "P_VCH_MOB_OTP",objUser.HomePhone,
                    "P_vchNewPassword",objUser.NewPassword,
                    "P_MSGOUT",string.Empty
                  
                 };

              RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_User_OTP", out param, objArray).ToString();
              
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          return param.ToString();
      }

      public List<MobileAppVersion> GetMobileAppVersion(MobileVersion objUser)
      {
          SqlDataReader reader;
          List<MobileAppVersion> list = new List<MobileAppVersion>();
          try
          {
              object[] arr = new object[] { "P_Action", objUser.Action};
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_MOB_APP_VERSION", arr);



              list = reader.DataReaderMapToList<MobileAppVersion>(MappingDirection.Auto);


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
