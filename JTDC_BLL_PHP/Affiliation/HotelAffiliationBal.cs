using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_DAL.Affiliation;
using JTDC_Entity.Affiliation;
using JTDC_PHP.CustomClass;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using JTDC_DAL;
using System.Web;
using System.Configuration;
using MailEngine;
using esms_client;


namespace JTDC_PHP.Affiliation
{
   public class HotelAffiliationBal:IHotelAffiliationBal
   {
       HotelAffiliationDal objdal = new HotelAffiliationDal();
       List<Facility> facilitylist;
       List<RoomType_Tariff> roomtype_tariff;
       string rval,rval1;
       string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
       string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
       string WebsiteLogInUrl = ConfigurationManager.AppSettings["WebsiteLogInUrl"];
       bool smsFlag = true;
       bool mailFlag = true;
       //, List<RoomType_Tariff> listr, List<Document> listd, List<Photo> listp
       public string ManageHotelAffiliation(HotelAffiliationE objAffl)
        {


            rval = objdal.ManageHotelAffiliation(objAffl);//,listf
            
            strVal = rval.Split('/');

            if (strVal.Length == 2)
            {
                if (strVal[0] == "22")
                {

                    rval1 = "1" + "/" + "Your application submitted successfully with Application No. '" + strVal[1].ToString() + "'.Please keep this no. for future references. ";
                    try
                    {
                        ConfigureSMSForHotelAff(objAffl.MobileNo, strVal[1].ToString());
                    }
                    catch (Exception)
                    {
                        smsFlag = false;
                    }
                    //SendEmailIDHotelAffiliation(objAffl.EmailID, strVal[1].ToString());
                }
            }
            else if (strVal[0] == "59")
            {
                rval1 = "2" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "604")
            {
                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            return rval1;


        }
       public string ManageAgencyRegistration(AgencyRegistration objAgncy)
       {

           rval = objdal.ManageAgencyRegistration(objAgncy);//,listf

           strVal = rval.Split('/');

           if (strVal.Length == 2)
           {
               if (strVal[0] == "25")
               {

                   rval1 = "1" + "/" + "You have registered successfully with Registration No. '" + strVal[1].ToString() + "'.Please keep this no. for future references. ";
                   try
                   {
                      // ConfigureSMSForHotelAff(objAffl.MobileNo, strVal[1].ToString());
                   }
                   catch (Exception)
                   {
                       smsFlag = false;
                   }
                   //SendEmailIDHotelAffiliation(objAffl.EmailID, strVal[1].ToString());
               }
           }
           else if (strVal[0] == "59")
           {
               rval1 = "2" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
           }
           else if (strVal[0] == "26")
           {
               rval1 = "26" ;
           }
           //else if (strVal[0] == "604")
           //{
           //    rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
           //}
           return rval1;
       }
       //Ex--- SendEmailID(Subject,FromMailId,ToMailId,PopulateBody(string ApplicationNo));

       public int SendEmailIDHotelAffiliation(string ToMailId,string ApplicationNo)
       {
           string From = DGMEmail;
           string To = ToMailId;
           string mailbody = PopulateBodyHotelAffiliation(ApplicationNo);

           CommonMail mail = new CommonMail();

           return mail.SendMail("Hotel Affiliation", From, To, mailbody);
       }

       public int SendEmailIDTransportAffiliation(string ToMailId, string ApplicationNo)
       {
           string From = DGMEmail;
           string To = ToMailId;
           string mailbody = PopulateBodyTransportAffiliation(ApplicationNo);

           CommonMail mail = new CommonMail();

           return mail.SendMail("Transport Affiliation", From, To, mailbody);
       }

       public int SendEmailIDAgentAffiliation(string ToMailId, string ApplicationNo)
       {
           string From = DGMEmail;
           string To = ToMailId;
           string mailbody = PopulateBodyAgentAffiliation(ApplicationNo);

           CommonMail mail = new CommonMail();

           return 1;// mail.SendMail("Agent Affiliation", From, To, mailbody);
       }

       private string PopulateBodyHotelAffiliation(string ApplicationNo)
       {
           string body = string.Empty;
          
           body =  "Thank you for using our online hotel affiliation system. Your application no "+ApplicationNo+" has been submitted. It will be approved for further process after verification of details provided by you during the affiliation.";
          
           return body;

       }

       private string PopulateBodyTransportAffiliation(string ApplicationNo)
       {
           string body = string.Empty;
          
           body = "Thank you for using our online transport affiliation system. Your application no "+ApplicationNo+" has been submitted. It will be approved for further process after verification of details provided by you during the affiliation.";
          
           return body;

       }

       private string PopulateBodyAgentAffiliation(string ApplicationNo)
       {
           string body = string.Empty;
         
           body ="Thank you for using our online agent affiliation system. Your application no "+ApplicationNo+" has been submitted. It will be approved for further process after verification of details provided by you during the affiliation.";
          
           return body;

       }


       protected void ConfigureSMSForHotelAff(string MobileNo, string ApplicationNo)
       {

           //var values = Cast(obj, new { FromSms = "", ToSms = "" });

           SMSGetwayTour.sendSingleSMS(MobileNo, "Your Hotel Application has been submitted successfully With Application no " + ApplicationNo + " .");


       }

       protected void ConfigureSMSForTransportAff(string MobileNo, string ApplicationNo)
       {

           //var values = Cast(obj, new { FromSms = "", ToSms = "" });

           SMSGetwayTour.sendSingleSMS(MobileNo, "Your Transport Application has been submitted successfully With Application no " + ApplicationNo + " .");


       }

       protected void ConfigureSMSForAgentAff(string MobileNo, string ApplicationNo)
       {

           //var values = Cast(obj, new { FromSms = "", ToSms = "" });

           SMSGetwayTour.sendSingleSMS(MobileNo, "Sales Agent Acknowledgement No " + ApplicationNo + " . Please track your status in \"Track Status\" link . Thank You");


       }
          


        public List<state> GetState(HotelAffiliationE objAffl)
        {
            return objdal.GetState(objAffl);
        }
        public List<state> GetGSTINState(HotelAffiliationE objAffl)
        {
            return objdal.GetGSTINState(objAffl);
        }

        public List<District> GetDistrict(HotelAffiliationE objAffl)
        {
            return objdal.GetDistrict(objAffl);
        }

        public List<Location> GetLocation(HotelAffiliationE objAffl)
        {
           return objdal.GetLocation(objAffl);
        }

        public List<Facility> GetFacility(HotelAffiliationE objAffl)
        {
            return objdal.GetFacility(objAffl);
        }

        public List<RoomType_Tariff> GetRoomType(HotelAffiliationE objAffl)
        {
            return objdal.GetRoomType(objAffl);
        }

        public List<Bank> GetBank(HotelAffiliationE objAffl)
        {
            return objdal.GetBank(objAffl);
        }


        public List<HotelAffiliationE> GetHotelAffiliation(HotelAffiliationE objAffl)
        {
            return objdal.GetHotelAffiliation(objAffl);
        }


        public List<Category> GetCategory(TransportAffiliationE objAffl)
        {
           return objdal.GetCategory(objAffl);
        }

        public List<SubCategory> GetSubCategory(TransportAffiliationE objAffl)
        {
            return objdal.GetSubCategory(objAffl);
        }

        public List<City> GetCity(TransportAffiliationE objAffl)
        {
            return objdal.GetCity(objAffl);
        }


        public string ManageTransportAffiliation(TransportAffiliationE objAffl)
        {
            rval= objdal.ManageTransportAffiliation(objAffl);

       
            strVal = rval.Split('/');

            if (strVal.Length == 3)
            {
                if (strVal[0] == "22")
                {

                    rval1 = "1" + "/" + "Your application submitted successfully with Application No. '" + strVal[1].ToString() + "'.Please keep this no. for future references. /" + strVal[2];
                    try
                    {
                        ConfigureSMSForTransportAff(objAffl.vchMob, strVal[1].ToString());
                    }
                    catch(Exception)
                    {
                        smsFlag=false;
                    }
                    //SendEmailIDTransportAffiliation(objAffl.vchEmailId, strVal[1].ToString());
                }
            }
            else if (strVal[0] == "59")
            {
                rval1 = "2" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "604")
            {
                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            return rval1;

        }

        string[] strVal;
        public string ManageAgentAffiliation(AgentAffiliationE objAffl)
        {


            rval = objdal.ManageAgentAffiliation(objAffl);
            strVal = rval.Split('/');

            if (strVal.Length == 2)
            {
                if (strVal[0] == "22")
                {

                    rval1 = "1" + "/" + strVal[0] + "/" + "Your application submitted successfully with Application No. '" + strVal[1].ToString() + "'.Please keep this no. for future references.";

                    try
                    {
                        ConfigureSMSForAgentAff(objAffl.vchMobileNo, strVal[1].ToString());
                    }
                    catch (Exception)
                    {
                        smsFlag = false;
                    }
                    //SendEmailIDAgentAffiliation(objAffl.vchEmailID, strVal[1].ToString());
                }
                else if (strVal[0] == "606")//// Renew sales agent
                {

                    rval1 = "1" + "/" + strVal[0] + "/" + "Your application is applied for renewal successfully with Application No. '" + strVal[1].ToString() + "'.Please keep this no. for future references.";

                    try
                    {
                        ConfigureSMSForAgentAff(objAffl.vchMobileNo, strVal[1].ToString());
                    }
                    catch (Exception)
                    {
                        smsFlag = false;
                    }
                    //SendEmailIDAgentAffiliation(objAffl.vchEmailID, strVal[1].ToString());
                }

            }
            else if (strVal[0] == "59")
            {
                rval1 = "2" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "604")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "23")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "24")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "14")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "28")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "29")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "30")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "32")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            else if (strVal[0] == "31")
            {
                rval1 = "1" + "/" + strVal[0] + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strVal[0]));
            }
            return rval1;
        }

        public List<TransportAffiliationE> GetTransportAffiliation(TransportAffiliationE objAffl)
        {
            return objdal.GetTransportAffiliation(objAffl);
        }

        public List<AgentAffiliationE> GetAgentAffiliation(AgentAffiliationE objAffl)
        {
            return objdal.GetAgentAffiliation(objAffl);
        }

        public int GetMaxUploadId(HotelAffiliationE objAffl)
        {
            CommonDAL obj = new CommonDAL();
            return obj.GetMaxUploadId(objAffl.Action);
        }
        public SingleWindowTrackSts TrackAffiliation(HotelAffiliationE objAffl)
        {
            HotelAffiliationDal objdal = new HotelAffiliationDal();
            SingleWindowTrackSts objSingle = new SingleWindowTrackSts();

            if (objAffl.intlevelid == 61)
            {
               
               
                IEnumerable<TrackSts> retval = from s in objdal.GetHotelAffiliation(objAffl)
                                               select new TrackSts
                                               {
                                                   ApplicationNo = s.vchapplicationno,
                                                   ApprovalCode = s.intApprovalSts,
                                                   ApprovalStatus = s.vchApprovests,
                                                   ApprovedDate = s.dtmPaymentdt,
                                                   ContactPerson = s.ContactPerson,
                                                   MobileNo = s.MobileNo,
                                                   PIN = s.PIN,
                                                   PropertyName = s.vchPropertyName,
                                                   Address = s.Address,
                                                   PaymentCode = s.intPaymentSts,
                                                   PaymentStatus = s.vchPaymentSts,
                                                   Actiontakenby = s.vchactiontakenby,
                                                   Actiontobetakenby = s.vchactiontobetakenby,
                                                   AppliedOn = s.CreatedOnn,
                                                   Amount = s.amount

                                               };
                objSingle.ListTrackSts = retval.ToList();

            }
            else if (objAffl.intlevelid == 62)
            {
                AgentAffiliationE objAfflA = new AgentAffiliationE();
                objAfflA.Action = objAffl.Action;
                objAfflA.vchapplicationNo = objAffl.vchapplicationno;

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
            }

            else if (objAffl.intlevelid == 63)
            {
                TransportAffiliationE objAfflT = new TransportAffiliationE();
                objAfflT.Action = objAffl.Action;
                objAfflT.vchApplicationNo = objAffl.vchapplicationno;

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
            }

            
            return objSingle;
        }

        public List<AgentAffiliationE> GetAgentAffiliationPaymentDtl(AgentAffiliationE objAffl)
        {
            return objdal.GetAgentAffiliationPaymentDtl(objAffl);
        }

        public List<AgentAffiliationE> GetTIC(AgentAffiliationE objAffl)
        {
            return objdal.GetTIC(objAffl);
        }

        public string ManageAgentAffiliationProfile(AgentAffiliationE objAffl)
        {
            //return objdal.ManageAgentAffiliationProfile(objAffl);

            rval = objdal.ManageAgentAffiliationProfile(objAffl);

            if (rval == "2")
            {

                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));

                   
            }
            else if (rval == "59")
            {
                rval1 = "2" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "604")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "23")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "24")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "14")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "28")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "29")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "30")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "32")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "31")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "605")
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "33") // incase no duplicacy returns 33 
            {
                rval1 = "1" + "/" + rval + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            return rval1;
        }

   }
}
