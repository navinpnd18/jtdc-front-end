using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity.Affiliation;
using JTDC_DAL.Affiliation;

namespace JTDC_BLL.Affiliation
{
    [ServiceContract]
   public interface IHotelAffiliationBal
    {
        [OperationContract]
        List<HotelAffiliationE> GetHotelAffiliation(HotelAffiliationE objAffl);
        [OperationContract]
        List<RoomType_Tariff> GetHotelAffiliationRoom(HotelAffiliationE objAffl);
        [OperationContract]
        string ManageHotelAffiliation(HotelAffiliationE objAffl);

        [OperationContract]
        List<state> GetState(HotelAffiliationE objAffl);
        [OperationContract]
        List<District> GetDistrict(HotelAffiliationE objAffl);
        [OperationContract]
        List<Location> GetLocation(HotelAffiliationE objAffl);
        [OperationContract]
        List<RoomType_Tariff> GetRoomType(HotelAffiliationE objAffl);
        [OperationContract]
        List<Bank> GetBank(HotelAffiliationE objAffl);

        [OperationContract]
        List<TransportAffiliationE> GetTransportAffiliation(TransportAffiliationE objAffl);
        [OperationContract]
        string ManageTransportAffiliation(TransportAffiliationE objAffl);
        [OperationContract]
        List<AgentAffiliationE> GetAgentAffiliation(AgentAffiliationE objAffl);
        [OperationContract]
        string ManageAgentAffiliation(AgentAffiliationE objAffl);
        [OperationContract]
        string ManageAgentBlockUnblock(AgentAffiliationE objAgent);
        [OperationContract]
        string ManageAffiliationConfiguration(HotelAffiliationE objAffl);
        [OperationContract]
        List<HotelAffiliationE> GetAffiliationConfiguration(HotelAffiliationE objAffl);
        [OperationContract]
        List<AgencyRegistration> GetAgencyRegistration(AgencyRegistration objAgent);
        [OperationContract]
        string ManageAgencyRegd(AgencyRegistration objAgency);
        [OperationContract]
        string ManageTouristStatistic(AgencyRegistration objAgncy);
        [OperationContract]
        List<AgencyRegistration> GetTouristStatistic(AgencyRegistration objAgent);
        [OperationContract]
        List<AgentAffiliationE> GetAgentAffiliationPaymentDtl(AgentAffiliationE objAffl);
        [OperationContract]
        string ManageDeemedApproval(AgentAffiliationE objAffl);

        [OperationContract]
        List<AgentAffiliationE> GetAgentAffiliationForProfileEditPermit(AgentAffiliationE objAffl);
        [OperationContract]
        string ManageAgentAffiliationProfile(AgentAffiliationE objAffl);
    }
}
