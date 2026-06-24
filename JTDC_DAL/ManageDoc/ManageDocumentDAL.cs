using System;
using System.Data.SqlClient;
using JTDC.DAL.Data;
using JTDC_Entity;
using System.Collections.Generic;


namespace JTDC_DAL
{
  public  class ManageDocumentDAL : IManageDocument
    {
        string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;
        private SqlDataReader reader;


        public string AddDoc(ManageDocE objDoc)
        {
            try
            {
                object[] objArray = new object[] { 
                    "P_ACTIONCODE", objDoc.Action,
                    "P_CATAGORYID",objDoc.CatagoryId,
                    "@P_vchTitle",objDoc.Title,
                    "P_FILENAME",objDoc.FileName,
                    "P_DESCRIPTION",objDoc.Description,
                    "P_INTCREATEDBY", objDoc.CreatedBy,
                    "P_INTDOCUMENTID",objDoc.DocumentId,
                    "P_INTDOCUMENTIDS",objDoc.DocumentIds,
                  "P_vchmsgout",""
                 };

                RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_DOCUMENT_MANAGE", out param, objArray).ToString();

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return param.ToString();
        }
        public List<ManageDocE> ViewDoc(ManageDocE objD)
        {
            List<ManageDocE> list = new List<ManageDocE>();

                try
                {
                    
                object[] objArray = new object[] { 
                    "P_ACTIONCODE", objD.Action,
                    "P_CATAGORYID",objD.CatagoryId,
                    "@P_vchTitle",objD.Title,
                    "P_FILENAME",objD.FileName,
                    "P_DESCRIPTION",objD.Description,
                    "P_INTDOCUMENTID",objD.DocumentId
                    ,"P_PAGENO",objD.PageNo
                    ,"P_PAGESIZE",objD.PageSize
                 };
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_DOCUMENT_MANAGE", objArray);
                    list = reader.DataReaderMapToList<ManageDocE>(MappingDirection.Auto);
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
      

       
    }
}
