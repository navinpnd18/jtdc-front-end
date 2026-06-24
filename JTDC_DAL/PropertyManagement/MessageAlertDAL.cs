using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using System.Data.SqlClient;
using JTDC.DAL.Data;

namespace JTDC_DAL
{
    public class MessageAlertDAL : IMessageAlertDAL
    {
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

        public List<MessageAlert> ViewLeasePropertyDueMsgAlrtDtls(MessageAlert objLeasPrptyMsgAlrt)
        {
            SqlDataReader reader;
            List<MessageAlert> list = new List<MessageAlert>();

            object[] arr = new object[] {  
                                            "P_ChrAction", objLeasPrptyMsgAlrt.Action
                                        };
            try
            {
                reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_PRO_LEASESHOP_MSGALERTDTLS", arr);
                list = reader.DataReaderMapToList<MessageAlert>(MappingDirection.Auto);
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
