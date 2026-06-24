using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_BLL.Fault;
using JTDC_DAL.Affiliation;
using JTDC_Entity.Affiliation;

namespace JTDC_BLL.Affiliation
{

    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
    public class HotelAffiliationBal:IHotelAffiliationBal
    {
        HotelAffiliationDal objdal = new HotelAffiliationDal();
        
     
    
      public  List<HotelAffiliationE>  GetHotelAffiliation(HotelAffiliationE objAffl)
        {
           return objdal.GetHotelAffiliation(objAffl);

        }

      public List<RoomType_Tariff> GetHotelAffiliationRoom(HotelAffiliationE objAffl)
      {
          return objdal.GetHotelAffiliationRoom(objAffl);

      }
      public string ManageHotelAffiliation(HotelAffiliationE objAffl)
      {
        return  objdal.ManageHotelAffiliation(objAffl);
          //,listr,listd,listp
      }


      public List<TransportAffiliationE> GetTransportAffiliation(TransportAffiliationE objAffl)
      {
          return objdal.GetTransportAffiliation(objAffl);
      }

      public string ManageTransportAffiliation(TransportAffiliationE objAffl)
      {
          return objdal.ManageTransportAffiliation(objAffl);
      }


      public List<AgentAffiliationE> GetAgentAffiliation(AgentAffiliationE objAffl)
      {
          return objdal.GetAgentAffiliation(objAffl);
      }


      public string ManageAgentAffiliation(AgentAffiliationE objAffl)
      {
          return objdal.ManageAgentAffiliation(objAffl);
      }


      public List<state> GetState(HotelAffiliationE objAffl)
      {
          return objdal.GetState(objAffl);
      }

      public List<District> GetDistrict(HotelAffiliationE objAffl)
      {
          return objdal.GetDistrict(objAffl);
      }

      public List<Location> GetLocation(HotelAffiliationE objAffl)
      {
          return objdal.GetLocation(objAffl);
      }

      public List<RoomType_Tariff> GetRoomType(HotelAffiliationE objAffl)
      {
          return objdal.GetRoomType(objAffl);
      }

      public List<Bank> GetBank(HotelAffiliationE objAffl)
      {
          return objdal.GetBank(objAffl);
      }
      public string ManageAgentBlockUnblock(AgentAffiliationE objAgent)
      {
          return objdal.ManageAgentBlockUnblock(objAgent);
      }
      public string ManageAffiliationConfiguration(HotelAffiliationE objAffl)
      {
          return objdal.ManageAffiliationConfiguration(objAffl);
      }
      public List<HotelAffiliationE> GetAffiliationConfiguration(HotelAffiliationE objAffl)
      {
          return objdal.GetAffiliationConfiguration(objAffl);
      }
      public List<AgencyRegistration> GetAgencyRegistration(AgencyRegistration objAgent)
      {
          return objdal.GetAgencyRegistration(objAgent);
      }
      public string ManageAgencyRegd(AgencyRegistration objAgency)
      {
          return objdal.ManageAgencyRegistration(objAgency);
          //,listr,listd,listp
      }

      public string ManageTouristStatistic(AgencyRegistration objAgncy)
      {
          return objdal.ManageTouristStatistic(objAgncy);

      }
      public List<AgencyRegistration> GetTouristStatistic(AgencyRegistration objAgent)
      {
          return objdal.GetTouristStatistic(objAgent);
      }

      public List<AgentAffiliationE> GetAgentAffiliationPaymentDtl(AgentAffiliationE objAffl)
      {
          return objdal.GetAgentAffiliationPaymentDtl(objAffl);
      }
    
        public string ManageDeemedApproval(AgentAffiliationE objAffl)
        {
            return objdal.ManageDeemedApproval(objAffl);
        }

       public List<AgentAffiliationE> GetAgentAffiliationForProfileEditPermit(AgentAffiliationE objAffl)
        {
            return objdal.GetAgentAffiliationForProfileEditPermit(objAffl);
        }

       public string ManageAgentAffiliationProfile(AgentAffiliationE objAffl)
       {
           return objdal.ManageAgentAffiliationProfile(objAffl);
       }
    }
}
