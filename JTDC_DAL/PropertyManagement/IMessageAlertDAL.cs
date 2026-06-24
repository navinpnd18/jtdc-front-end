using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface IMessageAlertDAL
    {
        List<MessageAlert> ViewLeasePropertyDueMsgAlrtDtls(MessageAlert objLeasPrptyMsgAlrt);
    }
}
