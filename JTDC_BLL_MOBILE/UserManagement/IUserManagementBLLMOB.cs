using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity.ManageUser;
using JTDC_Entity.Registration;
using JTDC_Entity.Affiliation;
using  JTDC_Entity;


namespace JTDC_BLL_MOBILE.UserManagement
{
    [ServiceContract]
    interface IUserManagementBLLMOB
    {
        [OperationContract]
        UserManagementEMOBJson user_login(UserRegistration objuser);
        [OperationContract]
        UserManagementEMOBJson signup(UserRegistration objuser);
        [OperationContract]
        StateEMOBJson state(UserRegistration objuser);
        [OperationContract]
        CountryEMOBJson country(UserRegistration objuser);
        [OperationContract]
        IdentityEMOBJson Identity(UserRegistration objuser);
        [OperationContract]
        BookingHistoryMOBJson my_hotel_booking(BookingHistoryE objBookHis);
        [OperationContract]
        SingleWindowTrackSts TrackHotelAffiliation(HotelAffiliationE objAffl);
        [OperationContract]
        SingleWindowTrackSts TrackTransportAffiliation(HotelAffiliationE objAffl);
        [OperationContract]
        SingleWindowTrackSts TrackAgentAffiliation(HotelAffiliationE objAffl);
        [OperationContract]
        UserManagementEMOB_OTPJson GenerateOTP(UserRegistration objuser);
        [OperationContract]
        List<MobileAppVersion> MobileApp_Version(MobileVersion ObjMob);
        [OperationContract]
        UserManagementEMOB_OTPJson ChangePwd(UserRegistration objuser);
    }
}
