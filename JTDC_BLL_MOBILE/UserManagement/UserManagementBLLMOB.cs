using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Registration;
using JTDC_Entity.ManageUser;
using JTDC_DAL.UserRegistrationDAL;
using JTDC_Entity.Affiliation;
using JTDC_DAL.Affiliation;
using System.ServiceModel.Web;
using JTDC_Entity;
using JTDC_DAL;
using esms_client;
namespace JTDC_BLL_MOBILE.UserManagement
{
  public class UserManagementBLLMOB:IUserManagementBLLMOB
  {
      //********************************************************  User log in   ******************************************************
      [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "user_login")]
        public UserManagementEMOBJson user_login(UserRegistration objuser)
        {
            UserRegistrationDAL obj = new UserRegistrationDAL();
            UserManagementEMOBJson objJsonData = new UserManagementEMOBJson();
            IEnumerable<UserManagementEMOB> retval = from s in obj.ListUser(objuser)
                                                     select new UserManagementEMOB
                                                        {
                                                            RegistrationId = s.RegistrationId,
                                                            Name = s.VisitorName,
                                                            Addresss = s.Addresss,
                                                            Mobile = s.Mobile,
                                                            EmailId = s.EmailId,
                                                            Photo = s.Imgpath,
                                                            status=s.Statuss,
                                                            UserName=s.Username,
                                                            City = s.City,
                                                            CountryNm = s.CountryNm,
                                                            StateNm = s.StateNm

                                                        };
          
            objJsonData.user_login_result = retval.ToList();
            objJsonData.statuss = retval.Select(r => r.status).First().ToString();
           
            return objJsonData;

        }


