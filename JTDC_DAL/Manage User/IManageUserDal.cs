using System;
using System.Data;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.ManageUser;

namespace JTDC_DAL.Manage_User
{
  public  interface IManageUserDal
    {
          List<ManageUserE> GetList(ManageUserE objmng);
    
         string ManageUser(ManageUserE objmng);
         List<SMSEmail> ViewSMSEmail(SMSEmail objSE);
         string LoginCrediantial(SMSEmail objSMSEmail);
         //DataTable ExecuteQuery(string strQuery);
         string ExecuteQuery(string strQuery);
         string ExecuteCUDQuery(string strQuery);
        List<ManageUserE> GetVisitor(ManageUserE objSE);
         string ManageVisitor(ManageUserE objmng);
         string MngNotficCatgory(Notification objNotficCat);
         List<Notification> ViewNotficCatgoryDtls(Notification objNotficCat);
         //Below function is added by Gayatri Prasad Das for DashBoard Report
         List<Notification> GetDashBoardNotific(Notification objNotfic);
         string CreatePassword(SMSEmail objSMSEmail);
         List<ManageUserE> Get_User_SMS_MAIL(ManageUserE objmng);
         string SendUserSMSEmail(ManageUserE objmng);
    }
}
