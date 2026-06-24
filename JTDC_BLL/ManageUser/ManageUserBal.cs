using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.ManageUser;
using JTDC_DAL.Manage_User;
using JTDC_BLL.Fault;

namespace JTDC_BLL.ManageUser
{
    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
    public class ManageUserBal : IManageUserBal
    {
        ManageUserDal objdal = new ManageUserDal();

        public List<ManageUserE> GetList(ManageUserE objmng)
        {
            return objdal.GetList(objmng);
        }

        public string ManageUser(ManageUserE objmng)
        {
            return objdal.ManageUser(objmng);
        }
        public List<SMSEmail> ViewSMSEmail(SMSEmail objSE)
        {
            return objdal.ViewSMSEmail(objSE);
        }
        public string LoginCrediantial(SMSEmail objSMSEmail)
        {
            return objdal.LoginCrediantial(objSMSEmail);
        }
        //public DataTa ble ExecuteQuery(string strQuery)
        //{
        //    return objdal.ExecuteQuery(strQuery);
        //}
        public string ExecuteQuery(string strQuery)
        {
            return objdal.ExecuteQuery(strQuery);
        }
        public string ExecuteCUDQuery(string strQuery)
        {
            return objdal.ExecuteCUDQuery(strQuery);
        }
        public List<ManageUserE> GetVisitor(ManageUserE objSE)
        {
            return objdal.GetVisitor(objSE);
        }
        public string ManageVisitor(ManageUserE objmng)
        {
            return objdal.ManageVisitor(objmng);
        }
        public string MngNotficCatgory(Notification objNotficCat)
        {
            return objdal.MngNotficCatgory(objNotficCat);
        }
        public List<Notification> ViewNotficCatgoryDtls(Notification objNotficCat)
        {
            return objdal.ViewNotficCatgoryDtls(objNotficCat);
        }
        //Below function is added by Gayatri Prasad Das for DashBoard Report
        public List<Notification> GetDashBoardNotific(Notification objNotfic)
        {
            return objdal.GetDashBoardNotific(objNotfic);
        }

        public string CreatePassword(SMSEmail objSMSEmail)
        {
            return objdal.CreatePassword(objSMSEmail);
        }

        public List<ManageUserE> Get_User_SMS_MAIL(ManageUserE objmng)
        {
            return objdal.Get_User_SMS_MAIL(objmng);
        }
        public string SendUserSMSEmail(ManageUserE objmng)
        {
            return objdal.SendUserSMSEmail(objmng);
        }
    }
}
