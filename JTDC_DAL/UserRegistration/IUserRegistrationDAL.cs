using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using JTDC_Entity.Registration;

namespace JTDC_DAL.UserRegistrationDAL
{
    public interface IUserRegistrationDAL
    {

        #region User Registration

                string AddUserRegistration(UserRegistration objUser);

                List<JTDC_Entity.Registration.UserRegistration> ListUser(JTDC_Entity.Registration.UserRegistration objUser);
                List<country> GetCountry(UserRegistration objUser);
                List<state> GetState(UserRegistration objUser);
                List<UserType> GetUserType(UserRegistration objUser);
                string CheckAvailability(UserRegistration UserName);
                List<Identity> GetIdentity(UserRegistration objUser);
                string MAXPHOTOID();
                
        #endregion

        #region Mobile OTP

                List<UserRegistration> GetOTP(UserRegistration objUser);
                string AddOTP(UserRegistration objUser);
      
        List<MobileAppVersion> GetMobileAppVersion(MobileVersion objUser);

        #endregion

    }
}
