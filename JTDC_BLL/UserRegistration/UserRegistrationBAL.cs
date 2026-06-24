using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Registration;
using JTDC_DAL.UserRegistrationDAL;
using JTDC_BLL.Fault;
using JTDC_BLL.UserRegistrationn;

namespace JTDC_BLL.UserRegistration
{
   [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
   public class UserRegistrationBAL:IUserRegistrationBAL
    {
      UserRegistrationDAL objdal = new UserRegistrationDAL();
        public string AddUserRegistration(JTDC_Entity.Registration.UserRegistration objUser)
        {
          return  objdal.AddUserRegistration(objUser);
        }

        public List<JTDC_Entity.Registration.UserRegistration> ListUser(JTDC_Entity.Registration.UserRegistration objUser)
        {
            return objdal.ListUser(objUser);
        }


        //public List<country> GetCountry()
        //{
        // return   objdal.GetCountry();
        //}


       


        public string MAXPHOTOID()
        {
            return objdal.MAXPHOTOID();
        }


        public string CheckAvailability(JTDC_Entity.Registration.UserRegistration UserName)
        {
            return objdal.CheckAvailability(UserName);
        }
    }
}
