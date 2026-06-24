using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.ManageUser;
using System.ServiceModel;

namespace JTDC_BLL
{
    [ServiceContract]
     interface IManageUserBal
   {
        [OperationContract]
       List<ManageUserE> GetList(ManageUserE objmng);
        [OperationContract]
       string ManageUser(ManageUserE objmng);
        [OperationContract]
        List<SMSEmail> ViewSMSEmail(SMSEmail objSE);
        [OperationContract]
        string LoginCrediantial(SMSEmail objSMSEmail);
        [OperationContract]
        //DataTable ExecuteQuery(string strQuery);
        string ExecuteQuery(string strQuery);
        [OperationContract]
        string ExecuteCUDQuery(string strQuery);
        [OperationContract]
        List<ManageUserE> GetVisitor(ManageUserE objSE);
        [OperationContract]
        string ManageVisitor(ManageUserE objmng);
        [OperationContract]
        string MngNotficCatgory(Notification objNotficCat);
        [OperationContract]
        List<Notification> ViewNotficCatgoryDtls(Notification objNotficCat);
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        [OperationContract]
        List<Notification> GetDashBoardNotific(Notification objNotfic);

        //Below function is added by Sonasri Tripathy for create new password to send agents
        [OperationContract]
        string CreatePassword(SMSEmail objSMSEmail);
        [OperationContract]
        List<ManageUserE> Get_User_SMS_MAIL(ManageUserE objmng);
        [OperationContract]
        string SendUserSMSEmail(ManageUserE objmng);
    }
}
