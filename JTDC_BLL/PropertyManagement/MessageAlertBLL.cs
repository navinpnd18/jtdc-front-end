using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    //class MessageAlertBLL
    //{
    //}
    public partial class PropertyManageBL : IPropertyManageBL
    {
        public List<MessageAlert> ViewLeasePropertyDueMsgAlrtDtls(MessageAlert objLeasPrptyMsgAlrt)
        {
            MessageAlertDAL obj = new MessageAlertDAL();
            return obj.ViewLeasePropertyDueMsgAlrtDtls(objLeasPrptyMsgAlrt);
        }
       
    }
}
