using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    public partial class TenderBL : ITenderBL
    {
        public string ManageTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageTender(objTender);
        }
        public string ManageUnappliedTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageUnappliedTender(objTender);
        }
        public List<Tender> ViewUnappliedTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewUnappliedTender(objTender);
        }
        public string ManageThreeBidTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageThreeBidTender(objTender);
        }
        public List<Tender> ViewTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewTender(objTender);
        }
        public string ManageCurrentTender(CurTender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageCurrentTender(objTender);
        }
        public List<Tender> ViewCurrentTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewCurrentTender(objTender);
        }
        public string ManageOpenedTender(CurTender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageOpenedTender(objTender);
        }
        public List<Tender> ViewOpenedTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewOpenedTender(objTender);
        }
        public List<Tender> Fillddlst(Tender objfldlst)
        {
            TenderDAL obj = new TenderDAL();
            return obj.Fillddlst(objfldlst);

        }
        public List<Tender> FillWNddlst(Tender objdd)
        {
            TenderDAL obj = new TenderDAL();
            return obj.FillWNddlst(objdd);
        }
        public string AddUploadDocument(Tender objUpld)
        {
            TenderDAL obj = new TenderDAL();
            return obj.AddUploadDocument(objUpld);
        }
        public List<Tender> ViewTndrDoc(Tender objTnV)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewTndrDoc(objTnV);
        }
        public string ManageAwardTender(Bidders objBidder)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageAwardTender(objBidder);
        }
        public List<Bidders> ViewAwardTender(Bidders objBidder)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewAwardTender(objBidder);
        }
        public List<Tender> ViewTenderstobeAwarded(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewTenderstobeAwarded(objTender);
        }
        public string ManageBidderRegistration(Bidders objBidder)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageBidderRegistration(objBidder);
        }
        public List<Bidders> ViewBidderRegistration(Bidders objBidder)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewBidderRegistration(objBidder);
        }
        public List<Tender> ViewCancelledTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewCancelledTender(objTender);
        }
        public List<Bidders> BiddersLogin(Bidders objBidder)
        {
            TenderDAL obj = new TenderDAL();
            return obj.BiddersLogin(objBidder);
        }
        public string ManageBidderLogin(Bidders objBidder)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageBidderLogin(objBidder);
        }
        public List<Bidders> ViewBidders(Bidders objBidder)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewBidders(objBidder);
        }
        public List<Tender> FillCommonDropdown(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.FillCommonDropdown(objTender);
        }
        public List<Tender> ViewTenderDocuments(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewTenderDocuments(objTender);
        }
        public string UploadCorrigenderDoc(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.UploadCorrigenderDoc(objTender);
        }
        public List<Tender> ViewAddendumorcorrigendum(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewAddendumorcorrigendum(objTender);
        }
        public string ManageUploadBOQ(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageUploadBOQ(objTender);
        }
        public List<Tender> ViewUploadBOQ(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewUploadBOQ(objTender);
        }
        public string ManageCommittee(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageCommittee(objTender);
        }
        public List<Tender> ViewCommittee(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewCommittee(objTender);
        }
        public string ManageLibrary(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageLibrary(objTender);
        }
        public List<Tender> ViewLibrary(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewLibrary(objTender);
        }
        public string ManageMandatoryDocs(MandatoryDoc objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageMandatoryDocs(objTender);
        }
        public List<MandatoryDoc> ViewMandatoryDocs(MandatoryDoc objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewMandatoryDocs(objTender);
        }
        public string ManageBidTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageBidTender(objTender);
        }
        public List<Tender> ViewBidTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewBidTender(objTender);
        }
        public List<Tender> NewTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.NewTender(objTender);
        }
        public string ManageNewTender(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageNewTender(objTender);
        }
        public string ManageBidderDocs(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ManageBidderDocs(objTender);
        }
        public List<Tender> ViewBidderDocs(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewBidderDocs(objTender);
        }
        public List<Tender> ViewAllDocs(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewAllDocs(objTender);
        }
        public string AddMandatoryDocument(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.AddMandatoryDocument(objTender);
        }
        public List<Tender> ViewMandatoryDocument(Tender objTender)
        {
            TenderDAL obj = new TenderDAL();
            return obj.ViewMandatoryDocument(objTender);
        }
    }
}
