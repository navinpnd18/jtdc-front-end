using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    //interface IMessageAlertBLL
    //{
    //}
    partial interface IPropertyManageBL
    {
        [OperationContract]
        List<MessageAlert> ViewLeasePropertyDueMsgAlrtDtls(MessageAlert objLeasPrptyMsgAlrt);
    }
}
