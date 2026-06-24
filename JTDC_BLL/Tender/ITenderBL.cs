using System.Collections.Generic;
using System.ServiceModel;
using JTDC_Entity;

namespace JTDC_BLL.Business
{
    [ServiceContract]
    public partial interface ITenderBL
    {
        [OperationContract]
        string ManageTender(Tender objTender);
        [OperationContract]
        string ManageUnappliedTender(Tender objTender);
        [OperationContract]
        List<Tender> ViewUnappliedTender(Tender objTender);
        [OperationContract]
        string ManageThreeBidTender(Tender objTender);
        [OperationContract]
        List<Tender> ViewTender(Tender objTender);
        [OperationContract]
        string ManageCurrentTender(CurTender objTender);
        [OperationContract]
        List<Tender> ViewCurrentTender(Tender objTender);
        [OperationContract]
        string ManageOpenedTender(CurTender objTender);
        [OperationContract]
        List<Tender> ViewOpenedTender(Tender objTender);
        [OperationContract]
        List<Tender> Fillddlst(Tender objfldlst);
        [OperationContract]
        List<Tender> FillWNddlst(Tender objdd);
        [OperationContract]
        string AddUploadDocument(Tender objUpld);
        [OperationContract]
        List<Tender> ViewTndrDoc(Tender objTnV);
        [OperationContract]
        string ManageAwardTender(Bidders objBidder);
        [OperationContract]
        List<Bidders> ViewAwardTender(Bidders objBidder);
        [OperationContract]
        List<Tender> ViewTenderstobeAwarded(Tender objTender);
        [OperationContract]
        string ManageBidderRegistration(Bidders objBidder);
        [OperationContract]
        List<Bidders> ViewBidderRegistration(Bidders objBidder);
        [OperationContract]
        List<Tender> ViewCancelledTender(Tender objTender);
        [OperationContract]
        List<Bidders> BiddersLogin(Bidders objBidder);
        [OperationContract]
        string ManageBidderLogin(Bidders objBidder);
        [OperationContract]
        List<Bidders> ViewBidders(Bidders objBidder);
        [OperationContract]
        List<Tender> FillCommonDropdown(Tender objTender);
        [OperationContract]
        List<Tender> ViewTenderDocuments(Tender objTender);
        [OperationContract]
        string UploadCorrigenderDoc(Tender objTender);
        [OperationContract]
        List<Tender> ViewAddendumorcorrigendum(Tender objTender);
        [OperationContract]
        string ManageUploadBOQ(Tender objTender);
        [OperationContract]
        List<Tender> ViewUploadBOQ(Tender objTender);
        [OperationContract]
        string ManageCommittee(Tender objTender);
        [OperationContract]
        List<Tender> ViewCommittee(Tender objTender);
        [OperationContract]
        string ManageLibrary(Tender objTender);
        [OperationContract]
        List<Tender> ViewLibrary(Tender objTender);
        [OperationContract]
        string ManageMandatoryDocs(MandatoryDoc objTender);
        [OperationContract]
        List<MandatoryDoc> ViewMandatoryDocs(MandatoryDoc objTender);
        [OperationContract]
        string ManageBidTender(Tender objTender);
        [OperationContract]
        List<Tender> ViewBidTender(Tender objTender);
        [OperationContract]
        List<Tender> NewTender(Tender objTender);
        [OperationContract]
        string ManageNewTender(Tender objTender);
        [OperationContract]
        string ManageBidderDocs(Tender objTender);
        [OperationContract]
        List<Tender> ViewBidderDocs(Tender objTender);
        [OperationContract]
        List<Tender> ViewAllDocs(Tender objTender);
        [OperationContract]
        string AddMandatoryDocument(Tender objTender);
        [OperationContract]
        List<Tender> ViewMandatoryDocument(Tender objTender);
    }
}