      //********************************************************  Sign Up   ******************************************************
      [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "signup")]
      public UserManagementEMOBJson signup(UserRegistration objuser)
      {
          UserRegistrationDAL obj = new UserRegistrationDAL();
          UserManagementEMOBJson objJsonData = new UserManagementEMOBJson();
          string result = obj.AddUserRegistration(objuser);// Action used "UM" for update and "A" for insert
          string[] resval = result.Split('/');
          if (resval.Length == 2)
          {
              objuser.Action = "L";
              objuser.LevelDetailId = 0;
             
              IEnumerable<UserManagementEMOB> retval = from s in obj.ListUser(objuser)
                                                       select new UserManagementEMOB
                                                       {
                                                           RegistrationId = s.RegistrationId,
                                                           Name = s.VisitorName,
                                                           Addresss = s.Addresss,
                                                           Mobile = s.Mobile,
                                                           EmailId = s.EmailId,
                                                           Photo = s.Imgpath,
                                                           status = s.Statuss,
                                                           City=s.City,
                                                           CountryNm=s.CountryNm,
                                                           StateNm=s.StateNm
                                                       };
              objJsonData.user_login_result = retval.ToList();
              objJsonData.statuss = "1";
              return objJsonData;
          }
          else if (resval[0] == "21") 
          {
              objuser.Action = "E";
              objuser.LevelDetailId = 0;

              IEnumerable<UserManagementEMOB> retval = from s in obj.ListUser(objuser)
                                                       select new UserManagementEMOB
                                                       {
                                                           RegistrationId = s.RegistrationId,
                                                           Name = s.VisitorName,
                                                           Addresss = s.Addresss,
                                                           Mobile = s.Mobile,
                                                           EmailId = s.EmailId,
                                                           Photo = s.Imgpath,
                                                           status = s.Statuss,
                                                           City = s.City,
                                                           CountryNm = s.CountryNm,
                                                           StateNm = s.StateNm
                                                       };
              objJsonData.user_login_result = retval.ToList();
              objJsonData.statuss = "1";
              return objJsonData;

          }
          else if (resval[0] == "4")
          {
              objJsonData.statuss = "2";
              return objJsonData;

          }
          else if (resval[0] == "14")//Check for mail
          {
            objJsonData.statuss = "4";
              return objJsonData;
          }
          else
          {

              objJsonData.statuss = "3";
              return objJsonData;

          }
         
      }



      [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "state")]
      public StateEMOBJson state(UserRegistration objuser)
      {
          UserRegistrationDAL obj = new UserRegistrationDAL();
          StateEMOBJson objJsonData = new StateEMOBJson();
          IEnumerable<statee> retval = from s in obj.GetState(objuser)
                                      select new statee
                                                   {
                                                      StateID=s.StateID,
                                                      StateNm=s.StateNm

                                                   };

          objJsonData.state_result = retval.ToList();
         
          return objJsonData;
      }

      [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "country")]
      public CountryEMOBJson country(UserRegistration objuser)
      {
          UserRegistrationDAL obj = new UserRegistrationDAL();
          CountryEMOBJson objJsonData = new CountryEMOBJson();
          IEnumerable<countryy> retval = from s in obj.GetCountry(objuser)
                                         select new countryy
                                       {
                                           CountryID = s.CountryID,
                                           CountryNm = s.CountryNm

                                       };

          objJsonData.country_result = retval.ToList();

          return objJsonData;
      }

       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "Identity")]
      public IdentityEMOBJson Identity(UserRegistration objuser)
      {
          UserRegistrationDAL obj = new UserRegistrationDAL();
          IdentityEMOBJson objJsonData = new IdentityEMOBJson();
          IEnumerable<Identity> retval = from s in obj.GetIdentity(objuser)
                                         select new Identity
                                         {
                                             IdentityId = s.IdentityId,
                                             IdentityName = s.IdentityName

                                         };

          objJsonData.Identity_result = retval.ToList();

          return objJsonData;
      }
       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "my_hotel_booking")]

      public BookingHistoryMOBJson my_hotel_booking(BookingHistoryE objBookHis)
       {
          PropertyManageDAL proxy=new PropertyManageDAL();
          BookingHistoryMOBJson objbook=new BookingHistoryMOBJson();
          IEnumerable<BookingHistoryMOB> retval = from s in proxy.GetBookingHistory(objBookHis)
                                                  select new BookingHistoryMOB
                                                  {

                                                      CheckInDate = s.CheckInDate,
                                                      CheckOutDate = s.CheckOutDate,
                                                      BookingDate = s.BookingDate,
                                                      CancelStatus = s.CancelStatus,
                                                      HotelName = s.HotelName,
                                                      NoOfRoom = s.NoOfRoom,
                                                      CustomerId = s.CustomerId,
                                                      TaxAmount = s.TaxAmount,
                                                      BitStatus = s.BitStatus,
                                                      TotalAmount = s.TotalAmount,
                                                      CustomerName = s.CustomerName,
                                                      intCancelStatus = s.intCancelStatus,
                                                      IdentityNo = s.IdentityNo,
                                                      IdentityTypeNm = s.IdentityTypeNm,
                                                      IdentityType = s.IdentityType,
                                                      intBookingId = s.intBookingId,
                                                      Addresss = s.Addresss,
                                                      PaidAmount = s.PaidAmount,
                                                      TransactionNo = s.TransactionNo,
                                                      Gender = s.Gender,
                                                      PaymentStatus=s.PaymentStatus,
                                                      BookingRefNo=s.BookingRefNo,
                                                      Photo=s.IdentityTypeNm,
                                                      Adult=s.AdultsNo,
                                                      child=s.ChildNo,
                                                      ExtPax=s.intExtraPerson
                                                  };

          objbook.listBookHistry = retval.ToList();
          return objbook;

       }



       //Method for Single Window Service

       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "HotelTrackStatus")]
       public SingleWindowTrackSts TrackHotelAffiliation(HotelAffiliationE objAffl)
       {
           HotelAffiliationDal objdal = new HotelAffiliationDal();
           SingleWindowTrackSts objSingle = new SingleWindowTrackSts();
           IEnumerable<TrackSts> retval = from s in objdal.GetHotelAffiliation(objAffl)
                                          select new TrackSts
                                          {
                                              ApplicationNo = s.vchapplicationno,
                                              ApprovalCode = s.intApprovalSts,
                                              ApprovalStatus = s.vchApprovests,
                                              ApprovedDate = s.dtmPaymentdt,
                                              ContactPerson=s.ContactPerson,
                                              MobileNo=s.MobileNo,
                                              PIN=s.PIN,
                                              PropertyName=s.vchPropertyName,
                                              Address=s.Address,
                                              PaymentCode=s.intPaymentSts,
                                              PaymentStatus=s.vchPaymentSts,
                                              Actiontakenby = s.vchactiontakenby,
                                              Actiontobetakenby = s.vchactiontobetakenby,
                                              AppliedOn=s.CreatedOnn,
                                              Amount=s.amount

                                          };

           objSingle.ListTrackSts = retval.ToList();
           return objSingle;
       }


       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "TransportTrackStatus")]
       public SingleWindowTrackSts TrackTransportAffiliation(HotelAffiliationE objAffl)
       {
           TransportAffiliationE objAfflT =new TransportAffiliationE();
           objAfflT.Action = objAffl.Action;
           objAfflT.vchApplicationNo = objAffl.vchapplicationno;

           HotelAffiliationDal objdal = new HotelAffiliationDal();
           SingleWindowTrackSts objSingle = new SingleWindowTrackSts();
           IEnumerable<TrackSts> retval = from s in objdal.GetTransportAffiliation(objAfflT)
                                          select new TrackSts
                                          {
                                              ApplicationNo = s.vchApplicationNo,
                                              ApprovalCode = s.intApprovalSts,
                                              ApprovalStatus = s.Approvests,
                                              ApprovedDate = s.dtmPaymentdt,
                                              ContactPerson = s.vchContactPerson,
                                              MobileNo = s.vchMob,
                                              PIN = s.vchPIN,
                                              PropertyName = s.vchTransporterName,
                                              Address = s.vchAddress,
                                              PaymentCode = s.intPaymentSts,
                                              PaymentStatus = s.PaymentSts,
                                              Actiontakenby = s.vchactiontakenby,
                                              Actiontobetakenby = s.vchactiontobetakenby,
                                              AppliedOn = s.CreatedOnn,
                                              Amount = s.amount

                                          };

           objSingle.ListTrackSts = retval.ToList();
           return objSingle;
       }


       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "AgentTrackStatus")]
       public SingleWindowTrackSts TrackAgentAffiliation(HotelAffiliationE objAffl)
       {
           AgentAffiliationE objAfflA = new AgentAffiliationE();
           objAfflA.Action = objAffl.Action;
           objAfflA.vchapplicationNo = objAffl.vchapplicationno;

           HotelAffiliationDal objdal = new HotelAffiliationDal();
           SingleWindowTrackSts objSingle = new SingleWindowTrackSts();
           IEnumerable<TrackSts> retval = from s in objdal.GetAgentAffiliation(objAfflA)
                                          select new TrackSts
                                          {
                                              ApplicationNo = s.vchapplicationNo,
                                              ApprovalCode = s.vchApprovests,
                                              ApprovalStatus = s.Approvests,
                                              ApprovedDate = s.dtmPaymentdt,
                                              ContactPerson = s.vchContactPerson,
                                              MobileNo = s.vchMobileNo,
                                              PIN = s.vchPIN,
                                              PropertyName = s.vchAgentName,
                                              Address = s.vchAddress,
                                              PaymentCode = s.vchPaymentSts,
                                              PaymentStatus = s.PaymentSts,
                                              Actiontakenby = s.vchactiontakenby,
                                              Actiontobetakenby = s.vchactiontobetakenby,
                                              AppliedOn = s.CreatedOnn,
                                              Amount = s.amount

                                          };

           objSingle.ListTrackSts = retval.ToList();
           return objSingle;
       }


       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "getVersion")]
       public List<MobileAppVersion> MobileApp_Version(MobileVersion ObjMob)
       {
           List<MobileAppVersion> lstResult = new List<MobileAppVersion>();
           UserRegistrationDAL obj = new UserRegistrationDAL();
           lstResult = obj.GetMobileAppVersion(ObjMob);
           return lstResult;

       }

       string rndNumbermob = string.Empty;
       bool smsFlag = true;

       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "GenerateOTP")]
       public UserManagementEMOB_OTPJson GenerateOTP(UserRegistration objuser)
       {
           UserRegistrationDAL obj = new UserRegistrationDAL();
           UserManagementEMOB_OTPJson objJsonData = new UserManagementEMOB_OTPJson();
           // generate OTP
           Random rdm = new Random();
           rndNumbermob = rdm.Next(1000, 9999).ToString();
           objuser.HomePhone = rndNumbermob;
           string result = obj.AddOTP(objuser);// Action used to validate mobile no and save OTP
           string[] resval = result.Split('-');
           if (resval[0] == "1")
           {
               //SMS OTP
               ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
               try
               {
                   ConfigureSMSForBooking(objuser.Mobile, rndNumbermob);
               }
               catch (Exception)
               {
                   smsFlag = false;
               }
               ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



               objJsonData.statuss = "1"; //saved OTP and validated mob no
               objJsonData.OTP = resval[1];
               return objJsonData;
           }
           else if (resval[0] == "2")
           {
               objJsonData.statuss = "2"; //invalid mob no
               return objJsonData;

           }

           return objJsonData;

       }


       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "ChangePwd")]
       public UserManagementEMOB_OTPJson ChangePwd(UserRegistration objuser)
       {
           UserRegistrationDAL obj = new UserRegistrationDAL();
           UserManagementEMOB_OTPJson objJsonData = new UserManagementEMOB_OTPJson();
         
           string result = obj.AddOTP(objuser);// Action used to validate otp and changed password
           
           if (result == "1")
           {
               objJsonData.statuss = "1"; //PASSWORD CHANGED
               
               return objJsonData;
           }
           else if (result == "2")
           {
               objJsonData.statuss = "2"; // INVALID OTP
               return objJsonData;

           }

           return objJsonData;

       }


       protected void ConfigureSMSForBooking(string MobileNo,string OTP)
       {

           try
           {
               SMSGetwayTour.sendSingleSMS(MobileNo, "Your OTP is " + OTP + " .");
           }
           catch (Exception ex)
           {
               throw ex;
               
           }
           finally
           {
               
           }

       }



  }







  }

