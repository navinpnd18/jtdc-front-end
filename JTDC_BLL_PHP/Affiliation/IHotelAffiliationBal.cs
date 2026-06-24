using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity.Affiliation;

namespace JTDC_PHP.Affiliation
{
    [ServiceContract]
    interface IHotelAffiliationBal
    {
        //HOTEL AFFILIATION 
       
        [OperationContract]
       string ManageHotelAffiliation(HotelAffiliationE objAffl);//, List<Facility> listf
        //, List<RoomType_Tariff> listr, List<Document> listd, List<Photo> listp
        [OperationContract]
        List<state> GetState(HotelAffiliationE objComplaint);
       
        [OperationContract]
        List<District> GetDistrict(HotelAffiliationE objComplaint);
        [OperationContract]
        List<Location> GetLocation(HotelAffiliationE objComplaint);
        [OperationContract]
        List<Facility> GetFacility(HotelAffiliationE objComplaint);
        [OperationContract]
        List<RoomType_Tariff> GetRoomType(HotelAffiliationE objComplaint);
        [OperationContract]
        List<Bank> GetBank(HotelAffiliationE objComplaint);
        [OperationContract]
        List<HotelAffiliationE> GetHotelAffiliation(HotelAffiliationE objAffl);
        [OperationContract]

        //TRANSPORT AFFILIATION 
        List<Category> GetCategory(TransportAffiliationE objAffl);
        [OperationContract]
        List<SubCategory> GetSubCategory(TransportAffiliationE objAffl);
        [OperationContract]
        List<City> GetCity(TransportAffiliationE objAffl);
        [OperationContract]
        string ManageTransportAffiliation(TransportAffiliationE objAffl);
        [OperationContract]
        List<TransportAffiliationE> GetTransportAffiliation(TransportAffiliationE objAffl);



        [OperationContract]
        string ManageAgentAffiliation(AgentAffiliationE objAffl);
        [OperationContract]
        List<AgentAffiliationE> GetAgentAffiliation(AgentAffiliationE objAffl);

        [OperationContract]
        int GetMaxUploadId(HotelAffiliationE objAffl);
        [OperationContract]
        int SendEmailIDHotelAffiliation(string ToMailId,string ApplicationNo);
        [OperationContract]
        int SendEmailIDTransportAffiliation(string ToMailId, string ApplicationNo);
        [OperationContract]
        int SendEmailIDAgentAffiliation(string ToMailId, string ApplicationNo);
        [OperationContract]
        SingleWindowTrackSts TrackAffiliation(HotelAffiliationE objAffl);
        [OperationContract]
        string ManageAgencyRegistration(AgencyRegistration objAgncy);

        [OperationContract]
        List<state> GetGSTINState(HotelAffiliationE objAffl);

        [OperationContract]
        List<AgentAffiliationE> GetAgentAffiliationPaymentDtl(AgentAffiliationE objAffl);

        [OperationContract]
        List<AgentAffiliationE> GetTIC(AgentAffiliationE objAffl);
        
        [OperationContract]
        string ManageAgentAffiliationProfile(AgentAffiliationE objAffl);
    }
}
