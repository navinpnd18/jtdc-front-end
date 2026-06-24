using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity.Registration;

namespace JTDC_PHP.Registration
{    [ServiceContract]
    interface IUserRegistrationBAL
    {
        
         //------------------------Used for Add new record and update existing user
        [OperationContract]
        string AddUserRegistration(UserRegistration objUser);

        //------------------------Used for edit record 
        [OperationContract]
         

        List<UserRegistration> ListUser(UserRegistration objUser);
        //------------------------Used to fill country
        [OperationContract]
        List<country> GetCountry(UserRegistration objUser);
        //------------------------Used to fill state on country wise
        [OperationContract]
        List<state> GetState(UserRegistration objUser);
        //------------------------Used to get max no
        [OperationContract]
        int MAXPHOTOID();
        //------------------------Used to check username availability
        [OperationContract]
        string CheckAvailability(UserRegistration UserName);
        //------------------------Used to fill user type
        [OperationContract]
        List<UserType> GetUserType(UserRegistration objUser);
     //------------------------Used to fill Identity
        [OperationContract]
        List<Identity> GetIdentity(UserRegistration objUser);
         [OperationContract]
         string ViewFacilityMaster();
    }  
}
