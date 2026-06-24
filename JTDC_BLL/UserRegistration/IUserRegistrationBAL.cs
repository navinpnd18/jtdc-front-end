using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity.Registration;

namespace JTDC_BLL.UserRegistrationn
{ [ServiceContract]
   public interface IUserRegistrationBAL
    {
      [OperationContract]
    string AddUserRegistration(JTDC_Entity.Registration.UserRegistration objUser);
    [OperationContract]
      List<JTDC_Entity.Registration.UserRegistration> ListUser(JTDC_Entity.Registration.UserRegistration objUser);
    //[OperationContract]
    //List<country> GetCountry();
    // [OperationContract]
    //List<state> GetState(JTDC_Entity.Registration.UserRegistration objUser);
    [OperationContract]
     string MAXPHOTOID();
    [OperationContract]
    string CheckAvailability(JTDC_Entity.Registration.UserRegistration UserName);
   
    }
}
