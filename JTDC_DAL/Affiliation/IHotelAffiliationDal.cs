using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Affiliation;

namespace JTDC_DAL.Affiliation
{
   public  interface IHotelAffiliationDal
    {
        //,List<RoomType_Tariff> listr,List<Document> listd,List<Photo> listp
        string ManageHotelAffiliation(HotelAffiliationE objAffl);//,List<Facility> listf
       List<state> GetState(HotelAffiliationE objAffl);
       List<District> GetDistrict(HotelAffiliationE objAffl);
       List<Location> GetLocation(HotelAffiliationE objAffl);
       List<Facility> GetFacility(HotelAffiliationE objAffl);
       List<RoomType_Tariff> GetRoomType(HotelAffiliationE objAffl);
       List<Bank> GetBank(HotelAffiliationE objAffl);
       List<HotelAffiliationE> GetHotelAffiliation(HotelAffiliationE objAffl);

       List<RoomType_Tariff> GetHotelAffiliationRoom(HotelAffiliationE objAffl);
       //-------------------------------------------TRANSPORT AFFILIATION
       List<Category> GetCategory(TransportAffiliationE objAffl);
       List<SubCategory> GetSubCategory(TransportAffiliationE objAffl);
       List<City> GetCity(TransportAffiliationE objAffl);

       string ManageTransportAffiliation(TransportAffiliationE objAffl);
       List<TransportAffiliationE> GetTransportAffiliation(TransportAffiliationE objAffl);

       //--------------------------------------------AGENT AFFILIATION

       string ManageAgentAffiliation(AgentAffiliationE objAffl);
       List<AgentAffiliationE> GetAgentAffiliation(AgentAffiliationE objAffl);
     //-------------------------------------------------Agent Block Unblock
       string ManageAgentBlockUnblock(AgentAffiliationE objAgent);

       string ManageAffiliationConfiguration(HotelAffiliationE objAffl);
       List<HotelAffiliationE> GetAffiliationConfiguration(HotelAffiliationE objAffl);
       string ManageAgencyRegistration(AgencyRegistration objAgncy);
       List<AgencyRegistration> GetAgencyRegistration(AgencyRegistration objAgent);
       string ManageTouristStatistic(AgencyRegistration objAgncy);
       List<AgencyRegistration> GetTouristStatistic(AgencyRegistration objAgent);
       List<state> GetGSTINState(HotelAffiliationE objAffl);
       List<AgentAffiliationE> GetAgentAffiliationPaymentDtl(AgentAffiliationE objAffl);
       // Added by Subhashree Chinaray on 02-09-2017
       string ManageDeemedApproval(AgentAffiliationE objAffl);
       //Added by Subhashree Chinaray on 04-12-2017
       string ManageAgentAffiliationProfile(AgentAffiliationE objAffl);
       List<AgentAffiliationE> GetAgentAffiliationForProfileEditPermit(AgentAffiliationE objAffl);
    }

}
