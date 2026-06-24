using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using JTDC.DAL.Data;
using JTDC_Entity;

namespace JTDC_DAL
{
    public class ManageTicDal :IManageTic
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;
        private SqlDataReader reader;
       
        public string AddTic(ManageTicE objTic)
        {
            try
            {
                object[] objArray = new object[] { 
                    "@P_ACTIONCODE" ,objTic.Action,
			        "@P_TICID",objTic.TicId,
                    "@P_OFFICENAME" ,objTic.NameOffice,
			        "@P_HEADOFFICE" ,objTic.HeadOffice,
			        "@P_ADDRESS",objTic.Address,
			        "@P_STATE" ,objTic.State,
			        "@P_CITY" ,objTic.City,
			        "@P_LOCATION" ,objTic.Location,
			        "@P_PIN" ,objTic.Pin,
			        "@P_CONTACTPERSON" ,objTic.ContactPerson,
			        "@P_PHONENO"	,objTic.PhoneNo,
			        "@P_EMAIL"	,objTic.EmailId,
			        "@P_CONTACTFRM" ,objTic.ContactFrom,
			        "@P_CONTACTTO" ,objTic.ContactTo,
			        "@P_PHOTO" ,objTic.UploadPhoto,
			        "@P_DESCRIPTION" ,objTic.Description,
			        "P_INTCREATEDBY" ,objTic.CreatedBy,
                    "@P_INTTICIDS",objTic.TicIds,
                    "@P_vchMobileNo",objTic.vchMobileNo,
                    "P_VCHMSGOUT",""
			
                  
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_MANAGE_TIC", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }

        public List<ManageTicE> ViewTic(ManageTicE objTic)
        {
            List<ManageTicE> listT = new List<ManageTicE>();

            try
            {

                object[] objArray = new object[] { 
                    "@P_ACTIONCODE" ,objTic.Action,
			        "@P_TICID",objTic.TicId,
                    "@P_OFFICENAME" ,objTic.NameOffice,
			        "@P_HEADOFFICE" ,objTic.HeadOffice,
			        "@P_ADDRESS",objTic.Address,
			        "@P_STATE" ,objTic.State,
			        "@P_CITY" ,objTic.City,
			        "@P_DISTRICT" ,objTic.Distrct,
			        "@P_PIN" ,objTic.Pin,
			        "@P_CONTACTPERSON" ,objTic.ContactPerson,
			        "@P_PHONENO"	,objTic.PhoneNo,
			        "@P_EMAIL"	,objTic.EmailId,
			        "@P_CONTACTFRM" ,objTic.ContactFrom,
			        "@P_CONTACTTO" ,objTic.ContactTo,
			        "@P_PHOTO" ,objTic.UploadPhoto,
			        "@P_DESCRIPTION" ,objTic.Description,
			        "P_INTCREATEDBY" ,objTic.CreatedBy,
                    "@P_PAGENO",objTic.PageNo,
                    "@P_PAGESIZE",objTic.PageSize
                    //"P_VCHMSGOUT",""
			
                  
                 };
                
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_MANAGE_TIC", objArray);
                listT = reader.DataReaderMapToList<ManageTicE>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            finally
            {
                reader = null;
            }

            return listT;

        }
        public List<ManageTicE> Fillddlst(ManageTicE objfldlst)
        {
            List<ManageTicE> lstT = new List<ManageTicE>();

            try
            {

                object[] objArray = new object[] { 
                    "@P_ACTIONCODE" ,objfldlst.Action,
			       
			        
                  
                 };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_MANAGE_TIC", objArray);
                lstT = reader.DataReaderMapToList<ManageTicE>(MappingDirection.Auto);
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

        public string ManageDocCategory(ManageTicE objTic)
        {
            try
            {
                object[] objArray = new object[] { 
                    "@p_CHRACTION" ,objTic.Action,
			        "@P_intCategoryId",objTic.CatgoryId,
                    "@P_vchCategoryName" ,objTic.CatgoryName,
			        "@P_vchDescription" ,objTic.Description,
			        "@P_intCreatedBy",objTic.CreatedBy
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TIC_DOC_CATEGORY", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }

        public List<ManageTicE> ViewDocCategory(ManageTicE objTic)
        {
            List<ManageTicE> listT = new List<ManageTicE>();

            try
            {

                object[] objArray = new object[] { 
                    "@p_CHRACTION" ,objTic.Action,
			        "@P_intCategoryId",objTic.CatgoryId,
                    "@P_vchCategoryName" ,objTic.CatgoryName,
			        "@P_vchDescription" ,objTic.Description,
			        "@P_intCreatedBy",objTic.CreatedBy,
                    "@P_PAGENO",objTic.PageNo,
                    "@P_PAGESIZE",objTic.PageSize
                 };

                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TIC_DOC_CATEGORY", objArray);
                listT = reader.DataReaderMapToList<ManageTicE>(MappingDirection.Auto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            finally
            {
                reader = null;
            }

            return listT;

        }
    }
}
